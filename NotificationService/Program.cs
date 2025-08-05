using Microsoft.Extensions.Options;
using NotificationService.Model;
using NotificationService.Services;
using NotificationService.DAL;
using Consul;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Cấu hình các model từ appsettings.json
builder.Services.Configure<GoogleSettingModel>(builder.Configuration.GetSection("GoogleAuth"));
builder.Services.Configure<RBMQModel>(builder.Configuration.GetSection("RabbitMQ"));

builder.Services.AddSingleton<GmailSender>();
builder.Services.AddSingleton<RabbitMQManagement>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Cấu hình Consul
builder.Services.AddSingleton<IHostedService, RegisterConsul>();
builder.Services.AddSingleton<IConsulClient, ConsulClient>(p => new ConsulClient(cfg =>
{
    var address = builder.Configuration["Consul:Host"];
    cfg.Address = new Uri(address);
}));

var app = builder.Build();

// Gọi StartConsuming sau khi service được build
var mqManager = app.Services.GetRequiredService<RabbitMQManagement>();
mqManager.StartAll();
// Swagger và pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
