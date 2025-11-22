using System.Threading.Tasks;

namespace EveryRecord.Domain.Events;

/// <summary>
/// 领域事件处理器接口
/// </summary>
/// <typeparam name="TDomainEvent">领域事件类型</typeparam>
public interface IDomainEventHandler<in TDomainEvent> where TDomainEvent : DomainEvent
{
    /// <summary>
    /// 处理领域事件
    /// </summary>
    /// <param name="domainEvent">领域事件</param>
    /// <returns>异步任务</returns>
    Task HandleAsync(TDomainEvent domainEvent);
}