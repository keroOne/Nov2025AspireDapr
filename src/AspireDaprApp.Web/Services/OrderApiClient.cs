using System.Text;
using System.Text.Json;

namespace AspireDaprApp.Web.Services;

public class OrderApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OrderApiClient> _logger;

    public OrderApiClient(HttpClient httpClient, ILogger<OrderApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<Order?> CreateOrderAsync(CreateOrderRequest request)
    {
        _logger.LogInformation("=== [OrderApiClient] CreateOrderAsync 開始 ===");
        _logger.LogInformation("HttpClient BaseAddress: {BaseAddress}", _httpClient.BaseAddress);
        
        try
        {
            var json = JsonSerializer.Serialize(request);
            _logger.LogInformation("リクエストJSON: {Json}", json);
            
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var url = "http://OrderService/api/orders";
            _logger.LogInformation("送信先URL: {Url}", url);
            _logger.LogInformation("Content-Type: application/json, Content-Length: {Length}", json.Length);
            
            _logger.LogInformation("HTTP POST リクエスト送信...");
            var response = await _httpClient.PostAsync(url, content);
            
            _logger.LogInformation("HTTP レスポンス受信: StatusCode={StatusCode}, ReasonPhrase={ReasonPhrase}", 
                response.StatusCode, response.ReasonPhrase);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("レスポンス内容: {Content}", responseContent);
                
                var order = JsonSerializer.Deserialize<Order>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                if (order != null)
                {
                    _logger.LogInformation("注文オブジェクトのデシリアライズ成功: OrderId={OrderId}", order.Id);
                }
                else
                {
                    _logger.LogWarning("注文オブジェクトのデシリアライズ結果が null");
                }
                
                _logger.LogInformation("=== [OrderApiClient] CreateOrderAsync 成功 ===");
                return order;
            }
            
            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogError("HTTP エラー: StatusCode={StatusCode}, Response={Response}", 
                response.StatusCode, errorContent);
            _logger.LogInformation("=== [OrderApiClient] CreateOrderAsync 失敗 ===");
            return null;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP リクエスト例外: URL={Url}, BaseAddress={BaseAddress}", 
                "http://OrderService/api/orders", _httpClient.BaseAddress);
            _logger.LogInformation("=== [OrderApiClient] CreateOrderAsync 例外終了 ===");
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[OrderApiClient] 予期しない例外");
            _logger.LogInformation("=== [OrderApiClient] CreateOrderAsync 例外終了 ===");
            return null;
        }
    }

    public async Task<Order?> GetOrderAsync(string id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"http://OrderService/api/orders/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Order>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting order: {OrderId}", id);
            return null;
        }
    }
}

public class Order
{
    public string Id { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class OrderItem
{
    public string ProductId { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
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

