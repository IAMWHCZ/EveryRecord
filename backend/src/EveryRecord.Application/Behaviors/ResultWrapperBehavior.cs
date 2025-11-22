namespace EveryRecord.Application.Behaviors;

/// <summary>
/// 统一响应包装行为 - 处理验证异常和业务异常
/// </summary>
public class ResultWrapperBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            var response = await next(cancellationToken);
                
            // 如果返回类型是Result或Result<T>，直接返回
            if (response != null && (response.GetType() == typeof(Result) || 
                                     (response.GetType().IsGenericType && response.GetType().GetGenericTypeDefinition() == typeof(Result<>))))
            {
                return response;
            }
                
            // 如果返回类型是Result<T>，但response不是Result类型，需要包装
            if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
            {
                var resultType = typeof(TResponse).GetGenericArguments()[0];
                var successMethod = typeof(Result<>).MakeGenericType(resultType).GetMethod("Success", [resultType]);
                var result = successMethod?.Invoke(null, [response]);
                return (TResponse)result!;
            }
                
            // 如果返回类型是Task<Result>，包装为Result
            if (typeof(TResponse) == typeof(Result))
            {
                return (TResponse)(object)Result.Success();
            }
                
            // 返回原始响应（不移除Result包装）
            return response;
        }
        catch (ValidationException validationException)
        {
            // 处理FluentValidation验证错误
            var errorMessages = validationException.Errors.Select(e => e.ErrorMessage).ToList();
            return CreateErrorResponse(errorMessages);
        }
        catch (ArgumentException argumentException)
        {
            // 处理领域层参数验证错误
            return CreateErrorResponse([argumentException.Message]);
        }
        catch (KeyNotFoundException keyNotFoundException)
        {
            // 处理找不到资源的错误
            return CreateErrorResponse([keyNotFoundException.Message]);
        }
    }

    /// <summary>
    /// 创建错误响应
    /// </summary>
    private TResponse CreateErrorResponse(List<string> errorMessages)
    {
        if (typeof(TResponse) == typeof(Result))
        {
            return (TResponse)(object)Result.Failure(errorMessages);
        }
        else if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
        {
            var resultType = typeof(TResponse).GetGenericArguments()[0];
            var failureMethod = typeof(Result<>).MakeGenericType(resultType).GetMethod("Failure", [typeof(List<string>)
            ]);
            var result = failureMethod?.Invoke(null, [errorMessages]);
            return (TResponse)result!;
        }
        else
        {
            // 如果不是Result类型，抛出ArgumentException让全局异常处理器处理
            throw new ArgumentException(string.Join("; ", errorMessages));
        }
    }
}