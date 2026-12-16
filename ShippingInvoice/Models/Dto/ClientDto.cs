using System.ComponentModel.DataAnnotations;

namespace ShippingInvoice.Models.Dto;

public sealed class ClientDto
{
    public int ClientId { get; init; }
    public string OperatingName { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string? Mobile { get; init; }
    public string Email { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public int? CompanyId { get; init; }
    public DateTime? AddedOn { get; init; }
    public DateTime? UpdatedOn { get; init; }
    public byte[] RowVersion { get; init; } = [];
}

public sealed class CreateClientDto
{
    [Required, StringLength(300)]
    public string OperatingName { get; init; } = string.Empty;

    [Required, StringLength(500)]
    public string Address { get; init; } = string.Empty;

    [StringLength(12)]
    public string? Mobile { get; init; }

    [Required, StringLength(80)]
    public string Email { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int? CompanyId { get; init; }

    public bool IsActive { get; init; } = true;
}

public sealed class UpdateClientDto
{
    [Required, StringLength(300)]
    public string OperatingName { get; init; } = string.Empty;

    [Required, StringLength(500)]
    public string Address { get; init; } = string.Empty;

    [StringLength(12)]
    public string? Mobile { get; init; }

    [Required, StringLength(80)]
    public string Email { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int? CompanyId { get; init; }

    public bool IsActive { get; init; }

    [Required, MinLength(8), MaxLength(8)]
    public byte[] RowVersion { get; init; } = [];
}
