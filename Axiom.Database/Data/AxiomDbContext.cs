using Axiom.Database.Auditing;
using Axiom.Database.Entities;
using Axiom.Shared.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Axiom.Database.Data;

public class AxiomDbContext(DbContextOptions<AxiomDbContext> options, IAuditUserProvider? auditUserProvider = null)
    : IdentityDbContext<ApplicationUser, ApplicationRole, long>(options)
{
    public DbSet<Product> Products { get; set; }
    public DbSet<LogEntry> Logs { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<Country> Countries { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<AccountingAccount> Accounts { get; set; }
    public DbSet<AccountingPeriod> AccountingPeriods { get; set; }
    public DbSet<JournalEntry> JournalEntries { get; set; }
    public DbSet<JournalEntryLine> JournalEntryLines { get; set; }
    public DbSet<AccountPeriodBalance> AccountPeriodBalances { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Vendor> Vendors { get; set; }
    public DbSet<PriceList> PriceLists { get; set; }
    public DbSet<PriceListItem> PriceListItems { get; set; }
    public DbSet<Warehouse> Warehouses { get; set; }
    public DbSet<ProductStandardCost> ProductStandardCosts { get; set; }
    public DbSet<DocumentType> DocumentTypes { get; set; }
    public DbSet<DocumentTypeModuleEffect> DocumentTypeModuleEffects { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<DocumentItem> DocumentItems { get; set; }
    public DbSet<DocumentAccountDetail> DocumentAccountDetails { get; set; }
    public DbSet<UserCompanyRole> UserCompanyRoles { get; set; }
    public DbSet<ExchangeRate> ExchangeRates { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Rename Identity tables (Constraint 16)
        builder.Entity<ApplicationUser>(b =>
        {
            b.ToTable("Users");
            b.Property(u => u.ProfilePictureUrl).HasMaxLength(2048);
        });
        builder.Entity<ApplicationRole>(b => b.ToTable("Roles"));
        builder.Entity<IdentityUserRole<long>>(b => b.ToTable("UserRoles"));
        builder.Entity<IdentityUserClaim<long>>(b => b.ToTable("UserClaims"));
        builder.Entity<IdentityUserLogin<long>>(b => b.ToTable("UserLogins"));
        builder.Entity<IdentityRoleClaim<long>>(b => b.ToTable("RoleClaims"));
        builder.Entity<IdentityUserToken<long>>(b => b.ToTable("UserTokens"));

        ConfigureAuditableEntities(builder);

        builder.Entity<LogEntry>(b =>
        {
            b.ToTable("Logs");
            b.HasKey(l => l.Id);
            b.Property(l => l.Id).ValueGeneratedOnAdd();
            b.Property(l => l.Message);
            b.Property(l => l.MessageTemplate);
            b.Property(l => l.Level).HasMaxLength(128);
            b.Property(l => l.TimeStamp).IsRequired();
            b.Property(l => l.Exception);
            b.Property(l => l.Properties).HasColumnType("xml");
            b.Property(l => l.OriginIP).HasMaxLength(50);
            b.Property(l => l.LoggedUser).HasMaxLength(256);
            b.Property(l => l.Client).HasMaxLength(50);
        });

        builder.Entity<Currency>(b =>
        {
            b.ToTable("Currencies");
            b.HasKey(c => c.Id);
            b.Property(c => c.Code2).HasMaxLength(2).IsRequired();
            b.Property(c => c.Code3).HasMaxLength(3).IsRequired();
            b.Property(c => c.Name).HasMaxLength(100).IsRequired();
            b.Property(c => c.Symbol).HasMaxLength(5);
            b.Property(c => c.DecimalPlaces).IsRequired();
            b.HasIndex(c => c.Code2).IsUnique();
            b.HasIndex(c => c.Code3).IsUnique();
        });

        builder.Entity<Country>(b =>
        {
            b.ToTable("Countries");
            b.HasKey(c => c.Id);
            b.Property(c => c.Code2).HasMaxLength(2).IsRequired();
            b.Property(c => c.Code3).HasMaxLength(3).IsRequired();
            b.Property(c => c.Name).HasMaxLength(100).IsRequired();
            b.Property(c => c.OfficialName).HasMaxLength(250).IsRequired();
            b.HasIndex(c => c.Code2).IsUnique();
            b.HasIndex(c => c.Code3).IsUnique();
            b.HasOne(c => c.DefaultCurrency)
                .WithMany(cu => cu.CountriesWithDefaultCurrency)
                .HasForeignKey(c => c.DefaultCurrencyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Company>(b =>
        {
            b.ToTable("Companies");
            b.HasKey(c => c.Id);
            b.Property(c => c.Code).HasMaxLength(20).IsRequired();
            b.Property(c => c.Name).HasMaxLength(200).IsRequired();
            b.HasIndex(c => c.Code).IsUnique();
            b.HasOne(c => c.Country)
                .WithMany(cn => cn.Companies)
                .HasForeignKey(c => c.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(c => c.BaseCurrency)
                .WithMany(cu => cu.CompaniesWithBaseCurrency)
                .HasForeignKey(c => c.BaseCurrencyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(c => c.DefaultPriceList)
                .WithMany()
                .HasForeignKey(c => c.DefaultPriceListId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<UserCompanyRole>(b =>
        {
            b.ToTable("UserCompanyRoles");
            b.HasKey(r => r.Id);
            b.Property(r => r.RoleName).HasMaxLength(256).IsRequired();
            b.HasOne(r => r.User)
                .WithMany(u => u.CompanyRoles)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(r => r.Company)
                .WithMany(c => c.UserRoles)
                .HasForeignKey(r => r.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(r => new { r.UserId, r.CompanyId, r.RoleName }).IsUnique();
            b.HasIndex(r => new { r.CompanyId, r.RoleName });
        });

        builder.Entity<AccountingAccount>(b =>
        {
            b.ToTable("AccountingAccounts");
            b.HasKey(a => a.Id);
            b.Property(a => a.Code).HasMaxLength(50).IsRequired();
            b.Property(a => a.Name).HasMaxLength(200).IsRequired();
            b.Property(a => a.AccountType).HasMaxLength(15).IsRequired();
            b.Property(a => a.NormalBalance).HasMaxLength(10).IsRequired();
            b.Property(a => a.IsActive).IsRequired();
            b.HasOne(a => a.Company)
                .WithMany(c => c.Accounts)
                .HasForeignKey(a => a.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(a => a.ParentAccount)
                .WithMany(c => c.SubAccounts)
                .HasForeignKey(a => a.ParentAccountId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasIndex(a => new { a.CompanyId, a.Id }).IsUnique();
            b.HasIndex(a => new { a.CompanyId, a.Code }).IsUnique();
        });

        builder.Entity<AccountingPeriod>(b =>
        {
            b.ToTable("AccountingPeriods");
            b.HasKey(a => a.Id);
            b.Property(a => a.CompanyId).IsRequired();
            b.Property(a => a.FiscalYear).IsRequired();
            b.Property(a => a.PeriodName).HasMaxLength(50).IsRequired();
            b.Property(a => a.StartDate).IsRequired();
            b.Property(a => a.EndDate).IsRequired();
            b.Property(a => a.Status).HasMaxLength(15).IsRequired();
            b.Property(a => a.IsAdjustment).IsRequired();
            b.HasOne(a => a.Company)
                .WithMany(cmp => cmp.Periods)
                .HasForeignKey(a => a.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(i => new { i.CompanyId, i.Id });
            b.HasIndex(i => new { i.CompanyId, i.FiscalYear, i.PeriodNumber })
                .IsUnique();
        });

        builder.Entity<JournalEntry>(b =>
        {
            b.ToTable("JournalEntries");
            b.HasKey(k => k.Id);
            b.HasIndex(i => new { i.CompanyId, i.Id });
            b.HasIndex(i => new { i.CompanyId, i.PeriodId, i.EntryDate });
            b.Property(a => a.CompanyId).IsRequired();
            b.Property(a => a.PeriodId).IsRequired();
            b.Property(a => a.EntryDate).IsRequired();
            b.Property(a => a.Reference).HasMaxLength(100);
            b.Property(a => a.Description).HasMaxLength(500);
            b.Property(p => p.Status).HasMaxLength(20).IsRequired();
            b.Property(p => p.SourceModule).HasMaxLength(50).IsRequired();
            b.HasOne(o => o.Company)
                .WithMany(cmp => cmp.JournalEntries)
                .HasForeignKey(o => o.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(o => o.Period)
                .WithMany(p => p.JournalEntries)
                .HasForeignKey(o => o.PeriodId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        builder.Entity<JournalEntryLine>(b =>
        {
            b.ToTable("JournalEntryLines");
            b.HasKey(k => k.Id);
            b.Property(p => p.JournalEntryId).IsRequired();
            b.Property(p => p.AccountId).IsRequired();
            b.Property(p => p.DebitAmount).HasPrecision(18, 2).IsRequired();
            b.Property(p => p.CreditAmount).HasPrecision(18, 2).IsRequired();
            b.Property(p => p.Description).HasMaxLength(500);
            b.HasOne(o => o.JournalEntry)
                .WithMany(m => m.Lines)
                .HasForeignKey(k => k.JournalEntryId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(o => o.Account)
                .WithMany(m => m.JournalEntries)
                .HasForeignKey(k => k.AccountId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        builder.Entity<AccountPeriodBalance>(b =>
        {
            b.ToTable("AccountPeriodBalances");
            b.HasKey(k => k.Id);
            b.Property(p => p.OpeningDebit).HasPrecision(18, 2);
            b.Property(p => p.OpeningCredit).HasPrecision(18, 2);
            b.Property(p => p.PeriodDebit).HasPrecision(18, 2);
            b.Property(p => p.PeriodCredit).HasPrecision(18, 2);
            b.Property(p => p.ClosingDebit).HasPrecision(18, 2);
            b.Property(p => p.ClosingCredit).HasPrecision(18, 2);
            b.HasOne(o => o.Period)
                .WithMany(m => m.AccountBalances)
                .HasForeignKey(k => k.PeriodId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasOne(o => o.Account)
                .WithMany(m => m.PeriodBalances)
                .HasForeignKey(k => k.AccountId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        builder.Entity<Client>(b =>
        {
            b.ToTable("Clients");
            b.HasKey(c => c.Id);
            b.Property(c => c.Code).HasMaxLength(20).IsRequired();
            b.Property(c => c.Name).HasMaxLength(200).IsRequired();
            b.HasOne(c => c.Company)
                .WithMany(cmp => cmp.Clients)
                .HasForeignKey(c => c.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(c => c.Account)
                .WithMany(a => a.Clients)
                .HasForeignKey(c => c.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(c => new { c.CompanyId, c.Code }).IsUnique();
        });

        builder.Entity<Vendor>(b =>
        {
            b.ToTable("Vendors");
            b.HasKey(v => v.Id);
            b.Property(v => v.Code).HasMaxLength(20).IsRequired();
            b.Property(v => v.Name).HasMaxLength(200).IsRequired();
            b.HasOne(v => v.Company)
                .WithMany(c => c.Vendors)
                .HasForeignKey(v => v.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(v => v.Account)
                .WithMany(a => a.Vendors)
                .HasForeignKey(v => v.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(v => new { v.CompanyId, v.Code }).IsUnique();
        });

        builder.Entity<PriceList>(b =>
        {
            b.ToTable("PriceLists");
            b.HasKey(p => p.Id);
            b.Property(p => p.Code).HasMaxLength(20).IsRequired();
            b.Property(p => p.Name).HasMaxLength(150).IsRequired();
            b.Property(p => p.ValidFrom).HasColumnType("date").IsRequired();
            b.Property(p => p.ValidTo).HasColumnType("date").IsRequired();
            b.Property(p => p.IsDefault).IsRequired();
            b.HasOne(p => p.Company)
                .WithMany(c => c.PriceLists)
                .HasForeignKey(p => p.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(p => p.Currency)
                .WithMany(c => c.PriceLists)
                .HasForeignKey(p => p.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(p => new { p.CompanyId, p.Code }).IsUnique();
        });

        builder.Entity<Product>(b =>
        {
            b.ToTable("Products");
            b.HasKey(p => p.Id);
            b.Property(p => p.Code).HasMaxLength(30).IsRequired();
            b.Property(p => p.Name).HasMaxLength(200).IsRequired();
            b.Property(p => p.IsService).IsRequired();
            b.HasOne(p => p.Company)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(p => p.Account)
                .WithMany(a => a.Products)
                .HasForeignKey(p => p.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(p => new { p.CompanyId, p.Code }).IsUnique();
        });

        builder.Entity<PriceListItem>(b =>
        {
            b.ToTable("PriceListItems");
            b.HasKey(p => p.Id);
            b.Property(p => p.Price).HasColumnType("decimal(18,2)").IsRequired();
            b.HasOne(p => p.PriceList)
                .WithMany(pl => pl.Items)
                .HasForeignKey(p => p.PriceListId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(p => p.Product)
                .WithMany(pr => pr.PriceListItems)
                .HasForeignKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(p => new { p.PriceListId, p.ProductId }).IsUnique();
        });

        builder.Entity<Warehouse>(b =>
        {
            b.ToTable("Warehouses");
            b.HasKey(w => w.Id);
            b.Property(w => w.Code).HasMaxLength(20).IsRequired();
            b.Property(w => w.Name).HasMaxLength(150).IsRequired();
            b.HasOne(w => w.Company)
                .WithMany(c => c.Warehouses)
                .HasForeignKey(w => w.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(w => new { w.CompanyId, w.Code }).IsUnique();
        });

        builder.Entity<ProductStandardCost>(b =>
        {
            b.ToTable("ProductStandardCosts");
            b.HasKey(p => p.Id);
            b.Property(p => p.StandardCost).HasColumnType("decimal(18,4)").IsRequired();
            b.HasOne(p => p.Company)
                .WithMany()
                .HasForeignKey(p => p.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(p => p.Warehouse)
                .WithMany(w => w.ProductStandardCosts)
                .HasForeignKey(p => p.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(p => p.Product)
                .WithMany(pr => pr.StandardCosts)
                .HasForeignKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(p => new { p.CompanyId, p.WarehouseId, p.ProductId }).IsUnique();
        });

        builder.Entity<DocumentType>(b =>
        {
            b.ToTable("DocumentTypes");
            b.HasKey(d => d.Id);
            b.Property(d => d.Code).HasMaxLength(20).IsRequired();
            b.Property(d => d.Name).HasMaxLength(150).IsRequired();
            b.HasOne(d => d.Company)
                .WithMany(c => c.DocumentTypes)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(d => d.CounterAccount)
                .WithMany(a => a.CounterDocumentTypes)
                .HasForeignKey(d => d.CounterAccountId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(d => d.Currency)
                .WithMany(c => c.DocumentTypes)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(d => new { d.CompanyId, d.Code }).IsUnique();
        });

        builder.Entity<DocumentTypeModuleEffect>(b =>
        {
            b.ToTable("DocumentTypeModuleEffects");
            b.HasKey(d => d.Id);
            b.Property(d => d.Module).HasConversion<int>().IsRequired();
            b.Property(d => d.Effect).HasConversion<int>().IsRequired();
            b.HasOne(d => d.DocumentType)
                .WithMany(dt => dt.ModuleEffects)
                .HasForeignKey(d => d.DocumentTypeId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(d => new { d.DocumentTypeId, d.Module }).IsUnique();
        });

        builder.Entity<Document>(b =>
        {
            b.ToTable("Documents");
            b.HasKey(d => d.Id);
            b.Property(d => d.Number).HasMaxLength(50).IsRequired();
            b.Property(d => d.DocumentDate).IsRequired();
            b.Property(d => d.AccountingState).HasConversion<int>().IsRequired();
            b.Property(d => d.ConversionFactor).HasColumnType("decimal(18,8)").IsRequired();
            b.Property(d => d.AmountInDocumentCurrency).HasColumnType("decimal(18,2)").IsRequired();
            b.Property(d => d.AmountInCompanyCurrency).HasColumnType("decimal(18,2)").IsRequired();
            b.HasOne(d => d.Company)
                .WithMany(c => c.Documents)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(d => d.DocumentType)
                .WithMany(t => t.Documents)
                .HasForeignKey(d => d.DocumentTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(d => d.Client)
                .WithMany(c => c.Documents)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(d => d.Vendor)
                .WithMany(v => v.Documents)
                .HasForeignKey(d => d.VendorId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(d => d.PriceList)
                .WithMany(p => p.Documents)
                .HasForeignKey(d => d.PriceListId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(d => d.DocumentCurrency)
                .WithMany(c => c.Documents)
                .HasForeignKey(d => d.DocumentCurrencyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(d => new { d.CompanyId, d.Number }).IsUnique();
        });

        builder.Entity<DocumentItem>(b =>
        {
            b.ToTable("DocumentItems");
            b.HasKey(i => i.Id);
            b.Property(i => i.Quantity).HasColumnType("decimal(18,4)").IsRequired();
            b.Property(i => i.UnitPrice).HasColumnType("decimal(18,4)").IsRequired();
            b.Property(i => i.Amount).HasColumnType("decimal(18,2)").IsRequired();
            b.HasOne(i => i.Document)
                .WithMany(d => d.Items)
                .HasForeignKey(i => i.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(i => i.Product)
                .WithMany(p => p.DocumentItems)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(i => i.Warehouse)
                .WithMany(w => w.DocumentItems)
                .HasForeignKey(i => i.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<DocumentAccountDetail>(b =>
        {
            b.ToTable("DocumentAccountDetails");
            b.HasKey(d => d.Id);
            b.Property(d => d.Amount).HasColumnType("decimal(18,2)").IsRequired();
            b.HasOne(d => d.Document)
                .WithMany(doc => doc.AccountDetails)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(d => d.Account)
                .WithMany(a => a.DocumentAccountDetails)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ExchangeRate>(b =>
        {
            b.ToTable("ExchangeRates");
            b.HasKey(d => d.Id);
            b.Property(p => p.CompanyId).IsRequired();
            b.Property(p => p.Date).IsRequired();
            b.Property(p => p.SourceCurrencyId).IsRequired();
            b.Property(p => p.TargetCurrencyId).IsRequired();
            b.Property(p => p.Rate).HasColumnType("decimal(18,4)").IsRequired();
            b.HasOne(d => d.Company)
                .WithMany()
                .HasForeignKey(k => k.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(d => d.SourceCurrency)
                .WithMany()
                .HasForeignKey(k => k.SourceCurrencyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(d => d.TargetCurrency)
                .WithMany()
                .HasForeignKey(k => k.TargetCurrencyId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(i => new { i.CompanyId, i.SourceCurrencyId, i.TargetCurrencyId, i.Date })
                .IsUnique();
        });

        // Seed System User (Constraint 15)
        var systemUser = new ApplicationUser
        {
            Id = -1,
            UserName = "SysAdmin@Axiom",
            NormalizedUserName = "SYSADMIN@AXIOM",
            Email = "SysAdmin@Axiom",
            NormalizedEmail = "SYSADMIN@AXIOM",
            EmailConfirmed = true,
            FullName = "System Admin",
            DefaultCompanyId = AccessDefaults.DemoCompanyId,
            ConcurrencyStamp = "dc9b701c-f7eb-42b4-a200-bbece513b0df",
            SecurityStamp = "a3c6d6bc-237d-4f45-9fc6-2c1b2f1e639d",
            PasswordHash = "AQAAAAIAAYagAAAAEFtstFlDjY5Gzi86IXWFhN5NvGT3EAC6tBvWRLjnnjsSzNs4Q6TwFJHck1SlGNDNAA==",
            CreatedAt = new DateTime(2026, 5, 15, 0, 0, 0, DateTimeKind.Utc),
            CreatedById = AuditDefaults.SystemUserId
        };

        builder.Entity<ApplicationUser>().HasData(systemUser);
    }

    public override int SaveChanges()
    {
        ApplyAuditValues();
        return base.SaveChanges();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditValues();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditValues();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditValues();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ApplyAuditValues()
    {
        var now = DateTime.UtcNow;
        var userId = auditUserProvider?.GetCurrentUserId() ?? AuditDefaults.SystemUserId;

        foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedById = userId;
                    entry.Entity.ModifiedAt = null;
                    entry.Entity.ModifiedById = null;
                    break;
                case EntityState.Modified:
                    entry.Property(entity => entity.CreatedAt).IsModified = false;
                    entry.Property(entity => entity.CreatedById).IsModified = false;
                    entry.Entity.ModifiedAt = now;
                    entry.Entity.ModifiedById = userId;
                    break;
            }
        }
    }

    private static void ConfigureAuditableEntities(ModelBuilder builder)
    {
        foreach (var entityType in builder.Model.GetEntityTypes()
                     .Where(entityType => typeof(IAuditableEntity).IsAssignableFrom(entityType.ClrType)))
        {
            builder.Entity(entityType.ClrType, entity =>
            {
                entity.Property(nameof(IAuditableEntity.CreatedAt))
                    .IsRequired()
                    .HasDefaultValueSql("SYSUTCDATETIME()");
                entity.Property(nameof(IAuditableEntity.CreatedById))
                    .IsRequired()
                    .HasDefaultValue(AuditDefaults.SystemUserId);
                entity.Property(nameof(IAuditableEntity.ModifiedAt));
                entity.Property(nameof(IAuditableEntity.ModifiedById));
            });
        }
    }
}