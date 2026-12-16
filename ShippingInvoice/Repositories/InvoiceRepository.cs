using Microsoft.EntityFrameworkCore;
using ShippingInvoice.Data;
using ShippingInvoice.Models.Dto;
using ShippingInvoice.Models.Entities;

namespace ShippingInvoice.Repositories;

public sealed class InvoiceRepository(ApplicationDbContext dbContext) : IInvoiceRepository
{
    public async Task<InvoiceSummaryDto> GetSummaryAsync(
        DateTime? fromDate,
        DateTime? toDate,
        int? clientId,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Invoices.AsNoTracking().AsQueryable();
        if (fromDate.HasValue)
        {
            query = query.Where(invoice => invoice.InvoiceDate >= fromDate.Value.Date);
        }

        if (toDate.HasValue && toDate.Value.Date < DateTime.MaxValue.Date)
        {
            var toDateExclusive = toDate.Value.Date.AddDays(1);
            query = query.Where(invoice => invoice.InvoiceDate < toDateExclusive);
        }

        if (clientId.HasValue)
        {
            query = query.Where(invoice => invoice.ClientId == clientId.Value);
        }

        var pendingStatuses = new[] { "PENDING", "SUBMITTED" };
        var paymentReceivedStatuses = new[] { "COMPLETED", "CONFIRMED", "IN-TRANSIT" };

        return await query
            .GroupBy(_ => 1)
            .Select(group => new InvoiceSummaryDto
            {
                TotalInvoiceCount = group.Count(),
                PendingInvoiceCount = group.Count(invoice => invoice.Status != null && pendingStatuses.Contains(invoice.Status.ToUpper())),
                PendingDueAmount = group.Sum(invoice => pendingStatuses.Contains(invoice.Status == null ? string.Empty : invoice.Status.ToUpper())
                    ? invoice.Amount + invoice.Taxes + invoice.ShippingCost
                    : 0m),
                PaymentReceivedInvoiceCount = group.Count(invoice => invoice.Status != null && paymentReceivedStatuses.Contains(invoice.Status.ToUpper())),
                PaymentReceivedAmount = group.Sum(invoice => paymentReceivedStatuses.Contains(invoice.Status == null ? string.Empty : invoice.Status.ToUpper())
                    ? invoice.Amount + invoice.Taxes + invoice.ShippingCost
                    : 0m),
                TotalTaxes = group.Sum(invoice => invoice.Taxes),
                TotalShippingCharges = group.Sum(invoice => invoice.ShippingCost)
            })
            .SingleOrDefaultAsync(cancellationToken) ?? new InvoiceSummaryDto();
    }

    public async Task<Invoice> AddInvoiceAsync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        dbContext.Invoices.Add(invoice);
        await dbContext.SaveChangesAsync(cancellationToken);
        return invoice;
    }

    public async Task<bool> DeleteInvoiceAsync(int invoiceId, CancellationToken cancellationToken = default)
    {
        var invoice = await dbContext.Invoices.FirstOrDefaultAsync(item => item.InvoiceId == invoiceId, cancellationToken);
        if (invoice is null)
        {
            return false;
        }

        dbContext.Invoices.Remove(invoice);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<(IReadOnlyList<Invoice> Items, int TotalCount)> GetPageAsync(
        int? clientId, string? invoiceNumber, DateTime? invoiceDate,
        string? status, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Invoices.AsNoTracking().AsQueryable();
        if (clientId.HasValue)
        {
            query = query.Where(invoice => invoice.ClientId == clientId.Value);
        }

        if (!string.IsNullOrWhiteSpace(invoiceNumber))
        {
            query = query.Where(invoice => invoice.InvoiceNumber.Contains(invoiceNumber));
        }

        if (invoiceDate.HasValue)
        {
            var start = invoiceDate.Value.Date;
            var end = start.AddDays(1);
            query = query.Where(invoice => invoice.InvoiceDate >= start && invoice.InvoiceDate < end);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(invoice => invoice.Status == status);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Include(invoice => invoice.Client)
            .Include(invoice => invoice.PurchaseOrder)
            .OrderBy(invoice => invoice.InvoiceId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<Invoice?> GetInvoiceByIdAsync(int invoiceId, CancellationToken cancellationToken = default)
    {
        return dbContext.Invoices.AsNoTracking().Where(x => x.InvoiceId == invoiceId)
            .Include(invoice => invoice.Client).Include(invoice => invoice.PurchaseOrder)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Invoice?> UpdateInvoiceAsync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        var existingInvoice = await dbContext.Invoices.Where(x => x.InvoiceId == invoice.InvoiceId).FirstOrDefaultAsync(cancellationToken);
        if (existingInvoice is null)
        {
            return null;
        }

        //setting row version to original value to avoid concurrency issues
        dbContext.Entry(existingInvoice).Property(x => x.RowVersion).OriginalValue = invoice.RowVersion;

        existingInvoice.ClientId = invoice.ClientId;
        existingInvoice.OrderId = invoice.OrderId;
        existingInvoice.Amount = invoice.Amount;
        existingInvoice.Taxes = invoice.Taxes;
        existingInvoice.ShippingCost = invoice.ShippingCost;
        existingInvoice.PaymentMode = invoice.PaymentMode;
        existingInvoice.Status = invoice.Status;
        existingInvoice.InvoiceDate = invoice.InvoiceDate;
        existingInvoice.UpdateOn = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);
        return existingInvoice;
    }
}
