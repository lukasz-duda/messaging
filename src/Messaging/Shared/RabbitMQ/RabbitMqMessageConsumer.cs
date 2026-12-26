using Messaging.Shared.Messaging;
using Messaging.Shared.RabbitMQ;
using Messaging.Shared.Serialization;
using RabbitMQ.Client.Events;

namespace Messaging.RabbitMQ;

public class RabbitMqMessageConsumer(ChannelFactory channelFactory, IServiceProvider serviceProvider, ISerializer serializer) : IMessageConsumer
{
    public async Task ConsumeMessage<TMessage>(string queue, CancellationToken cancellationToken = default) where TMessage : class, IMessage
    {
        var channel = await channelFactory.CreateForConsumer();
        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (model, eventArgs) =>
        {
            var message = serializer.Deserialize<TMessage>(eventArgs.Body.ToArray());
            try
            {
                if (message is not null)
                {
                    await HandleMessageAsync(message, cancellationToken);
                }
            }
            finally
            {
                await channel.BasicAckAsync(deliveryTag: eventArgs.DeliveryTag, multiple: false, cancellationToken);
            }
        };

        await channel.BasicConsumeAsync(queue: queue, autoAck: false, consumer: consumer, consumerTag: "messaging", exclusive: false, arguments: null, noLocal: false, cancellationToken: cancellationToken);
    }

    private async Task HandleMessageAsync<TMessage>(TMessage message, CancellationToken cancellationToken = default) where TMessage : class, IMessage
    {
        using var scope = serviceProvider.CreateAsyncScope();
        var messageHandler = scope.ServiceProvider.GetRequiredService<IMessageHandler<TMessage>>();
        await messageHandler.HandleAsync(message, cancellationToken);
    }
}