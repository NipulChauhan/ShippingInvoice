using System.Net.Mail;
using ShippingInvoice.Authentication;
using ShippingInvoice.Models.Dto;
using ShippingInvoice.Models.Entities;
using ShippingInvoice.Repositories;

namespace ShippingInvoice.Services;

public sealed class ClientService(
    IClientRepository clientRepository,
    IEntityAccessService entityAccessService,
    IRequestUserContext requestUserContext) : IClientService
{
    public async Task<IReadOnlyList<ClientDto>> GetAllAsync()
    {
        var clients = await clientRepository.GetAllClient();
        return clients.Select(ToDto).ToList();
    }

    public async Task<ClientDto?> GetByIdAsync(int clientId)
    {
        ValidateId(clientId, nameof(clientId));
        var client = await clientRepository.GetClientByIdAsync(clientId);
        return client is null ? null : ToDto(client);
    }

    public async Task<ClientDto> AddAsync(CreateClientDto clientDto)
    {
        ArgumentNullException.ThrowIfNull(clientDto);
        ValidateClient(clientDto.OperatingName, clientDto.Address, clientDto.Mobile, clientDto.Email);
        var companyId = requestUserContext.CanAccessAllCompanies ? clientDto.CompanyId : requestUserContext.CompanyId;
        await entityAccessService.EnsureCompanyAccessibleAsync(companyId);

        var client = new Client
        {
            OperatingName = clientDto.OperatingName.Trim(),
            Address = clientDto.Address.Trim(),
            Mobile = NormalizeMobile(clientDto.Mobile),
            Email = clientDto.Email.Trim(),
            IsActive = clientDto.IsActive,
            CompanyId = companyId,
            AddedOn = DateTime.UtcNow
        };

        return ToDto(await clientRepository.AddClientAsync(client));
    }

    public async Task<bool> UpdateAsync(int clientId, UpdateClientDto clientDto)
    {
        ArgumentNullException.ThrowIfNull(clientDto);
        ValidateId(clientId, nameof(clientId));
        ValidateClient(clientDto.OperatingName, clientDto.Address, clientDto.Mobile, clientDto.Email);
        var companyId = requestUserContext.CanAccessAllCompanies ? clientDto.CompanyId : requestUserContext.CompanyId;
        await entityAccessService.EnsureCompanyAccessibleAsync(companyId);

        var updatedClient = await clientRepository.UpdateClientAsync(new Client
        {
            ClientId = clientId,
            OperatingName = clientDto.OperatingName.Trim(),
            Address = clientDto.Address.Trim(),
            Mobile = NormalizeMobile(clientDto.Mobile),
            Email = clientDto.Email.Trim(),
            IsActive = clientDto.IsActive,
            CompanyId = companyId,
            RowVersion = clientDto.RowVersion
        });

        return updatedClient is not null;
    }

    public async Task<bool> DeleteAsync(int clientId)
    {
        ValidateId(clientId, nameof(clientId));
        return await clientRepository.DeleteClientAsync(clientId);
    }

    private static void ValidateClient(string operatingName, string address, string? mobile, string email)
    {
        ValidateText(operatingName, 300, nameof(operatingName));
        ValidateText(address, 500, nameof(address));
        ValidateText(email, 80, nameof(email));
        if (!MailAddress.TryCreate(email.Trim(), out _))
        {
            throw new GeneralValidationException("Email must be a valid email address.");
        }

        if (!string.IsNullOrWhiteSpace(mobile) && mobile.Trim().Length > 12)
        {
            throw new GeneralValidationException("Mobile must not exceed 12 characters.");
        }
    }

    private static void ValidateText(string value, int maxLength, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new GeneralValidationException($"{propertyName} is required.");
        }

        if (value.Trim().Length > maxLength)
        {
            throw new GeneralValidationException($"{propertyName} must not exceed {maxLength} characters.");
        }
    }

    private static void ValidateId(int id, string propertyName)
    {
        if (id <= 0)
        {
            throw new GeneralValidationException($"{propertyName} must be greater than zero.");
        }
    }

    private static string? NormalizeMobile(string? mobile) =>
        string.IsNullOrWhiteSpace(mobile) ? null : mobile.Trim();

    private static ClientDto ToDto(Client client) => new()
    {
        ClientId = client.ClientId,
        OperatingName = client.OperatingName,
        Address = client.Address,
        Mobile = client.Mobile?.TrimEnd(),
        Email = client.Email,
        IsActive = client.IsActive,
        CompanyId = client.CompanyId,
        AddedOn = client.AddedOn,
        UpdatedOn = client.UpdatedOn,
        RowVersion = client.RowVersion
    };
}
