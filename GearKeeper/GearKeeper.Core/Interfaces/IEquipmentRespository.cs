using GearKeeper.Core.Models;
namespace GearKeeper.Core.Interfaces;
public interface IEquipmentRepository
{
    Task<List<Equipment>> GetAllAsync();
    Task<Equipment?> GetByIdAsync(int id);
    Task AddAsync(Equipment equipment);
    Task SaveChangesAsync();
}
