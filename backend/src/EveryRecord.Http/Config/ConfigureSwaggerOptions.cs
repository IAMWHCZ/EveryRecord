using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace EveryRecord.Http.Config;

public class ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider) : IConfigureOptions<SwaggerGenOptions>
{
    public void Configure(SwaggerGenOptions options)
    {
        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, CreateInfoForApiVersion(description));
        }

        // 自定义SchemaId，包含命名空间以避免同名冲突
        options.CustomSchemaIds(type =>
            !string.IsNullOrEmpty(type.Namespace) ? $"{type.Namespace.Replace(".", "_")}_{type.Name}" : type.Name);

        // 添加隐藏Schema的DocumentFilter - 只清除Components.Schemas
        options.DocumentFilter<HideSchemaDocumentFilter>();

        // 添加处理HideInSwaggerAttribute的OperationFilter
        options.OperationFilter<HideInSwaggerOperationFilter>();

        
    }

    private OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
    {
        var info = new OpenApiInfo
        {
            Title = "EveryRecord Web API",
            Version = description.ApiVersion.ToString(),
            Description = "EveryRecord General Web API."
        };
        return info;
    }
}