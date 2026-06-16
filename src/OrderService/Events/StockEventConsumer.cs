using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using SharedEvents.Events;

namespace OrderService.Events;

public sealed class StockEventConsumer : BackgroundService
{
    private readonly IConnection _conn;
    private readonly IModel _ch;

    public StockEventConsumer(IConfiguration config)
    {
        var factory = new ConnectionFactory
        {
            HostName = config.GetValue<string>("RABBITMQ_HOST") ?? "rabbitmq",
            UserName = config.GetValue<string>("RABBITMQ_USER") ?? "guest",
            Password = config.GetValue<string>("RABBITMQ_PASS") ?? "guest",
            DispatchConsumersAsync = true
        };
        _conn = factory.CreateConnection();
        _ch = _conn.CreateModel();
        _ch.ExchangeDeclare("app.events", ExchangeType.Direct, durable: true);
        var q = _ch.QueueDeclare().QueueName;
        _ch.QueueBind(q, "app.events", "stock.updated");
        var consumer = new AsyncEventingBasicConsumer(_ch);
        consumer.Received += async (_, ea) =>
        {
            var body = ea.Body.ToArray();
            var evt = JsonSerializer.Deserialize<StockUpdatedEvent>(body);
            // For the PoC we log or handle business logic such as reserving items for pending orders
            Console.WriteLine($\"[OrderService] Stock updated for {evt?.ProductId}, qty={evt?.NewQuantity}\");
            await Task.Yield();
        };
        _ch.BasicConsume(q, true, consumer);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.CompletedTask;
}
