namespace AgroMG.Domain.Entities;

public sealed class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Presentation { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal SuggestedPrice { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<NoteLine> NoteLines { get; set; } = new List<NoteLine>();
}
