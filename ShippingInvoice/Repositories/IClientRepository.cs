using ShippingInvoice.Models.Entities;

namespace ShippingInvoice.Repositories
{
    public interface IClientRepository
    {
        Task<List<Client>> GetAllClient();
        Task<Client> GetClientByIdAsync(int clientId);
        Task<Client> AddClientAsync(Client client);
        Task<Client> UpdateClientAsync(Client client);
        Task<bool> DeleteClientAsync(int clientId);
    }
}
