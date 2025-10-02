using MassTransit;

var builder = WebApplication.CreateBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Add services to the container.
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<Consumers.OrderSubmittedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ReceiveEndpoint("order-service", e =>
        {
            e.ConfigureConsumer<Consumers.OrderSubmittedConsumer>(context);

            // Configure RabbitMQ DLQ for this queue
            e.SetQuorumQueue(); // Recommended for production, optional for dev
            e.SetQueueArgument("x-dead-letter-exchange", "order-service-dlx");
            e.SetQueueArgument("x-dead-letter-routing-key", "order-service-dlq"); // Route dead-lettered messages to order-service-dlq
        });

        // Explicitly declare the DLQ for demonstration purposes.
        // The binding to order-service-dlx is handled by the x-dead-letter-exchange/routing-key on the main queue.
        cfg.ReceiveEndpoint("order-service-dlq", e =>
        {
            e.DiscardFaultedMessages(); // Discard messages that end up here after multiple retries/redeliveries
        });

        cfg.ConfigureEndpoints(context);
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // For detailed exceptions in development
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers(); // Map controllers after UseHttpsRedirection

app.Run();
