using Shared.Contracts;

namespace OrderProcessor.Worker;

using Confluent.Kafka;
using System.Text.Json;
using static Shared.Contracts.Events;

public class Worker : BackgroundService
{
    private readonly IConfiguration _configuration;

    public Worker(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        return Task.Run(() =>
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = "localhost:9092",
                GroupId = "order-processors",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer = new ConsumerBuilder<string, string>(config).Build();
            consumer.Subscribe("orders");

            Console.WriteLine("Consumer started...");

            while (!stoppingToken.IsCancellationRequested)
            {
                var result = consumer.Consume(stoppingToken);

                var order = JsonSerializer.Deserialize<Events.OrderCreatedEvent>(result.Message.Value);

                Console.WriteLine($" Processed Order: {order!.OrderId} - {order.Amount}");
            }
        }, stoppingToken);
    }
}
