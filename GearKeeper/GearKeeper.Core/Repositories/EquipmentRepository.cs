using GearKeeper.Core.Data;
using GearKeeper.Core.Interfaces;
using GearKeeper.Core.Models;
using Microsoft.EntityFrameworkCore;
namespace GearKeeper.Core.Repositories;
public sealed class EquipmentRepository(GearKeeperDbContext db) :
IEquipmentRepository
{
    public Task<List<Equipment>> GetAllAsync(CancellationToken
    cancellationToken) =>
    db.Equipment.AsNoTracking().OrderBy(item =>
    item.Id).ToListAsync(cancellationToken);
    public Task<Equipment?> GetByIdAsync(int id, CancellationToken
    cancellationToken) =>
    db.Equipment.FirstOrDefaultAsync(item => item.Id == id,
    cancellationToken);
    public async Task AddAsync(Equipment equipment, CancellationToken
    cancellationToken)
    {
    db.Equipment.Add(equipment);
    await db.SaveChangesAsync(cancellationToken);
    }
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    =>
    await db.SaveChangesAsync(cancellationToken);
}