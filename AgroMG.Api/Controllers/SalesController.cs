using System.Security.Claims;
using AgroMG.Domain.DTOs;
using AgroMG.Domain.Entities;
using AgroMG.Domain.Enums;
using AgroMG.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroMG.Api.Controllers;

[ApiController]
[Route("api/sales")]
[Route("api/ventas")]
[Authorize(Policy = "active-user")]
public sealed class SalesController(AgroDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RemittanceNoteDto>>> GetAll(CancellationToken cancellationToken)
    {
        var notes = await dbContext.Notes
            .AsNoTracking()
            .Include(note => note.Details)
            .OrderByDescending(note => note.NoteDate)
            .ThenByDescending(note => note.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(notes.Select(ToDto).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RemittanceNoteDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var note = await dbContext.Notes
            .AsNoTracking()
            .Include(item => item.Details)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        return note is null ? NotFound() : Ok(ToDto(note));
    }

    [HttpGet("client/{clientId:guid}")]
    public async Task<ActionResult<IReadOnlyList<RemittanceNoteDto>>> GetByClient(Guid clientId, CancellationToken cancellationToken)
    {
        var notes = await dbContext.Notes
            .AsNoTracking()
            .Include(note => note.Details)
            .Where(note => note.ClientId == clientId)
            .OrderByDescending(note => note.NoteDate)
            .ThenByDescending(note => note.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(notes.Select(ToDto).ToList());
    }

    [HttpPost]
    [Authorize(Policy = "data-editor")]
    public async Task<ActionResult<RemittanceNoteDto>> Create(SaveRemittanceNoteRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Folio)) return BadRequest("El folio es obligatorio.");
        if (!TryParseStatus(request.ValidationStatus, out var status)) return BadRequest("Estado de validación inválido.");

        var actorId = GetActorId();
        if (!await dbContext.Clients.AsNoTracking().AnyAsync(client => client.Id == request.ClientId, cancellationToken))
            return BadRequest("El cliente no existe.");

        var note = new RemittanceNote
        {
            Id = Guid.NewGuid(),
            Folio = request.Folio.Trim(),
            NoteDate = request.NoteDate,
            ClientId = request.ClientId,
            Subtotal = request.Subtotal,
            Vat = request.Vat,
            DeclaredTotal = request.DeclaredTotal,
            CalculatedTotal = request.CalculatedTotal,
            ValidationStatus = status,
            ResponsibleUserId = actorId
        };

        foreach (var line in request.Details)
        {
            if (line.ProductId.HasValue && !await dbContext.Products.AsNoTracking().AnyAsync(product => product.Id == line.ProductId.Value, cancellationToken))
                return BadRequest("Uno de los productos no existe.");

            note.Details.Add(new NoteLine
            {
                Id = Guid.NewGuid(),
                NoteId = note.Id,
                ProductId = line.ProductId,
                OriginalDescription = line.OriginalDescription.Trim(),
                Quantity = line.Quantity,
                Unit = line.Unit.Trim(),
                UnitPrice = line.UnitPrice,
                Amount = line.Amount
            });
        }

        dbContext.Notes.Add(note);
        dbContext.AuditEvents.Add(new AuditEvent { ActorUserId = actorId, Action = "crear", EntityName = "ventas/notas", EntityId = note.Id });
        await dbContext.SaveChangesAsync(cancellationToken);
        await dbContext.Entry(note).Collection(item => item.Details).LoadAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = note.Id }, ToDto(note));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "data-editor")]
    public async Task<ActionResult<RemittanceNoteDto>> Update(Guid id, SaveRemittanceNoteRequest request, CancellationToken cancellationToken)
    {
        var note = await dbContext.Notes.Include(item => item.Details).SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (note is null) return NotFound();
        if (string.IsNullOrWhiteSpace(request.Folio)) return BadRequest("El folio es obligatorio.");
        if (!TryParseStatus(request.ValidationStatus, out var status)) return BadRequest("Estado de validación inválido.");

        note.Folio = request.Folio.Trim();
        note.NoteDate = request.NoteDate;
        note.ClientId = request.ClientId;
        note.Subtotal = request.Subtotal;
        note.Vat = request.Vat;
        note.DeclaredTotal = request.DeclaredTotal;
        note.CalculatedTotal = request.CalculatedTotal;
        note.ValidationStatus = status;

        dbContext.NoteLines.RemoveRange(note.Details);
        note.Details.Clear();
        foreach (var line in request.Details)
        {
            note.Details.Add(new NoteLine
            {
                Id = line.Id ?? Guid.NewGuid(),
                NoteId = note.Id,
                ProductId = line.ProductId,
                OriginalDescription = line.OriginalDescription.Trim(),
                Quantity = line.Quantity,
                Unit = line.Unit.Trim(),
                UnitPrice = line.UnitPrice,
                Amount = line.Amount
            });
        }

        dbContext.AuditEvents.Add(new AuditEvent { ActorUserId = GetActorId(), Action = "actualizar", EntityName = "ventas/notas", EntityId = note.Id });
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(ToDto(note));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "data-editor")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var note = await dbContext.Notes.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (note is null) return NotFound();

        dbContext.Notes.Remove(note);
        dbContext.AuditEvents.Add(new AuditEvent { ActorUserId = GetActorId(), Action = "eliminar", EntityName = "ventas/notas", EntityId = note.Id });
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private Guid GetActorId()
    {
        var userId = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var actorId)) throw new InvalidOperationException("El token no contiene un identificador de usuario válido para auditoría.");
        return actorId;
    }

    private static bool TryParseStatus(string value, out NoteValidationStatus status)
    {
        return Enum.TryParse(value, true, out status) && Enum.IsDefined(status);
    }

    private static RemittanceNoteDto ToDto(Domain.Entities.RemittanceNote note) => new(
        note.Id,
        note.Folio,
        note.NoteDate,
        note.ClientId,
        note.Subtotal,
        note.Vat,
        note.DeclaredTotal,
        note.CalculatedTotal,
        note.ValidationStatus,
        note.ResponsibleUserId,
        note.Details
            .OrderBy(detail => detail.Id)
            .Select(detail => new NoteLineDto(
                detail.Id,
                detail.NoteId,
                detail.ProductId,
                detail.OriginalDescription,
                detail.Quantity,
                detail.Unit,
                detail.UnitPrice,
                detail.Amount))
            .ToList());
}
