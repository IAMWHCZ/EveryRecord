# HideInSwagger 特性使用指南

## 概述

`HideInSwagger` 是一个自定义特性(Attribute)，用于在 ASP.NET Core Web API 项目中隐藏指定的 API 端点，使其不在 Swagger 文档中显示。这对于隐藏内部 API、管理接口或其他不应公开的端点非常有用。
## 特性定义

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public class HideInSwaggerAttribute : Attribute
{
    public string? Reason { get; set; }
    
    public HideInSwaggerAttribute(string? reason = null)
    {
        Reason = reason;
    }
}
```

> 注意：在C#中，特性(Attribute)是一种特殊的类，用于为程序元素(如类、方法、属性等)添加元数据信息。特性本身不执行任何操作，但可以通过反射在运行时被读取和使用。HideInSwaggerAttribute(string reason)
    {
        Reason = reason;
    }
}
```

## 使用方法

### 1. 在方法上使用特性

```csharp
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    // 公开的API - 会显示在Swagger中
    [HttpGet("profile")]
    public IActionResult GetUserProfile()
    {
        return Ok("用户资料");
    }

    // 隐藏的API - 不会显示在Swagger中
    [HttpGet("internal-stats")]
    [HideInSwagger("内部统计接口，不对外暴露")]
    public IActionResult GetInternalStats()
    {
        return Ok("内部统计数据");
    }
}
```

### 2. 在控制器类上使用特性

```csharp
// 整个控制器的所有方法都会被隐藏
[ApiController]
[Route("api/[controller]")]
[HideInSwagger("内部服务控制器，不对外暴露")]
public class SystemController : ControllerBase
{
    [HttpGet("config")]
    public IActionResult GetSystemConfig()
    {
        return Ok("系统配置");
    }

    [HttpPost("maintenance")]
    public IActionResult SystemMaintenance()
    {
        return Ok("系统维护完成");
    }
}
```

### 3. 不带原因的简单隐藏

```csharp
[HttpDelete("cleanup")]
[HideInSwagger] // 不指定原因
public IActionResult CleanupData()
{
    return Ok("清理完成");
}
```

## 实现原理

`HideInSwaggerOperationFilter` 实现了 `IOperationFilter` 接口，通过反射检查API方法或控制器类上是否应用了`HideInSwagger`特性。当检测到该特性时，过滤器会修改Swagger操作信息：

1. **特性检测**：使用反射检查方法或控制器类上的`HideInSwagger`特性
2. **信息清空**：清空响应、参数和请求体内容
3. **状态标记**：添加404响应和隐藏说明
4. **可见性控制**：在Swagger文档中显示为隐藏状态

## 最佳实践

### 1. 明确指定隐藏原因
```csharp
[HideInSwagger("管理员专用接口，需要特殊权限")]
```

### 2. 命名规范
为隐藏原因提供清晰的描述，如"内部管理接口"、"系统同步接口"等

### 3. 特性应用
特性可以应用于控制器类或具体的方法上，根据需要选择合适的应用位置

### 4. 继承特性
由于特性设置了`Inherited = true`，子类会继承父类的隐藏设置

### 5. 文档说明
在代码注释中说明为什么需要隐藏特定的API端点，并在项目的README或API文档中说明使用了此特性，避免开发者困惑。

### 6. 用于以下场景
- **内部API**: 系统内部调用的接口
- **管理接口**: 管理员专用的接口
- **废弃接口**: 即将下线但仍需保留的接口

### 7. 配合权限控制
虽然Swagger中隐藏了，但仍需要实现适当的权限控制：
```csharp
[HideInSwagger("需要管理员权限")]
[Authorize(Roles = "Admin")]
[HttpDelete("user/{id}")]
public IActionResult DeleteUser(string id)
{
    // 实现代码
}
```

## 注意事项

1. **仅影响Swagger文档**: 此特性只影响API文档的显示，不会阻止API的实际调用。隐藏的API仍然可以被正常访问

2. **安全性**: 特性本身不提供安全保护，必须配合适当的认证和授权机制

3. **版本兼容性**: 确保使用的Swagger版本与过滤器实现兼容

4. **C#特性语法**: 在C#中，使用特性时可以省略"Attribute"后缀，如`[HideInSwagger]`等同于`[HideInSwaggerAttribute]`

## 示例项目结构

```
Controllers/
├── PublicController.cs          // 公开API
├── UserController.cs            // 用户相关API（部分隐藏）
└── AdminController.cs           // 管理API（部分隐藏）
```
Attributes/
└── HideInSwaggerAttribute.cs    // 特性定义

Config/
├── ConfigureSwaggerOptions.cs   // Swagger配置
├── HideInSwaggerOperationFilter.cs  // 过滤器
└── HideSchemaDocumentFilter.cs     // Schema隐藏过滤器
```

## 集成步骤

1. 添加特性类和过滤器类到项目
2. 在 `ConfigureSwaggerOptions` 中注册 `HideInSwaggerOperationFilter`
3. 在需要隐藏的API上应用特性
4. 重新编译并运行项目

这样就能够灵活地控制API文档的可见性，提高API文档的质量和安全性。