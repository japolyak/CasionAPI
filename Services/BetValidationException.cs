namespace CasinoApi.Services;

/// <summary>
/// Thrown when a bet breaks a business rule. Derives from <see cref="ArgumentException"/>
/// as the spec requires, and carries a machine-readable <see cref="Code"/>.
/// </summary>
public class BetValidationException : ArgumentException
{
    public string Code { get; }

    public BetValidationException(string code, string message) : base(message)
    {
        Code = code;
    }
}
