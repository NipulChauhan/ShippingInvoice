namespace ShippingInvoice.Models.Entities;

public sealed class User
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int? CompanyId { get; set; }
    public string Role { get; set; } = string.Empty;
    public DateTime? AddedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }

    public Company? Company { get; set; }
}
