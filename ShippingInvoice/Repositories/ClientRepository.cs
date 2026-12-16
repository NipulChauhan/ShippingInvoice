using Microsoft.EntityFrameworkCore;
using ShippingInvoice.Data;
using ShippingInvoice.Models.Entities;

namespace ShippingInvoice.Repositories
{
    public class ClientRepository(ApplicationDbContext dbContext) : IClientRepository
    {
        public async Task<Client> AddClientAsync(Client client)
        {
            dbContext.Clients.Add(client);
            await dbContext.SaveChangesAsync();
            return client;
        }

        public async Task<bool> DeleteClientAsync(int clientId)
        {
            var clientToDelete = await dbContext.Clients.Where(x => x.ClientId == clientId).FirstOrDefaultAsync();
            if (clientToDelete is null)
                return false;

            dbContext.Clients.Remove(clientToDelete);
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<Client>> GetAllClient()
        {
            var list = await dbContext.Clients.AsNoTracking().ToListAsync();
            return list;
        }

        public async Task<Client> GetClientByIdAsync(int clientId)
        {
            var client = await dbContext.Clients.AsNoTracking().Where(x => x.ClientId == clientId).FirstOrDefaultAsync();
            return client;
        }

        public async Task<Client> UpdateClientAsync(Client client)
        {
            var oldClient = await dbContext.Clients.Where(x => x.ClientId == client.ClientId).FirstOrDefaultAsync();
            if (oldClient is null)
                return null!;

            dbContext.Entry(oldClient).Property(x => x.RowVersion).OriginalValue = client.RowVersion;

            // Update the properties of the existing client
            oldClient.OperatingName = client.OperatingName;
            oldClient.Email = client.Email;
            oldClient.Mobile = client.Mobile;
            oldClient.Address = client.Address;
            oldClient.IsActive = client.IsActive;
            oldClient.CompanyId = client.CompanyId;
            oldClient.UpdatedOn = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            return oldClient;
        }
    }
}
