namespace ShippingInvoice.Models.Dto;

public sealed class InvoiceSummaryDto
{
    public int TotalInvoiceCount { get; init; }
    public int PendingInvoiceCount { get; init; }
    public decimal PendingDueAmount { get; init; }
    public int PaymentReceivedInvoiceCount { get; init; }
    public decimal PaymentReceivedAmount { get; init; }
    public decimal TotalTaxes { get; init; }
    public decimal TotalShippingCharges { get; init; }
}
