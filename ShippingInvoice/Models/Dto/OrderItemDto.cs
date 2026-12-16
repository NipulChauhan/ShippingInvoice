using System.ComponentModel.DataAnnotations;

namespace ShippingInvoice.Models.Dto;

public sealed class OrderItemDto
{
    public int OrderItemId { get; init; }
    public int OrderId { get; init; }
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public decimal? Price { get; init; }
    public int Quantity { get; init; }
    public DateTime? AddedOn { get; init; }
    public DateTime? UpdatedOn { get; init; }

    public byte[] RowVersion { get; init; } = [];
}

public sealed class CreateOrderItemDto
{
    [Range(1, int.MaxValue)]
    public int OrderId { get; init; }

    [Range(1, int.MaxValue)]
    public int ProductId { get; init; }

    [Required, StringLength(150)]
    public string ProductName { get; init; } = string.Empty;

    public decimal? Price { get; init; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; init; }
}

public sealed class UpdateOrderItemDto
{
    [Range(1, int.MaxValue)]
    public int OrderId { get; init; }

    [Range(1, int.MaxValue)]
    public int ProductId { get; init; }

    [Required, StringLength(150)]
    public string ProductName { get; init; } = string.Empty;

    public decimal? Price { get; init; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; init; }

    [Required, MinLength(8), MaxLength(8)]
    public byte[] RowVersion { get; init; } = [];
}
