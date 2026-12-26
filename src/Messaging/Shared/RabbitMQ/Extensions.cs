using Messaging.RabbitMQ;
using Messaging.Shared.Messaging;
using RabbitMQ.Client;

namespace Messaging.Shared.RabbitMQ;

public static class Extensions
{
    public static async Task<IServiceCollection> AddRabbitMQAsync(this IServiceCollection services)
    {
        var factory = new ConnectionFactory
        {
            HostName = "localhost",
            UserName = "user",
            Password = "password"
        };

        var consumerConnection = await factory.CreateConnectionAsync("messaging-consumer");
        var connectionProvider = new ConnectionProvider(consumerConnection);

        services.AddSingleton(svc => connectionProvider);

        services.AddTransient<ChannelFactory>();

        services.AddSingleton<IMessageConsumer, RabbitMqMessageConsumer>();
        return services;
    }
}