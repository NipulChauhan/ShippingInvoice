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
    public class PurchaseOrderController(IPurchaseOrderService purchaseOrderService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<PurchaseOrderDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<PurchaseOrderDto>>> GetAll()
        {
            var purchaseOrders = await purchaseOrderService.GetAllAsync();
            return Ok(purchaseOrders);
        }

        [HttpGet("{orderId:int}")]
        [ProducesResponseType(typeof(PurchaseOrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PurchaseOrderDto>> GetById(int orderId)
        {
            var purchaseOrder = await purchaseOrderService.GetByIdAsync(orderId);
            return purchaseOrder is null ? NotFound() : Ok(purchaseOrder);
        }

        [HttpPost]
        [ProducesResponseType(typeof(PurchaseOrderDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PurchaseOrderDto>> Add(CreatePurchaseOrderDto purchaseOrder)
        {
            try
            {
                var createdPurchaseOrder = await purchaseOrderService.AddAsync(purchaseOrder);
                return CreatedAtAction(nameof(Add), new { purchaseOrderId = createdPurchaseOrder.OrderId }, createdPurchaseOrder);
            }
            catch (GeneralValidationException exception)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Purchase order validation failed",
                    Detail = exception.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
        }

        [HttpPut("{orderId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(int orderId, UpdatePurchaseOrderDto purchaseOrder)
        {
            try
            {
                var updated = await purchaseOrderService.UpdateAsync(orderId, purchaseOrder);
                return updated ? NoContent() : NotFound();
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
                    Title = "Purchase order validation failed",
                    Detail = exception.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
        }
    }
}
