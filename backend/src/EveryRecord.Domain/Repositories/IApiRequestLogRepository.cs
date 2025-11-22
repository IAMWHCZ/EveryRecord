using EveryRecord.Domain.Entities;

namespace EveryRecord.Domain.Repositories;

/// <summary>
/// API请求日志仓库接口，定义日志相关的数据操作功能
/// </summary>
public interface IApiRequestLogRepository : IRepository<ApiRequestLog>
{
    /// <summary>
    /// 根据状态码获取日志
    /// </summary>
    /// <param name="statusCode">HTTP状态码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>符合条件的日志集合</returns>
    Task<IEnumerable<ApiRequestLog>> GetByStatusCodeAsync(int statusCode, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据时间段获取日志
    /// </summary>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>符合条件的日志集合</returns>
    Task<IEnumerable<ApiRequestLog>> GetByTimeRangeAsync(DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取最近的N条日志
    /// </summary>
    /// <param name="count">日志数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>最近的日志集合，按时间倒序排列</returns>
    Task<IEnumerable<ApiRequestLog>> GetRecentLogsAsync(int count, CancellationToken cancellationToken = default);
}