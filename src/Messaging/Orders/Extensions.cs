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
        return services;
    }
}