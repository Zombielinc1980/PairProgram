using Microsoft.AspNetCore.Mvc;
using GearKeeper.Core.DTOs;
using GearKeeper.Core.Interfaces;

namespace GearKeeper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowersController(IBorrowerService borrowerService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BorrowerResponse>>> GetAll()
    {
        var borrowers = await borrowerService.GetAllAsync();
        return Ok(borrowers);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BorrowerResponse>> GetById(int id)
    {
        var borrower = await borrowerService.GetByIdAsync(id);
        return borrower is null ? NotFound() : Ok(borrower);
    }

    [HttpPost]
    public async Task<ActionResult<BorrowerResponse>> Create(CreateBorrowerRequest request)
    {
        var borrower = await borrowerService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = borrower.Id }, borrower);
    }
}