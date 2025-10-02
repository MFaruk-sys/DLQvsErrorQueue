using MassTransit;
using Contracts;
using Microsoft.Extensions.Logging;

namespace Consumers;

public class OrderSubmittedConsumer : IConsumer<OrderSubmitted>
{
    private readonly ILogger<OrderSubmittedConsumer> _logger;

    public OrderSubmittedConsumer(ILogger<OrderSubmittedConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<OrderSubmitted> context)
    {
        _logger.LogInformation("OrderSubmittedConsumer: Consuming OrderId: {OrderId}, Amount: {Amount}",
            context.Message.OrderId, context.Message.Amount);

        if (context.Message.Amount < 0)
        {
            _logger.LogError("OrderSubmittedConsumer: Invalid order amount {Amount} for OrderId: {OrderId}. Throwing exception.",
                context.Message.Amount, context.Message.OrderId);
            throw new ArgumentException($"Invalid order amount: {context.Message.Amount}");
        }

        _logger.LogInformation("OrderSubmittedConsumer: OrderId: {OrderId} processed successfully.", context.Message.OrderId);
        return Task.CompletedTask;
    }
}
