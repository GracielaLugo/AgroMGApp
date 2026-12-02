namespace AgroMG.Domain.DTOs;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string Presentation,
    string Unit,
    decimal SuggestedPrice,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record SaveProductRequest(
    string Name,
    string Presentation,
    string Unit,
    decimal SuggestedPrice);
