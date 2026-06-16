namespace SharedEvents.Events;

public record StockUpdatedEvent(Guid ProductId, int NewQuantity, int Threshold, DateTime OccurredAt);

public record OrderCreatedEvent(Guid OrderId, Guid UserId, decimal Total, DateTime CreatedAt);

public record OrderUpdatedEvent(Guid OrderId, string Status, DateTime UpdatedAt);
