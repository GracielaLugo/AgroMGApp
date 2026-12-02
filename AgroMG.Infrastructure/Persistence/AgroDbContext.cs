using AgroMG.Domain.Entities;
using AgroMG.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AgroMG.Infrastructure.Persistence;

public sealed class AgroDbContext(DbContextOptions<AgroDbContext> options) : DbContext(options)
{
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<RemittanceNote> Notes => Set<RemittanceNote>();
    public DbSet<NoteLine> NoteLines => Set<NoteLine>();
    public DbSet<NoteImage> NoteImages => Set<NoteImage>();
    public DbSet<CustomerPayment> Payments => Set<CustomerPayment>();
    public DbSet<PaymentApplication> PaymentApplications => Set<PaymentApplication>();
    public DbSet<PreparedInvoice> PreparedInvoices => Set<PreparedInvoice>();
    public DbSet<PreparedInvoiceNote> PreparedInvoiceNotes => Set<PreparedInvoiceNote>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.ToTable("usuarios_perfiles");
            entity.HasKey(x => x.UserId);
            entity.Property(x => x.UserId).HasColumnName("usuario_id");
            entity.Property(x => x.FullName).HasColumnName("nombre_completo").HasMaxLength(200).IsRequired();
            entity.Property(x => x.Role).HasColumnName("rol").HasConversion<string>().HasMaxLength(20);
            entity.Property(x => x.IsActive).HasColumnName("activo");
            entity.Property(x => x.CreatedAt).HasColumnName("creado_en");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("clientes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name).HasColumnName("nombre").HasMaxLength(250).IsRequired();
            entity.Property(x => x.Rfc).HasColumnName("rfc").HasMaxLength(13);
            entity.Property(x => x.Address).HasColumnName("domicilio").HasMaxLength(500).IsRequired();
            entity.Property(x => x.Phone).HasColumnName("telefono").HasMaxLength(30).IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("fecha_registro");
            entity.Property(x => x.IsActive).HasColumnName("activo");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("productos");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name).HasColumnName("nombre").HasMaxLength(200).IsRequired();
            entity.Property(x => x.Presentation).HasColumnName("presentacion").HasMaxLength(100).IsRequired();
            entity.Property(x => x.Unit).HasColumnName("unidad_medida").HasMaxLength(30).IsRequired();
            entity.Property(x => x.SuggestedPrice).HasColumnName("precio_sugerido").HasPrecision(18, 4);
            entity.Property(x => x.IsActive).HasColumnName("activo");
            entity.Property(x => x.CreatedAt).HasColumnName("creado_en");
        });

        modelBuilder.Entity<RemittanceNote>(entity =>
        {
            entity.ToTable("notas");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Folio).HasColumnName("folio").HasMaxLength(80).IsRequired();
            entity.Property(x => x.NoteDate).HasColumnName("fecha");
            entity.Property(x => x.ClientId).HasColumnName("cliente_id");
            entity.Property(x => x.Subtotal).HasColumnName("subtotal").HasPrecision(18, 2);
            entity.Property(x => x.Vat).HasColumnName("iva").HasPrecision(18, 2);
            entity.Property(x => x.DeclaredTotal).HasColumnName("total_declarado").HasPrecision(18, 2);
            entity.Property(x => x.CalculatedTotal).HasColumnName("total_calculado").HasPrecision(18, 2);
            entity.Property(x => x.ValidationStatus).HasColumnName("estado_validacion").HasConversion<string>().HasMaxLength(30);
            entity.Property(x => x.ResponsibleUserId).HasColumnName("usuario_responsable_id");
            entity.Property(x => x.CreatedAt).HasColumnName("creado_en");
            entity.HasOne(x => x.Client).WithMany(x => x.Notes).HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ResponsibleUser).WithMany().HasForeignKey(x => x.ResponsibleUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.Folio).IsUnique();
            entity.HasIndex(x => new { x.ClientId, x.NoteDate });
        });

        modelBuilder.Entity<NoteLine>(entity =>
        {
            entity.ToTable("detalle_notas");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.NoteId).HasColumnName("nota_id");
            entity.Property(x => x.ProductId).HasColumnName("producto_id");
            entity.Property(x => x.OriginalDescription).HasColumnName("descripcion_original").HasMaxLength(500).IsRequired();
            entity.Property(x => x.Quantity).HasColumnName("cantidad").HasPrecision(18, 4);
            entity.Property(x => x.Unit).HasColumnName("unidad_medida").HasMaxLength(30).IsRequired();
            entity.Property(x => x.UnitPrice).HasColumnName("precio_unitario").HasPrecision(18, 4);
            entity.Property(x => x.Amount).HasColumnName("importe").HasPrecision(18, 2);
            entity.HasOne(x => x.Note).WithMany(x => x.Details).HasForeignKey(x => x.NoteId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Product).WithMany(x => x.NoteLines).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(x => x.NoteId);
        });

        modelBuilder.Entity<NoteImage>(entity =>
        {
            entity.ToTable("imagenes_notas");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.NoteId).HasColumnName("nota_id");
            entity.Property(x => x.StoragePath).HasColumnName("ruta_almacenamiento").HasMaxLength(1000).IsRequired();
            entity.Property(x => x.ContentType).HasColumnName("tipo_contenido").HasMaxLength(100).IsRequired();
            entity.Property(x => x.SizeBytes).HasColumnName("tamano_bytes");
            entity.Property(x => x.UploadedAt).HasColumnName("subida_en");
            entity.HasOne(x => x.Note).WithMany(x => x.Images).HasForeignKey(x => x.NoteId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CustomerPayment>(entity =>
        {
            entity.ToTable("abonos");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.ClientId).HasColumnName("cliente_id");
            entity.Property(x => x.PaymentDate).HasColumnName("fecha");
            entity.Property(x => x.Amount).HasColumnName("monto").HasPrecision(18, 2);
            entity.Property(x => x.Reference).HasColumnName("referencia").HasMaxLength(150);
            entity.Property(x => x.PaymentMethod).HasColumnName("metodo_pago").HasMaxLength(40).IsRequired();
            entity.Property(x => x.ResponsibleUserId).HasColumnName("usuario_responsable_id");
            entity.Property(x => x.CreatedAt).HasColumnName("creado_en");
            entity.HasOne(x => x.Client).WithMany(x => x.Payments).HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ResponsibleUser).WithMany().HasForeignKey(x => x.ResponsibleUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.ClientId, x.PaymentDate });
        });

        modelBuilder.Entity<PaymentApplication>(entity =>
        {
            entity.ToTable("aplicaciones_abonos");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.PaymentId).HasColumnName("abono_id");
            entity.Property(x => x.NoteId).HasColumnName("nota_id");
            entity.Property(x => x.Amount).HasColumnName("monto_aplicado").HasPrecision(18, 2);
            entity.Property(x => x.AppliedAt).HasColumnName("aplicado_en");
            entity.HasOne(x => x.Payment).WithMany(x => x.Applications).HasForeignKey(x => x.PaymentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Note).WithMany().HasForeignKey(x => x.NoteId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.PaymentId, x.NoteId }).IsUnique();
        });

        modelBuilder.Entity<PreparedInvoice>(entity =>
        {
            entity.ToTable("facturas_preparadas");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.ClientId).HasColumnName("cliente_id");
            entity.Property(x => x.Name).HasColumnName("nombre").HasMaxLength(200).IsRequired();
            entity.Property(x => x.Total).HasColumnName("total").HasPrecision(18, 2);
            entity.Property(x => x.ResponsibleUserId).HasColumnName("usuario_responsable_id");
            entity.Property(x => x.CreatedAt).HasColumnName("creado_en");
            entity.HasOne(x => x.Client).WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ResponsibleUser).WithMany().HasForeignKey(x => x.ResponsibleUserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PreparedInvoiceNote>(entity =>
        {
            entity.ToTable("factura_notas");
            entity.HasKey(x => new { x.PreparedInvoiceId, x.NoteId });
            entity.Property(x => x.PreparedInvoiceId).HasColumnName("factura_preparada_id");
            entity.Property(x => x.NoteId).HasColumnName("nota_id");
            entity.HasOne(x => x.PreparedInvoice).WithMany(x => x.Notes).HasForeignKey(x => x.PreparedInvoiceId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Note).WithMany().HasForeignKey(x => x.NoteId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditEvent>(entity =>
        {
            entity.ToTable("auditoria");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.ActorUserId).HasColumnName("usuario_id");
            entity.Property(x => x.Action).HasColumnName("accion").HasMaxLength(100).IsRequired();
            entity.Property(x => x.EntityName).HasColumnName("entidad").HasMaxLength(100).IsRequired();
            entity.Property(x => x.EntityId).HasColumnName("entidad_id");
            entity.Property(x => x.MetadataJson).HasColumnName("metadatos").HasColumnType("jsonb");
            entity.Property(x => x.CreatedAt).HasColumnName("creado_en");
            entity.HasOne(x => x.Actor).WithMany().HasForeignKey(x => x.ActorUserId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(x => x.CreatedAt);
        });
    }
}
