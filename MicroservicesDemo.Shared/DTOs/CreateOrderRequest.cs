namespace MicroservicesDemo.Shared.DTOs;

/// <summary>
/// Create order request DTO
/// </summary>
public class CreateOrderRequest
{
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}

/// <summary>
/// Create order item request DTO
/// </summary>
public class CreateOrderItemRequest
{
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

/// <summary>
/// Update order status request DTO
/// </summary>
public class UpdateOrderStatusRequest
{
    public string Status { get; set; } = string.Empty;
}
