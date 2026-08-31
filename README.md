# Orders API with Kafka

A small .NET 8 demonstration that shows an ASP.NET Core API publishing order events to a Kafka topic using Redpanda, and a background worker consuming those events.

This project is meant as a lightweight sample for learning event-driven processing with Kafka in a local development environment.

## Overview

The solution contains three main .NET projects:

- `OrderService` — ASP.NET Core API that accepts an order and publishes it to Kafka.
- `OrderProcessor.Worker` — background consumer that subscribes to the `orders` topic and processes each message.
- `OrderAnalytics.Worker` — a second worker project that is scaffolded but not yet connected to Kafka.
- `Shared.Contracts` — shared event contract used by the API and consumers.

The infrastructure is defined in `docker-compose.yml` and runs a single Redpanda broker locally.

## Architecture

1. A client sends an order payload to the API.
2. `OrderService` publishes an `OrderCreatedEvent` to the `orders` Kafka topic.
3. `OrderProcessor.Worker` consumes the message from that topic.
4. The worker deserializes the JSON payload and writes the result to the console.

## Project structure

```text
OrdersApiWithKafka/
├── docker-compose.yml
├── KafkaOrderAPIDemo.sln
├── README.md
├── Shared.Contracts/
│   └── Events.cs
├── OrderService/
│   ├── Program.cs
│   ├── KafkaOrderProducer.cs
│   ├── appsettings.json
│   └── ...
├── OrderProcessor.Worker/
│   ├── Program.cs
│   ├── Worker.cs
│   └── ...
├── OrderAnalytics.Worker/
│   ├── Program.cs
│   ├── Worker.cs
│   └── ...
└── ...
```

## Technologies

- .NET 8
- ASP.NET Core Minimal API
- Confluent.Kafka
- Redpanda (Kafka-compatible broker)
- Docker Compose

## Prerequisites

Before running the project, make sure you have:

- Docker Desktop or Docker Engine installed
- .NET 8 SDK installed
- A terminal with access to `dotnet` and `docker`

## Start Kafka / Redpanda

From the project root, start the broker:

```bash
docker compose up -d
```

This starts Redpanda on:

- Kafka broker: `localhost:9092`
- Admin / metrics port: `localhost:9644`

## Run the application

### 1. Restore dependencies

```bash
dotnet restore
```

### 2. Start the consumer worker

```bash
dotnet run --project OrderProcessor.Worker
```

The worker connects to `localhost:9092` and subscribes to the `orders` topic.

### 3. Start the API

Open a second terminal and run:

```bash
dotnet run --project OrderService
```

The API is configured to launch Swagger in development mode. With the default profile, it listens on:

- HTTP: `http://localhost:5177`
- HTTPS: `https://localhost:7065`

## Send a sample order

The API exposes a POST endpoint:

```http
POST /orders
```

Example request body:

```json
{
  "orderId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "customerName": "Jane Doe",
  "amount": 149.99,
  "createdAt": "2026-08-31T12:00:00Z"
}
```

You can send it using curl:

```bash
curl -X POST "http://localhost:5177/orders" \
  -H "Content-Type: application/json" \
  -d '{
    "orderId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "customerName": "Jane Doe",
    "amount": 149.99,
    "createdAt": "2026-08-31T12:00:00Z"
  }'
```

If the worker is running, it should consume the message and log output similar to:

```text
Processed Order: 3fa85f64-5717-4562-b3fc-2c963f66afa6 - 149.99
```

## Event contract

The shared event is defined in `Shared.Contracts/Events.cs`:

```csharp
public record OrderCreatedEvent(
    Guid OrderId,
    string CustomerName,
    decimal Amount,
    DateTime CreatedAt
);
```

## Configuration notes

The API reads its Kafka bootstrap server from:

```json
"Kafka": {
  "BootstrapServers": "localhost:9092"
}
```

This is defined in `OrderService/appsettings.json`.

## Useful URLs

- API Swagger: `http://localhost:5177/swagger`
- Redpanda admin: `http://localhost:9644`

## Notes

- This solution is intended for local development and learning.
- `OrderAnalytics.Worker` is currently a starter worker and is not yet processing Kafka messages.
- The code is intentionally simple and easy to extend for retries, dead-letter handling, event storage, or additional analytics consumers.

## Verified build status

The solution was validated with:

```bash
dotnet build KafkaOrderAPIDemo.sln
```

This currently builds successfully in the workspace.
