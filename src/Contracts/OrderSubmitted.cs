namespace Contracts;

public record OrderSubmitted(Guid OrderId, DateTime Timestamp, decimal Amount, string CustomerId);
