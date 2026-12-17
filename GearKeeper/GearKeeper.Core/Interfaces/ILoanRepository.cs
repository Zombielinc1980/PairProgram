using GearKeeper.Core.Models;
 
namespace GearKeeper.Core.Interfaces;
 
public interface ILoanRepository
{
    Task<List<Loan>> GetAllAsync();
    Task<Loan?> GetByIdAsync(int id);
    Task<bool> HasActiveLoanAsync(int equipmentId);
    Task AddAsync(Loan loan);
    Task SaveChangesAsync();
}
 
