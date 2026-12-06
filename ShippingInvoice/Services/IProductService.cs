using ShippingInvoice.Models.Dto;

namespace ShippingInvoice.Services;

public interface IProductService
{
    Task<PagedResultDto<ProductDto>> GetAllAsync(
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);
    Task<ProductDto?> GetByIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<ProductDto> AddAsync(CreateProductDto product, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int productId, UpdateProductDto product, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int productId, CancellationToken cancellationToken = default);
}
