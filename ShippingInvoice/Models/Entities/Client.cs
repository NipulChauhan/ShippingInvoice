namespace ShippingInvoice.Models.Entities;

public sealed class Client
{
    public int ClientId { get; set; }
    public string OperatingName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Mobile { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime? AddedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }

    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
}
