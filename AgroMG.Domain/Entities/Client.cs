namespace AgroMG.Domain.Entities;

public sealed class Client
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Rfc { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public bool IsActive { get; set; } = true;
    public ICollection<RemittanceNote> Notes { get; set; } = new List<RemittanceNote>();
    public ICollection<CustomerPayment> Payments { get; set; } = new List<CustomerPayment>();
}
