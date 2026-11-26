using lab14_c_.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace lab14_c_.Data.Configurations
{
    /// <summary>
    /// Configuración compartida: PK con el nombre del diagrama, auditoría y filtro global de eliminación lógica.
    /// </summary>
    public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
    {
        protected abstract string TableName { get; }
        protected abstract string IdColumnName { get; }

        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.ToTable(TableName);
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasColumnName(IdColumnName);

            builder.Property(e => e.IsActive).HasDefaultValue(true);

            // Los registros eliminados lógicamente nunca aparecen en las consultas.
            builder.HasQueryFilter(e => e.IsActive);

            ConfigureEntity(builder);
        }

        protected abstract void ConfigureEntity(EntityTypeBuilder<T> builder);
    }

    public class CustomerConfiguration : BaseEntityConfiguration<Customer>
    {
        protected override string TableName => "Customers";
        protected override string IdColumnName => "idCustomers";

        protected override void ConfigureEntity(EntityTypeBuilder<Customer> builder)
        {
            builder.Property(c => c.FirstName).HasMaxLength(45).IsRequired();
            builder.Property(c => c.LastName).HasMaxLength(45).IsRequired();
            builder.Property(c => c.DocumentNumber).HasMaxLength(45).IsRequired();
            builder.Property(c => c.Email).HasMaxLength(100);

            // Único solo entre los activos: permite reutilizar el documento de un cliente eliminado.
            builder.HasIndex(c => c.DocumentNumber).IsUnique().HasFilter("[IsActive] = 1");
        }
    }

    public class ProductConfiguration : BaseEntityConfiguration<Product>
    {
        protected override string TableName => "Products";
        protected override string IdColumnName => "idProducts";

        protected override void ConfigureEntity(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Name).HasMaxLength(45).IsRequired();
            builder.Property(p => p.Price).HasPrecision(18, 2);
        }
    }

    public class InvoiceConfiguration : BaseEntityConfiguration<Invoice>
    {
        protected override string TableName => "Invoices";
        protected override string IdColumnName => "idInvoices";

        protected override void ConfigureEntity(EntityTypeBuilder<Invoice> builder)
        {
            builder.Property(i => i.CustomerId).HasColumnName("Customers_idCustomers");
            builder.Property(i => i.InvoiceNumber).HasMaxLength(45).IsRequired();
            builder.Property(i => i.Total).HasPrecision(18, 2);

            builder.HasIndex(i => i.InvoiceNumber).IsUnique().HasFilter("[IsActive] = 1");

            builder.HasOne(i => i.Customer)
                   .WithMany(c => c.Invoices)
                   .HasForeignKey(i => i.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class DetailConfiguration : BaseEntityConfiguration<Detail>
    {
        protected override string TableName => "Details";
        protected override string IdColumnName => "idDetails";

        protected override void ConfigureEntity(EntityTypeBuilder<Detail> builder)
        {
            builder.Property(d => d.ProductId).HasColumnName("Products_idProducts");
            builder.Property(d => d.InvoiceId).HasColumnName("Invoices_idInvoices");
            builder.Property(d => d.Price).HasPrecision(18, 2);
            builder.Property(d => d.SubTotal).HasPrecision(18, 2);

            builder.HasOne(d => d.Product)
                   .WithMany(p => p.Details)
                   .HasForeignKey(d => d.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.Invoice)
                   .WithMany(i => i.Details)
                   .HasForeignKey(d => d.InvoiceId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
