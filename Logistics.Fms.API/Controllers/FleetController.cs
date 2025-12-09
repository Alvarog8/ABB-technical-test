using Logistics.Fms.API.Services;
using Logistics.Shared.Dtos;
using Logistics.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Fms.API.Controllers
{
    /// <summary>
    /// Manages the fleet of Autonomous Mobile Robots (AMRs).
    /// Acts as the interface to receive and schedule transport missions from the ERP.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class FleetController : ControllerBase
    {
        private readonly IFleetService _fleetService;

        // HARDWARE SIMULATION:
        // A static semaphore acts as a throttle to simulate a finite number of physical AMRs.
        // If all AMRs are busy, incoming requests will wait here (Queueing) without rejecting the HTTP request.
        private static readonly SemaphoreSlim _amrPool = new SemaphoreSlim(2);

        public FleetController
        (
            IFleetService fleetService
        )
        {
            _fleetService = fleetService;
        }

        /// <summary>
        /// Receives a movement order from the ERP and schedules a AMR for execution.
        /// Implements a "Fire-and-Forget" pattern to avoid blocking the ERP while the AMR moves.
        /// </summary>
        /// <param name="orderData">The details of the mission (Source, Target, ID).</param>
        /// <returns>HTTP 202 Accepted, indicating the mission is queued for processing.</returns>
        [HttpPost]
        public IActionResult ReceiveMission(MovementOrder orderData)
        {
            if (orderData == null) return BadRequest(ResultDto<string>.Failure("Invalid data"));

            Task.Run(async () =>
            {
                // Wait until a AMR is available.
                await _amrPool.WaitAsync();

                try
                {
                    await _fleetService.ProcessArmMissionAsync(orderData.OrderId, orderData.SourceLocation, orderData.TargetLocation);
                }
                finally
                {
                    _amrPool.Release();
                }
            });

            // Confirm to the ERP that the message was received, not that the job is done.
            return Accepted(ResultDto<string>.Success(
                orderData.OrderId.ToString(),
                "Mission received. Added to robot queue."
            ));
        }
    }
}
