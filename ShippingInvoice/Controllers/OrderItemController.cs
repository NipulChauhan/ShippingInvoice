using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShippingInvoice.Models.Dto;
using ShippingInvoice.Models.Entities;
using ShippingInvoice.Services;
using Microsoft.EntityFrameworkCore;

namespace ShippingInvoice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderItemController(IOrderItemService orderItemService) : ControllerBase
    {
        [HttpGet("{orderItemId:int}")]
        [ProducesResponseType(typeof(OrderItemDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OrderItemDto>> GetById(int orderItemId)
        {
            var orderItem = await orderItemService.GetByIdAsync(orderItemId);
            return orderItem is null ? NotFound() : Ok(orderItem);
        }

        [HttpPost]
        [ProducesResponseType(typeof(CreateOrderItemDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<OrderItemDto>> Add(CreateOrderItemDto orderItem, CancellationToken cancellationToken)
        {
            try
            {
                var createdOrderItem = await orderItemService.AddAsync(orderItem, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { orderItemId = createdOrderItem.OrderItemId }, createdOrderItem);
            }
            catch (GeneralValidationException exception)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Order item validation failed",
                    Detail = exception.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
        }

        [HttpPut("{orderItemId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(int orderItemId, UpdateOrderItemDto orderItem)
        {
            try
            {
                var updated = await orderItemService.UpdateAsync(orderItemId, orderItem);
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
                    Title = "Order item validation failed",
                    Detail = exception.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
        }
    }
}
