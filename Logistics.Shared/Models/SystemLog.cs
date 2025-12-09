using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logistics.Shared.Models
{
    [Table("SystemLogs")]
    public class SystemLog
    {
        [Key]
        public int Id { get; set; }

        public DateTime LogTimestamp { get; set; } = DateTime.Now;

        public int ServiceSourceId { get; set; }

        public int EventTypeId { get; set; }

        public string? MessageBody { get; set; } 
    }
}
