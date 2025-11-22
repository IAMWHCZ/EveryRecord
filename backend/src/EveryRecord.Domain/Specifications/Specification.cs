using System.Linq.Expressions;

namespace EveryRecord.Domain.Specifications;

/// <summary>
/// 规范基类，提供构建查询规范的便捷方法
/// </summary>
/// <typeparam name="T">实体类型</typeparam>
public abstract class Specification<T> : ISpecification<T>
{
    /// <summary>
    /// 查询条件表达式
    /// </summary>
    public Expression<Func<T, bool>>? Criteria { get; protected set; }

    /// <summary>
    /// 排序表达式集合
    /// </summary>
    public List<(Expression<Func<T, object>> KeySelector, bool IsDescending)> OrderByExpressions { get; } = [];

    /// <summary>
    /// 要包含的关联实体
    /// </summary>
    public List<Expression<Func<T, object>>> Includes { get; } = [];

    /// <summary>
    /// 要选择的投影表达式
    /// </summary>
    public Expression<Func<T, object>>? Selector { get; protected set; }

    /// <summary>
    /// 是否启用分页
    /// </summary>
    public bool IsPagingEnabled { get; protected set; } = false;

    /// <summary>
    /// 页码（从0开始）
    /// </summary>
    public int PageIndex { get; protected set; } = 0;

    /// <summary>
    /// 每页大小
    /// </summary>
    public int PageSize { get; protected set; } = 0;

    /// <summary>
    /// 设置查询条件
    /// </summary>
    /// <param name="criteria">查询条件表达式</param>
    protected void SetCriteria(Expression<Func<T, bool>> criteria)
    {
        Criteria = criteria;
    }

    /// <summary>
    /// 添加升序排序
    /// </summary>
    /// <param name="keySelector">排序键选择器</param>
    protected void AddOrderBy(Expression<Func<T, object>> keySelector)
    {
        OrderByExpressions.Add((keySelector, false));
    }

    /// <summary>
    /// 添加降序排序
    /// </summary>
    /// <param name="keySelector">排序键选择器</param>
    protected void AddOrderByDescending(Expression<Func<T, object>> keySelector)
    {
        OrderByExpressions.Add((keySelector, true));
    }

    /// <summary>
    /// 添加关联实体包含
    /// </summary>
    /// <param name="includeExpression">关联实体表达式</param>
    protected void AddInclude(Expression<Func<T, object>> includeExpression)
    {
        Includes.Add(includeExpression);
    }

    /// <summary>
    /// 设置选择器（投影）
    /// </summary>
    /// <param name="selector">选择器表达式</param>
    protected void SetSelector(Expression<Func<T, object>> selector)
    {
        Selector = selector;
    }

    /// <summary>
    /// 设置分页
    /// </summary>
    /// <param name="pageIndex">页码（从0开始）</param>
    /// <param name="pageSize">每页大小</param>
    protected void ApplyPaging(int pageIndex, int pageSize)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
        IsPagingEnabled = true;
    }
}