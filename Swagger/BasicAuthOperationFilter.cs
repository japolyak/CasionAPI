using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CasinoApi.Swagger;

/// <summary>
/// Adds the Basic security requirement only to endpoints that require authorization,
/// so public endpoints are not shown with a lock in Swagger UI.
/// </summary>
public sealed class BasicAuthOperationFilter : IOperationFilter
{
    public const string SecuritySchemeId = "basic";

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;
        var requiresAuth = metadata.OfType<IAuthorizeData>().Any()
                           && !metadata.OfType<IAllowAnonymous>().Any();
        if (!requiresAuth)
            return;

        operation.Security ??= new List<OpenApiSecurityRequirement>();
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = SecuritySchemeId }
            }] = Array.Empty<string>()
        });
    }
}
