using AspireDaprApp.InventoryService.Models;
using AspireDaprApp.InventoryService.Services;
using Dapr.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Daprクライアントの追加
builder.Services.AddDaprClient();

// サービスの登録
builder.Services.AddScoped<InventoryService>();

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

// Pub/Subサブスクリプション
app.MapPost("/orders", async (OrderCreatedEvent orderEvent, InventoryService inventoryService) =>
{
    await inventoryService.UpdateInventoryAsync(orderEvent);
    return Results.Ok();
}).WithTopic("pubsub", "orders");

app.UseCors();
app.MapControllers();

app.Run();
