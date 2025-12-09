using System.ComponentModel.DataAnnotations;

namespace Logistics.Shared.Dtos
{
    public class CreateOrderRequest
    {
        [Required]
        public string SourceLocation { get; set; } = string.Empty;

        [Required]
        public string TargetLocation { get; set; } = string.Empty;
    }

    public class UpdateStatusDto
    {
        public Guid OrderId { get; set; }

        public string NewStatus { get; set; } = string.Empty;
    }
}
