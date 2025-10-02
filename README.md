# DLQ vs Error Queue in MassTransit with RabbitMQ

This project demonstrates the difference between MassTransit's default error queue and a custom RabbitMQ Dead Letter Queue (DLQ) configuration.

## Project Structure

- `src/Api`: Web API host project to publish `OrderSubmitted` messages.
- `src/Contracts`: Defines the `OrderSubmitted` message contract.
- `src/Consumers`: Contains the `OrderSubmittedConsumer` which processes messages and sometimes throws an exception.

## Key Concepts

This project highlights:
1.  MassTransit with RabbitMQ configuration in `Api/Program.cs`.
2.  `OrderSubmittedConsumer` throws an `ArgumentException` for negative amounts.
3.  MassTransit's default error queue (`order-service_error`) for consumer failures.
4.  RabbitMQ DLQ (`order-service-dlq`) configured via `x-dead-letter-exchange` on the main queue.

## How to Run

1.  **Install RabbitMQ**:
    ```bash
    docker run -d --hostname my-rabbit --name some-rabbit -p 5672:5672 -p 15672:15672 rabbitmq:3-management
    ```
    Access RabbitMQ Management UI at `http://localhost:15672` (guest/guest).

2.  **Build and Run the API**:
    ```bash
    dotnet run --project src/Api/Api.csproj
    ```
    Swagger UI will be available at `https://localhost:7001/swagger`.

## Testing

Use Swagger UI (`https://localhost:7001/swagger`) to send POST requests to `/orders`.

1.  **Valid Order (Success)**: `amount: 100.00`. Expect successful processing, no messages in error/DLQ queues.
2.  **Invalid Order (MassTransit Error Queue)**: `amount: -50.00`. Expect `OrderSubmittedConsumer` to fail, message moves to `order-service_error` after retries.
3.  **RabbitMQ DLQ**: To trigger the DLQ, manually delete the `order-service` queue in RabbitMQ Management UI *after* publishing a valid order (while API is running). The message will then be dead-lettered to `order-service-dlq`.

## Summary of Differences

*   **MassTransit Error Queue**: For application-level failures (consumer exceptions after retries).
*   **RabbitMQ DLQ**: For broker-level issues (message expiration, unroutable messages, queue limits, rejected messages).
