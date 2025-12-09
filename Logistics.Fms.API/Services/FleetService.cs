using Logistics.Shared;
using Logistics.Shared.Data;
using Logistics.Shared.Dtos;
using Logistics.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;

namespace Logistics.Fms.API.Services
{
    /// <summary>
    /// Simulates the logic of the Fleet Management System (FMS).
    /// Handles the lifecycle of a robotic mission (Accept -> Pick -> Deliver).
    /// </summary>
    public class FleetService : IFleetService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _erpUrl = Environment.GetEnvironmentVariable("ERPURL")!;

        public FleetService
        (
            IServiceScopeFactory scopeFactory,
            IHttpClientFactory httpClientFactory
        )
        {
            _scopeFactory = scopeFactory;
            _httpClientFactory = httpClientFactory;
        }

        private async Task SendLogMenssage(Guid orderId, string status)
        {
            var producer = new Shared.Services.RabbitMqService();
            var logMessage = new
            {
                ServiceSourceId = Constants.ServiceSource.Fms,
                EventTypeId = Constants.EventType.StatusChanged,
                Description = orderId,
                Status = status
            };
            await producer.SendMessageAsync(logMessage);
        }

        /// <summary>
        /// Persists the status locally. 
        /// Even though the DB is shared in this test, this simulates the FMS maintaining its own state.
        /// </summary>
        private async Task UpdateStatusInDb(LogisticsContext context, Guid orderId, OrderStatusEnum newStatus)
        {
            var order = await context.MovementOrders.FirstOrDefaultAsync(o => o.OrderId == orderId);
            if (order != null)
            {
                order.Status = newStatus;
                order.UpdatedAt = DateTime.Now;
                await context.SaveChangesAsync();
            }
        }

        private async Task NotifyErp(HttpClient client, Guid orderId, string statusText)
        {
            var callbackData = new UpdateStatusDto
            {
                OrderId = orderId,
                NewStatus = statusText
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(callbackData), Encoding.UTF8, "application/json");

            await client.PostAsync(_erpUrl, jsonContent);
        }

        /// <summary>
        /// Simulates the physical execution of a mission by an AMR.
        /// Uses Task.Delay to represent travel time.
        /// </summary>
        public async Task ProcessArmMissionAsync(Guid orderId, string source, string target)
        {
            // Create a new scope because we are running in a background thread
            using (var scope = _scopeFactory.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<LogisticsContext>();
                var client = _httpClientFactory.CreateClient();

                try
                {
                    // Step 1: Mission Accepted 
                    await UpdateStatusInDb(context, orderId, OrderStatusEnum.Accepted);
                    await SendLogMenssage(orderId, nameof(OrderStatusEnum.Accepted));

                    // Simulation: Travel to Source (5 seconds)
                    await Task.Delay(5000);

                    // Step 2: Pick up
                    await UpdateStatusInDb(context, orderId, OrderStatusEnum.PickedUp);
                    await SendLogMenssage(orderId, nameof(OrderStatusEnum.PickedUp));
                    await NotifyErp(client, orderId, nameof(OrderStatusEnum.PickedUp));

                    // Simulation: Travel to Target (5 seconds)
                    await Task.Delay(5000);

                    // STEP 3: Delivery
                    await UpdateStatusInDb(context, orderId, OrderStatusEnum.Delivered);
                    await SendLogMenssage(orderId, nameof(OrderStatusEnum.Delivered));
                    await NotifyErp(client, orderId, nameof(OrderStatusEnum.Delivered));
                }
                catch (Exception ex)
                {
                    // Error Handling: Report failures to the Audit Log
                    var producer = new Shared.Services.RabbitMqService();
                    var logMessage = new
                    {
                        ServiceSourceId = Constants.ServiceSource.Fms,
                        EventTypeId = Constants.EventType.Error,
                        Description = orderId,
                        Message = ex.Message
                    };
                    await producer.SendMessageAsync(logMessage);
                }
            }
        }
    }

    public interface IFleetService
    {
        Task ProcessArmMissionAsync(Guid orderId, string source, string target);
    }
}
