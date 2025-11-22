namespace EveryRecord.Domain.Common;

/// <summary>
/// 领域服务接口
/// 标记所有领域服务的基础接口
/// </summary>
public interface IDomainService
{
    // 标记接口，用于依赖注入和类型标识
}

/// <summary>
/// 领域服务接口泛型版本
/// 提供特定类型的领域服务
/// </summary>
/// <typeparam name="TEntity">相关实体类型</typeparam>
public interface IDomainService<TEntity> : IDomainService
    where TEntity : Entity
{
    // 特定实体类型的领域服务
}