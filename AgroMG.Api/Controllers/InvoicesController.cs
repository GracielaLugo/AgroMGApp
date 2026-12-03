using System.Security.Claims;
using AgroMG.Domain.DTOs;
using AgroMG.Domain.Entities;
using AgroMG.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroMG.Api.Controllers;

[ApiController]
[Route("api/invoices")]
[Route("api/facturas")]
[Authorize(Policy = "active-user")]
public sealed class InvoicesController(AgroDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PreparedInvoiceDto>>> GetAll(CancellationToken cancellationToken)
    {
        var invoices = await dbContext.PreparedInvoices
            .AsNoTracking()
            .Include(invoice => invoice.Notes)
            .OrderByDescending(invoice => invoice.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(invoices.Select(ToDto).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PreparedInvoiceDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await dbContext.PreparedInvoices
            .AsNoTracking()
            .Include(item => item.Notes)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        return invoice is null ? NotFound() : Ok(ToDto(invoice));
    }

    [HttpGet("client/{clientId:guid}")]
    public async Task<ActionResult<IReadOnlyList<PreparedInvoiceDto>>> GetByClient(Guid clientId, CancellationToken cancellationToken)
    {
        var invoices = await dbContext.PreparedInvoices
            .AsNoTracking()
            .Include(invoice => invoice.Notes)
            .Where(invoice => invoice.ClientId == clientId)
            .OrderByDescending(invoice => invoice.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(invoices.Select(ToDto).ToList());
    }

    [HttpPost]
    [Authorize(Policy = "data-editor")]
    public async Task<ActionResult<PreparedInvoiceDto>> Create(SavePreparedInvoiceRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("El nombre es obligatorio.");

        var actorId = GetActorId();
        var invoice = new PreparedInvoice
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            Name = request.Name.Trim(),
            Total = request.Total,
            ResponsibleUserId = actorId,
            Notes = request.NoteIds.Select(noteId => new PreparedInvoiceNote { PreparedInvoiceId = Guid.Empty, NoteId = noteId }).ToList()
        };

        foreach (var invoiceNote in invoice.Notes) invoiceNote.PreparedInvoiceId = invoice.Id;
        dbContext.PreparedInvoices.Add(invoice);
        dbContext.AuditEvents.Add(new AuditEvent { ActorUserId = actorId, Action = "crear", EntityName = "facturas_preparadas", EntityId = invoice.Id });
        await dbContext.SaveChangesAsync(cancellationToken);
        await dbContext.Entry(invoice).Collection(item => item.Notes).LoadAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, ToDto(invoice));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "data-editor")]
    public async Task<ActionResult<PreparedInvoiceDto>> Update(Guid id, SavePreparedInvoiceRequest request, CancellationToken cancellationToken)
    {
        var invoice = await dbContext.PreparedInvoices.Include(item => item.Notes).SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (invoice is null) return NotFound();
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("El nombre es obligatorio.");

        invoice.ClientId = request.ClientId;
        invoice.Name = request.Name.Trim();
        invoice.Total = request.Total;
        dbContext.PreparedInvoiceNotes.RemoveRange(invoice.Notes);
        invoice.Notes.Clear();
        foreach (var noteId in request.NoteIds.Distinct())
        {
            invoice.Notes.Add(new PreparedInvoiceNote { PreparedInvoiceId = invoice.Id, NoteId = noteId });
        }

        dbContext.AuditEvents.Add(new AuditEvent { ActorUserId = GetActorId(), Action = "actualizar", EntityName = "facturas_preparadas", EntityId = invoice.Id });
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(ToDto(invoice));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "data-editor")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await dbContext.PreparedInvoices.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (invoice is null) return NotFound();

        dbContext.PreparedInvoices.Remove(invoice);
        dbContext.AuditEvents.Add(new AuditEvent { ActorUserId = GetActorId(), Action = "eliminar", EntityName = "facturas_preparadas", EntityId = invoice.Id });
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private Guid GetActorId()
    {
        var userId = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var actorId)) throw new InvalidOperationException("El token no contiene un identificador de usuario válido para auditoría.");
        return actorId;
    }

    private static PreparedInvoiceDto ToDto(Domain.Entities.PreparedInvoice invoice) => new(
        invoice.Id,
        invoice.ClientId,
        invoice.Name,
        invoice.Total,
        invoice.ResponsibleUserId,
        invoice.CreatedAt,
        invoice.Notes.Select(note => note.NoteId).ToList());
}
