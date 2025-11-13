using AspireDaprApp.OrderService.Models;
using Dapr.Client;

namespace AspireDaprApp.OrderService.Services;

public class OrderService
{
    private readonly DaprClient _daprClient;
    private readonly ILogger<OrderService> _logger;
    private const string StateStoreName = "statestore";
    private const string PubSubName = "pubsub";
    private const string TopicName = "orders";

    public OrderService(DaprClient daprClient, ILogger<OrderService> logger)
    {
        _daprClient = daprClient;
        _logger = logger;
    }

    public async Task<Order> CreateOrderAsync(CreateOrderRequest request)
    {
        var order = new Order
        {
            Items = request.Items.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                // 実際の実装では、商品情報をInventoryServiceから取得
                ProductName = $"Product {item.ProductId}",
                Price = 1000m // スタブ価格
            }).ToList()
        };

        order.TotalAmount = order.Items.Sum(item => item.Price * item.Quantity);

        // State Storeに保存
        await _daprClient.SaveStateAsync(StateStoreName, $"order-{order.Id}", order);
        _logger.LogInformation("Order saved to state store: {OrderId}", order.Id);

        // Pub/Subでイベント発行
        var orderEvent = new OrderCreatedEvent
        {
            OrderId = order.Id,
            CreatedAt = order.CreatedAt,
            Items = order.Items,
            TotalAmount = order.TotalAmount
        };

        await _daprClient.PublishEventAsync(PubSubName, TopicName, orderEvent);
        _logger.LogInformation("Order event published: {OrderId}", order.Id);

        return order;
    }

    public async Task<Order?> GetOrderAsync(string id)
    {
        var order = await _daprClient.GetStateAsync<Order>(StateStoreName, $"order-{id}");
        return order;
    }

    public async Task<List<Order>> GetAllOrdersAsync()
    {
        // 簡易実装：実際の実装では、クエリ機能を使用
        // ここでは空のリストを返す（実装を簡略化）
        return new List<Order>();
    }
}

public class CreateOrderRequest
{
    public List<OrderItemRequest> Items { get; set; } = new();
}

public class OrderItemRequest
{
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

