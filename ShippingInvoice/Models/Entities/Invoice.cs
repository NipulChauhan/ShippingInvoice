using System.ComponentModel.DataAnnotations;

namespace ShippingInvoice.Models.Entities;

public sealed class Invoice
{
    public int InvoiceId { get; set; }
    public int ClientId { get; set; }
    public int OrderId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Taxes { get; set; }
    public decimal ShippingCost { get; set; }
    public string? PaymentMode { get; set; }
    public string? Status { get; set; }
    public DateTime? InvoiceDate { get; set; }
    public DateTime? UpdateOn { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    public Client Client { get; set; } = null!;

    public PurchaseOrder PurchaseOrder { get; set; } = null!;
}
