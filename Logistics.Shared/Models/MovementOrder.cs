using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logistics.Shared.Models
{
    [Table("MovementOrders")]
    public class MovementOrder
    {
        [Key]
        public int Id { get; set; }

        public Guid OrderId { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public string SourceLocation { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string TargetLocation { get; set; } = string.Empty;

        public int StatusId { get; set; }

        [NotMapped]
        public OrderStatusEnum Status
        {
            get => (OrderStatusEnum)StatusId;
            set => StatusId = (int)value;
        }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }
    }
}
