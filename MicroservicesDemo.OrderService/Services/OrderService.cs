using Microsoft.EntityFrameworkCore;
using MicroservicesDemo.OrderService.Data;
using MicroservicesDemo.OrderService.Entities;
using MicroservicesDemo.Shared.DTOs;

namespace MicroservicesDemo.OrderService.Services;

/// <summary>
/// Order business logic service
/// </summary>
public class OrderService : IOrderService
{
    private readonly OrderDbContext _context;
    private readonly ILogger<OrderService> _logger;

    public OrderService(OrderDbContext context, ILogger<OrderService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ApiResponse<List<OrderDto>>> GetAllOrdersAsync(Guid userId)
    {
        try
        {
            var orders = await _context.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var orderDtos = orders.Select(o => new OrderDto
            {
                Id = o.Id,
                UserId = o.UserId,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                CreatedAt = o.CreatedAt,
                Items = o.Items.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    OrderId = i.OrderId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            }).ToList();

            return ApiResponse<List<OrderDto>>.SuccessResponse(orderDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving orders for user: {UserId}", userId);
            return ApiResponse<List<OrderDto>>.ErrorResponse("An error occurred while retrieving orders");
        }
    }

    public async Task<ApiResponse<OrderDto>> GetOrderByIdAsync(Guid orderId, Guid userId)
    {
        try
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
            {
                return ApiResponse<OrderDto>.ErrorResponse("Order not found");
            }

            var orderDto = new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                Items = order.Items.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    OrderId = i.OrderId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };

            return ApiResponse<OrderDto>.SuccessResponse(orderDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving order: {OrderId}", orderId);
            return ApiResponse<OrderDto>.ErrorResponse("An error occurred while retrieving the order");
        }
    }

    public async Task<ApiResponse<OrderDto>> CreateOrderAsync(CreateOrderRequest request, Guid userId)
    {
        try
        {
            if (request.Items == null || !request.Items.Any())
            {
                return ApiResponse<OrderDto>.ErrorResponse("Order must contain at least one item");
            }

            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                Items = request.Items.Select(i => new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };

            order.TotalAmount = order.Items.Sum(i => i.Price * i.Quantity);

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Order created: {OrderId} for user: {UserId}", order.Id, userId);

            var orderDto = new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                Items = order.Items.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    OrderId = i.OrderId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };

            return ApiResponse<OrderDto>.SuccessResponse(orderDto, "Order created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order for user: {UserId}", userId);
            return ApiResponse<OrderDto>.ErrorResponse("An error occurred while creating the order");
        }
    }

    public async Task<ApiResponse<OrderDto>> UpdateOrderStatusAsync(Guid orderId, string status, Guid userId)
    {
        try
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
            {
                return ApiResponse<OrderDto>.ErrorResponse("Order not found");
            }

            order.Status = status;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Order status updated: {OrderId} to {Status}", orderId, status);

            var orderDto = new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                Items = new List<OrderItemDto>()
            };

            return ApiResponse<OrderDto>.SuccessResponse(orderDto, "Order status updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating order status: {OrderId}", orderId);
            return ApiResponse<OrderDto>.ErrorResponse("An error occurred while updating the order status");
        }
    }
}
