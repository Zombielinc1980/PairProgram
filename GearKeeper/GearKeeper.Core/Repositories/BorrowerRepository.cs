using GearKeeper.Core.Data;
using GearKeeper.Core.Interfaces;
using GearKeeper.Core.Models;
using Microsoft.EntityFrameworkCore;
namespace GearKeeper.Core.Repositories;
public sealed class BorrowerRepository(GearKeeperDbContext db) :
IBorrowerRepository
{
    public Task<List<Borrower>> GetAllAsync() =>
    db.Borrowers.AsNoTracking().OrderBy(item =>
    item.Id).ToListAsync();
    public Task<Borrower?> GetByIdAsync(int id) =>
    db.Borrowers.FirstOrDefaultAsync(item => item.Id == id);
    public async Task AddAsync(Borrower borrower)
    {
    db.Borrowers.Add(borrower);
    await db.SaveChangesAsync();
    }
    public async Task SaveChangesAsync()
    =>
    await db.SaveChangesAsync();
}
