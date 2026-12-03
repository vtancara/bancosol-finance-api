using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace BancoSol.Finance.Api.Swagger;

/// <summary>Ejemplo de respuesta de error que se muestra en Swagger (CU 6).</summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class ProblemExampleAttribute(int status, string title, string detail) : Attribute
{
    public int Status => status;
    public string Title => title;
    public string Detail => detail;
}

public sealed class ProblemExampleFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        foreach (var example in context.MethodInfo.GetCustomAttributes(false).OfType<ProblemExampleAttribute>())
        {
            if (operation.Responses?.TryGetValue(example.Status.ToString(), out var response) != true
                || response?.Content is null)
                continue;

            foreach (var mediaType in response.Content.Values.OfType<OpenApiMediaType>())
                mediaType.Example = new JsonObject
                {
                    ["title"] = example.Title,
                    ["status"] = example.Status,
                    ["detail"] = example.Detail
                };
        }
    }
}
