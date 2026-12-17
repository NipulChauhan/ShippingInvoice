using ShippingInvoice.Models.Dto;
using ShippingInvoice.Models.Entities;
using ShippingInvoice.Repositories;

namespace ShippingInvoice.Services;

public sealed class PurchaseOrderService(
    IPurchaseOrderRepository purchaseOrderRepository,
    IEntityAccessService entityAccessService) : IPurchaseOrderService
{
    public async Task<IReadOnlyList<PurchaseOrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await purchaseOrderRepository.GetAllAsync(cancellationToken);
        return orders.Select(ToDto).ToList();
    }

    public async Task<PurchaseOrderDto?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        ValidateId(orderId, nameof(orderId));
        var order = await purchaseOrderRepository.GetByIdAsync(orderId, cancellationToken);
        return order is null ? null : ToDto(order);
    }

    public async Task<PurchaseOrderDto> AddAsync(CreatePurchaseOrderDto orderDto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderDto);
        ValidateOrder(orderDto.ClientId, orderDto.OrderAmount, orderDto.Taxes, orderDto.OrderDate);
        await entityAccessService.EnsureClientAccessibleAsync(orderDto.ClientId, cancellationToken);

        var order = new PurchaseOrder
        {
            ClientId = orderDto.ClientId,
            OrderAmount = orderDto.OrderAmount,
            Taxes = orderDto.Taxes,
            OrderDate = orderDto.OrderDate
        };
        return ToDto(await purchaseOrderRepository.AddAsync(order, cancellationToken));
    }

    public async Task<bool> UpdateAsync(int orderId, UpdatePurchaseOrderDto orderDto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderDto);
        ValidateId(orderId, nameof(orderId));
        ValidateOrder(orderDto.ClientId, orderDto.OrderAmount, orderDto.Taxes, orderDto.OrderDate);
        await entityAccessService.EnsureClientAccessibleAsync(orderDto.ClientId, cancellationToken);

        return await purchaseOrderRepository.UpdateAsync(new PurchaseOrder
        {
            OrderId = orderId,
            ClientId = orderDto.ClientId,
            OrderAmount = orderDto.OrderAmount,
            Taxes = orderDto.Taxes,
            OrderDate = orderDto.OrderDate,
            RowVersion = orderDto.RowVersion
        }, cancellationToken);
    }

    public Task<bool> DeleteAsync(int orderId, CancellationToken cancellationToken = default)
    {
        ValidateId(orderId, nameof(orderId));
        return purchaseOrderRepository.DeleteAsync(orderId, cancellationToken);
    }

    private static void ValidateOrder(int clientId, decimal orderAmount, decimal taxes, DateTime orderDate)
    {
        ValidateId(clientId, nameof(clientId));
        ValidateAmount(orderAmount, 9999999999999.99m, nameof(orderAmount));
        ValidateAmount(taxes, 9999999999.99m, nameof(taxes));
        if (orderDate == default)
        {
            throw new GeneralValidationException("OrderDate is required.");
        }
    }

    private static void ValidateAmount(decimal value, decimal maximum, string propertyName)
    {
        if (value < 0 || value > maximum)
        {
            throw new GeneralValidationException($"{propertyName} must be between zero and {maximum}.");
        }
    }

    private static void ValidateId(int id, string propertyName)
    {
        if (id <= 0)
        {
            throw new GeneralValidationException($"{propertyName} must be greater than zero.");
        }
    }

    private static PurchaseOrderDto ToDto(PurchaseOrder order) => new()
    {
        OrderId = order.OrderId,
        ClientId = order.ClientId,
        OrderAmount = order.OrderAmount,
        Taxes = order.Taxes,
        OrderDate = order.OrderDate,
        RowVersion = order.RowVersion
    };
}
