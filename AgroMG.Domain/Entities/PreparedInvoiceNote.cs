namespace AgroMG.Domain.Entities;

public sealed class PreparedInvoiceNote
{
    public Guid PreparedInvoiceId { get; set; }
    public Guid NoteId { get; set; }
    public PreparedInvoice? PreparedInvoice { get; set; }
    public RemittanceNote? Note { get; set; }
}
