using ShippingInvoice.Models.Dto;
using ShippingInvoice.Models.Entities;

namespace ShippingInvoice.Repositories;

public interface IInvoiceRepository
{
    Task<InvoiceSummaryDto> GetSummaryAsync(
        DateTime? fromDate,
        DateTime? toDate,
        int? clientId,
        CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Invoice> Items, int TotalCount)> GetPageAsync(
        int? clientId,
        string? invoiceNumber,
        DateTime? invoiceDate,
        string? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<Invoice?> GetInvoiceByIdAsync(int invoiceId, CancellationToken cancellationToken = default);
    Task<Invoice> AddInvoiceAsync(Invoice invoice, CancellationToken cancellationToken = default);
    Task<Invoice?> UpdateInvoiceAsync(Invoice invoice, CancellationToken cancellationToken = default);
    Task<bool> DeleteInvoiceAsync(int invoiceId, CancellationToken cancellationToken = default);
}
