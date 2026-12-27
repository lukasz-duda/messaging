using Messaging.Orders.Logging;
using Messaging.Orders.Messaging.Consuming.OrderPlaced;
using Messaging.Shared.Executor;
using Messaging.Shared.Messaging;
using Messaging.Shared.RabbitMQ;
using Messaging.Shared.Serialization;

namespace Messaging.Orders;

public static class Extensions
{
    public static async Task<IServiceCollection> AddOrders(this IServiceCollection services)
    {
        services.AddSerialization();
        await services.AddRabbitMQAsync();
        services.AddMessaging();
        services.AddHostedService<OrdersConsumerService>();

        services.AddTransient<IMessageExecutionStep>((svc) => new LoggingStep("1"));
        services.AddTransient<IMessageExecutionStep>((svc) => new LoggingStep("2"));
        services.Decorate<IMessageHandler<OrderPlaced>, LoggingDecorator<OrderPlaced>>();

        return services;
    }
}