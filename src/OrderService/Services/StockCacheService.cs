using System;
using System.Collections.Concurrent;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SharedEvents.Events;

namespace OrderService.Services;

public sealed class StockCacheService : BackgroundService
{
    private readonly ConcurrentDictionary<Guid, int> _stock = new();
    private readonly IConnection _conn;
    private readonly IModel _ch;

    public StockCacheService(IConfiguration config)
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
        var q = _ch.QueueDeclare(queue: "order.stock.cache", durable: true, exclusive: false, autoDelete: false).QueueName;
        _ch.QueueBind(q, "app.events", "stock.updated");
        var consumer = new AsyncEventingBasicConsumer(_ch);
        consumer.Received += async (_, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var evt = JsonSerializer.Deserialize<StockUpdatedEvent>(body);
                if (evt is not null)
                {
                    _stock.AddOrUpdate(evt.ProductId, evt.NewQuantity, (_, __) => evt.NewQuantity);
                }
            }
            catch
            {
                // log if available
            }

            await Task.Yield();
        };
        _ch.BasicConsume(q, true, consumer);
    }

    public bool TryGetStock(Guid productId, out int quantity) => _stock.TryGetValue(productId, out quantity);

    protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.CompletedTask;

    public override void Dispose()
    {
        _ch?.Close();
        _conn?.Close();
        base.Dispose();
    }
}
