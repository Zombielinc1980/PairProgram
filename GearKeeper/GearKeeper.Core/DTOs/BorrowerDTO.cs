using System.ComponentModel.DataAnnotations;

namespace GearKeeper.Core.DTOs;

public sealed record BorrowerResponse(int Id, string Name, string Email);

public sealed record CreateBorrowerRequest
{
    [Required, StringLength(200)]
    public required string Name { get; init; }

    [Required, EmailAddress, StringLength(320)]
    public required string Email { get; init; }
}