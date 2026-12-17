using GearKeeper.Core.Models;
namespace GearKeeper.Core.Interfaces;
public interface IEquipmentRepository
{
    Task<List<Equipment>> GetAllAsync(CancellationToken cancellationToken);
    Task<Equipment?> GetByIdAsync(int id, CancellationToken
    cancellationToken);
    Task AddAsync(Equipment equipment, CancellationToken
    cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}