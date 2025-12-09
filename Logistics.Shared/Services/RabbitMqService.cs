using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace Logistics.Shared.Services
{
    /// <summary>
    /// Shared service to encapsulate RabbitMQ publishing logic.
    /// Used by both ERP and FMS to send audit logs.
    /// </summary>
    public class RabbitMqService
    {
        /// <summary>
        /// Publishes a message to the traceability queue.
        /// </summary>
        /// <param name="messageObject">The object to serialize and send.</param>
        public async Task SendMessageAsync(object messageObject)
        {
            var factory = new ConnectionFactory { HostName = Constants.RabbitMq.HostName };

            // NOTE: For this assessment, we create a new connection per message for simplicity.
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

            string json = JsonSerializer.Serialize(messageObject);
            var body = Encoding.UTF8.GetBytes(json);

            var props = new BasicProperties();

            await channel.BasicPublishAsync
            (
                exchange: "",
                routingKey: Constants.RabbitMq.QueueName,
                mandatory: false,
                basicProperties: props,
                body: body
            );
        }
    }
}
