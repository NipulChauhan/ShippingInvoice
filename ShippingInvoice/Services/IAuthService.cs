using ShippingInvoice.Models.Dto;

namespace ShippingInvoice.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}
