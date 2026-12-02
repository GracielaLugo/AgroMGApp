using System.Security.Claims;
using AgroMG.Domain.DTOs;
using AgroMG.Domain.Entities;
using AgroMG.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroMG.Api.Controllers;

[ApiController]
[Route("api/products")]
[Authorize(Policy = "active-user")]
public sealed class ProductsController(AgroDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAll(CancellationToken cancellationToken)
    {
        var products = await dbContext.Products.AsNoTracking().OrderBy(product => product.Name)
            .Select(product => ToDto(product)).ToListAsync(cancellationToken);
        return Ok(products);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return product is null ? NotFound() : Ok(ToDto(product));
    }

    [HttpPost]
    [Authorize(Policy = "data-editor")]
    public async Task<ActionResult<ProductDto>> Create(SaveProductRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("El nombre del producto es obligatorio.");
        if (request.SuggestedPrice < 0) return BadRequest("El precio sugerido no puede ser negativo.");
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Presentation = request.Presentation.Trim(),
            Unit = request.Unit.Trim(),
            SuggestedPrice = request.SuggestedPrice
        };
        dbContext.Products.Add(product);
        AddAudit("crear", product.Id);
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, ToDto(product));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "data-editor")]
    public async Task<ActionResult<ProductDto>> Update(Guid id, SaveProductRequest request, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (product is null) return NotFound();
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("El nombre del producto es obligatorio.");
        if (request.SuggestedPrice < 0) return BadRequest("El precio sugerido no puede ser negativo.");
        product.Name = request.Name.Trim();
        product.Presentation = request.Presentation.Trim();
        product.Unit = request.Unit.Trim();
        product.SuggestedPrice = request.SuggestedPrice;
        AddAudit("actualizar", product.Id);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(ToDto(product));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "data-editor")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (product is null) return NotFound();
        product.IsActive = false;
        AddAudit("desactivar", product.Id);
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

        dbContext.AuditEvents.Add(new AuditEvent { ActorUserId = actorId, Action = action, EntityName = "productos", EntityId = entityId });
    }

    private static ProductDto ToDto(Product product) => new(product.Id, product.Name, product.Presentation, product.Unit, product.SuggestedPrice, product.IsActive, product.CreatedAt);
}
