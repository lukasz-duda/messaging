using Messaging.Shared.Messaging;

namespace Messaging.Orders.Messaging.Consuming.OrderPlaced;

public record OrderPlaced(Guid CustomerId) : IMessage;