using System.ComponentModel.DataAnnotations;

namespace ShippingInvoice.Models.Dto;

public sealed class PurchaseOrderDto
{
    public int OrderId { get; init; }
    public int ClientId { get; init; }
    public decimal OrderAmount { get; init; }
    public decimal Taxes { get; init; }
    public DateTime OrderDate { get; init; }
    public byte[] RowVersion { get; init; } = [];
}

public sealed class CreatePurchaseOrderDto
{
    [Range(1, int.MaxValue)]
    public int ClientId { get; init; }

    public decimal OrderAmount { get; init; }
    public decimal Taxes { get; init; }

    public DateTime OrderDate { get; init; }
}

public sealed class UpdatePurchaseOrderDto
{
    [Range(1, int.MaxValue)]
    public int ClientId { get; init; }

    public decimal OrderAmount { get; init; }
    public decimal Taxes { get; init; }

    public DateTime OrderDate { get; init; }

    [Required, MinLength(8), MaxLength(8)]
    public byte[] RowVersion { get; init; } = [];
}
