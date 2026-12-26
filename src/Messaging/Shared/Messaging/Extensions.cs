using Messaging.Shared.Executor;

namespace Messaging.Shared.Messaging;

public static class Extensions
{
    public static IServiceCollection AddMessaging(this IServiceCollection services)
    {
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();

        services.Scan(x => x.FromAssemblies(assemblies)
           .AddClasses(c => c.AssignableTo(typeof(IMessageHandler<>)))
           .AsImplementedInterfaces()
           .WithTransientLifetime());

        services.AddScoped<IMessageExecutor, MessageExecutor>();

        services.TryDecorate(typeof(IMessageHandler<>), typeof(MessageHandlerExecutorDecorator<>));

        return services;
    }
}