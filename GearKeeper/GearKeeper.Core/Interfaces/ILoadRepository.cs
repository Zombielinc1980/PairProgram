using GearKeeper.Core.Models;
 
namespace GearKeeper.Core.Interfaces;
 
public interface ILoanRepository
{
    Task<List<Loan>> GetAllAsync(CancellationToken cancellationToken);
    Task<Loan?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> HasActiveLoanAsync(int equipmentId, CancellationToken cancellationToken);
    Task AddAsync(Loan loan, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
 