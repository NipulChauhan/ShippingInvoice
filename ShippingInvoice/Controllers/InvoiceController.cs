using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShippingInvoice.Models.Dto;
using ShippingInvoice.Services;

namespace ShippingInvoice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InvoiceController(IInvoiceService invoiceService) : ControllerBase
    {
        [HttpGet("summary")]
        [ProducesResponseType(typeof(InvoiceSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InvoiceSummaryDto>> GetSummary(
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null,
            [FromQuery] int? clientId = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var summary = await invoiceService.GetSummaryAsync(fromDate, toDate, clientId, cancellationToken);
                return Ok(summary);
            }
            catch (GeneralValidationException exception)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invoice summary filter validation failed",
                    Detail = exception.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<InvoiceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<InvoiceDto>>> GetAll(int? clientId = null, string? invoiceNumber = null,
            DateTime? invoiceDate = null, string? status = null, int pageNumber = 1, int pageSize = 10)
        {
            var invoices = await invoiceService.GetAllInvoicesAsync(clientId, invoiceNumber, invoiceDate, status, pageNumber, pageSize);
            return Ok(invoices);
        }

        [HttpGet("{invoiceId:int}")]
        [ProducesResponseType(typeof(InvoiceDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoiceDto>> GetById(int invoiceId)
        {
            var invoice = await invoiceService.GetByIdAsync(invoiceId);
            return invoice is null ? NotFound() : Ok(invoice);
        }

        [HttpPost]
        [ProducesResponseType(typeof(InvoiceDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InvoiceDto>> Add(CreateInvoiceDto invoice)
        {
            try
            {
                var createdInvoice = await invoiceService.AddAsync(invoice);
                return CreatedAtAction(nameof(GetById), new { invoiceId = createdInvoice.InvoiceId }, createdInvoice);
            }
            catch (GeneralValidationException exception)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invoice validation failed",
                    Detail = exception.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
        }

        [HttpPut("{invoiceId:int}")]
        [ProducesResponseType(typeof(InvoiceDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(int invoiceId, UpdateInvoiceDto invoice)
        {
            try
            {
                var updated = await invoiceService.UpdateAsync(invoiceId, invoice);
                return updated is null ? NotFound() : Ok(updated);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Concurrency conflict",
                    Detail = "The record was modified by another user. Reload it and retry your changes.",
                    Status = StatusCodes.Status409Conflict
                });
            }
            catch (GeneralValidationException exception)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invoice validation failed",
                    Detail = exception.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
        }
    }
}
