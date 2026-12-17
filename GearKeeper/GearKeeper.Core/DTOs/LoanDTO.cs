using System.ComponentModel.DataAnnotations;
using GearKeeper.Core.Models;
namespace GearKeeper.Core.DTOs;
public sealed record LoanResponse(int Id, int EquipmentId, Equipment Equipment, int BorrowerId, Borrower Borrower, 
DateTimeOffset CheckedOutAt, DateTimeOffset DueAt, DateTimeOffset? ReturnedAt);
public sealed record CreateLoanRequest
{
    [Required]
    public required Equipment Equipment { get; init; }
    [Required]
    public required Borrower Borrower { get; init; }
    [Required]
    public required DateTimeOffset DueAt { get; init; }
}