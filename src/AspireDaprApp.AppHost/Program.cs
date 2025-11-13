var builder = DistributedApplication.CreateBuilder(args);

// OrderService
var orderService = builder.AddProject<Projects.AspireDaprApp_OrderService>("OrderService")
    .WithHttpEndpoint(name: "orderService-http", env: "HTTP_PORT")
    .WithExternalHttpEndpoints();

// InventoryService
var inventoryService = builder.AddProject<Projects.AspireDaprApp_InventoryService>("InventoryService")
    .WithHttpEndpoint(name: "inventoryService-http", env: "HTTP_PORT")
    .WithExternalHttpEndpoints();

// Webフロントエンド
var web = builder.AddProject<Projects.AspireDaprApp_Web>("Web")
    .WithReference(orderService)
    .WithReference(inventoryService)
    .WithHttpEndpoint(name: "web-http", env: "HTTP_PORT")
    .WithExternalHttpEndpoints();

builder.Build().Run();

