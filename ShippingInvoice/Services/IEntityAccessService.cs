namespace ShippingInvoice.Services;

public interface IEntityAccessService
{
    Task EnsureCompanyAccessibleAsync(int? companyId, CancellationToken cancellationToken = default);
    Task EnsureClientAccessibleAsync(int clientId, CancellationToken cancellationToken = default);
    Task EnsurePurchaseOrderAccessibleAsync(int orderId, int? clientId = null, CancellationToken cancellationToken = default);
}
