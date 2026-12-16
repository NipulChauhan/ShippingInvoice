using System.ComponentModel.DataAnnotations;

namespace ShippingInvoice.Models.Entities;

public sealed class Product
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductCategory { get; set; }
    public decimal Price { get; set; }
    public int MinQty { get; set; }
    public int MaxQty { get; set; }
    public DateTime? AddedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
