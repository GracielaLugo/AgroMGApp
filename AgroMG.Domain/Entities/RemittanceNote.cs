using AgroMG.Domain.Enums;

namespace AgroMG.Domain.Entities;

public sealed class RemittanceNote
{
    public Guid Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateOnly NoteDate { get; set; }
    public Guid ClientId { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Vat { get; set; }
    public decimal DeclaredTotal { get; set; }
    public decimal CalculatedTotal { get; set; }
    public NoteValidationStatus ValidationStatus { get; set; } = NoteValidationStatus.PendingReview;
    public Guid ResponsibleUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public Client? Client { get; set; }
    public UserProfile? ResponsibleUser { get; set; }
    public ICollection<NoteLine> Details { get; set; } = new List<NoteLine>();
    public ICollection<NoteImage> Images { get; set; } = new List<NoteImage>();

    public decimal CalculateProductTotal() => Details.Sum(detail => detail.Amount);
}
