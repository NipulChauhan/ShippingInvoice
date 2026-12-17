using Microsoft.EntityFrameworkCore;
using ShippingInvoice.Data;

namespace ShippingInvoice.Services;

public sealed class EntityAccessService(ApplicationDbContext dbContext) : IEntityAccessService
{
    public async Task EnsureCompanyAccessibleAsync(int? companyId, CancellationToken cancellationToken = default)
    {
        if (companyId.HasValue && !await dbContext.Companies.AnyAsync(company => company.CompanyId == companyId.Value, cancellationToken))
        {
            throw new GeneralValidationException("Company was not found or is not accessible.");
        }
    }

    public async Task EnsureClientAccessibleAsync(int clientId, CancellationToken cancellationToken = default)
    {
        if (!await dbContext.Clients.AnyAsync(client => client.ClientId == clientId, cancellationToken))
        {
            throw new GeneralValidationException("Client was not found or is not accessible.");
        }
    }

    public async Task EnsurePurchaseOrderAccessibleAsync(int orderId, int? clientId = null, CancellationToken cancellationToken = default)
    {
        var query = dbContext.PurchaseOrders.Where(order => order.OrderId == orderId);
        if (clientId.HasValue)
        {
            query = query.Where(order => order.ClientId == clientId.Value);
        }

        if (!await query.AnyAsync(cancellationToken))
        {
            throw new GeneralValidationException("Purchase order was not found or is not accessible for the selected client.");
        }
    }
}
