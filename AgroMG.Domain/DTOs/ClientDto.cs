namespace AgroMG.Domain.DTOs;

public sealed record ClientDto(
    Guid Id,
    string Name,
    string? Rfc,
    string Address,
    string Phone,
    DateTimeOffset CreatedAt,
    bool IsActive);

public sealed record SaveClientRequest(
    string Name,
    string? Rfc,
    string Address,
    string Phone);
