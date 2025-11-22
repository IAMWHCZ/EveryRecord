using EveryRecord.Domain.Common;
using EveryRecord.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using EveryRecord.Domain.Specifications;

namespace EveryRecord.Infrastructure.Repositories;

/// <summary>
/// 通用仓库基类，提供基本的数据操作功能实现
/// </summary>
/// <typeparam name="TEntity">实体类型</typeparam>
/// <typeparam name="TDbContext">数据库上下文类型</typeparam>
public class RepositoryBase<TEntity, TDbContext> : IRepository<TEntity> 
    where TEntity : Entity 
    where TDbContext : DbContext
{
    private readonly TDbContext _dbContext;
    private readonly DbSet<TEntity> _dbSet;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">数据库上下文实例</param>
    protected RepositoryBase(TDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _dbSet = _dbContext.Set<TEntity>();
    }

    /// <summary>
    /// 根据ID获取实体
    /// </summary>
    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync([id], cancellationToken);
    }

    /// <summary>
    /// 获取所有实体
    /// </summary>
    public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 根据条件查询实体
    /// </summary>
    public async Task<IEnumerable<TEntity>> FindAsync(Func<TEntity, bool> predicate, CancellationToken cancellationToken = default)
    {
        // 使用ToListAsync进行异步操作，然后在内存中过滤
        var allEntities = await _dbSet.ToListAsync(cancellationToken);
        return allEntities.Where(predicate);
    }

    /// <summary>
    /// 添加单个实体
    /// </summary>
    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    /// <summary>
    /// 批量添加实体
    /// </summary>
    /// <param name="entities">要添加的实体集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        if (entities == null) throw new ArgumentNullException(nameof(entities));
        await _dbSet.AddRangeAsync(entities, cancellationToken);
    }

    /// <summary>
    /// 批量添加实体并立即保存
    /// </summary>
    /// <param name="entities">要添加的实体集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>受影响的行数</returns>
    public async Task<int> AddRangeAndSaveAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        await AddRangeAsync(entities, cancellationToken);
        return await SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 更新实体
    /// </summary>
    /// <param name="entity">要更新的实体</param>
    public void Update(TEntity entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        entity.UpdateTimestamp();
        _dbContext.Entry(entity).State = EntityState.Modified;
    }

    /// <summary>
    /// 更新实体并立即保存
    /// </summary>
    /// <param name="entity">要更新的实体</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>受影响的行数</returns>
    public async Task<int> UpdateAndSaveAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Update(entity);
        return await SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 批量更新实体
    /// </summary>
    /// <param name="entities">要更新的实体集合</param>
    public void UpdateRange(IEnumerable<TEntity> entities)
    {
        ArgumentNullException.ThrowIfNull(entities);
        foreach (var entity in entities)
        {
            entity.UpdateTimestamp();
            _dbContext.Entry(entity).State = EntityState.Modified;
        }
    }

    /// <summary>
    /// 批量更新实体并立即保存
    /// </summary>
    /// <param name="entities">要更新的实体集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>受影响的行数</returns>
    public async Task<int> UpdateRangeAndSaveAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        UpdateRange(entities);
        return await SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 删除实体
    /// </summary>
    /// <param name="entity">要删除的实体</param>
    public void Delete(TEntity entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        _dbSet.Remove(entity);
    }

    /// <summary>
    /// 删除实体并立即保存
    /// </summary>
    /// <param name="entity">要删除的实体</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>受影响的行数</returns>
    public async Task<int> DeleteAndSaveAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Delete(entity);
        return await SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 根据ID删除实体
    /// </summary>
    /// <param name="id">实体ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity != null)
        {
            Delete(entity);
        }
    }

    /// <summary>
    /// 根据ID删除实体并立即保存
    /// </summary>
    /// <param name="id">实体ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>受影响的行数</returns>
    public async Task<int> DeleteByIdAndSaveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await DeleteByIdAsync(id, cancellationToken);
        return await SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 批量删除实体
    /// </summary>
    /// <param name="entities">要删除的实体集合</param>
    public void DeleteRange(IEnumerable<TEntity> entities)
    {
        if (entities == null) throw new ArgumentNullException(nameof(entities));
        _dbSet.RemoveRange(entities);
    }

    /// <summary>
    /// 批量删除实体并立即保存
    /// </summary>
    /// <param name="entities">要删除的实体集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>受影响的行数</returns>
    public async Task<int> DeleteRangeAndSaveAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        DeleteRange(entities);
        return await SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 保存更改
    /// </summary>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 检查实体是否存在
    /// </summary>
    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(e => e.Id == id, cancellationToken);
    }

    /// <summary>
    /// 执行自定义查询
    /// </summary>
    /// <param name="query">查询函数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>查询结果</returns>
    public async Task<IEnumerable<TEntity>> ExecuteQueryAsync(Func<IQueryable<TEntity>, IQueryable<TEntity>> query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        
        var queryable = _dbSet.AsQueryable();
        var resultQuery = query(queryable);
        
        return await resultQuery.ToListAsync(cancellationToken);
    }
    
    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="pageIndex">页码（从0开始）</param>
    /// <param name="pageSize">每页大小</param>
    /// <param name="predicate">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    public async Task<(IEnumerable<TEntity> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsQueryable();
        
        if (predicate != null)
        {
            query = query.Where(predicate);
        }
        
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        
        return (items, totalCount);
    }
    
    /// <summary>
    /// 高级分页查询（支持排序和选择）
    /// </summary>
    /// <typeparam name="TResult">结果类型</typeparam>
    /// <param name="pageIndex">页码（从0开始）</param>
    /// <param name="pageSize">每页大小</param>
    /// <param name="predicate">查询条件</param>
    /// <param name="orderBy">排序表达式</param>
    /// <param name="selector">选择器</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    public async Task<(IEnumerable<TResult> Items, int TotalCount)> GetPagedAsync<TResult>(
        int pageIndex, 
        int pageSize, 
        Expression<Func<TEntity, bool>>? predicate = null, 
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Expression<Func<TEntity, TResult>>? selector = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsQueryable();
        
        if (predicate != null)
        {
            query = query.Where(predicate);
        }
        
        var totalCount = await query.CountAsync(cancellationToken);
        
        if (orderBy != null)
        {
            query = orderBy(query);
        }
        
        query = query.Skip(pageIndex * pageSize).Take(pageSize);
        
        var items = selector != null 
            ? await query.Select(selector).ToListAsync(cancellationToken)
            : await query.Cast<TResult>().ToListAsync(cancellationToken);
        
        return (items, totalCount);
    }
    
    /// <summary>
    /// 根据条件获取实体
    /// </summary>
    /// <param name="predicate">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>符合条件的实体集合</returns>
    public async Task<IEnumerable<TEntity>> GetWhereAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(predicate).ToListAsync(cancellationToken);
    }
    
    /// <summary>
    /// 根据条件获取单个实体
    /// </summary>
    /// <param name="predicate">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>符合条件的实体，如果不存在则返回null</returns>
    public async Task<TEntity?> GetFirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);
    }
    
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="predicate">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>实体数量</returns>
    public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return predicate != null 
            ? await _dbSet.CountAsync(predicate, cancellationToken)
            : await _dbSet.CountAsync(cancellationToken);
    }
    
    /// <summary>
    /// 根据条件删除实体
    /// </summary>
    /// <param name="predicate">删除条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除的实体数量</returns>
    public async Task<int> DeleteWhereAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        var entities = await _dbSet.Where(predicate).ToListAsync(cancellationToken);
        if (entities.Count == 0) return 0;
        
        _dbSet.RemoveRange(entities);
        return entities.Count;
    }
    
    /// <summary>
    /// 批量更新特定字段
    /// </summary>
    /// <param name="predicate">更新条件</param>
    /// <param name="updateExpression">更新表达式</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新的实体数量</returns>
    public async Task<int> UpdateWhereAsync(Expression<Func<TEntity, bool>> predicate, Action<TEntity> updateExpression, CancellationToken cancellationToken = default)
    {
        var entities = await _dbSet.Where(predicate).ToListAsync(cancellationToken);
        if (entities.Count == 0) return 0;
        
        foreach (var entity in entities)
        {
            updateExpression(entity);
            _dbSet.Update(entity);
        }
        
        return entities.Count;
    }
    
    /// <summary>
    /// 批量更新特定字段并立即保存
    /// </summary>
    /// <param name="predicate">更新条件</param>
    /// <param name="updateExpression">更新表达式</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新的实体数量</returns>
    public async Task<int> UpdateWhereAndSaveAsync(Expression<Func<TEntity, bool>> predicate, Action<TEntity> updateExpression, CancellationToken cancellationToken = default)
    {
        var count = await UpdateWhereAsync(predicate, updateExpression, cancellationToken);
        if (count > 0)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        return count;
    }
    
    /// <summary>
    /// 根据ID批量获取实体
    /// </summary>
    /// <param name="ids">ID集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>实体集合</returns>
    public async Task<IEnumerable<TEntity>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(e => ids.Contains(e.Id)).ToListAsync(cancellationToken);
    }
    
    /// <summary>
    /// 检查是否存在符合条件的实体
    /// </summary>
    /// <param name="predicate">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>如果存在则返回true，否则返回false</returns>
    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(predicate, cancellationToken);
    }
    
    /// <summary>
    /// 批量获取并锁定实体（用于乐观并发）
    /// </summary>
    /// <param name="predicate">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>实体集合</returns>
    public async Task<IEnumerable<TEntity>> GetWithLockAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(predicate).AsNoTracking().ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 应用规范到查询
    /// </summary>
    /// <param name="query">原始查询</param>
    /// <param name="specification">查询规范</param>
    /// <returns>应用规范后的查询</returns>
    protected IQueryable<TEntity> ApplySpecification(IQueryable<TEntity> query, ISpecification<TEntity> specification)
    {
        // 应用查询条件
        if (specification.Criteria != null)
        {
            query = query.Where(specification.Criteria);
        }

        // 应用排序
        foreach (var (keySelector, isDescending) in specification.OrderByExpressions)
        {
            if (isDescending)
            {
                query = query.OrderByDescending(keySelector);
            }
            else
            {
                query = query.OrderBy(keySelector);
            }
        }

        // 应用包含关系
        foreach (var include in specification.Includes)
        {
            query = query.Include(include);
        }

        // 应用分页
        if (specification.IsPagingEnabled)
        {
            query = query.Skip(specification.PageIndex * specification.PageSize).Take(specification.PageSize);
        }

        return query;
    }

    /// <summary>
    /// 根据规范获取实体集合
    /// </summary>
    /// <param name="specification">查询规范</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>符合规范的实体集合</returns>
    public async Task<IEnumerable<TEntity>> GetBySpecificationAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(specification);
        
        var query = _dbSet.AsQueryable();
        query = ApplySpecification(query, specification);
        
        return await query.ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 根据规范获取单个实体
    /// </summary>
    /// <param name="specification">查询规范</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>符合规范的单个实体，如果不存在则返回null</returns>
    public async Task<TEntity?> GetSingleBySpecificationAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(specification);
        
        var query = _dbSet.AsQueryable();
        query = ApplySpecification(query, specification);
        
        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// 根据规范进行分页查询
    /// </summary>
    /// <param name="specification">查询规范</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果（实体集合和总数）</returns>
    public async Task<(IEnumerable<TEntity> Items, int TotalCount)> GetPagedBySpecificationAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(specification);
        
        // 创建一个不应用分页的查询来计算总数
        var countQuery = _dbSet.AsQueryable();
        if (specification.Criteria != null)
        {
            countQuery = countQuery.Where(specification.Criteria);
        }
        
        var totalCount = await countQuery.CountAsync(cancellationToken);
        
        // 应用规范获取分页数据
        var query = _dbSet.AsQueryable();
        query = ApplySpecification(query, specification);
        
        var items = await query.ToListAsync(cancellationToken);
        
        return (items, totalCount);
    }

    /// <summary>
    /// 根据规范计算实体数量
    /// </summary>
    /// <param name="specification">查询规范</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>符合规范的实体数量</returns>
    public async Task<int> CountBySpecificationAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(specification);
        
        var query = _dbSet.AsQueryable();
        if (specification.Criteria != null)
        {
            query = query.Where(specification.Criteria);
        }
        
        return await query.CountAsync(cancellationToken);
    }

    /// <summary>
    /// 根据规范检查是否存在实体
    /// </summary>
    /// <param name="specification">查询规范</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>如果存在则返回true，否则返回false</returns>
    public async Task<bool> AnyBySpecificationAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(specification);
        
        var query = _dbSet.AsQueryable();
        if (specification.Criteria != null)
        {
            query = query.Where(specification.Criteria);
        }
        
        return await query.AnyAsync(cancellationToken);
    }
}