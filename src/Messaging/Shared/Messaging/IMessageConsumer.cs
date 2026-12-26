namespace Messaging.Shared.Messaging;

public interface IMessageConsumer
{
    public Task ConsumeMessage<TMessage>(string queue, CancellationToken cancellationToken) where TMessage : class, IMessage;
}