using Messaging.Shared.Messaging;

namespace Messaging.Orders.Messaging.Consuming.OrderPlaced;

public class OrderPlacedHandler : IMessageHandler<OrderPlaced>
{
    public Task HandleAsync(OrderPlaced message, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}