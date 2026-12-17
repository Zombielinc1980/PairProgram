using GearKeeper.Core.Data;
using GearKeeper.Core.Interfaces;
using GearKeeper.Core.Models;
using Microsoft.EntityFrameworkCore;
namespace GearKeeper.Core.Repositories;
public sealed class LoanRepository(GearKeeperDbContext db) :
ILoanRepository
{
    public Task<List<Loan>> GetAllAsync() =>
    db.Loans.AsNoTracking().OrderBy(item =>
    item.Id).ToListAsync();
    public Task<Loan?> GetByIdAsync(int id) =>
    db.Loans.FirstOrDefaultAsync(item => item.Id == id);
    public async Task AddAsync(Loan loan)
    {
    db.Loans.Add(loan);
    await db.SaveChangesAsync();
    }
    public async Task SaveChangesAsync()
    =>
    await db.SaveChangesAsync();

    public async Task<bool> HasActiveLoanAsync(int equipmentId)
    {
        var matchingLoan = await db.Loans.FirstOrDefaultAsync(item => item.EquipmentId == equipmentId);
        if (matchingLoan == null) return false;
        return true;
    }
}
