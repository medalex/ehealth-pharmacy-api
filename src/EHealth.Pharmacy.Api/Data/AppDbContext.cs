using EHealth.Pharmacy.Models;
using Microsoft.EntityFrameworkCore;

namespace EHealth.Pharmacy.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ReceivedPrescription> Prescriptions => Set<ReceivedPrescription>();
    public DbSet<PharmacyStaff> PharmacyStaff => Set<PharmacyStaff>();
    public DbSet<PharmacyStaffCredential> PharmacyStaffCredentials => Set<PharmacyStaffCredential>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReceivedPrescription>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Status).HasConversion<string>();
        });

        // One credential per staff member, one staff member per login; a staff member removed takes the
        // credential along.
        modelBuilder.Entity<PharmacyStaffCredential>(c =>
        {
            c.HasIndex(x => x.Login).IsUnique();
            c.HasIndex(x => x.StaffId).IsUnique();
            c.HasOne<PharmacyStaff>().WithMany().HasForeignKey(x => x.StaffId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
