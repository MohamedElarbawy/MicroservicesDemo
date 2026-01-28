using MicroservicesDemo.Shared.DTOs;

namespace MicroservicesDemo.OrderService.Services;

/// <summary>
/// Order service interface
/// </summary>
public interface IOrderService
{
    Task<ApiResponse<List<OrderDto>>> GetAllOrdersAsync(Guid userId);
    Task<ApiResponse<OrderDto>> GetOrderByIdAsync(Guid orderId, Guid userId);
    Task<ApiResponse<OrderDto>> CreateOrderAsync(CreateOrderRequest request, Guid userId);
    Task<ApiResponse<OrderDto>> UpdateOrderStatusAsync(Guid orderId, string status, Guid userId);
}
