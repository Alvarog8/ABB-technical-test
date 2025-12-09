using Logistics.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Shared.Data
{
    public class LogisticsContext : DbContext
    {
        public LogisticsContext(DbContextOptions<LogisticsContext> options) : base(options)
        {
        }

        public DbSet<MovementOrder> MovementOrders { get; set; }

        public DbSet<SystemLog> SystemLogs { get; set; }
    }
}
