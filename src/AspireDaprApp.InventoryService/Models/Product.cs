namespace AspireDaprApp.InventoryService.Models;

public class Product
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

public class InventoryUpdate
{
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Operation { get; set; } = string.Empty; // "decrease" or "increase"
}

