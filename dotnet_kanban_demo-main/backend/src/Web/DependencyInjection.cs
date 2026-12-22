using System.Text.Json.Serialization;

namespace Kanban.Web;

public static class DependencyInjection
{
    public static void AddWebServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddProblemDetails();
        builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
        builder.Services.AddOpenApi(options => options.AddOperationTransformer((operation, context, _) =>
        {
            if (context.Description.HttpMethod == "POST")
            {
                operation.Parameters ??= [];
                operation.Parameters.Add(new Microsoft.OpenApi.OpenApiParameter
                {
                    Name = "Idempotency-Key",
                    In = Microsoft.OpenApi.ParameterLocation.Header,
                    Required = true,
                    Description = "Use a unique key for each creation and reuse it for retries.",
                    Schema = new Microsoft.OpenApi.OpenApiSchema
                    {
                        Type = Microsoft.OpenApi.JsonSchemaType.String,
                        MinLength = 1,
                        MaxLength = 128
                    }
                });
            }
            return Task.CompletedTask;
        }));
        builder.Services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        // Explicit deployment origins; no wildcard with sensitive APIs.
        var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? ["http://localhost:5173"];
        builder.Services.AddCors(options => options.AddPolicy("frontend", p =>
            p.WithOrigins(origins).AllowAnyMethod().AllowAnyHeader()));
    }
}
