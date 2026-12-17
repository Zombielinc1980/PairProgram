using GearKeeper.Core.DTOs;

namespace GearKeeper.Core.Interfaces;

public interface IBorrowerService
{
    Task<IReadOnlyList<BorrowerResponse>> GetAllAsync();
    Task<BorrowerResponse?> GetByIdAsync(int id);
    Task<BorrowerResponse> CreateAsync(CreateBorrowerRequest request);
}