namespace MicroservicesDemo.OrderService.Entities;

/// <summary>
/// Order item entity model
/// </summary>
public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public Order? Order { get; set; }
}
