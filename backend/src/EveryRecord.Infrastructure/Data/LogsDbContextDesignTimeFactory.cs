using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace EveryRecord.Infrastructure.Data;

/// <summary>
/// LogsDbContext的设计时工厂，用于EF Core迁移工具
/// </summary>
public class LogsDbContextDesignTimeFactory : IDesignTimeDbContextFactory<LogsDbContext>
{
    public LogsDbContext CreateDbContext(string[] args)
    {
        // 创建DbContextOptions构建器
        var optionsBuilder = new DbContextOptionsBuilder<LogsDbContext>();

        // 从配置中获取连接字符串，或者使用默认值
        var connectionString =
            "Server=127.0.0.1,1433;Database=EveryRecordLogs;User Id=SA;Password=Cz18972621866!@#;TrustServerCertificate=true;";

        optionsBuilder.UseSqlServer(connectionString);

        return new LogsDbContext(optionsBuilder.Options);
    }
}