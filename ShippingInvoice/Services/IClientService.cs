using ShippingInvoice.Models.Dto;

namespace ShippingInvoice.Services;

public interface IClientService
{
    Task<IReadOnlyList<ClientDto>> GetAllAsync();
    Task<ClientDto?> GetByIdAsync(int clientId);
    Task<ClientDto> AddAsync(CreateClientDto client);
    Task<bool> UpdateAsync(int clientId, UpdateClientDto client);
    Task<bool> DeleteAsync(int clientId);
}
