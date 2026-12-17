using GearKeeper.Core.Data;
using GearKeeper.Core.Interfaces;
using GearKeeper.Core.Models;
using Microsoft.EntityFrameworkCore;
namespace GearKeeper.Core.Repositories;
public sealed class EquipmentRepository(GearKeeperDbContext db) :
IEquipmentRepository
{
    public Task<List<Equipment>> GetAllAsync() =>
    db.Equipment.AsNoTracking().OrderBy(item =>
    item.Id).ToListAsync();
    public Task<Equipment?> GetByIdAsync(int id) =>
    db.Equipment.FirstOrDefaultAsync(item => item.Id == id);
    public async Task AddAsync(Equipment equipment)
    {
    db.Equipment.Add(equipment);
    await db.SaveChangesAsync();
    }
    public async Task SaveChangesAsync()
    =>
    await db.SaveChangesAsync();
}
