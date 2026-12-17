using Microsoft.EntityFrameworkCore;
using ShippingInvoice.Authentication;
using ShippingInvoice.Models.Entities;

namespace ShippingInvoice.Data;

public sealed class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    IRequestUserContext requestUserContext) : DbContext(options)
{
    private bool IsAuthenticated => requestUserContext.IsAuthenticated;
    private bool CanAccessAllCompanies => requestUserContext.CanAccessAllCompanies;
    private bool HasCompanyScope => requestUserContext.HasCompanyScope;
    private int? CurrentCompanyId => requestUserContext.CompanyId;

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("Clients", "dbo");
            entity.HasQueryFilter(client => IsAuthenticated &&
                (CanAccessAllCompanies || (HasCompanyScope && client.CompanyId == CurrentCompanyId)));
            entity.HasKey(client => client.ClientId).HasName("PK_Clients");
            entity.Property(client => client.ClientId).UseIdentityColumn();
            entity.Property(client => client.OperatingName).HasMaxLength(300).IsRequired();
            entity.Property(client => client.Address).HasMaxLength(500).IsRequired();
            entity.Property(client => client.Mobile).HasColumnType("nchar(12)").IsFixedLength();
            entity.Property(client => client.Email).HasMaxLength(80).IsRequired();
            entity.Property(client => client.IsActive).HasDefaultValue(true);
            entity.Property(client => client.CompanyId);
            entity.Property(client => client.AddedOn).HasColumnType("datetime");
            entity.Property(client => client.UpdatedOn).HasColumnType("datetime");
            entity.HasOne(client => client.Company)
                .WithMany(company => company.Clients)
                .HasForeignKey(client => client.CompanyId)
                .HasConstraintName("FK_Clients_Company")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("Company", "dbo");
            entity.HasQueryFilter(company => IsAuthenticated &&
                (CanAccessAllCompanies || (HasCompanyScope && company.CompanyId == CurrentCompanyId)));
            entity.HasKey(company => company.CompanyId).HasName("PK_Company");
            entity.Property(company => company.CompanyId).UseIdentityColumn();
            entity.Property(company => company.CompanyName).HasMaxLength(250).IsRequired();
            entity.Property(company => company.Email).HasMaxLength(150).IsRequired();
            entity.Property(company => company.Mobile).HasColumnType("nchar(15)").IsFixedLength();
            entity.Property(company => company.Address).HasMaxLength(300);
            entity.Property(company => company.PostalCode).HasColumnType("nchar(10)").IsFixedLength();
            entity.Property(company => company.OperatingCurrency).HasColumnType("nchar(50)").IsFixedLength().IsRequired();
            entity.Property(company => company.AddedOn).HasColumnType("datetime");
            entity.Property(company => company.UpdatedOn).HasColumnType("datetime");
            entity.HasMany(company => company.Users)
                .WithOne(user => user.Company)
                .HasForeignKey(user => user.CompanyId)
                .HasConstraintName("FK_Users_Company")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users", "dbo");
            entity.HasKey(user => user.UserId).HasName("PK_Users");
            entity.Property(user => user.UserId).UseIdentityColumn();
            entity.Property(user => user.Name).HasMaxLength(150).IsRequired();
            entity.Property(user => user.Email).HasMaxLength(100).IsRequired();
            entity.Property(user => user.PasswordHash).HasColumnName("Password").HasMaxLength(100).IsRequired();
            entity.Property(user => user.Role).HasMaxLength(30).IsRequired();
            entity.Property(user => user.AddedOn).HasColumnType("datetime");
            entity.Property(user => user.UpdatedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.ToTable("Invoices", "dbo");
            entity.HasQueryFilter(invoice => IsAuthenticated &&
                (CanAccessAllCompanies || (HasCompanyScope && Clients.Any(client => client.ClientId == invoice.ClientId))));
            entity.HasKey(invoice => invoice.InvoiceId).HasName("PK_Invoices");
            entity.Property(invoice => invoice.InvoiceId).UseIdentityColumn();
            entity.Property(invoice => invoice.InvoiceNumber).HasMaxLength(80).IsRequired();
            entity.Property(invoice => invoice.Amount).HasPrecision(15, 2);
            entity.Property(invoice => invoice.Taxes).HasPrecision(12, 2);
            entity.Property(invoice => invoice.ShippingCost).HasPrecision(12, 2);
            entity.Property(invoice => invoice.PaymentMode).HasMaxLength(100);
            entity.Property(invoice => invoice.Status).HasMaxLength(50);
            entity.Property(invoice => invoice.InvoiceDate).HasColumnType("datetime");
            entity.Property(invoice => invoice.UpdateOn).HasColumnType("datetime");
            entity.HasOne(invoice => invoice.Client)
                .WithMany(client => client.Invoices)
                .HasForeignKey(invoice => invoice.ClientId)
                .HasConstraintName("FK_Invoices_Clients")
                .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(invoice => invoice.PurchaseOrder)
                .WithMany()
                .HasForeignKey(invoice => invoice.OrderId)
                .HasConstraintName("FK_Invoices_PurchaseOrder")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItem", "dbo");
            entity.HasQueryFilter(item => IsAuthenticated &&
                (CanAccessAllCompanies || (HasCompanyScope && PurchaseOrders.Any(order => order.OrderId == item.OrderId))));
            entity.HasKey(item => item.OrderItemId).HasName("PK_OrderItem");
            entity.Property(item => item.OrderItemId).UseIdentityColumn();
            entity.Property(item => item.ProductName).HasMaxLength(150).IsRequired();
            entity.Property(item => item.Price).HasPrecision(12, 2);
            entity.Property(item => item.AddedOn).HasColumnType("datetime");
            entity.Property(item => item.UpdatedOn).HasColumnType("datetime");
            entity.HasOne(item => item.Product)
                .WithMany(product => product.OrderItems)
                .HasForeignKey(item => item.ProductId)
                .HasConstraintName("FK_OrderItem_Products")
                .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(item => item.PurchaseOrder)
                .WithMany(order => order.OrderItems)
                .HasForeignKey(item => item.OrderId)
                .HasConstraintName("FK_OrderItem_PurchaseOrder")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products", "dbo");
            entity.HasKey(product => product.ProductId).HasName("PK_Products");
            entity.Property(product => product.ProductId).UseIdentityColumn();
            entity.Property(product => product.ProductName).HasMaxLength(150).IsRequired();
            entity.Property(product => product.ProductCategory).HasMaxLength(100);
            entity.Property(product => product.Price).HasPrecision(12, 2);
            entity.Property(product => product.AddedOn).HasColumnType("datetime");
            entity.Property(product => product.UpdatedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.ToTable("PurchaseOrder", "dbo");
            entity.HasQueryFilter(order => IsAuthenticated &&
                (CanAccessAllCompanies || (HasCompanyScope && Clients.Any(client => client.ClientId == order.ClientId))));
            entity.HasKey(order => order.OrderId).HasName("PK_PurchaseOrder");
            entity.Property(order => order.OrderId).UseIdentityColumn();
            entity.Property(order => order.OrderAmount).HasPrecision(15, 2);
            entity.Property(order => order.Taxes).HasPrecision(10, 2);
            entity.Property(order => order.OrderDate).HasColumnType("datetime");
            entity.HasOne(order => order.Client)
                .WithMany(client => client.PurchaseOrders)
                .HasForeignKey(order => order.ClientId)
                .HasConstraintName("FK_PurchaseOrder_Clients")
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
