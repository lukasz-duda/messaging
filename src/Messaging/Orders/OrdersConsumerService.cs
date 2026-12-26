using Messaging.Orders.Messaging.Consuming.OrderPlaced;
using Messaging.Shared.Messaging;

namespace Messaging.Orders;

public class OrdersConsumerService(IMessageConsumer messageConsumer) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        await messageConsumer.ConsumeMessage<OrderPlaced>(queue: "order-placed-queue", cancellationToken);
    }
}