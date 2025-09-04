using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using ReportService.Data;
using ReportService.Models;

namespace ReportService.Messaging;


using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

public class ReportListener : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReportListener> _logger;
    private readonly IConfiguration _config;

    private IConnection? _connection;
    private IModel? _channel;
    private string _queueName = string.Empty;

    public ReportListener(IServiceScopeFactory scopeFactory, ILogger<ReportListener> logger, IConfiguration config)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _config = config;
    }

    public override Task StartAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory()
        {
            HostName = _config["RabbitMQ:Host"] ?? "localhost"
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _queueName = _config["RabbitMQ:Queue"] ?? "order-created";
        _channel.QueueDeclare(
            queue: _queueName,
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        _logger.LogInformation("Connected to RabbitMQ, listening on {Queue}", _queueName);

        return base.StartAsync(cancellationToken);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new EventingBasicConsumer(_channel);

        consumer.Received += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            _logger.LogInformation("Received message: {Message}", message);

            try
            {
                var orderCreatedEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(message);

                if (orderCreatedEvent != null)
                {
                    using var scope = _scopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<ReportDbContext>();

                    var productSales = new ProductSales
                    {
                        ProductId = orderCreatedEvent.Id,
                        ProductName = orderCreatedEvent.Customer,
                        TotalQuantity =1
                    };

                    dbContext.ProductSales.Add(productSales);
                    await dbContext.SaveChangesAsync(stoppingToken);

                    _logger.LogInformation("Saved productSales {ProductName} to database", productSales.ProductName);
                }

                _channel!.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message: {Message}", message);
                _channel!.BasicNack(ea.DeliveryTag, false, requeue: true);
            }
        };

        _channel!.BasicConsume(
            queue: _queueName,
            autoAck: false,
            consumer: consumer);

        return Task.CompletedTask;
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}


public record OrderCreatedEvent(Guid Id, string Customer, DateTime CreatedAt);
