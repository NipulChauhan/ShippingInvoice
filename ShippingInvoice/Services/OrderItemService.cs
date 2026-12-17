using ShippingInvoice.Models.Dto;
using ShippingInvoice.Models.Entities;
using ShippingInvoice.Repositories;

namespace ShippingInvoice.Services;

public sealed class OrderItemService(
    IOrderItemRepository orderItemRepository,
    IEntityAccessService entityAccessService) : IOrderItemService
{
    public async Task<IReadOnlyList<OrderItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orderItems = await orderItemRepository.GetAllAsync(cancellationToken);
        return orderItems.Select(ToDto).ToList();
    }

    public async Task<OrderItemDto?> GetByIdAsync(int orderItemId, CancellationToken cancellationToken = default)
    {
        ValidateId(orderItemId, nameof(orderItemId));
        var orderItem = await orderItemRepository.GetByIdAsync(orderItemId, cancellationToken);
        return orderItem is null ? null : ToDto(orderItem);
    }

    public async Task<OrderItemDto> AddAsync(CreateOrderItemDto itemDto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(itemDto);
        ValidateItem(itemDto.OrderId, itemDto.ProductId, itemDto.ProductName, itemDto.Price, itemDto.Quantity);
        await entityAccessService.EnsurePurchaseOrderAccessibleAsync(itemDto.OrderId, cancellationToken: cancellationToken);

        var orderItem = new OrderItem
        {
            OrderId = itemDto.OrderId,
            ProductId = itemDto.ProductId,
            ProductName = itemDto.ProductName.Trim(),
            Price = itemDto.Price,
            Quantity = itemDto.Quantity,
            AddedOn = DateTime.UtcNow
        };
        return ToDto(await orderItemRepository.AddAsync(orderItem, cancellationToken));
    }

    public async Task<bool> UpdateAsync(int orderItemId, UpdateOrderItemDto itemDto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(itemDto);
        ValidateId(orderItemId, nameof(orderItemId));
        ValidateItem(itemDto.OrderId, itemDto.ProductId, itemDto.ProductName, itemDto.Price, itemDto.Quantity);
        await entityAccessService.EnsurePurchaseOrderAccessibleAsync(itemDto.OrderId, cancellationToken: cancellationToken);

        return await orderItemRepository.UpdateAsync(new OrderItem
        {
            OrderItemId = orderItemId,
            OrderId = itemDto.OrderId,
            ProductId = itemDto.ProductId,
            ProductName = itemDto.ProductName.Trim(),
            Price = itemDto.Price,
            Quantity = itemDto.Quantity,
            UpdatedOn = DateTime.UtcNow,
            RowVersion = itemDto.RowVersion
        }, cancellationToken);
    }

    public Task<bool> DeleteAsync(int orderItemId, CancellationToken cancellationToken = default)
    {
        ValidateId(orderItemId, nameof(orderItemId));
        return orderItemRepository.DeleteAsync(orderItemId, cancellationToken);
    }

    private static void ValidateItem(int orderId, int productId, string productName, decimal? price, int quantity)
    {
        ValidateId(orderId, nameof(orderId));
        ValidateId(productId, nameof(productId));
        if (string.IsNullOrWhiteSpace(productName) || productName.Trim().Length > 150)
        {
            throw new GeneralValidationException("ProductName is required and must not exceed 150 characters.");
        }

        if (price is < 0 or > 9999999999.99m)
        {
            throw new GeneralValidationException("Price must be null or between zero and 9999999999.99.");
        }

        if (quantity <= 0)
        {
            throw new GeneralValidationException("Quantity must be greater than zero.");
        }
    }

    private static void ValidateId(int id, string propertyName)
    {
        if (id <= 0)
        {
            throw new GeneralValidationException($"{propertyName} must be greater than zero.");
        }
    }

    private static OrderItemDto ToDto(OrderItem item) => new()
    {
        OrderItemId = item.OrderItemId,
        OrderId = item.OrderId,
        ProductId = item.ProductId,
        ProductName = item.ProductName,
        Price = item.Price,
        Quantity = item.Quantity,
        AddedOn = item.AddedOn,
        UpdatedOn = item.UpdatedOn,
        RowVersion = item.RowVersion
    };
}
