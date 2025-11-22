using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using EveryRecord.Infrastructure.Extensions;

namespace EveryRecord.Infrastructure.Repositories;

/// <summary>
/// 工作单元实现，提供事务管理功能
/// </summary>
/// <typeparam name="TDbContext">数据库上下文类型</typeparam>
public class UnitOfWork<TDbContext> : IUnitOfWork<TDbContext> where TDbContext : DbContext
{
    private IDbContextTransaction? _transaction;

    /// <summary>
    /// 数据库上下文
    /// </summary>
    public TDbContext DbContext { get; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">数据库上下文实例</param>
    public UnitOfWork(TDbContext dbContext)
    {
        DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    /// <summary>
    /// 开始事务
    /// </summary>
    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            throw new InvalidOperationException("事务已经开始");
        }

        _transaction = await DbContext.Database.BeginTransactionAsync(cancellationToken);
    }

    /// <summary>
    /// 提交事务
    /// </summary>
    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("没有活动的事务");
        }

        try
        {
            await _transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <summary>
    /// 回滚事务
    /// </summary>
    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("没有活动的事务");
        }

        try
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <summary>
    /// 保存更改
    /// </summary>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await DbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        _transaction?.Dispose();
        _transaction = null;
    }

    /// <summary>
    /// 异步释放资源
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }
}