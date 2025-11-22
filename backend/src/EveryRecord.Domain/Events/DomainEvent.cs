using System;

namespace EveryRecord.Domain.Events;

/// <summary>
/// 领域事件基类
/// </summary>
public abstract class DomainEvent
{
    /// <summary>
    /// 事件ID
    /// </summary>
    public Guid Id { get; } = Guid.NewGuid();

    /// <summary>
    /// 事件发生时间
    /// </summary>
    public DateTime OccurredAt { get; } = DateTime.UtcNow;

    /// <summary>
    /// 事件源（触发事件的实体ID）
    /// </summary>
    public Guid SourceId { get; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="sourceId">事件源ID</param>
    protected DomainEvent(Guid sourceId)
    {
        SourceId = sourceId;
    }
}