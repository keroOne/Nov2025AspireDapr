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
        _logger.LogInformation("=== [OrderService] CreateOrderAsync 開始 ===");
        _logger.LogInformation("リクエストアイテム数: {Count}", request.Items?.Count ?? 0);

        var items = request.Items ?? new List<OrderItemRequest>();

        var order = new Order
        {
            Items = items.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                // 実際の実装では、商品情報をInventoryServiceから取得
                ProductName = $"Product {item.ProductId}",
                Price = 1000m // スタブ価格
            }).ToList()
        };

        order.TotalAmount = order.Items.Sum(item => item.Price * item.Quantity);
        _logger.LogInformation("注文オブジェクト作成: OrderId={OrderId}, TotalAmount={TotalAmount}, Items={ItemCount}", 
            order.Id, order.TotalAmount, order.Items.Count);

        // State Storeに保存
        _logger.LogInformation("Dapr State Storeに保存開始: StoreName={StoreName}, Key={Key}", 
            StateStoreName, $"order-{order.Id}");
        try
        {
            await _daprClient.SaveStateAsync(StateStoreName, $"order-{order.Id}", order);
            _logger.LogInformation("Dapr State Storeに保存成功: OrderId={OrderId}", order.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Dapr State Storeへの保存に失敗: OrderId={OrderId}", order.Id);
            throw;
        }

        // Pub/Subでイベント発行
        var orderEvent = new OrderCreatedEvent
        {
            OrderId = order.Id,
            CreatedAt = order.CreatedAt,
            Items = order.Items,
            TotalAmount = order.TotalAmount
        };

        _logger.LogInformation("Dapr Pub/Subでイベント発行開始: PubSubName={PubSubName}, Topic={Topic}, OrderId={OrderId}", 
            PubSubName, TopicName, order.Id);
        try
        {
            await _daprClient.PublishEventAsync(PubSubName, TopicName, orderEvent);
            _logger.LogInformation("Dapr Pub/Subでイベント発行成功: OrderId={OrderId}", order.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Dapr Pub/Subでのイベント発行に失敗: OrderId={OrderId}", order.Id);
            // 注文は既に保存されているので、例外を再スローしない（ログのみ）
        }

        _logger.LogInformation("=== [OrderService] CreateOrderAsync 成功 ===");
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

