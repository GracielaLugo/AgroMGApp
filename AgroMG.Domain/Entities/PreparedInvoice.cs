namespace AgroMG.Domain.Entities;

public sealed class PreparedInvoice
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public Guid ResponsibleUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public Client? Client { get; set; }
    public UserProfile? ResponsibleUser { get; set; }
    public ICollection<PreparedInvoiceNote> Notes { get; set; } = new List<PreparedInvoiceNote>();
}
