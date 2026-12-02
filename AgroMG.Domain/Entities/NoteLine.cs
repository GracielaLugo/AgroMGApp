namespace AgroMG.Domain.Entities;

public sealed class NoteLine
{
    public Guid Id { get; set; }
    public Guid NoteId { get; set; }
    public Guid? ProductId { get; set; }
    public string OriginalDescription { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal Amount { get; set; }
    public RemittanceNote? Note { get; set; }
    public Product? Product { get; set; }

    public decimal CalculateAmount() => decimal.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);
}
