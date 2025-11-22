# Serilog集成SQL Server配置指南

## 概述
EveryRecord项目已成功集成Serilog日志系统，支持将日志存储到SQL Server数据库。

## 配置结构

### 1. 配置文件
- `appsettings.json` - 基础配置
- `appsettings.Development.json` - 开发环境配置
- `appsettings.Production.json` - 生产环境配置

### 2. 日志存储
- **控制台输出**: 开发环境实时查看
- **文件存储**: 按日期滚动保存到本地文件
- **SQL Server**: 结构化存储到数据库

## 数据库表结构

### Logs表字段说明
```sql
[Id] INT IDENTITY(1,1) PRIMARY KEY          -- 主键
[Message] NVARCHAR(128) NOT NULL            -- 日志消息
[MessageTemplate] NVARCHAR(256) NULL      -- 消息模板
[Level] NVARCHAR(128) NOT NULL            -- 日志级别
[TimeStamp] DATETIME NOT NULL               -- 时间戳
[Exception] NVARCHAR(1024) NULL            -- 异常信息
[UserId] NVARCHAR(128) NULL                -- 用户ID
[RequestPath] NVARCHAR(256) NULL          -- 请求路径
[RequestMethod] NVARCHAR(10) NULL         -- 请求方法
[SourceContext] NVARCHAR(256) NULL        -- 来源上下文
[MachineName] NVARCHAR(128) NULL          -- 机器名
[ThreadId] INT NULL                        -- 线程ID
[Application] NVARCHAR(128) NULL          -- 应用名称
[Environment] NVARCHAR(50) NULL          -- 环境名称
```

## 测试API端点

### 1. 测试日志级别
```
GET /api/v1/TestLogging/test-levels
```
测试不同级别的日志记录（Debug, Information, Warning, Error, Critical）。

### 2. 测试日志服务
```
GET /api/v1/TestLogging/test-service
```
测试通过ILoggerService接口记录日志。

### 3. 测试用户日志
```
GET /api/v1/TestLogging/test-user-logs
```
测试带用户ID的日志记录。

### 4. 测试性能日志
```
GET /api/v1/TestLogging/test-performance
```
测试性能监控日志。

### 5. 测试SQL存储
```
GET /api/v1/TestLogging/test-sql-logging
```
测试日志存储到SQL Server。

## 使用示例

### 在控制器中使用
```csharp
private readonly ILoggerService _loggerService;

public MyController(ILoggerService loggerService)
{
    _loggerService = loggerService;
}

[HttpGet("test")]
public IActionResult Test()
{
    _loggerService.LogInformation("用户访问了测试接口");
    return Ok("测试完成");
}
```

### 记录用户相关日志
```csharp
public IActionResult UserAction(string userId)
{
    _loggerService.LogInformationWithUser(userId, "用户执行了某个操作");
    return Ok("操作完成");
}
```

## 配置说明

### 开发环境
- 最小日志级别: Debug
- 输出: 控制台 + 文件
- 文件路径: `logs/log-.txt`
- 保留天数: 7天

### 生产环境
- 最小日志级别: Information
- 输出: 文件 + SQL Server
- 文件路径: `logs/log-.txt`
- 保留天数: 30天
- SQL Server: 连接字符串在配置文件中设置

## 性能优化

### 数据库索引
已创建以下索引优化查询性能：
- IX_Logs_Timestamp - 按时间戳降序
- IX_Logs_Level - 按日志级别
- IX_Logs_UserId - 按用户ID
- IX_Logs_RequestPath - 按请求路径

### 日志清理
提供了存储过程`sp_CleanupOldLogs`用于清理旧日志：
```sql
EXEC sp_CleanupOldLogs @DaysToKeep = 30
```

## 注意事项

1. **连接字符串**: 确保在配置文件中正确设置SQL Server连接字符串
2. **权限**: 确保数据库用户有创建表和写入数据的权限
3. **性能**: 在高并发场景下，考虑使用异步日志写入
4. **存储**: 定期清理旧日志以避免数据库存储空间不足
5. **安全**: 避免在日志中记录敏感信息如密码、密钥等

## 故障排除

### 日志不写入数据库
1. 检查连接字符串是否正确
2. 确认数据库表是否存在
3. 查看控制台或文件日志获取错误信息
4. 检查Serilog配置是否正确加载

### 性能问题
1. 检查数据库索引是否存在
2. 考虑调整日志级别过滤
3. 监控数据库写入性能
4. 考虑使用批量写入