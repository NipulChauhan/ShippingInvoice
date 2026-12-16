using System.ComponentModel.DataAnnotations;

namespace ShippingInvoice.Models.Dto;

public sealed class ProductDto
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string? ProductCategory { get; init; }
    public decimal Price { get; init; }
    public int MinQty { get; init; }
    public int MaxQty { get; init; }
    public DateTime? AddedOn { get; init; }
    public DateTime? UpdatedOn { get; init; }

    public byte[] RowVersion { get; init; } = [];
}

public sealed class CreateProductDto
{
    [Required, StringLength(150)]
    public string ProductName { get; init; } = string.Empty;

    [StringLength(100)]
    public string? ProductCategory { get; init; }

    [Range(typeof(decimal), "0", "9999999999.99")]
    public decimal Price { get; init; }
    public int MinQty { get; init; }
    public int MaxQty { get; init; }
}

public sealed class UpdateProductDto
{
    [Required, StringLength(150)]
    public string ProductName { get; init; } = string.Empty;

    [StringLength(100)]
    public string? ProductCategory { get; init; }

    [Range(typeof(decimal), "0", "9999999999.99")]
    public decimal Price { get; init; }
    public int MinQty { get; init; }
    public int MaxQty { get; init; }

    [Required, MinLength(8), MaxLength(8)]
    public byte[] RowVersion { get; init; } = [];
}
