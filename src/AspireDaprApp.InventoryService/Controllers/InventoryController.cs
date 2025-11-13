using AspireDaprApp.InventoryService.Models;
using AspireDaprApp.InventoryService.Services;
using Microsoft.AspNetCore.Mvc;

namespace AspireDaprApp.InventoryService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly Services.InventoryService _inventoryService;
    private readonly ILogger<InventoryController> _logger;

    public InventoryController(Services.InventoryService inventoryService, ILogger<InventoryController> logger)
    {
        _inventoryService = inventoryService;
        _logger = logger;
    }

    [HttpGet("products")]
    public async Task<ActionResult<List<Product>>> GetProducts()
    {
        try
        {
            var products = await _inventoryService.GetAllProductsAsync();
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting products");
            return StatusCode(500, new { error = "Failed to get products" });
        }
    }

    [HttpGet("products/{id}")]
    public async Task<ActionResult<Product>> GetProduct(string id)
    {
        try
        {
            var product = await _inventoryService.GetProductAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting product: {ProductId}", id);
            return StatusCode(500, new { error = "Failed to get product" });
        }
    }

    [HttpGet("stock/{productId}")]
    public async Task<ActionResult<int>> GetStock(string productId)
    {
        try
        {
            var stock = await _inventoryService.GetStockAsync(productId);
            return Ok(new { productId, stock });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting stock: {ProductId}", productId);
            return StatusCode(500, new { error = "Failed to get stock" });
        }
    }

    [HttpPost("stock")]
    public async Task<ActionResult> SetStock([FromBody] SetStockRequest request)
    {
        try
        {
            await _inventoryService.SetStockAsync(request.ProductId, request.Quantity);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting stock: {ProductId}", request.ProductId);
            return StatusCode(500, new { error = "Failed to set stock" });
        }
    }
}

public class SetStockRequest
{
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

