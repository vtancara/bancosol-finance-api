using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace BancoSol.Finance.Api;

/// <summary>Errores de formato en español, sin exponer tipos internos de .NET.</summary>
public static class ValidationResponses
{
    public static void ConfigureMvc(MvcOptions options)
    {
        options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider());
        options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
            (value, field) => $"El valor '{value}' no es válido para {field}.");
        options.ModelBindingMessageProvider.SetNonPropertyAttemptedValueIsInvalidAccessor(
            value => $"El valor '{value}' no es válido.");
    }

    public static void ConfigureApiBehavior(ApiBehaviorOptions options) =>
        options.InvalidModelStateResponseFactory = context =>
        {
            var invalid = context.ModelState.Where(e => e.Value!.Errors.Count > 0).ToList();
            // Si el JSON no se pudo leer (claves "$..."), el resto de errores solo confunde
            var jsonErrors = invalid.Where(e => e.Key.StartsWith('$')).ToList();

            var errors = jsonErrors.Count > 0
                ? jsonErrors.ToDictionary(
                    e => e.Key,
                    _ => new[] { "JSON mal formado o valor con tipo/formato inválido (fechas: YYYY-MM-DD)." })
                : invalid.ToDictionary(
                    e => e.Key,
                    e => e.Value!.Errors.Select(x => x.ErrorMessage).ToArray());

            var factory = context.HttpContext.RequestServices
                .GetRequiredService<Microsoft.AspNetCore.Mvc.Infrastructure.ProblemDetailsFactory>();
            var problem = factory.CreateProblemDetails(context.HttpContext,
                StatusCodes.Status400BadRequest, "Solicitud inválida", detail: "Revise los campos indicados en 'errors'.");
            problem.Extensions["errors"] = errors;

            return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
        };
}
