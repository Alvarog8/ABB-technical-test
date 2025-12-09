using Logistics.Shared.Data;
using Logistics.Traceability.Worker;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

// LogisticsDb configuration
var connectionString = Environment.GetEnvironmentVariable("LOGISTICSDB");

builder.Services.AddDbContext<LogisticsContext>(options =>
    options.UseSqlServer(connectionString));

var host = builder.Build();
host.Run();
