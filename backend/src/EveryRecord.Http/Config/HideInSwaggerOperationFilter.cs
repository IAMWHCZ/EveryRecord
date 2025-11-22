using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;
using EveryRecord.Http.Attributes;

namespace EveryRecord.Http.Config;

/// <summary>
/// Swagger OperationFilter，用于处理HideInSwagger特性
/// 根据特性设置隐藏指定的API操作
/// </summary>
public class HideInSwaggerOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // 检查方法上是否有HideInSwagger特性
        var hideAttribute = context.MethodInfo.GetCustomAttributes(typeof(HideInSwaggerAttribute), true)
            .FirstOrDefault() as HideInSwaggerAttribute;

        // 检查控制器类上是否有HideInSwagger特性
        var controllerHideAttribute = context.MethodInfo.DeclaringType?.GetCustomAttributes(typeof(HideInSwaggerAttribute), true)
            .FirstOrDefault() as HideInSwaggerAttribute;

        // 如果方法或控制器标记了HideInSwagger特性，则通过清空操作信息来隐藏
        if (hideAttribute != null || controllerHideAttribute != null)
        {
            // 通过移除所有响应来使操作在Swagger UI中不可见
            operation.Responses?.Clear();
            
            // 添加一个空的响应，这样操作仍然存在但看起来无效
            operation.Responses?.Add("404", new OpenApiResponse 
            { 
                Description = "API已隐藏" 
            });
            
            // 添加说明信息
            var reason = hideAttribute?.Reason ?? controllerHideAttribute?.Reason ?? "内部API";
            operation.Summary = $"[已隐藏] {operation.Summary ?? ""}";
            operation.Description = $"此API已被隐藏，原因：{reason}";
            
            // 清空参数，使其看起来不可用
            operation.Parameters?.Clear();

            // 如果有请求体，也清空
            operation.RequestBody?.Content?.Clear();
        }
    }
}