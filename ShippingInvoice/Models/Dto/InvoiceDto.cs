using System.ComponentModel.DataAnnotations;

namespace ShippingInvoice.Models.Dto;

public sealed class InvoiceDto
{
    public int InvoiceId { get; init; }
    public int ClientId { get; init; }
    public int OrderId { get; init; }
    public string InvoiceNumber { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public decimal Taxes { get; init; }
    public decimal ShippingCost { get; init; }
    public string? PaymentMode { get; init; }
    public string? Status { get; init; }
    public DateTime? InvoiceDate { get; init; }//its can be used as Added On
    public DateTime? UpdateOn { get; init; }

    public byte[] RowVersion { get; init; } = [];
}

public sealed class CreateInvoiceDto
{
    [Range(1, int.MaxValue)]
    public int ClientId { get; init; }

    [Range(1, int.MaxValue)]
    public int OrderId { get; init; }

    public decimal Amount { get; init; }
    public decimal Taxes { get; init; }
    public decimal ShippingCost { get; init; }

    [StringLength(100)]
    public string? PaymentMode { get; init; }

    [StringLength(50)]
    public string? Status { get; init; }

    public DateTime? InvoiceDate { get; init; }
}

public sealed class UpdateInvoiceDto
{
    [Range(1, int.MaxValue)]
    public int ClientId { get; init; }

    [Range(1, int.MaxValue)]
    public int OrderId { get; init; }

    public decimal Amount { get; init; }
    public decimal Taxes { get; init; }
    public decimal ShippingCost { get; init; }

    [StringLength(100)]
    public string? PaymentMode { get; init; }

    [StringLength(50)]
    public string? Status { get; init; }

    public DateTime? InvoiceDate { get; init; }

    [Required, MinLength(8), MaxLength(8)]
    public byte[] RowVersion { get; init; } = [];
}
