using GearKeeper.Core.Models;
 
namespace GearKeeper.Core.Interfaces;
 
public interface IBorrowerRepository
{
    Task<List<Borrower>> GetAllAsync(CancellationToken cancellationToken);
    Task<Borrower?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(Borrower borrower, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}