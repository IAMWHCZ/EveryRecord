using EveryRecord.Domain.Entities;
using EveryRecord.Domain.Repositories;
using EveryRecord.Infrastructure.Data;

namespace EveryRecord.Infrastructure.Repositories;

/// <summary>
/// API请求日志仓库，提供日志相关的数据操作功能
/// </summary>
public class ApiRequestLogRepository : RepositoryBase<ApiRequestLog, LogsDbContext>, IApiRequestLogRepository
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">日志数据库上下文实例</param>
    public ApiRequestLogRepository(LogsDbContext dbContext) 
        : base(dbContext)
    {}

    /// <summary>
    /// 根据状态码获取日志
    /// </summary>
    /// <param name="statusCode">HTTP状态码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>符合条件的日志集合</returns>
    public async Task<IEnumerable<ApiRequestLog>> GetByStatusCodeAsync(int statusCode, CancellationToken cancellationToken = default)
    {
        return await ExecuteQueryAsync(query => query.Where(log => log.StatusCode == statusCode), cancellationToken);
    }

    /// <summary>
    /// 根据时间段获取日志
    /// </summary>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>符合条件的日志集合</returns>
    public async Task<IEnumerable<ApiRequestLog>> GetByTimeRangeAsync(DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default)
    {
        return await ExecuteQueryAsync(query => query.Where(log => log.Timestamp >= startTime && log.Timestamp <= endTime), cancellationToken);
    }

    /// <summary>
    /// 获取最近的N条日志
    /// </summary>
    /// <param name="count">日志数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>最近的日志集合，按时间倒序排列</returns>
    public async Task<IEnumerable<ApiRequestLog>> GetRecentLogsAsync(int count, CancellationToken cancellationToken = default)
    {
        return await ExecuteQueryAsync(query => query.OrderByDescending(log => log.Timestamp).Take(count), cancellationToken);
    }
}