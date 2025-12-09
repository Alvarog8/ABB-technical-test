using Logistics.Erp.API.Services;
using Logistics.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Erp.API.Controllers
{
    /// <summary>
    /// Manages the lifecycle of pallet movement orders.
    /// Acts as the primary entry point for creating missions and receiving status updates.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrdersService _ordersService;

        public OrdersController
        (
            IOrdersService ordersService
        )
        {
            _ordersService = ordersService;
        }

        /// <summary>
        /// Retrieves the full history of movement orders registered in the system.
        /// </summary>
        /// <returns>A list of all orders with their current status.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var result = await _ordersService.GetAllOrdersAsync();
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Creates a new movement order and dispatches it to the Fleet Management System (FMS).
        /// </summary>
        /// <param name="request">Source and Target locations for the pallet.</param>
        /// <returns>The created order with its initial 'Pending' status.</returns>
        /// <response code="201">Order created and dispatched successfully.</response>
        /// <response code="400">Invalid request data or business rule violation.</response>
        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderRequest request)
        {
            var result = await _ordersService.CreateOrderAsync(request);

            if (result.IsSuccess)
            {
                return CreatedAtAction(nameof(GetAllOrders), new { id = result.Data.Id }, result);
            }

            return BadRequest(result);
        }

        /// <summary>
        /// Callback endpoint designed to be consumed by the FMS.
        /// Updates the status of an existing order (e.g., PickedUp, Delivered).
        /// </summary>
        /// <param name="updateDto">Contains the order ID and the new status.</param>
        /// <response code="200">Status updated successfully.</response>
        /// <response code="404">The order ID provided does not exist.</response>
        /// <response code="400">Invalid status transition or data format.</response>
        [HttpPost("callback")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateStatusDto updateDto)
        {
            var result = await _ordersService.UpdateStatusAsync(updateDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            if (result.Message == "Order not found")
            {
                return NotFound(result);
            }

            return BadRequest(result);
        }
    }
}
