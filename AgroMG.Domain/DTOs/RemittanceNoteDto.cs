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

public sealed record CustomerPaymentDto(
    Guid Id,
    Guid ClientId,
    DateTimeOffset PaymentDate,
    decimal Amount,
    string? Reference,
    string PaymentMethod,
    Guid ResponsibleUserId,
    DateTimeOffset CreatedAt);

public sealed record PreparedInvoiceDto(
    Guid Id,
    Guid ClientId,
    string Name,
    decimal Total,
    Guid ResponsibleUserId,
    DateTimeOffset CreatedAt,
    IReadOnlyList<Guid> NoteIds);

public sealed record SaveRemittanceNoteRequest(
    string Folio,
    DateOnly NoteDate,
    Guid ClientId,
    decimal Subtotal,
    decimal Vat,
    decimal DeclaredTotal,
    decimal CalculatedTotal,
    string ValidationStatus,
    IReadOnlyList<SaveNoteLineRequest> Details);

public sealed record SaveNoteLineRequest(
    Guid? Id,
    Guid? ProductId,
    string OriginalDescription,
    decimal Quantity,
    string Unit,
    decimal UnitPrice,
    decimal Amount);

public sealed record SaveCustomerPaymentRequest(
    Guid ClientId,
    DateTimeOffset PaymentDate,
    decimal Amount,
    string? Reference,
    string PaymentMethod);

public sealed record SavePreparedInvoiceRequest(
    Guid ClientId,
    string Name,
    decimal Total,
    IReadOnlyList<Guid> NoteIds);
