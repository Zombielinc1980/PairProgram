namespace GearKeeper.Core.Services;

using Core.Interfaces;
using Core.Models;
using Core.DTOs;
using Microsoft.VisualBasic;


// DbContext -> Repository -> Service -> Controller
public class LoanService(ILoanRepository repository)
{
    public async Task<IEnumerable<LoanResponse>> GetAllAsync()
    {
        var allLoans = await repository.GetAllAsync();
        return allLoans.Select(l => new LoanResponse(
            l.Id, l.EquipmentId, l.Equipment, l.BorrowerId, l.Borrower, l.CheckedOutAt, l.DueAt, l.ReturnedAt
        ));
    }

    public async Task<LoanResponse> GetByIDAsync(int id)
    {
        var l = await repository.GetByIdAsync(id);
        if (l == null || l.Borrower == null || l.Equipment == null)
        {
            return null;
        }
        return new LoanResponse(
            l.Id, l.EquipmentId, l.Equipment, l.BorrowerId, l.Borrower, l.CheckedOutAt, l.DueAt, l.ReturnedAt
        );
    }

    public async Task<LoanResponse> AddAsync(CreateLoanRequest request)
    {
        var now = DateTimeOffset.UtcNow;
        var loan = new Loan{
            EquipmentId = request.Equipment.Id,
            Equipment = request.Equipment,
            BorrowerId = request.Borrower.Id,
            Borrower = request.Borrower,
            CheckedOutAt = now,
            DueAt = now.AddDays(1)
        };

        await repository.AddAsync(loan);

        return new LoanResponse(
            loan.Id, loan.EquipmentId, loan.Equipment, loan.BorrowerId, loan.Borrower, loan.CheckedOutAt, loan.DueAt, loan.ReturnedAt
        );
    }

    public async Task<LoanResponse> ReturnAsync(int id)
    {
        var loan = await repository.GetByIdAsync(id);

        if (loan == null) return null;
        if (!await repository.HasActiveLoanAsync(loan.EquipmentId)) return null;
        
        loan.ReturnedAt = DateTimeOffset.UtcNow;
        await repository.SaveChangesAsync();

        return new LoanResponse(
            loan.Id, loan.EquipmentId, loan.Equipment, loan.BorrowerId, loan.Borrower, loan.CheckedOutAt, loan.DueAt, loan.ReturnedAt
        );
    }
}
