using AspireDaprApp.OrderService.Models;
using AspireDaprApp.OrderService.Services;
using Microsoft.AspNetCore.Mvc;

namespace AspireDaprApp.OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly Services.OrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(Services.OrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder([FromBody] CreateOrderRequest request)
    {
        _logger.LogInformation("=== [OrdersController] CreateOrder 開始 ===");
        
        if (request == null)
        {
            _logger.LogWarning("リクエストが null です");
            return BadRequest(new { error = "Request body is required" });
        }
        
        _logger.LogInformation("リクエスト受信: {ItemCount} アイテム", request.Items?.Count ?? 0);
        if (request.Items != null)
        {
            foreach (var item in request.Items)
            {
                _logger.LogInformation("  - 商品ID: {ProductId}, 数量: {Quantity}", item.ProductId, item.Quantity);
            }
        }
        
        try
        {
            _logger.LogInformation("OrderService.CreateOrderAsync を呼び出し...");
            var order = await _orderService.CreateOrderAsync(request);
            
            if (order == null)
            {
                _logger.LogWarning("OrderService.CreateOrderAsync が null を返しました");
                return StatusCode(500, new { error = "Failed to create order" });
            }
            
            _logger.LogInformation("注文作成成功: OrderId={OrderId}, TotalAmount={TotalAmount}, Items={ItemCount}", 
                order.Id, order.TotalAmount, order.Items?.Count ?? 0);
            _logger.LogInformation("=== [OrdersController] CreateOrder 成功 ===");
            return Ok(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[OrdersController] 注文作成中に例外発生");
            _logger.LogInformation("=== [OrdersController] CreateOrder 例外終了 ===");
            return StatusCode(500, new { error = "Failed to create order", details = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrder(string id)
    {
        try
        {
            var order = await _orderService.GetOrderAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting order: {OrderId}", id);
            return StatusCode(500, new { error = "Failed to get order" });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<Order>>> GetOrders()
    {
        try
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting orders");
            return StatusCode(500, new { error = "Failed to get orders" });
        }
    }
}

