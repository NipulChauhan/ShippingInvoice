using ShippingInvoice.Models.Dto;

namespace ShippingInvoice.Services;

public interface IPurchaseOrderService
{
    Task<IReadOnlyList<PurchaseOrderDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PurchaseOrderDto?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);
    Task<PurchaseOrderDto> AddAsync(CreatePurchaseOrderDto purchaseOrder, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int orderId, UpdatePurchaseOrderDto purchaseOrder, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int orderId, CancellationToken cancellationToken = default);
}
