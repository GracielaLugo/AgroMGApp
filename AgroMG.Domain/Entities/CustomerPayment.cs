namespace AgroMG.Domain.Entities;

public sealed class CustomerPayment
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public DateTimeOffset PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public Guid ResponsibleUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public Client? Client { get; set; }
    public UserProfile? ResponsibleUser { get; set; }
    public ICollection<PaymentApplication> Applications { get; set; } = new List<PaymentApplication>();
}
