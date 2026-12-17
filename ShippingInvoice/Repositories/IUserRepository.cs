using ShippingInvoice.Models.Entities;

namespace ShippingInvoice.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task UpdatePasswordHashAsync(int userId, string passwordHash, CancellationToken cancellationToken = default);
}
