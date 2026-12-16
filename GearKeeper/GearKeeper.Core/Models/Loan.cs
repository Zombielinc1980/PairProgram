namespace GearKeeper.Core.Models;

public class Loan
{
public int Id { get; set; }
public int EquipmentId { get; set; }
public Equipment Equipment { get; set; } = null!;
public int BorrowerId { get; set; }
public Borrower Borrower { get; set; } = null!;
public DateTimeOffset CheckedOutAt { get; set; }
public DateTimeOffset DueAt { get; set; }
public DateTimeOffset? ReturnedAt { get; set; }
}