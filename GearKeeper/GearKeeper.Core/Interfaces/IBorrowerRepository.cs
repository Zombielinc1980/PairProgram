using GearKeeper.Core.Models;
 
namespace GearKeeper.Core.Interfaces;
 
public interface IBorrowerRepository
{
    Task<List<Borrower>> GetAllAsync();
    Task<Borrower?> GetByIdAsync(int id);
    Task AddAsync(Borrower borrower);
    Task SaveChangesAsync();
}
