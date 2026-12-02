using AgroMG.Domain.Enums;

namespace AgroMG.Domain.DTOs;

public sealed record RemittanceNoteDto(
    Guid Id,
    string Folio,
    DateOnly NoteDate,
    Guid ClientId,
    decimal Subtotal,
    decimal Vat,
    decimal DeclaredTotal,
    decimal CalculatedTotal,
    NoteValidationStatus ValidationStatus,
    Guid ResponsibleUserId,
    IReadOnlyList<NoteLineDto> Details);

public sealed record NoteLineDto(
    Guid Id,
    Guid NoteId,
    Guid? ProductId,
    string OriginalDescription,
    decimal Quantity,
    string Unit,
    decimal UnitPrice,
    decimal Amount);
