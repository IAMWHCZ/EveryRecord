namespace EveryRecord.Application.Common;

/// <summary>
/// 查询处理器接口 - 返回结果的查询
/// </summary>
/// <typeparam name="TQuery">查询类型</typeparam>
/// <typeparam name="TResponse">响应类型</typeparam>
public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>;