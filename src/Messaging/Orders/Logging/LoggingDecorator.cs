using Messaging.Shared.Messaging;

namespace Messaging.Orders.Logging;

public class LoggingDecorator<TMessage>(IMessageHandler<TMessage> handler, ILogger<IMessageHandler<TMessage>> logger) : IMessageHandler<TMessage> where TMessage : class, IMessage
{
    public async Task HandleAsync(TMessage message, CancellationToken cancellationToken = default)
    {
        logger.LogInformation($"Before handling message: {message.GetType().Name} || {message}");
        await handler.HandleAsync(message, cancellationToken);
    }
}