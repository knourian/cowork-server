using Microsoft.OpenApi.Models;

using Swashbuckle.AspNetCore.SwaggerGen;

namespace CoWork.Framework.AspNetCore.Swagger;

public class ResponseTypeSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        ArgumentNullException.ThrowIfNull(schema);

        ArgumentNullException.ThrowIfNull(context);

        if (context.Type.IsGenericType && context.Type.GetGenericTypeDefinition() == typeof(Response<>))
        {
            var responseType = context.Type.GetGenericArguments()[0];

            if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(List<>))
            {
                var itemType = responseType.GetGenericArguments()[0];
                var itemSchema = context.SchemaGenerator.GenerateSchema(itemType, context.SchemaRepository);
                schema.Type = "array";
                schema.Items = itemSchema;
            }
            else
            {
                schema.Reference = null;
                schema.Properties.Clear();
                schema.Type = "object";
                var props = responseType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                foreach (var prop in props)
                {
                    schema.Properties[prop.Name] =
                        context.SchemaGenerator.GenerateSchema(prop.PropertyType, context.SchemaRepository);
                }
            }
        }
    }
}