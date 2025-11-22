using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace StreamingAPI.Swagger
{
    // OperationFilter to support IFormFile multipart/form-data in Swagger UI
    public class FileUploadOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var fileParams = context.MethodInfo.GetParameters().Where(p => p.ParameterType == typeof(IFormFile) || p.ParameterType == typeof(IFormFileCollection));
            if (!fileParams.Any()) return;

            // ensure request body is initialized
            operation.RequestBody = operation.RequestBody ?? new OpenApiRequestBody();

            var mediaType = new OpenApiMediaType
            {
                Schema = new OpenApiSchema
                {
                    Type = "object",
                    Properties = fileParams.ToDictionary(
                        p => p.Name ?? "file",
                        p => (OpenApiSchema)new OpenApiSchema { Type = "string", Format = "binary" }
                    )
                }
            };

            operation.RequestBody.Content["multipart/form-data"] = mediaType;
        }
    }
}
