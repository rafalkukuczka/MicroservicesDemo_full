using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using ReportService.Data;
using ReportService.Models;

namespace ReportService.Messaging;

public class ReportListener : BackgroundService
{
    private readonly ConnectionFactory _factory;

    public ReportListener(string hostName)
    {
        _factory = new ConnectionFactory { HostName = hostName };
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var connection = _factory.CreateConnection();
        var channel = connection.CreateModel();

        channel.QueueDeclare(queue: "order-created",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += (_, ea) =>
        {
            var body = ea.Body.ToArray();
            var json = Encoding.UTF8.GetString(body);
            var msg = JsonSerializer.Deserialize<OrderCreatedEvent>(json);
            Console.WriteLine($"[ReportService] Received OrderCreated: {msg?.Id} / {msg?.Customer} @ {msg?.CreatedAt:O}");

            // In a real app you'd update the DB here (injected scoped service).
        };

        channel.BasicConsume(queue: "order-created", autoAck: true, consumer: consumer);
        return Task.CompletedTask;
    }
}

public record OrderCreatedEvent(Guid Id, string Customer, DateTime CreatedAt);
