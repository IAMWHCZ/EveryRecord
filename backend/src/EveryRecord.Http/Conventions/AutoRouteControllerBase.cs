namespace EveryRecord.Http.Conventions;

/// <summary>
/// 基础控制器 - 不使用[ApiController]特性以避免严格路由要求
/// 使用传统控制器模式，支持约定式路由
/// </summary>
[Route("api/[controller]")]
public abstract class AutoRouteControllerBase : Controller
{
    /// <summary>
    /// 获取当前API版本
    /// </summary>
    protected virtual string ApiVersion
    {
        get
        {
            var versionAttr = GetType().GetCustomAttributes(typeof(ApiVersionAttribute), false)
                .FirstOrDefault() as ApiVersionAttribute;

            return versionAttr?.Versions.Any() == true ? versionAttr.Versions[0].ToString() : "1.0";
        }
    }

    /// <summary>
    /// 创建标准化的成功响应
    /// </summary>
    /// <param name="data">响应数据</param>
    /// <param name="message">成功消息</param>
    protected IActionResult Success(object? data = null, string message = "操作成功")
    {
        return Ok(new
        {
            Success = true,
            Message = message,
            Data = data,
            Version = ApiVersion,
            Timestamp = DateTime.UtcNow
        });
    }

    /// <summary>
    /// 创建标准化的错误响应
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="statusCode">HTTP状态码</param>
    protected IActionResult Error(string message, int statusCode = 400)
    {
        return StatusCode(statusCode, new
        {
            Success = false,
            Message = message,
            Data = (object?)null,
            Version = ApiVersion,
            Timestamp = DateTime.UtcNow
        });
    }
}