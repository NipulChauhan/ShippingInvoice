using ShippingInvoice.Models.Dto;

namespace ShippingInvoice.Services;

public interface IOrderItemService
{
    Task<IReadOnlyList<OrderItemDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<OrderItemDto?> GetByIdAsync(int orderItemId, CancellationToken cancellationToken = default);
    Task<OrderItemDto> AddAsync(CreateOrderItemDto orderItem, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int orderItemId, UpdateOrderItemDto orderItem, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int orderItemId, CancellationToken cancellationToken = default);
}
