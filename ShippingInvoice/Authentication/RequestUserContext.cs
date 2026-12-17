using System.Globalization;
using System.Security.Claims;

namespace ShippingInvoice.Authentication;

public interface IRequestUserContext
{
    bool IsAuthenticated { get; }
    bool CanAccessAllCompanies { get; }
    bool HasCompanyScope { get; }
    int? CompanyId { get; }
}

public sealed class RequestUserContext(IHttpContextAccessor httpContextAccessor) : IRequestUserContext
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public bool CanAccessAllCompanies =>
        User?.FindFirst("company_access")?.Value == "all";

    public bool HasCompanyScope =>
        User?.FindFirst("company_access")?.Value == "company" && CompanyId.HasValue;

    public int? CompanyId
    {
        get
        {
            var value = User?.FindFirst("company_id")?.Value;
            if (value is null)
            {
                return null;
            }

            if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var companyId) || companyId <= 0)
            {
                throw new InvalidOperationException("The authenticated token contains an invalid company identifier.");
            }

            return companyId;
        }
    }
}
