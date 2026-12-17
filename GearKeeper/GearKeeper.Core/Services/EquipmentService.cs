namespace GearKeeper.Core.Services;

using Core.Interfaces;
using Core.Models;
using Core.DTOs;
using Microsoft.VisualBasic;


// DbContext -> Repository -> Service -> Controller

public class EquipmentService(IEquipmentRepository repository)
{
    public async Task<IEnumerable<EquipmentResponse>> AddLoanService(Loan loan)
    {
        if (loan.Borrower == null || loan.Equipment == null)
        {
            return null;
        }
        if (loan.CheckedOutAt > loan.DueAt)
        {
            return null;
        }
        
        // gotta implement this method
        var allLoans = GetAllLoansAsync();
        foreach (var l in allLoans)
        {
            if (l.Equipment == loan.Equipment && l.ReturnedAt == null)
            {
                return null;
            }
        }

        
    }

    public async Task<IEnumerable<RecordDTO>> GetAllRecordsAsync()
    {
        var records = await repository.GetAllAsync();
        return records.Select(r => new RecordDTO(
            r.Id, r.Title, r.Artist, r.Genre.ToString(), r.ReleaseYear, r.IsNewArrival
        ));
    }

    public async Task<RecordDTO?> GetRandomRecordAsync()
    {
        var allRecords = await repository.GetAllAsync();

        if (!allRecords.Any()) return null;

        var random = new Random();
        var randomRecord = allRecords.ElementAt(random.Next(allRecords.Count()));

        return new RecordDTO(
            randomRecord.Id,
            randomRecord.Title,
            randomRecord.Artist,
            randomRecord.Genre.ToString(),
            randomRecord.ReleaseYear,
            randomRecord.IsNewArrival
        );
    }
}