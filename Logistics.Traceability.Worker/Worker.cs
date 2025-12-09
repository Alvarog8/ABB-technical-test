using Logistics.Shared.Data;
using Logistics.Shared.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using Constants = Logistics.Shared.Constants;

namespace Logistics.Traceability.Worker
{
    /// <summary>
    /// Background service dedicated to audit logging.
    /// Listens to RabbitMQ events asynchronously and persists them into the SQL Database.
    /// </summary>
    public class Worker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<Worker> _logger;

        public Worker
        (
            IServiceProvider serviceProvider, 
            ILogger<Worker> logger
        )
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Traceability Module starting...");

            var factory = new ConnectionFactory() { HostName = "localhost" };

            try
            {
                using var connection = await factory.CreateConnectionAsync();
                using var channel = await connection.CreateChannelAsync();

                await channel.QueueDeclareAsync
                (
                    queue: Constants.RabbitMq.QueueName, 
                    durable: false, 
                    exclusive: false, 
                    autoDelete: false, 
                    arguments: null
                );

                var consumer = new AsyncEventingBasicConsumer(channel);

                consumer.ReceivedAsync += async (sender, ea) =>
                {
                    try
                    {
                        var body = ea.Body.ToArray();
                        var message = Encoding.UTF8.GetString(body);
                        _logger.LogInformation($"[RABBIT] Message received: {message}");

                        await SaveLogToDb(message);
                    }
                    catch (Exception ex)
                    {
                        // We log the error but keep the consumer alive
                        _logger.LogError($"Error processing message: {ex.Message}");
                    }
                };

                await channel.BasicConsumeAsync
                (
                    queue: Constants.RabbitMq.QueueName,
                    autoAck: true, 
                    consumer: consumer
                );

                // Keep the service running until cancellation is requested
                while (!stoppingToken.IsCancellationRequested)
                {
                    await Task.Delay(1000, stoppingToken);
                }
            }
            catch (Exception ex)
            {
                // In a production environment, we should implement a retry policy (e.g., Polly)
                // to reconnect to the Broker if the connection is lost.
                _logger.LogError($"CRITICAL RABBITMQ ERROR: {ex.Message}");
                await Task.Delay(5000, stoppingToken);
            }
        }

        private async Task SaveLogToDb(string jsonMessage)
        {
            // BackgroundServices are Singletons, but DbContext is Scoped.
            // We must manually create a scope to resolve the DbContext, otherwise it would crash.
            using (var scope = _serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<LogisticsContext>();

                try
                {
                    var doc = JsonDocument.Parse(jsonMessage);
                    var root = doc.RootElement;

                    int sourceId = root.TryGetProperty("ServiceSourceId", out var s) ? s.GetInt32() : 1;
                    int typeId = root.TryGetProperty("EventTypeId", out var t) ? t.GetInt32() : 3;

                    var logEntry = new SystemLog
                    {
                        LogTimestamp = DateTime.Now,
                        ServiceSourceId = sourceId,
                        EventTypeId = typeId,
                        MessageBody = jsonMessage
                    };

                    context.SystemLogs.Add(logEntry);
                    await context.SaveChangesAsync();

                    Console.WriteLine("Log saved to SQL Database.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving log: {ex.Message}");
                }
            }
        }
    }
}
