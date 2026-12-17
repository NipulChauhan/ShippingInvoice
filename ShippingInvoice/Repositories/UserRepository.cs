using Microsoft.EntityFrameworkCore;
using ShippingInvoice.Data;
using ShippingInvoice.Models.Entities;

namespace ShippingInvoice.Repositories;

public sealed class UserRepository(ApplicationDbContext dbContext) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        dbContext.Users.AsNoTracking()
            .OrderBy(user => user.UserId)
            .FirstOrDefaultAsync(user => user.Email.ToUpper() == email, cancellationToken);

    public async Task UpdatePasswordHashAsync(int userId, string passwordHash, CancellationToken cancellationToken = default)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(user => user.UserId == userId, cancellationToken);
        if (user is null)
        {
            throw new InvalidOperationException("The user account was not found while updating its password hash.");
        }

        user.PasswordHash = passwordHash;
        user.UpdatedOn = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
