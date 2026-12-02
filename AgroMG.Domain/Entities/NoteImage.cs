namespace AgroMG.Domain.Entities;

public sealed class NoteImage
{
    public Guid Id { get; set; }
    public Guid NoteId { get; set; }
    public string StoragePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public DateTimeOffset UploadedAt { get; set; } = DateTimeOffset.UtcNow;
    public RemittanceNote? Note { get; set; }
}
