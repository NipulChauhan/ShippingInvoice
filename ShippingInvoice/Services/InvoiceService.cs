using ShippingInvoice.Models.Dto;
using ShippingInvoice.Models.Entities;
using ShippingInvoice.Repositories;

namespace ShippingInvoice.Services;

public sealed class InvoiceService(
    IInvoiceRepository invoiceRepository,
    IEntityAccessService entityAccessService) : IInvoiceService
{
    public Task<InvoiceSummaryDto> GetSummaryAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int? clientId = null,
        CancellationToken cancellationToken = default)
    {
        if (clientId is <= 0)
        {
            throw new GeneralValidationException("ClientId must be greater than zero when provided.");
        }

        if (fromDate.HasValue && toDate.HasValue && fromDate.Value.Date > toDate.Value.Date)
        {
            throw new GeneralValidationException("FromDate must be on or before ToDate.");
        }

        return invoiceRepository.GetSummaryAsync(fromDate, toDate, clientId, cancellationToken);
    }

    public async Task<PagedResultDto<InvoiceDto>> GetAllInvoicesAsync(
        int? clientId = null,
        string? invoiceNumber = null,
        DateTime? invoiceDate = null,
        string? status = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        ValidatePage(pageNumber, pageSize);
        if (clientId is <= 0)
        {
            throw new GeneralValidationException("ClientId must be greater than zero when provided.");
        }

        var (items, totalCount) = await invoiceRepository.GetPageAsync(
            clientId, invoiceNumber?.Trim(), invoiceDate, status?.Trim(), pageNumber, pageSize, cancellationToken);
        return new PagedResultDto<InvoiceDto>
        {
            Items = items.Select(ToDto).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<InvoiceDto?> GetByIdAsync(int invoiceId, CancellationToken cancellationToken = default)
    {
        ValidateId(invoiceId, nameof(invoiceId));
        var invoice = await invoiceRepository.GetInvoiceByIdAsync(invoiceId, cancellationToken);
        return invoice is null ? null : ToDto(invoice);
    }

    public async Task<InvoiceDto> AddAsync(CreateInvoiceDto invoiceDto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(invoiceDto);
        ValidateInvoice(invoiceDto.ClientId, invoiceDto.OrderId, invoiceDto.Amount, invoiceDto.Taxes,
            invoiceDto.ShippingCost, invoiceDto.PaymentMode, invoiceDto.Status);
        await entityAccessService.EnsureClientAccessibleAsync(invoiceDto.ClientId, cancellationToken);
        await entityAccessService.EnsurePurchaseOrderAccessibleAsync(invoiceDto.OrderId, invoiceDto.ClientId, cancellationToken);

        var invoice = new Invoice
        {
            ClientId = invoiceDto.ClientId,
            OrderId = invoiceDto.OrderId,
            InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}",
            Amount = invoiceDto.Amount,
            Taxes = invoiceDto.Taxes,
            ShippingCost = invoiceDto.ShippingCost,
            PaymentMode = NormalizeOptional(invoiceDto.PaymentMode),
            Status = NormalizeOptional(invoiceDto.Status),
            InvoiceDate = invoiceDto.InvoiceDate ?? DateTime.UtcNow
        };

        return ToDto(await invoiceRepository.AddInvoiceAsync(invoice, cancellationToken));
    }

    public async Task<InvoiceDto?> UpdateAsync(int invoiceId, UpdateInvoiceDto invoiceDto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(invoiceDto);
        ValidateId(invoiceId, nameof(invoiceId));
        ValidateInvoice(invoiceDto.ClientId, invoiceDto.OrderId, invoiceDto.Amount, invoiceDto.Taxes,
            invoiceDto.ShippingCost, invoiceDto.PaymentMode, invoiceDto.Status);
        await entityAccessService.EnsureClientAccessibleAsync(invoiceDto.ClientId, cancellationToken);
        await entityAccessService.EnsurePurchaseOrderAccessibleAsync(invoiceDto.OrderId, invoiceDto.ClientId, cancellationToken);

        var invoice = await invoiceRepository.UpdateInvoiceAsync(new Invoice
        {
            InvoiceId = invoiceId,
            ClientId = invoiceDto.ClientId,
            OrderId = invoiceDto.OrderId,
            Amount = invoiceDto.Amount,
            Taxes = invoiceDto.Taxes,
            ShippingCost = invoiceDto.ShippingCost,
            PaymentMode = NormalizeOptional(invoiceDto.PaymentMode),
            Status = NormalizeOptional(invoiceDto.Status),
            InvoiceDate = invoiceDto.InvoiceDate,
            RowVersion = invoiceDto.RowVersion
        }, cancellationToken);
        return invoice is null ? null : ToDto(invoice);
    }

    public Task<bool> DeleteAsync(int invoiceId, CancellationToken cancellationToken = default)
    {
        ValidateId(invoiceId, nameof(invoiceId));
        return invoiceRepository.DeleteInvoiceAsync(invoiceId, cancellationToken);
    }

    private static void ValidateInvoice(int clientId, int orderId, decimal amount, decimal taxes,
        decimal shippingCost, string? paymentMode, string? status)
    {
        ValidateId(clientId, nameof(clientId));
        ValidateId(orderId, nameof(orderId));
        ValidateAmount(amount, 9999999999999.99m, nameof(amount));
        ValidateAmount(taxes, 9999999999.99m, nameof(taxes));
        ValidateAmount(shippingCost, 9999999999.99m, nameof(shippingCost));
        ValidateOptionalLength(paymentMode, 100, nameof(paymentMode));
        ValidateOptionalLength(status, 50, nameof(status));
    }

    private static void ValidateAmount(decimal value, decimal maximum, string propertyName)
    {
        if (value < 0 || value > maximum)
        {
            throw new GeneralValidationException($"{propertyName} must be between zero and {maximum}.");
        }
    }

    private static void ValidateOptionalLength(string? value, int maxLength, string propertyName)
    {
        if (value?.Trim().Length > maxLength)
        {
            throw new GeneralValidationException($"{propertyName} must not exceed {maxLength} characters.");
        }
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void ValidatePage(int pageNumber, int pageSize)
    {
        if (pageNumber is < 1 or > 1_000_000)
        {
            throw new GeneralValidationException("PageNumber must be between 1 and 1,000,000.");
        }

        if (pageSize is < 1 or > 100)
        {
            throw new GeneralValidationException("PageSize must be between 1 and 100.");
        }
    }

    private static void ValidateId(int id, string propertyName)
    {
        if (id <= 0)
        {
            throw new GeneralValidationException($"{propertyName} must be greater than zero.");
        }
    }

    private static InvoiceDto ToDto(Invoice invoice) => new()
    {
        InvoiceId = invoice.InvoiceId,
        ClientId = invoice.ClientId,
        OrderId = invoice.OrderId,
        InvoiceNumber = invoice.InvoiceNumber,
        Amount = invoice.Amount,
        Taxes = invoice.Taxes,
        ShippingCost = invoice.ShippingCost,
        PaymentMode = invoice.PaymentMode,
        Status = invoice.Status,
        InvoiceDate = invoice.InvoiceDate,
        UpdateOn = invoice.UpdateOn,
        RowVersion = invoice.RowVersion
    };
}
