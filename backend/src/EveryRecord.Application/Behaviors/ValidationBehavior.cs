namespace EveryRecord.Application.Behaviors;

/// <summary>
/// 验证行为管道 - 自动处理验证并返回Result包装
/// </summary>
public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next(cancellationToken);
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Any())
        {
            return CreateValidationErrorResponse(failures);
        }

        return await next(cancellationToken);
    }

    /// <summary>
    /// 创建验证错误响应
    /// </summary>
    private TResponse CreateValidationErrorResponse(IList<FluentValidation.Results.ValidationFailure> failures)
    {
        var errorMessages = failures.Select(e => e.ErrorMessage).ToList();
        var combinedError = string.Join("; ", errorMessages);

        if (typeof(TResponse) == typeof(Result))
        {
            return (TResponse)(object)Result.Failure(combinedError);
        }
        else if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
        {
            var resultType = typeof(TResponse).GetGenericArguments()[0];
            var failureMethod = typeof(Result<>).MakeGenericType(resultType).GetMethod("Failure", [typeof(string)]);
            var result = failureMethod?.Invoke(null, [combinedError]);
            return (TResponse)result!;
        }
        else
        {
            // 如果不是Result类型，抛出异常让ResultWrapperBehavior处理
            throw new ValidationException(failures);
        }
    }
}