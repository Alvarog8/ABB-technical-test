using Logistics.Fms.API.Services;
using Logistics.Shared.Data;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// SWAGGER CONFIGURATION WITH XML COMMENTS
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Logistics FMS API",
        Version = "v1",
        Description = "API for the Fleet Management System simulation (AMR Control)."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    c.IncludeXmlComments(xmlPath);
});

// HTTP Client & Domain Services
builder.Services.AddHttpClient();
builder.Services.AddScoped<IFleetService, FleetService>();

// Database Configuration
var connectionString = Environment.GetEnvironmentVariable("LOGISTICSDB");

builder.Services.AddDbContext<LogisticsContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
