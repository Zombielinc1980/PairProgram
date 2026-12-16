using GearKeeper.Core.DTOs;
namespace GearKeeper.Core.Interfaces;
public interface IEquipmentService
{
Task<IReadOnlyList<EquipmentResponse>> GetAllAsync(CancellationToken
cancellationToken);
Task<EquipmentResponse?> GetByIdAsync(int id, CancellationToken
cancellationToken);
Task<EquipmentResponse> CreateAsync(CreateEquipmentRequest request,
CancellationToken cancellationToken);
Task<EquipmentResponse?> UpdateAsync(int id, UpdateEquipmentRequest
request, CancellationToken cancellationToken);
}