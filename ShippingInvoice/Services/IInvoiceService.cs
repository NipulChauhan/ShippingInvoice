using ShippingInvoice.Models.Dto;

namespace ShippingInvoice.Services;

public interface IInvoiceService
{
    Task<InvoiceSummaryDto> GetSummaryAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int? clientId = null,
        CancellationToken cancellationToken = default);
    Task<PagedResultDto<InvoiceDto>> GetAllInvoicesAsync(
        int? clientId = null,
        string? invoiceNumber = null,
        DateTime? invoiceDate = null,
        string? status = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);
    Task<InvoiceDto?> GetByIdAsync(int invoiceId, CancellationToken cancellationToken = default);
    Task<InvoiceDto> AddAsync(CreateInvoiceDto invoice, CancellationToken cancellationToken = default);
    Task<InvoiceDto?> UpdateAsync(int invoiceId, UpdateInvoiceDto invoice, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int invoiceId, CancellationToken cancellationToken = default);
}
