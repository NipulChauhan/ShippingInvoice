using Microsoft.EntityFrameworkCore;
using ShippingInvoice.Data;
using ShippingInvoice.Models.Entities;

namespace ShippingInvoice.Repositories;

public sealed class ProductRepository(ApplicationDbContext dbContext) : IProductRepository
{
    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPageAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var products = dbContext.Products.AsNoTracking();
        var totalCount = await products.CountAsync(cancellationToken);
        var items = await products
            .OrderBy(product => product.ProductId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        return dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(product => product.ProductId == productId, cancellationToken);
    }

    public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        return product;
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var existingProduct = await dbContext.Products
            .FirstOrDefaultAsync(item => item.ProductId == product.ProductId, cancellationToken);

        if (existingProduct is null)
        {
            return false;
        }

        dbContext.Entry(existingProduct).Property(item => item.RowVersion).OriginalValue = product.RowVersion;
        existingProduct.ProductName = product.ProductName;
        existingProduct.ProductCategory = product.ProductCategory;
        existingProduct.Price = product.Price;
        existingProduct.MinQty = product.MinQty;
        existingProduct.MaxQty = product.MaxQty;
        existingProduct.UpdatedOn = product.UpdatedOn;

        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int productId, CancellationToken cancellationToken = default)
    {
        var product = await dbContext.Products
            .FirstOrDefaultAsync(item => item.ProductId == productId, cancellationToken);

        if (product is null)
        {
            return false;
        }

        dbContext.Products.Remove(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
