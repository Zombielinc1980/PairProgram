using GearKeeper.Core.DTOs;
namespace GearKeeper.Core.Interfaces;
public interface IEquipmentService
{
    Task<IReadOnlyList<EquipmentResponse>> GetAllAsync();
    Task<EquipmentResponse?> GetByIdAsync(int id);
    Task<EquipmentResponse> CreateAsync(CreateEquipmentRequest request);
    Task<EquipmentResponse?> UpdateAsync(int id, UpdateEquipmentRequest
    request);
}
