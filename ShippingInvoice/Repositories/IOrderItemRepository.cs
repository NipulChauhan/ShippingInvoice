using ShippingInvoice.Models.Entities;

namespace ShippingInvoice.Repositories;

public interface IOrderItemRepository
{
    Task<IReadOnlyList<OrderItem>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<OrderItem?> GetByIdAsync(int orderItemId, CancellationToken cancellationToken = default);
    Task<OrderItem> AddAsync(OrderItem orderItem, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(OrderItem orderItem, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int orderItemId, CancellationToken cancellationToken = default);
}
