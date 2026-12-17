namespace GearKeeper.Core.Services;

using Core.Interfaces;
using Core.Models;
using Core.DTOs;
using Microsoft.VisualBasic;


// DbContext -> Repository -> Service -> Controller
public class EquipmentService(IEquipmentRepository repository)
{
    public async Task<IEnumerable<EquipmentResponse>> GetAllAsync()
    {
        var equipment = await repository.GetAllAsync();
        return equipment.Select(e => new EquipmentResponse(
            e.Id, e.Name, e.Description, e.Condition
        ));
    }

    public async Task<EquipmentResponse> GetByIDAsync(int id)
    {
        var equipment = await repository.GetByIdAsync(id);
        if (equipment == null) return null;
        
        return new EquipmentResponse(
            equipment.Id, equipment.Name, equipment.Description, equipment.Condition
        );
    }

    public async Task<EquipmentResponse> AddAsync(CreateEquipmentRequest request)
    {
        var equipment = new Equipment{
            Name = request.Name,
            Description = request.Description,
            Condition = request.Condition
        };

        await repository.AddAsync(equipment);

        return new EquipmentResponse(
            equipment.Id,equipment.Name, equipment.Description, equipment.Condition
        );
    }

    public async Task<EquipmentResponse> UpdateAsync(int id, UpdateEquipmentRequest request)
    {
        var equipment = await repository.GetByIdAsync(id);
        if (equipment == null) return null;

        equipment.Name = request.Name;
        equipment.Description = request.Description;
        equipment.Condition = request.Condition;

        await repository.SaveChangesAsync();

        return new EquipmentResponse(
            equipment.Id, equipment.Name, equipment.Description, equipment.Condition
        );
    }
}
