using GearKeeper.Core.DTOs;

namespace GearKeeper.Core.Interfaces;

public interface ILoanService
{
    Task<IReadOnlyList<LoanResponse>> GetAllAsync();
    Task<LoanResponse?> GetByIdAsync(int id);
    Task<LoanResponse> CheckoutAsync(CreateLoanRequest request);
    Task<LoanResponse?> ReturnAsync(int id);
}