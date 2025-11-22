
using EveryRecord.Application.Interfaces.Files;
using EveryRecord.Application.Interfaces.Identity;
using EveryRecord.Application.Interfaces.Logging;
using EveryRecord.Domain.Entities.Identity;
using EveryRecord.Infrastructure.Data;
using EveryRecord.Infrastructure.Identity;
using EveryRecord.Infrastructure.Services;
using EveryRecord.Infrastructure.Services.Logging;
using EveryRecord.Shared.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TickerQ.DependencyInjection;

namespace EveryRecord.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // 注册JWT配置
        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

        // 注册LogsDbContext
        services.AddDbContext<LogsDbContext>(options =>
        {
            // 从配置中获取连接字符串，或者使用默认值
            var connectionString = configuration.GetConnectionString("LogsDb")
                ?? "Server=127.0.0.1,1433;Database=EveryRecordLogs;User Id=SA;Password=Cz18972621866!@#;TrustServerCertificate=true;";
            
            options.UseSqlServer(connectionString);
        });

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new KeyNotFoundException("DefaultConnection not found.");

            options
                .UseSqlServer(connectionString); 
        });
        
        // 添加Identity和Entity Framework存储
        services.AddIdentityCore<User>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;
        })
        .AddRoles<Role>()
        .AddEntityFrameworkStores<ApplicationDbContext>();
        
        // 注册日志服务
        services.AddScoped<ILoggerService, LoggerService>();
        
        // 注册Token服务
        services.AddScoped<ITokenService, TokenService>();

        services.AddScoped<IFileService, FileService>();

        services.AddRepositoriesWithAutoDiscovery();

        services.AddUnitOfWork<ApplicationDbContext>();

        services.AddTickerQ();
        
        return services;
    }
}