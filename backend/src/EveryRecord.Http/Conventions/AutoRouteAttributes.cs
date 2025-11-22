namespace EveryRecord.Http.Conventions;

/// <summary>
/// 自动路由特性 - 用于自动生成小驼峰路由
/// 使用方式: [AutoRouteGet("loginByCode")] 或 [AutoRoutePost("register")]
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class AutoRouteAttribute : Attribute
{
    public string RouteTemplate { get; }
    public string HttpMethod { get; }
    
    protected AutoRouteAttribute(string httpMethod, string routeTemplate)
    {
        HttpMethod = httpMethod;
        RouteTemplate = routeTemplate;
    }
}

/// <summary>
/// 自动生成GET路由
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class AutoRouteGetAttribute(string routeTemplate) : AutoRouteAttribute("GET", routeTemplate);

/// <summary>
/// 自动生成POST路由
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class AutoRoutePostAttribute(string routeTemplate) : AutoRouteAttribute("POST", routeTemplate);

/// <summary>
/// 自动生成PUT路由
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class AutoRoutePutAttribute(string routeTemplate) : AutoRouteAttribute("PUT", routeTemplate);

/// <summary>
/// 自动生成DELETE路由
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class AutoRouteDeleteAttribute(string routeTemplate) : AutoRouteAttribute("DELETE", routeTemplate);