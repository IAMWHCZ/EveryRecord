using Microsoft.EntityFrameworkCore;using Microsoft.Extensions.DependencyInjection;using System.Threading.Tasks;

namespace EveryRecord.Infrastructure.Data;

/// <summary>
/// LogsDbContext迁移相关配置和工具方法
/// </summary>
public static class LogsDbContextMigrations
{
    /// <summary>
    /// 应用数据库迁移
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    /// <returns>异步任务</returns>
    public static async Task ApplyMigrationsAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        using var context = scope.ServiceProvider.GetRequiredService<LogsDbContext>();
        
        // 应用所有待处理的迁移
        await context.Database.MigrateAsync();
    }
    
    /// <summary>
    /// 确保数据库已创建
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    /// <returns>异步任务</returns>
    public static async Task EnsureDatabaseCreatedAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        using var context = scope.ServiceProvider.GetRequiredService<LogsDbContext>();
        
        // 确保数据库已创建
        await context.Database.EnsureCreatedAsync();
    }
}