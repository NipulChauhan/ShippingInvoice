using System.ComponentModel.DataAnnotations;

namespace ShippingInvoice.Models.Entities;

public sealed class PurchaseOrder
{
    public int OrderId { get; set; }
    public int ClientId { get; set; }
    public decimal OrderAmount { get; set; }
    public decimal Taxes { get; set; }
    public DateTime OrderDate { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    public Client Client { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
