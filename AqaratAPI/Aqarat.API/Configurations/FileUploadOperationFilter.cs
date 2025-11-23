using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

public class FileUploadOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.RequestBody == null || context.MethodInfo.GetCustomAttribute<ConsumesAttribute>()?.ContentTypes.Contains("multipart/form-data") != true)
            return;

        var schema = new OpenApiSchema
        {
            Type = "object",
            Properties = new Dictionary<string, OpenApiSchema>()
        };

        var properties = context.MethodInfo
            .GetParameters()
            .SelectMany(p => p.ParameterType.GetProperties());

        foreach (var property in properties)
        {
            if (property.PropertyType == typeof(IFormFile))
            {
                schema.Properties.Add(property.Name, new OpenApiSchema
                {
                    Type = "string",
                    Format = "binary"
                });
            }
            else if (typeof(IEnumerable<IFormFile>).IsAssignableFrom(property.PropertyType))
            {
                schema.Properties.Add(property.Name, new OpenApiSchema
                {
                    Type = "array",
                    Items = new OpenApiSchema
                    {
                        Type = "string",
                        Format = "binary"
                    }
                });
            }
            else if (property.PropertyType.IsClass && property.PropertyType != typeof(string))
            {
                foreach (var subProperty in property.PropertyType.GetProperties())
                {
                    if (subProperty.PropertyType == typeof(IFormFile))
                    {
                        schema.Properties.Add($"{property.Name}.{subProperty.Name}", new OpenApiSchema
                        {
                            Type = "string",
                            Format = "binary"
                        });
                    }
                }
            }
        }

        operation.RequestBody = new OpenApiRequestBody
        {
            Content = new Dictionary<string, OpenApiMediaType>
            {
                ["multipart/form-data"] = new OpenApiMediaType
                {
                    Schema = schema
                }
            }
        };
    }
}