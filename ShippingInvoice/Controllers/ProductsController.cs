using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShippingInvoice.Models.Dto;
using ShippingInvoice.Services;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ShippingInvoice.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResultDto<ProductDto>>> GetAll(
        [FromQuery, Range(1, 1_000_000)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var products = await productService.GetAllAsync(pageNumber, pageSize, cancellationToken);
        return Ok(products);
    }

    [HttpGet("{productId:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> GetById(int productId, CancellationToken cancellationToken)
    {
        var product = await productService.GetByIdAsync(productId, cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductDto>> Add(CreateProductDto product, CancellationToken cancellationToken)
    {
        try
        {
            var createdProduct = await productService.AddAsync(product, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { productId = createdProduct.ProductId }, createdProduct);
        }
        catch (GeneralValidationException exception)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Product validation failed",
                Detail = exception.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    [HttpPut("{productId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int productId, UpdateProductDto product, CancellationToken cancellationToken)
    {
        try
        {
            var updated = await productService.UpdateAsync(productId, product, cancellationToken);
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
                Title = "Product validation failed",
                Detail = exception.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    [HttpDelete("{productId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int productId, CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await productService.DeleteAsync(productId, cancellationToken);
            return deleted ? NoContent() : NotFound();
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
    }
}
