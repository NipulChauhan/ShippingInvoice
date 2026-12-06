using ShippingInvoice.Models.Entities;

namespace ShippingInvoice.Repositories;

public interface IPurchaseOrderRepository
{
    Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PurchaseOrder?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);
    Task<PurchaseOrder> AddAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int orderId, CancellationToken cancellationToken = default);
}
