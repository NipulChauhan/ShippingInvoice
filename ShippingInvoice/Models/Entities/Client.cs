using System.ComponentModel.DataAnnotations;

namespace ShippingInvoice.Models.Entities;

public sealed class Client
{
    public int ClientId { get; set; }
    public string OperatingName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Mobile { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int? CompanyId { get; set; }
    public DateTime? AddedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    public Company? Company { get; set; }
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
}
