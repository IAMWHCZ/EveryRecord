namespace EveryRecord.Application.Common;

public interface IQuery<out TResponse> : IRequest<TResponse>;