using GearKeeper.Core.Models;
using Microsoft.EntityFrameworkCore;
namespace GearKeeper.Core.Data;

public class GearKeeperDbContext(DbContextOptions<GearKeeperDbContext>
options) : DbContext(options)
{
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<Borrower> Borrowers => Set<Borrower>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Loan>()
        .HasOne(loan => loan.Equipment).WithMany()
        .HasForeignKey(loan =>
        loan.EquipmentId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Loan>()
        .HasOne(loan => loan.Borrower).WithMany()
        .HasForeignKey(loan =>
        loan.BorrowerId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Loan>()
        .HasIndex(loan => loan.EquipmentId).IsUnique()
        .HasFilter("\"ReturnedAt\" IS NULL");
    }
}
