using Logistics.Shared;
using Logistics.Shared.Data;
using Logistics.Shared.Dtos;
using Logistics.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Erp.API.Services
{
    /// <summary>
    /// Implements the business logic for Order Management.
    /// Handles database persistence, FMS communication, and audit logging.
    /// </summary>
    public class OrdersService : IOrdersService
    {
        private readonly LogisticsContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _fmsUrl = Environment.GetEnvironmentVariable("FMSURL")!;

        public OrdersService
        (
            LogisticsContext context,
            IHttpClientFactory httpClientFactory
        )
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Helper method to push audit logs to RabbitMQ without blocking the main flow.
        /// </summary>
        private async Task SendLogMenssage(MovementOrder newOrder)
        {
            try
            {
                var producer = new Shared.Services.RabbitMqService();

                var logMessage = new
                {
                    ServiceSourceId = Constants.ServiceSource.Erp,
                    EventTypeId = Constants.EventType.OrderCreated,
                    OrderId = newOrder.OrderId,
                    Data = newOrder
                };

                await producer.SendMessageAsync(logMessage);
            }
            catch (Exception ex)
            {
                // In a production enviromment this must to be a log
                Console.WriteLine($"RabbitMQ Error: {ex.Message}");
            }
        }

        public async Task<ResultDto<List<MovementOrder>>> GetAllOrdersAsync()
        {
            try 
            {
                var orders = await _context.MovementOrders.ToListAsync();
                return ResultDto<List<MovementOrder>>.Success(orders);
            }
            catch (Exception ex) 
            {
                return ResultDto<List<MovementOrder>>.Failure(ex.Message);
            }
        }

        /// <summary>
        /// Orchestrates the creation of an order:
        /// 1. Persist to DB.
        /// 2. Notify FMS via HTTP.
        /// 3. Log event to RabbitMQ.
        /// </summary>
        public async Task<ResultDto<MovementOrder>> CreateOrderAsync(CreateOrderRequest request)
        {
            try
            {
                // 1. Persistence
                var newOrder = new MovementOrder
                {
                    SourceLocation = request.SourceLocation,
                    TargetLocation = request.TargetLocation,
                    Status = OrderStatusEnum.Pending,
                    CreatedAt = DateTime.Now
                };

                await _context.MovementOrders.AddAsync(newOrder);
                await _context.SaveChangesAsync();

                // 2. FMS Notification (Synchronous)
                var client = _httpClientFactory.CreateClient();

                var jsonContent = new StringContent
                (
                    System.Text.Json.JsonSerializer.Serialize(newOrder),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                await client.PostAsync(_fmsUrl, jsonContent);

                // 3. Traceability
                await SendLogMenssage(newOrder);

                return ResultDto<MovementOrder>.Success(newOrder);
            }
            catch (Exception ex)
            {
                return ResultDto<MovementOrder>.Failure(ex.Message);
            }
        }

        /// <summary>
        /// Processes callbacks from the FMS to update order status.
        /// </summary>
        public async Task<ResultDto<string>> UpdateStatusAsync(UpdateStatusDto request)
        {
            var order = await _context.MovementOrders.FirstOrDefaultAsync(o => o.OrderId == request.OrderId);

            if (order == null)
                return ResultDto<string>.Failure("Order not found");

            if (Enum.TryParse<OrderStatusEnum>(request.NewStatus, out var newStatusEnum))
            {
                order.Status = newStatusEnum;
                order.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                return ResultDto<string>.Success(
                     data: request.NewStatus,
                     message: $"Order status updated to {request.NewStatus}"
                );
            }

            return ResultDto<string>.Failure($"Invalid status code: {request.NewStatus}");
        }
    }

    public interface IOrdersService
    {
        Task<ResultDto<List<MovementOrder>>> GetAllOrdersAsync();

        Task<ResultDto<MovementOrder>> CreateOrderAsync(CreateOrderRequest request);

        Task<ResultDto<string>> UpdateStatusAsync(UpdateStatusDto request);
    }
}
