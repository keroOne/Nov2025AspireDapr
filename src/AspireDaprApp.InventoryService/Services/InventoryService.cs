using AspireDaprApp.InventoryService.Models;
using Dapr.Client;

namespace AspireDaprApp.InventoryService.Services;

public class InventoryService
{
    private readonly DaprClient _daprClient;
    private readonly ILogger<InventoryService> _logger;
    private const string StateStoreName = "statestore";

    public InventoryService(DaprClient daprClient, ILogger<InventoryService> logger)
    {
        _daprClient = daprClient;
        _logger = logger;
    }

    public Task<List<Product>> GetAllProductsAsync()
    {
        // 初期商品データを返す（実際の実装ではState Storeから取得）
        return Task.FromResult(new List<Product>
        {
            new Product { Id = "1", Name = "商品A", Description = "商品Aの説明", Price = 1000m, Stock = 10 },
            new Product { Id = "2", Name = "商品B", Description = "商品Bの説明", Price = 2000m, Stock = 20 },
            new Product { Id = "3", Name = "商品C", Description = "商品Cの説明", Price = 3000m, Stock = 15 }
        });
    }

    public async Task<Product?> GetProductAsync(string id)
    {
        var products = await GetAllProductsAsync();
        return products.FirstOrDefault(p => p.Id == id);
    }

    public async Task UpdateInventoryAsync(OrderCreatedEvent orderEvent)
    {
        _logger.LogInformation("Processing inventory update for order: {OrderId}", orderEvent.OrderId);

        foreach (var item in orderEvent.Items)
        {
            var product = await GetProductAsync(item.ProductId);
            if (product == null)
            {
                _logger.LogWarning("Product not found: {ProductId}", item.ProductId);
                continue;
            }

            // State Storeから現在の在庫を取得
            var currentStock = await _daprClient.GetStateAsync<int>(StateStoreName, $"inventory-{item.ProductId}");
            
            // 在庫を減らす
            var newStock = currentStock - item.Quantity;
            if (newStock < 0)
            {
                _logger.LogWarning("Insufficient stock for product: {ProductId}, requested: {Quantity}, available: {Stock}", 
                    item.ProductId, item.Quantity, currentStock);
                newStock = 0;
            }

            // State Storeに保存
            await _daprClient.SaveStateAsync(StateStoreName, $"inventory-{item.ProductId}", newStock);
            _logger.LogInformation("Updated inventory for product {ProductId}: {NewStock}", item.ProductId, newStock);
        }
    }

    public async Task<int> GetStockAsync(string productId)
    {
        var stock = await _daprClient.GetStateAsync<int>(StateStoreName, $"inventory-{productId}");
        return stock;
    }

    public async Task SetStockAsync(string productId, int quantity)
    {
        await _daprClient.SaveStateAsync(StateStoreName, $"inventory-{productId}", quantity);
        _logger.LogInformation("Set stock for product {ProductId}: {Quantity}", productId, quantity);
    }
}

