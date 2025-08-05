using Consul;
using Gateway.Service;
using Yarp.ReverseProxy.Configuration; // <-- Đảm bảo bạn có namespace này nếu cần

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. Đăng ký Consul client
builder.Services.AddSingleton<IConsulClient>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var consulHost = config["ServiceDiscovery:consul:Host"];
    return new ConsulClient(c => c.Address = new Uri(consulHost));
});
builder.Services.AddReverseProxy() // Đăng ký YARP Reverse Proxy
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy")); // Tải cấu hình từ appsettings.json
// 2. Đăng ký ConsulServiceDiscovery để thay thế cấu hình proxy
builder.Services.AddSingleton<IProxyConfigProvider, ConsulServiceDiscovery>();
builder.Services.AddHostedService<ConsulServiceDiscovery>(); // chạy background update config

// KHÔNG cần gọi .LoadFromConfig nếu dùng dynamic config

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapReverseProxy(); // Quan trọng để reverse proxy hoạt động

app.Run();
