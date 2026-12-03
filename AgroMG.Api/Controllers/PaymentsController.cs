using System.Security.Claims;
using AgroMG.Domain.DTOs;
using AgroMG.Domain.Entities;
using AgroMG.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroMG.Api.Controllers;

[ApiController]
[Route("api/payments")]
[Route("api/abonos")]
[Authorize(Policy = "active-user")]
public sealed class PaymentsController(AgroDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerPaymentDto>>> GetAll(CancellationToken cancellationToken)
    {
        var payments = await dbContext.Payments
            .AsNoTracking()
            .OrderByDescending(payment => payment.PaymentDate)
            .ToListAsync(cancellationToken);

        return Ok(payments.Select(ToDto).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CustomerPaymentDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var payment = await dbContext.Payments
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        return payment is null ? NotFound() : Ok(ToDto(payment));
    }

    [HttpGet("client/{clientId:guid}")]
    public async Task<ActionResult<IReadOnlyList<CustomerPaymentDto>>> GetByClient(Guid clientId, CancellationToken cancellationToken)
    {
        var payments = await dbContext.Payments
            .AsNoTracking()
            .Where(payment => payment.ClientId == clientId)
            .OrderByDescending(payment => payment.PaymentDate)
            .ToListAsync(cancellationToken);

        return Ok(payments.Select(ToDto).ToList());
    }

    [HttpPost]
    [Authorize(Policy = "data-editor")]
    public async Task<ActionResult<CustomerPaymentDto>> Create(SaveCustomerPaymentRequest request, CancellationToken cancellationToken)
    {
        if (request.Amount <= 0) return BadRequest("El monto debe ser mayor que cero.");
        if (string.IsNullOrWhiteSpace(request.PaymentMethod)) return BadRequest("El método de pago es obligatorio.");

        var actorId = GetActorId();
        var payment = new CustomerPayment
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            PaymentDate = request.PaymentDate,
            Amount = request.Amount,
            Reference = string.IsNullOrWhiteSpace(request.Reference) ? null : request.Reference.Trim(),
            PaymentMethod = request.PaymentMethod.Trim(),
            ResponsibleUserId = actorId
        };

        dbContext.Payments.Add(payment);
        dbContext.AuditEvents.Add(new AuditEvent { ActorUserId = actorId, Action = "crear", EntityName = "abonos", EntityId = payment.Id });
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = payment.Id }, ToDto(payment));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "data-editor")]
    public async Task<ActionResult<CustomerPaymentDto>> Update(Guid id, SaveCustomerPaymentRequest request, CancellationToken cancellationToken)
    {
        var payment = await dbContext.Payments.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (payment is null) return NotFound();
        if (request.Amount <= 0) return BadRequest("El monto debe ser mayor que cero.");
        if (string.IsNullOrWhiteSpace(request.PaymentMethod)) return BadRequest("El método de pago es obligatorio.");

        payment.ClientId = request.ClientId;
        payment.PaymentDate = request.PaymentDate;
        payment.Amount = request.Amount;
        payment.Reference = string.IsNullOrWhiteSpace(request.Reference) ? null : request.Reference.Trim();
        payment.PaymentMethod = request.PaymentMethod.Trim();

        dbContext.AuditEvents.Add(new AuditEvent { ActorUserId = GetActorId(), Action = "actualizar", EntityName = "abonos", EntityId = payment.Id });
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(ToDto(payment));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "data-editor")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var payment = await dbContext.Payments.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (payment is null) return NotFound();

        dbContext.Payments.Remove(payment);
        dbContext.AuditEvents.Add(new AuditEvent { ActorUserId = GetActorId(), Action = "eliminar", EntityName = "abonos", EntityId = payment.Id });
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private Guid GetActorId()
    {
        var userId = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var actorId)) throw new InvalidOperationException("El token no contiene un identificador de usuario válido para auditoría.");
        return actorId;
    }

    private static CustomerPaymentDto ToDto(Domain.Entities.CustomerPayment payment) => new(
        payment.Id,
        payment.ClientId,
        payment.PaymentDate,
        payment.Amount,
        payment.Reference,
        payment.PaymentMethod,
        payment.ResponsibleUserId,
        payment.CreatedAt);
}
