using APIServiceManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace APIServiceManagement.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
 
    public virtual DbSet<User> Users { get; set; }
    public DbSet<AdminStateAssignment> AdminStateAssignments { get; set; }
    public DbSet<Banner> Banners { get; set; }
    public DbSet<BookingRequest> BookingRequests { get; set; }
    public DbSet<BookingStatusHistory> BookingStatusHistories { get; set; }
    public DbSet<BookingStatus> BookingStatuses { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<CityPincode> CityPincodes { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<ProviderService> ProviderServices { get; set; }
    public DbSet<RoleTermsCondition> RoleTermsConditions { get; set; }
    public virtual DbSet<Role> Roles { get; set; }
    public DbSet<ServicePrice> ServicePrices { get; set; }
    public DbSet<ServiceProviderVerification> ServiceProviderVerifications { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<ServiceType> ServiceTypes { get; set; }
    public DbSet<State> States { get; set; }
    public DbSet<TermsAndCondition> TermsAndConditions { get; set; }
    public DbSet<CustomerPincodePreference> CustomerPincodePreferences { get; set; }
    public DbSet<ServiceProviderPincodePreference> ServiceProviderPincodePreferences { get; set; }
    public DbSet<UserRegistrationStep> UserRegistrationSteps { get; set; }
    public DbSet<UsersAddress> UsersAddresses { get; set; }
    public DbSet<UsersExtraInfo> UsersExtraInfos { get; set; }
    public DbSet<UserStatus> UserStatuses { get; set; }
    public virtual DbSet<VerificationStatus> VerificationStatuses { get; set; }
    public DbSet<ServiceProviderLeaveDay> ServiceProviderLeaveDays { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<BookingAssignment> BookingAssignments { get; set; }
    public DbSet<DiscountMaster> DiscountMasters { get; set; }
    public DbSet<LocationPriceAdjustment> LocationPriceAdjustments { get; set; }
    public DbSet<TaxMaster> TaxMasters { get; set; }
    public DbSet<CompanyConfiguration> CompanyConfigurations { get; set; }
    public DbSet<InvoiceMaster> InvoiceMasters { get; set; }
    public DbSet<InvoiceTax> InvoiceTaxes { get; set; }
    public DbSet<InvoiceDiscount> InvoiceDiscounts { get; set; }
    public DbSet<InvoiceAddOn> InvoiceAddOns { get; set; }
    public DbSet<CreditNoteMaster> CreditNoteMasters { get; set; }
    public DbSet<CreditNoteTax> CreditNoteTaxes { get; set; }
    public DbSet<CreditNoteDiscount> CreditNoteDiscounts { get; set; }
    public DbSet<CreditNoteAddOn> CreditNoteAddOns { get; set; }
    public DbSet<CreditNoteAuditHistory> CreditNoteAuditHistories { get; set; }
    public DbSet<CreditNoteApplication> CreditNoteApplications { get; set; }
    public DbSet<UserTermination> UserTerminations { get; set; }
    public DbSet<ProviderAvailability> ProviderAvailabilities { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProviderService>()
            .HasKey(providerService => new { providerService.UserId, providerService.ServiceId });

        modelBuilder.Entity<RoleTermsCondition>()
            .HasKey(roleTermsCondition => new { roleTermsCondition.RoleId, roleTermsCondition.TermsConditionsId });

        modelBuilder.Entity<RoleTermsCondition>()
            .HasOne(roleTermsCondition => roleTermsCondition.Role)
            .WithMany(role => role.RoleTermsConditions)
            .HasForeignKey(roleTermsCondition => roleTermsCondition.RoleId);

        modelBuilder.Entity<RoleTermsCondition>()
            .HasOne(roleTermsCondition => roleTermsCondition.TermsAndCondition)
            .WithMany(termsAndCondition => termsAndCondition.RoleTermsConditions)
            .HasForeignKey(roleTermsCondition => roleTermsCondition.TermsConditionsId);

        modelBuilder.Entity<ProviderService>()
            .HasOne(providerService => providerService.Service)
            .WithMany(service => service.ProviderServices)
            .HasForeignKey(providerService => providerService.ServiceId);

        modelBuilder.Entity<ProviderService>()
            .HasOne(providerService => providerService.User)
            .WithMany()
            .HasForeignKey(providerService => providerService.UserId);

        modelBuilder.Entity<ServiceProviderVerification>()
            .HasOne(verification => verification.ProviderUser)
            .WithMany()
            .HasForeignKey(verification => verification.ProviderUserId);

        modelBuilder.Entity<ServiceProviderVerification>()
            .HasOne(verification => verification.AssignedAdmin)
            .WithMany()
            .HasForeignKey(verification => verification.AssignedAdminId);

        modelBuilder.Entity<ServiceProviderVerification>()
            .HasOne(verification => verification.VerifiedByUser)
            .WithMany()
            .HasForeignKey(verification => verification.VerifiedBy);

        modelBuilder.Entity<User>()
            .HasOne(user => user.Status)
            .WithMany()
            .HasForeignKey(user => user.StatusId);

        modelBuilder.Entity<User>()
            .HasOne(user => user.VerificationStatus)
            .WithMany(status => status.Users)
            .HasForeignKey(user => user.VerificationStatusId);

        // Configure CustomerPincodePreference table - table name: customer_pincode_preferences
        modelBuilder.Entity<CustomerPincodePreference>(entity =>
        {
            entity.ToTable("customer_pincode_preferences");
            
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");
            
            entity.Property(e => e.UserId)
                .HasColumnName("user_id")
                .IsRequired();
            
            entity.Property(e => e.Pincode)
                .HasColumnName("pincode")
                .HasMaxLength(6)
                .IsRequired();
            
            entity.Property(e => e.IsPrimary)
                .HasColumnName("is_primary")
                .HasDefaultValue(false);
            
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            // Foreign key relationship
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Unique constraint: one user can have only one entry per pincode
            entity.HasIndex(e => new { e.UserId, e.Pincode })
                .IsUnique()
                .HasDatabaseName("UQ_CustomerPincodePreferences_User_Pincode");
        });

        // Configure ServiceProviderPincodePreference table - table name: service_provider_pincode_preferences
        modelBuilder.Entity<ServiceProviderPincodePreference>(entity =>
        {
            entity.ToTable("service_provider_pincode_preferences");
            
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");
            
            entity.Property(e => e.UserId)
                .HasColumnName("user_id")
                .IsRequired();
            
            entity.Property(e => e.Pincode)
                .HasColumnName("pincode")
                .HasMaxLength(6)
                .IsRequired();
            
            entity.Property(e => e.IsPrimary)
                .HasColumnName("is_primary")
                .HasDefaultValue(false);
            
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            // Foreign key relationship
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Unique constraint: one service provider can have only one entry per pincode
            entity.HasIndex(e => new { e.UserId, e.Pincode })
                .IsUnique()
                .HasDatabaseName("UQ_ServiceProviderPincodePreferences_User_Pincode");
        });

        // Configure ServiceType relationship with BookingRequest
        modelBuilder.Entity<BookingRequest>()
            .HasOne(booking => booking.ServiceType)
            .WithMany(serviceType => serviceType.BookingRequests)
            .HasForeignKey(booking => booking.ServiceTypeId)
            .OnDelete(DeleteBehavior.SetNull);

        // Configure ServiceType relationship with Service
        modelBuilder.Entity<ServiceType>()
            .HasOne(st => st.Service)
            .WithMany()
            .HasForeignKey(st => st.ServiceId)
            .OnDelete(DeleteBehavior.SetNull);

        // Configure BookingStatus relationships
        modelBuilder.Entity<BookingRequest>()
            .HasOne(booking => booking.StatusNavigation)
            .WithMany(status => status.BookingRequests)
            .HasForeignKey(booking => booking.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BookingStatusHistory>()
            .HasOne(history => history.StatusNavigation)
            .WithMany(status => status.BookingStatusHistories)
            .HasForeignKey(history => history.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure Category Image and Icon as nullable
        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(e => e.Image)
                .IsRequired(false);
            entity.Property(e => e.Icon)
                .IsRequired(false);
        });

        // Configure Service Image and Icon as nullable
        modelBuilder.Entity<Service>(entity =>
        {
            entity.Property(e => e.Image)
                .IsRequired(false);
            entity.Property(e => e.Icon)
                .IsRequired(false);
        });

        // Configure AdminStateAssignment - one state can only be assigned to one admin
        modelBuilder.Entity<AdminStateAssignment>(entity =>
        {
            // Unique constraint: one state can only be assigned to one admin
            entity.HasIndex(e => e.StateId)
                .IsUnique()
                .HasDatabaseName("UQ_AdminStateAssignments_StateId");
        });

        // Configure ServiceProviderLeaveDay entity
        modelBuilder.Entity<ServiceProviderLeaveDay>(entity =>
        {
            entity.ToTable("service_provider_leave_days");

            entity.Property(e => e.LeaveDate)
                .HasColumnName("leave_date")
                .HasColumnType("date");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("now()");

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("now()");

            entity.HasIndex(e => new { e.ServiceProviderId, e.LeaveDate })
                .IsUnique()
                .HasDatabaseName("UQ_ServiceProviderLeaveDays_ServiceProviderId_LeaveDate");
        });

        modelBuilder.Entity<ProviderAvailability>(entity =>
        {
            entity.ToTable("provider_availability");

            entity.Property(e => e.Pincode)
                .HasColumnName("pincode")
                .HasMaxLength(10)
                .IsRequired();

            entity.Property(e => e.BusinessDate)
                .HasColumnName("business_date")
                .HasColumnType("date");

            entity.Property(e => e.CheckInTimeUtc)
                .HasColumnName("check_in_time_utc")
                .HasColumnType("timestamp with time zone");

            entity.Property(e => e.CheckOutTimeUtc)
                .HasColumnName("check_out_time_utc")
                .HasColumnType("timestamp with time zone");

            entity.HasIndex(e => new { e.Pincode, e.BusinessDate, e.IsActive })
                .HasDatabaseName("idx_provider_availability_pincode_date_active");

            entity.HasIndex(e => new { e.ServiceProviderId, e.BusinessDate })
                .HasDatabaseName("idx_provider_availability_provider_date");

            entity.HasOne(e => e.ServiceProvider)
                .WithMany()
                .HasForeignKey(e => e.ServiceProviderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure BookingAssignment entity
        modelBuilder.Entity<BookingAssignment>(entity =>
        {
            entity.ToTable("booking_assignments");
            
            // Configure timestamp columns to ensure UTC
            entity.Property(e => e.AssignedAt)
                .HasColumnName("assigned_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("now()");
            
            entity.Property(e => e.UnassignedAt)
                .HasColumnName("unassigned_at")
                .HasColumnType("timestamp with time zone");
            
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("now()");
            
            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("now()");

            entity.HasOne(e => e.AssignedByUser)
                .WithMany()
                .HasForeignKey(e => e.AssignedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Configure InvoiceMaster entity relationships
        modelBuilder.Entity<InvoiceMaster>(entity =>
        {
            entity.HasOne(e => e.Booking)
                .WithMany()
                .HasForeignKey(e => e.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Customer)
                .WithMany()
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ServiceProvider)
                .WithMany()
                .HasForeignKey(e => e.ServiceProviderId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Service)
                .WithMany()
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.InvoiceNumber)
                .IsUnique();

            entity.HasIndex(e => e.BookingId)
                .IsUnique();
        });

        // Configure InvoiceTax entity relationships
        modelBuilder.Entity<InvoiceTax>(entity =>
        {
            entity.HasOne(e => e.Invoice)
                .WithMany(i => i.InvoiceTaxes)
                .HasForeignKey(e => e.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Tax)
                .WithMany()
                .HasForeignKey(e => e.TaxId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure InvoiceDiscount entity relationships
        modelBuilder.Entity<InvoiceDiscount>(entity =>
        {
            entity.HasOne(e => e.Invoice)
                .WithMany(i => i.InvoiceDiscounts)
                .HasForeignKey(e => e.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Discount)
                .WithMany()
                .HasForeignKey(e => e.DiscountId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Configure InvoiceAddOn entity relationships
        modelBuilder.Entity<InvoiceAddOn>(entity =>
        {
            entity.HasOne(e => e.Invoice)
                .WithMany(i => i.InvoiceAddOns)
                .HasForeignKey(e => e.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure CreditNoteMaster entity relationships
        modelBuilder.Entity<CreditNoteMaster>(entity =>
        {
            entity.HasOne(e => e.Invoice)
                .WithMany()
                .HasForeignKey(e => e.InvoiceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Booking)
                .WithMany()
                .HasForeignKey(e => e.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Customer)
                .WithMany()
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ServiceProvider)
                .WithMany()
                .HasForeignKey(e => e.ServiceProviderId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Service)
                .WithMany()
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.CreatedByUser)
                .WithMany()
                .HasForeignKey(e => e.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.CreditNoteNumber)
                .IsUnique();
        });

        // Configure CreditNoteTax entity relationships
        modelBuilder.Entity<CreditNoteTax>(entity =>
        {
            entity.HasOne(e => e.CreditNote)
                .WithMany(cn => cn.CreditNoteTaxes)
                .HasForeignKey(e => e.CreditNoteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Tax)
                .WithMany()
                .HasForeignKey(e => e.TaxId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure CreditNoteDiscount entity relationships
        modelBuilder.Entity<CreditNoteDiscount>(entity =>
        {
            entity.HasOne(e => e.CreditNote)
                .WithMany(cn => cn.CreditNoteDiscounts)
                .HasForeignKey(e => e.CreditNoteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Discount)
                .WithMany()
                .HasForeignKey(e => e.DiscountId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Configure CreditNoteAddOn entity relationships
        modelBuilder.Entity<CreditNoteAddOn>(entity =>
        {
            entity.HasOne(e => e.CreditNote)
                .WithMany(cn => cn.CreditNoteAddOns)
                .HasForeignKey(e => e.CreditNoteId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure CreditNoteAuditHistory entity relationships
        modelBuilder.Entity<CreditNoteAuditHistory>(entity =>
        {
            entity.HasOne(e => e.CreditNote)
                .WithMany(cn => cn.AuditHistory)
                .HasForeignKey(e => e.CreditNoteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ChangedByUser)
                .WithMany()
                .HasForeignKey(e => e.ChangedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure UserTermination entity relationships
        modelBuilder.Entity<UserTermination>(entity =>
        {
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.TerminatedByUser)
                .WithMany()
                .HasForeignKey(e => e.TerminatedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure CreditNoteApplication entity relationships
        modelBuilder.Entity<CreditNoteApplication>(entity =>
        {
            entity.HasOne(e => e.CreditNote)
                .WithMany(cn => cn.Applications)
                .HasForeignKey(e => e.CreditNoteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Invoice)
                .WithMany()
                .HasForeignKey(e => e.InvoiceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.AppliedByUser)
                .WithMany()
                .HasForeignKey(e => e.AppliedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries())
        {
            // Ensure all DateTime properties are UTC
            foreach (var property in entry.Properties.Where(p => p.Metadata.ClrType == typeof(DateTime) || p.Metadata.ClrType == typeof(DateTime?)))
            {
                if (property.CurrentValue != null && property.CurrentValue is DateTime dateTime)
                {
                    // Convert to UTC if not already UTC
                    if (dateTime.Kind != DateTimeKind.Utc)
                    {
                        var utcDateTime = dateTime.Kind == DateTimeKind.Local 
                            ? dateTime.ToUniversalTime() 
                            : DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
                        property.CurrentValue = utcDateTime;
                    }
                }
            }

            if (entry.State == EntityState.Added)
            {
                if (entry.Properties.Any(p => p.Metadata.Name == "CreatedAt"))
                {
                    entry.Property("CreatedAt").CurrentValue = utcNow;
                }
                if (entry.Properties.Any(p => p.Metadata.Name == "UpdatedAt"))
                {
                    entry.Property("UpdatedAt").CurrentValue = utcNow;
                }
            }
            if (entry.State == EntityState.Modified)
            {
                if (entry.Properties.Any(p => p.Metadata.Name == "UpdatedAt"))
                {
                    entry.Property("UpdatedAt").CurrentValue = utcNow;
                }
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
