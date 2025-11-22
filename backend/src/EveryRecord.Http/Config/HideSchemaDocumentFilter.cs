using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.OpenApi;

namespace EveryRecord.Http.Config;

/// <summary>
/// 自定义DocumentFilter，用于隐藏Swagger文档中的Schema部分
/// 简化版本，只清除Components.Schemas
/// </summary>
public class HideSchemaDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        // 隐藏components中的schemas部分
        swaggerDoc.Components?.Schemas?.Clear();
    }
}