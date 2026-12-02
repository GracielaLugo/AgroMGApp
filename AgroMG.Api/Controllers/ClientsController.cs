using System.Security.Claims;
using AgroMG.Domain.DTOs;
using AgroMG.Domain.Entities;
using AgroMG.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroMG.Api.Controllers;

[ApiController]
[Route("api/clients")]
[Authorize(Policy = "active-user")]
public sealed class ClientsController(AgroDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetAll(CancellationToken cancellationToken)
    {
        var clients = await dbContext.Clients.AsNoTracking().OrderBy(client => client.Name)
            .Select(client => ToDto(client)).ToListAsync(cancellationToken);
        return Ok(clients);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClientDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var client = await dbContext.Clients.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return client is null ? NotFound() : Ok(ToDto(client));
    }

    [HttpPost]
    [Authorize(Policy = "data-editor")]
    public async Task<ActionResult<ClientDto>> Create(SaveClientRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("El nombre del cliente es obligatorio.");
        var client = new Client
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Rfc = string.IsNullOrWhiteSpace(request.Rfc) ? null : request.Rfc.Trim().ToUpperInvariant(),
            Address = request.Address.Trim(),
            Phone = request.Phone.Trim()
        };
        dbContext.Clients.Add(client);
        AddAudit("crear", client.Id);
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = client.Id }, ToDto(client));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "data-editor")]
    public async Task<ActionResult<ClientDto>> Update(Guid id, SaveClientRequest request, CancellationToken cancellationToken)
    {
        var client = await dbContext.Clients.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (client is null) return NotFound();
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("El nombre del cliente es obligatorio.");
        client.Name = request.Name.Trim();
        client.Rfc = string.IsNullOrWhiteSpace(request.Rfc) ? null : request.Rfc.Trim().ToUpperInvariant();
        client.Address = request.Address.Trim();
        client.Phone = request.Phone.Trim();
        AddAudit("actualizar", client.Id);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(ToDto(client));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "data-editor")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var client = await dbContext.Clients.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (client is null) return NotFound();
        client.IsActive = false;
        AddAudit("desactivar", client.Id);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private void AddAudit(string action, Guid entityId)
    {
        var userId = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var actorId))
        {
            throw new InvalidOperationException("El token no contiene un identificador de usuario válido para auditoría.");
        }

        dbContext.AuditEvents.Add(new AuditEvent { ActorUserId = actorId, Action = action, EntityName = "clientes", EntityId = entityId });
    }

    private static ClientDto ToDto(Client client) => new(client.Id, client.Name, client.Rfc, client.Address, client.Phone, client.CreatedAt, client.IsActive);
}
