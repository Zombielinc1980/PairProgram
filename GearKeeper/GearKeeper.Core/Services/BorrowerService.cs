namespace GearKeeper.Core.Services;

using Core.Interfaces;
using Core.Models;
using Core.DTOs;

public class BorrowerService(IBorrowerRepository borrowers) : IBorrowerService
{
    public async Task<IReadOnlyList<BorrowerResponse>> GetAllAsync() =>
        (await borrowers.GetAllAsync()).Select(ToResponse).ToList();

    public async Task<BorrowerResponse?> GetByIdAsync(int id)
    {
        var borrower = await borrowers.GetByIdAsync(id);
        return borrower is null ? null : ToResponse(borrower);
    }

    public async Task<BorrowerResponse> CreateAsync(CreateBorrowerRequest request)
    {
        var borrower = new Borrower { Name = request.Name, Email = request.Email };
        await borrowers.AddAsync(borrower);
        return ToResponse(borrower);
    }

    private static BorrowerResponse ToResponse(Borrower b) => new(b.Id, b.Name, b.Email);
}