using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Contracts;

namespace Api.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IPublishEndpoint publishEndpoint, ILogger<OrdersController> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] OrderSubmitted order)
    {
        _logger.LogInformation("OrdersController: Received order for OrderId: {OrderId}, Amount: {Amount}",
            order.OrderId, order.Amount);

        await _publishEndpoint.Publish(order);

        _logger.LogInformation("OrdersController: Published OrderSubmitted message for OrderId: {OrderId}", order.OrderId);
        return Accepted(order);
    }
}
