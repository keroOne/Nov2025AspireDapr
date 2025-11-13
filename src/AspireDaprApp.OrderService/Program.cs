using AspireDaprApp.OrderService.Services;
using Dapr.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Daprクライアントの追加
builder.Services.AddDaprClient();

// サービスの登録
builder.Services.AddScoped<OrderService>();

// CORS設定
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();

var app = builder.Build();

app.MapDefaultEndpoints();

// CloudEventsのサポート
app.UseCloudEvents();
app.MapSubscribeHandler();


app.UseCors();
app.MapControllers();

app.Run();
