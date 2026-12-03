using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using CasinoApi.Models;
using CasinoApi.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace CasinoApi.Authentication;

public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "BasicAuthentication";

    private readonly IUserService _userService;

    public BasicAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IUserService userService) : base(options, logger, encoder)
    {
        _userService = userService;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var rawHeader = Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(rawHeader))
            return Task.FromResult(AuthenticateResult.Fail("Missing Authorization Header"));

        if (!AuthenticationHeaderValue.TryParse(rawHeader, out var header) ||
            !string.Equals(header.Scheme, "Basic", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization Scheme"));

        if (!TryDecodeCredentials(header.Parameter, out var username, out var password))
            return Task.FromResult(AuthenticateResult.Fail("Invalid Basic Authentication Credentials"));

        var user = _userService.ValidateCredentials(username, password);
        if (user is null)
            return Task.FromResult(AuthenticateResult.Fail("Invalid Username or Password"));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Username),
            new Claim(ClaimTypes.Name, user.Username),
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name));
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    /// <summary>Returns 401 with a WWW-Authenticate header and the shared error contract as body.</summary>
    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        var result = await HandleAuthenticateOnceSafeAsync();

        Response.StatusCode = StatusCodes.Status401Unauthorized;
        Response.Headers.WWWAuthenticate = "Basic realm=\"Casino API\", charset=\"UTF-8\"";
        await Response.WriteAsJsonAsync(new ErrorResponse(
            ErrorCodes.Unauthorized,
            result.Failure?.Message ?? "Authentication required."));
    }

    private static bool TryDecodeCredentials(string? encoded, out string username, out string password)
    {
        username = password = string.Empty;
        if (string.IsNullOrWhiteSpace(encoded))
            return false;

        string decoded;
        try
        {
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
        }
        catch (FormatException)
        {
            return false;
        }

        var separator = decoded.IndexOf(':');
        if (separator <= 0)
            return false;

        username = decoded[..separator];
        password = decoded[(separator + 1)..];
        return true;
    }
}
