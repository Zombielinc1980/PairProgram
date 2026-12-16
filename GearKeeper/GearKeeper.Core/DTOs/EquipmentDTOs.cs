using System.ComponentModel.DataAnnotations;
namespace GearKeeper.Core.DTOs;
public sealed record EquipmentResponse(int Id, string Name, string
Description, string Condition);
public sealed record CreateEquipmentRequest
{
[Required, StringLength(200)]
public required string Name { get; init; }
[Required, StringLength(1000)]
public required string Description { get; init; }
[Required, StringLength(100)]
public required string Condition { get; init; }
}
public sealed record UpdateEquipmentRequest
{
[Required, StringLength(200)]
public required string Name { get; init; }
[Required, StringLength(1000)]
public required string Description { get; init; }
[Required, StringLength(100)]
public required string Condition { get; init; }
}