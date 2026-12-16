using ShippingInvoice.Models.Dto;
using ShippingInvoice.Models.Entities;
using ShippingInvoice.Repositories;

namespace ShippingInvoice.Services;

public sealed class ProductService(IProductRepository productRepository) : IProductService
{
    public async Task<PagedResultDto<ProductDto>> GetAllAsync(
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber is < 1 or > 1_000_000)
        {
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be between 1 and 1,000,000.");
        }

        if (pageSize is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be between 1 and 100.");
        }

        var (products, totalCount) = await productRepository.GetPageAsync(pageNumber, pageSize, cancellationToken);
        return new PagedResultDto<ProductDto>
        {
            Items = products.Select(ToDto).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<ProductDto?> GetByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(productId, cancellationToken);
        return product is null ? null : ToDto(product);
    }

    public async Task<ProductDto> AddAsync(CreateProductDto productDto, CancellationToken cancellationToken = default)
    {
        ValidateQuantities(productDto.MinQty, productDto.MaxQty);

        var product = new Product
        {
            ProductName = productDto.ProductName,
            ProductCategory = productDto.ProductCategory,
            Price = productDto.Price,
            MinQty = productDto.MinQty,
            MaxQty = productDto.MaxQty,
            AddedOn = DateTime.UtcNow
        };

        var createdProduct = await productRepository.AddAsync(product, cancellationToken);
        return ToDto(createdProduct);
    }

    public Task<bool> UpdateAsync(int productId, UpdateProductDto productDto, CancellationToken cancellationToken = default)
    {
        ValidateQuantities(productDto.MinQty, productDto.MaxQty);

        var product = new Product
        {
            ProductId = productId,
            ProductName = productDto.ProductName,
            ProductCategory = productDto.ProductCategory,
            Price = productDto.Price,
            MinQty = productDto.MinQty,
            MaxQty = productDto.MaxQty,
            UpdatedOn = DateTime.UtcNow,
            RowVersion = productDto.RowVersion
        };

        return productRepository.UpdateAsync(product, cancellationToken);
    }

    public Task<bool> DeleteAsync(int productId, CancellationToken cancellationToken = default)
    {
        return productRepository.DeleteAsync(productId, cancellationToken);
    }

    private static void ValidateQuantities(int minQty, int maxQty)
    {
        if (minQty < 0)
        {
            throw new GeneralValidationException("MinQty must be greater than or equal to zero.");
        }

        if (maxQty < 0)
        {
            throw new GeneralValidationException("MaxQty must be greater than or equal to zero.");
        }

        if (maxQty < minQty)
        {
            throw new GeneralValidationException("MaxQty must be greater than or equal to MinQty.");
        }
    }

    private static ProductDto ToDto(Product product)
    {
        return new ProductDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            ProductCategory = product.ProductCategory,
            Price = product.Price,
            MinQty = product.MinQty,
            MaxQty = product.MaxQty,
            AddedOn = product.AddedOn,
            UpdatedOn = product.UpdatedOn,
            RowVersion = product.RowVersion
        };
    }
}
