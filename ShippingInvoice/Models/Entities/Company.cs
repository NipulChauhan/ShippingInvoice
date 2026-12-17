namespace ShippingInvoice.Models.Entities;

public sealed class Company
{
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Mobile { get; set; }
    public string? Address { get; set; }
    public string? PostalCode { get; set; }
    public string OperatingCurrency { get; set; } = string.Empty;
    public DateTime? AddedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }

    public ICollection<Client> Clients { get; set; } = new List<Client>();
    public ICollection<User> Users { get; set; } = new List<User>();
}
