namespace AspireDaprApp.OrderService.Models;

public class OrderCreatedEvent
{
    public string OrderId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
}

