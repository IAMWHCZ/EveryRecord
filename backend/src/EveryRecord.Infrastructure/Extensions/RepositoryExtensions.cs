using EveryRecord.Infrastructure.Data;
using EveryRecord.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using EveryRecord.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EveryRecord.Infrastructure.Extensions
{
    /// <summary>
    /// 仓库依赖注入扩展方法
    /// </summary>
    public static class RepositoryExtensions
    {
        /// <summary>
        /// 添加仓库服务到依赖注入容器
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <returns>服务集合</returns>
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            // 注册UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork<LogsDbContext>>();
        
            // 注册具体的仓库实现
            services.AddScoped<IApiRequestLogRepository, ApiRequestLogRepository>();
        
            return services;
        }

        /// <summary>
        /// 自动扫描并注册所有仓库实现（基于约定）
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <returns>服务集合</returns>
        public static IServiceCollection AddRepositoriesWithAutoDiscovery(this IServiceCollection services)
        {
            // 获取当前程序集
            var assembly = Assembly.GetExecutingAssembly();
        
            // 注册UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork<ApplicationDbContext>>();
        
            // 查找所有实现了IRepository接口的类
            var repositoryTypes = assembly.GetTypes()
                .Where(type => type is { IsClass: true, IsAbstract: false } && 
                               type.GetInterfaces().Any(i => 
                                   i.IsGenericType && 
                                   i.GetGenericTypeDefinition() == typeof(IRepository<>)));
        
            // 注册所有仓库实现
            foreach (var repositoryType in repositoryTypes)
            {
                // 获取实现的接口（排除泛型接口的基接口）
                var interfaces = repositoryType.GetInterfaces()
                    .Where(i => i != typeof(IRepository<>).MakeGenericType(
                        repositoryType.BaseType!.GetGenericArguments()[0]));
            
                foreach (var @interface in interfaces)
                {
                    services.AddScoped(@interface, repositoryType);
                }
            }
        
            return services;
        }

        /// <summary>
        /// 为指定的DbContext添加UnitOfWork
        /// </summary>
        /// <typeparam name="TDbContext">数据库上下文类型</typeparam>
        /// <param name="services">服务集合</param>
        /// <returns>服务集合</returns>
        public static IServiceCollection AddUnitOfWork<TDbContext>(this IServiceCollection services)
            where TDbContext : DbContext
        {
            services.AddScoped<IUnitOfWork, UnitOfWork<TDbContext>>();
            services.AddScoped<IUnitOfWork<TDbContext>, UnitOfWork<TDbContext>>();
        
            return services;
        }
        }
    }
    
    /// <summary>
    /// 特定数据库上下文的工作单元接口
    /// </summary>
    /// <typeparam name="TDbContext">数据库上下文类型</typeparam>
    public interface IUnitOfWork<out TDbContext> : IUnitOfWork
        where TDbContext : DbContext
    {
        /// <summary>
        /// 获取数据库上下文
        /// </summary>
        TDbContext DbContext { get; }
    }