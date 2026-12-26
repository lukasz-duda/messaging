using RabbitMQ.Client;

namespace Messaging.Shared.RabbitMQ;

public class ChannelFactory(ConnectionProvider connnectionProvider)
{
    private readonly ThreadLocal<IChannel> _consumerCache = new(true);

    public async Task<IChannel> CreateForConsumer() => await Create(connnectionProvider.ConsumerConnection, _consumerCache);

    private static async Task<IChannel> Create(IConnection connection, ThreadLocal<IChannel> cache)
    {
        if (cache.Value is not null)
        {
            return cache.Value;
        }

        var channel = await connection.CreateChannelAsync();
        cache.Value = channel;
        return channel;
    }

    public void Dispose()
    {
        foreach (var channel in _consumerCache.Values)
        {
            channel.Dispose();
        }

        _consumerCache.Dispose();
    }
}