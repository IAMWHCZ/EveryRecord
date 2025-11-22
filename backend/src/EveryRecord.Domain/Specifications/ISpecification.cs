using System.Linq.Expressions;

namespace EveryRecord.Domain.Specifications;

/// <summary>
/// 规范接口，用于定义查询条件
/// 实现规范模式，使查询逻辑可复用和组合
/// </summary>
/// <typeparam name="T">实体类型</typeparam>
public interface ISpecification<T>
{
    /// <summary>
    /// 查询条件表达式
    /// </summary>
    Expression<Func<T, bool>>? Criteria { get; }

    /// <summary>
    /// 排序表达式集合
    /// </summary>
    List<(Expression<Func<T, object>> KeySelector, bool IsDescending)> OrderByExpressions { get; }

    /// <summary>
    /// 要包含的关联实体
    /// </summary>
    List<Expression<Func<T, object>>> Includes { get; }

    /// <summary>
    /// 要选择的投影表达式
    /// </summary>
    Expression<Func<T, object>>? Selector { get; }

    /// <summary>
    /// 是否启用分页
    /// </summary>
    bool IsPagingEnabled { get; }

    /// <summary>
    /// 页码（从0开始）
    /// </summary>
    int PageIndex { get; }

    /// <summary>
    /// 每页大小
    /// </summary>
    int PageSize { get; }
}