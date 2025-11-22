using EveryRecord.Domain.Entities;
using EveryRecord.Infrastructure.Data;
using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace EveryRecord.Http.Middleware;

public class RequestLoggingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, LogsDbContext logsDbContext)
    {
        var stopwatch = Stopwatch.StartNew();
        var request = context.Request;

        // 生成关联ID
        var correlationId = Guid.NewGuid();
        context.TraceIdentifier = correlationId.ToString();

        // 获取用户信息
        var userId = GetUserId(context.User);
        var userAgent = request.Headers.UserAgent.ToString();
        var clientIp = GetClientIpAddress(context);

        // 创建API请求日志对象
        var apiLog = new ApiRequestLog
        {
            
            Timestamp = DateTime.UtcNow,
            RequestMethod = request.Method,
            RequestPath = request.Path.ToString(),
            UserId = userId,
            UserAgent = userAgent,
            ClientIP = clientIp,
            ServerName = Environment.MachineName,
            Environment = context.RequestServices.GetRequiredService<IHostEnvironment>().EnvironmentName,
            CorrelationId = correlationId.ToString(),
            IsSuccess = true
        };

        // 保存原始响应流，使其在finally块中也可用
        var originalResponseBodyStream = context.Response.Body;

        try
        {
            // 创建API请求日志对象，不记录额外的日志消息

            // 记录请求体（如果需要）
            if (ShouldLogRequestBody(request))
            {
                request.EnableBuffering();
                using var reader = new StreamReader(request.Body, Encoding.UTF8, true, 1024, true);
                var requestBody = await reader.ReadToEndAsync();
                // 重置流位置
                request.Body.Position = 0;

                if (!string.IsNullOrWhiteSpace(requestBody))
                {
                    apiLog.RequestBody = requestBody;
                    // 记录请求体到API日志对象，不记录额外的日志消息
                }
            }

            // 创建响应体流的副本以记录响应
            using var responseBodyMemoryStream = new MemoryStream();
            context.Response.Body = responseBodyMemoryStream;

            await next(context);

            stopwatch.Stop();
            var statusCode = context.Response.StatusCode;

            // 更新响应时间和状态码
            apiLog.StatusCode = statusCode;
            apiLog.ResponseTime = (int)stopwatch.ElapsedMilliseconds;
            apiLog.IsSuccess = statusCode is >= 200 and < 400;

            // 记录响应体（如果需要）
            if (ShouldLogResponseBody(context.Response))
            {
                responseBodyMemoryStream.Position = 0;
                var responseBody = await new StreamReader(responseBodyMemoryStream).ReadToEndAsync();

                // 重置流位置以便写入原始流
                responseBodyMemoryStream.Position = 0;
                await responseBodyMemoryStream.CopyToAsync(originalResponseBodyStream);

                if (!string.IsNullOrWhiteSpace(responseBody))
                {
                    apiLog.ResponseBody = responseBody;
                    // 记录响应体到数据库日志对象
                }
            }
            else
            {
                // 复制响应体到原始流
                responseBodyMemoryStream.Position = 0;
                await responseBodyMemoryStream.CopyToAsync(originalResponseBodyStream);
            }
            await LogApiRequestAsync(apiLog, logsDbContext);
        }

        catch (Exception ex)
        {
            stopwatch.Stop();

            // 更新错误信息
            apiLog.StatusCode = 500;
            apiLog.ResponseTime = (int)stopwatch.ElapsedMilliseconds;
            apiLog.IsSuccess = false;
            apiLog.ErrorMessage = ex.Message;

            // 获取作用域服务LogsDbContext并记录请求详情
            using var scope = context.RequestServices.CreateScope();
            await LogApiRequestAsync(apiLog, logsDbContext);

            // 只记录到ApiRequestLogs表，不记录额外的日志消息
            throw;
        }

        finally
        {
            // 确保响应流被恢复
            context.Response.Body = originalResponseBodyStream;
        }
    }

    private async Task LogApiRequestAsync(ApiRequestLog? apiLog, LogsDbContext logsDbContext)
    {
        if (apiLog == null)
            return;

        try
        {
            // 创建数据库日志实体
            var dbLog = new ApiRequestLog
            {
                Timestamp = apiLog.Timestamp,
                RequestMethod = apiLog.RequestMethod,
                RequestPath = apiLog.RequestPath,
                RequestHeaders = apiLog.RequestHeaders,
                RequestBody = apiLog.RequestBody,
                StatusCode = apiLog.StatusCode,
                ResponseHeaders = apiLog.ResponseHeaders,
                ResponseBody = apiLog.ResponseBody,
                ResponseTime = apiLog.ResponseTime,
                UserId = apiLog.UserId,
                UserAgent = apiLog.UserAgent,
                ClientIP = apiLog.ClientIP,
                ServerName = apiLog.ServerName,
                Environment = apiLog.Environment,
                IsSuccess = apiLog.IsSuccess,
                ErrorMessage = apiLog.ErrorMessage,
                CorrelationId = apiLog.CorrelationId,
                Properties = apiLog.Properties
            };

            // 添加到数据库上下文
            await logsDbContext.AddAsync(dbLog);
            // 保存更改
            await logsDbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            // 记录数据库操作错误，但不影响主流程
            Console.WriteLine($"Failed to save API request log: {ex.Message}");
        }
    }

    private string? GetUserId(ClaimsPrincipal user)
    {
        if (user?.Identity?.IsAuthenticated == true)
        {
            // 尝试获取用户ID声明
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier) ??
                              user.FindFirst("sub") ??
                              user.FindFirst(ClaimTypes.Name);

            return userIdClaim?.Value;
        }

        return "Anonymous";
    }

    private string GetClientIpAddress(HttpContext context)
    {
        if (context == null) return "Unknown";

        // 尝试获取真实IP地址（考虑代理和负载均衡器）
        var ipAddress = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = context.Request.Headers["X-Real-IP"].FirstOrDefault();
        }

        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = context.Connection.RemoteIpAddress?.ToString();
        }

        return ipAddress ?? "Unknown";
    }

    private bool ShouldLogRequestBody(HttpRequest request)
    {

        // 只记录特定类型的请求和内容类型
        var contentTypesToLog = new[] { "application/json", "application/xml", "text/plain" };
        var methodsToLog = new[] { "POST", "PUT", "PATCH" };

        return methodsToLog.Contains(request.Method) &&
               contentTypesToLog.Any(ct => request.ContentType?.Contains(ct) == true);
    }

    private bool ShouldLogResponseBody(HttpResponse response)
    {
        // 只记录特定内容类型的响应
        var contentTypesToLog = new[] { "application/json", "application/xml", "text/plain" };
        return contentTypesToLog.Any(ct => response.ContentType?.Contains(ct) == true) &&
               response.Body.Length < 1024 * 1024; // 限制响应体大小为1MB
    }

    private string SanitizeRequestBody(string body, PathString path)
    {
        try
        {
            // 敏感路径列表
            var sensitivePaths = new[] { "/auth", "/login", "/register", "/password" };
            if (sensitivePaths.Any(p => path.Value != null && path.Value.Contains(p, StringComparison.OrdinalIgnoreCase)))
            {
                return "[Sanitized sensitive request body]";
            }

            // 尝试解析为JSON并移除敏感字段
            var json = JsonDocument.Parse(body);
            var sanitized = new Dictionary<string, object>();

            foreach (var property in json.RootElement.EnumerateObject())
            {
                var propertyName = property.Name.ToLower();
                if (IsSensitiveField(propertyName))
                {
                    sanitized[property.Name] = "[REDACTED]";
                }
                else
                {
                    sanitized[property.Name] = property.Value.ToString();
                }
            }

            return JsonSerializer.Serialize(sanitized);
        }
        catch
        {
            return "[Unable to sanitize request body]";
        }
    }

    private string SanitizeResponseBody(string body, int statusCode)
    {
        try
        {
            // 对于错误响应，只记录状态码和简短消息
            if (statusCode >= 400)
            {
                return $"[Error response: StatusCode={statusCode}]";
            }

            // 对于大响应，截断它
            if (body.Length > 500)
            {
                return body[..500] + "... [Truncated]";
            }

            return body;
        }
        catch
        {
            return "[Unable to sanitize response body]";
        }
    }

    private bool IsSensitiveField(string fieldName)
    {
        var sensitiveFields = new[]
            { "password", "pass", "pwd", "token", "secret", "key", "credit", "card", "cvv", "expiry" };
        return sensitiveFields.Any(sf => fieldName.Contains(sf, StringComparison.OrdinalIgnoreCase));
    }

    private string SerializeProperties(ApiRequestLog apiLog)
    {
        try
        {
            var properties = new Dictionary<string, object>
            {
                { "RequestScheme", apiLog.RequestMethod },
                { "RequestQueryString", apiLog.RequestPath },
                { "IsAjaxRequest", false },
                { "RequestSize", 0 },
                { "ResponseSize", 0 }
            };

            return JsonSerializer.Serialize(properties);
        }
        catch
        {
            return "{}";
        }
    }
}