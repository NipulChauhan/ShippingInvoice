using Microsoft.EntityFrameworkCore;
using ShippingInvoice.Data;
using ShippingInvoice.Models.Entities;

namespace ShippingInvoice.Repositories;

public sealed class PurchaseOrderRepository(ApplicationDbContext dbContext) : IPurchaseOrderRepository
{
    public async Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.PurchaseOrders
            .AsNoTracking()
            .Include(order => order.Client)
            .Include(order => order.OrderItems)
                .ThenInclude(item => item.Product)
            .OrderBy(order => order.OrderId)
            .ToListAsync(cancellationToken);
    }

    public Task<PurchaseOrder?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return dbContext.PurchaseOrders
            .AsNoTracking()
            .Include(order => order.Client)
            .Include(order => order.OrderItems)
                .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(order => order.OrderId == orderId, cancellationToken);
    }

    public async Task<PurchaseOrder> AddAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken = default)
    {
        dbContext.PurchaseOrders.Add(purchaseOrder);
        await dbContext.SaveChangesAsync(cancellationToken);
        return purchaseOrder;
    }

    public async Task<bool> UpdateAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken = default)
    {
        var existingOrder = await dbContext.PurchaseOrders
            .FirstOrDefaultAsync(order => order.OrderId == purchaseOrder.OrderId, cancellationToken);

        if (existingOrder is null)
        {
            return false;
        }

        dbContext.Entry(existingOrder).Property(order => order.RowVersion).OriginalValue = purchaseOrder.RowVersion;
        existingOrder.ClientId = purchaseOrder.ClientId;
        existingOrder.OrderAmount = purchaseOrder.OrderAmount;
        existingOrder.Taxes = purchaseOrder.Taxes;
        existingOrder.OrderDate = purchaseOrder.OrderDate;

        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var order = await dbContext.PurchaseOrders
            .FirstOrDefaultAsync(item => item.OrderId == orderId, cancellationToken);

        if (order is null)
        {
            return false;
        }

        dbContext.PurchaseOrders.Remove(order);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
