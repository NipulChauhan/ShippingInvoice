using Microsoft.EntityFrameworkCore;
using ShippingInvoice.Data;
using ShippingInvoice.Models.Entities;

namespace ShippingInvoice.Repositories;

public sealed class OrderItemRepository(ApplicationDbContext dbContext) : IOrderItemRepository
{
    public async Task<IReadOnlyList<OrderItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.OrderItems
            .AsNoTracking()
            .Include(item => item.Product)
            .Include(item => item.PurchaseOrder)
            .OrderBy(item => item.OrderItemId)
            .ToListAsync(cancellationToken);
    }

    public Task<OrderItem?> GetByIdAsync(int orderItemId, CancellationToken cancellationToken = default)
    {
        return dbContext.OrderItems
            .AsNoTracking()
            .Include(item => item.Product)
            .Include(item => item.PurchaseOrder)
            .FirstOrDefaultAsync(item => item.OrderItemId == orderItemId, cancellationToken);
    }

    public async Task<OrderItem> AddAsync(OrderItem orderItem, CancellationToken cancellationToken = default)
    {
        dbContext.OrderItems.Add(orderItem);
        await dbContext.SaveChangesAsync(cancellationToken);
        return orderItem;
    }

    public async Task<bool> UpdateAsync(OrderItem orderItem, CancellationToken cancellationToken = default)
    {
        var existingItem = await dbContext.OrderItems
            .FirstOrDefaultAsync(item => item.OrderItemId == orderItem.OrderItemId, cancellationToken);

        if (existingItem is null)
        {
            return false;
        }

        dbContext.Entry(existingItem).Property(item => item.RowVersion).OriginalValue = orderItem.RowVersion;
        existingItem.OrderId = orderItem.OrderId;
        existingItem.ProductId = orderItem.ProductId;
        existingItem.ProductName = orderItem.ProductName;
        existingItem.Price = orderItem.Price;
        existingItem.Quantity = orderItem.Quantity;
        existingItem.UpdatedOn = orderItem.UpdatedOn;

        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int orderItemId, CancellationToken cancellationToken = default)
    {
        var orderItem = await dbContext.OrderItems
            .FirstOrDefaultAsync(item => item.OrderItemId == orderItemId, cancellationToken);

        if (orderItem is null)
        {
            return false;
        }

        dbContext.OrderItems.Remove(orderItem);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
