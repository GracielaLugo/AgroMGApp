namespace AgroMG.Domain.Entities;

public sealed class PaymentApplication
{
    public Guid Id { get; set; }
    public Guid PaymentId { get; set; }
    public Guid NoteId { get; set; }
    public decimal Amount { get; set; }
    public DateTimeOffset AppliedAt { get; set; } = DateTimeOffset.UtcNow;
    public CustomerPayment? Payment { get; set; }
    public RemittanceNote? Note { get; set; }
}
