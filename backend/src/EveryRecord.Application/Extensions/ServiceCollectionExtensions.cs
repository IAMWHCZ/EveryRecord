using EveryRecord.Application.Behaviors;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace EveryRecord.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        // Register validation behavior (优先级高，先执行)
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // Register result wrapper behavior (优先级低，后执行)
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ResultWrapperBehavior<,>));

        // Register FluentValidation validators
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Register Mapster
        services.AddSingleton(TypeAdapterConfig.GlobalSettings);
        services.AddScoped<IMapper, ServiceMapper>();

        return services;
    }
}