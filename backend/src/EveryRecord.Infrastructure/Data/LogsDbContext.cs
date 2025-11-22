using EveryRecord.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EveryRecord.Infrastructure.Data;

/// <summary>
/// 日志数据库上下文，用于管理日志相关实体
/// </summary>
public class LogsDbContext : DbContext
{
    /// <summary>
    /// API请求日志表
    /// </summary>
    public DbSet<ApiRequestLog> ApiRequestLogs { get; set; }

    /// <summary>
    /// 构造函数，接收DbContextOptions配置
    /// </summary>
    /// <param name="options">DbContext配置选项</param>
    public LogsDbContext(DbContextOptions<LogsDbContext> options) : base(options)
    {}

    /// <summary>
    /// 配置实体关系和其他模型配置
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // 配置ApiRequestLog实体
        modelBuilder.Entity<ApiRequestLog>(entity =>
        {
            // 配置主键
            entity.HasKey(e => e.Id);
            
            // 配置索引，提高查询性能
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => e.StatusCode);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.ClientIP);
            entity.HasIndex(e => e.CorrelationId);
            entity.HasIndex(e => new { e.RequestMethod, e.RequestPath });
            entity.HasIndex(e => e.ResponseTime);
            
            // 配置列映射和约束
            entity.Property(e => e.RequestMethod).HasMaxLength(10);
            entity.Property(e => e.RequestPath).HasMaxLength(2048);
            entity.Property(e => e.UserId).HasMaxLength(256);
            entity.Property(e => e.ClientIP).HasMaxLength(50);
            entity.Property(e => e.CorrelationId).HasMaxLength(100);
            entity.Property(e => e.ServerName).HasMaxLength(256);
            entity.Property(e => e.UserAgent).HasMaxLength(512);
        });
    }
}