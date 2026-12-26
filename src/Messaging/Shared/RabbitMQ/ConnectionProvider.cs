using RabbitMQ.Client;

namespace Messaging.Shared.RabbitMQ;

public class ConnectionProvider(IConnection consumerConnection)
{
    public IConnection ConsumerConnection { get; } = consumerConnection;
}