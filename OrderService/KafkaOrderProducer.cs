namespace OrderService;
using Confluent.Kafka;
using System.Text.Json;
using static Shared.Contracts.Events;

public class KafkaOrderProducer
{
    private readonly IProducer<string, string> _producer;

    public KafkaOrderProducer(IConfiguration config)
    {
        var producerConfig = new ProducerConfig
        {
            BootstrapServers = config["Kafka:BootstrapServers"]
        };

        _producer = new ProducerBuilder<string, string>(producerConfig).Build();
    }

    public async Task PublishAsync(OrderCreatedEvent order)
    {
        var message = JsonSerializer.Serialize(order);

        await _producer.ProduceAsync("orders", new Message<string, string>
        {
            Key = order.OrderId.ToString(),
            Value = message
        });
    }
}