using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShippingInvoice.Models.Dto;
using ShippingInvoice.Services;

namespace ShippingInvoice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClientController(IClientService clientService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<ClientDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDto<ClientDto>>> GetAll()
        {
            var clients = await clientService.GetAllAsync();
            return Ok(clients);
        }

        [HttpGet("{clientId:int}")]
        [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClientDto>> GetById(int clientId)
        {
            var client = await clientService.GetByIdAsync(clientId);
            return client is null ? NotFound() : Ok(client);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClientDto>> Add(CreateClientDto client)
        {
            try
            {
                var createdClient = await clientService.AddAsync(client);
                return CreatedAtAction(nameof(GetById), new { clientId = createdClient.ClientId }, createdClient);
            }
            catch (GeneralValidationException exception)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Client validation failed",
                    Detail = exception.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
        }

        [HttpPut("{clientId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(int clientId, UpdateClientDto client)
        {
            try
            {
                var updated = await clientService.UpdateAsync(clientId, client);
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
                    Title = "Client validation failed",
                    Detail = exception.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
        }
    }
}
