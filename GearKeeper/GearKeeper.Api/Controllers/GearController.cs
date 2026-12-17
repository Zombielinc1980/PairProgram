using Microsoft.AspNetCore.Mvc;
using GearKeeper.Core.DTOs;
using GearKeeper.Core.Interfaces;

namespace GearKeeper.Api.Controllers;

[ApiController]
[Route("api")]
public class GearController(
    IEquipmentService equipmentService,
    IBorrowerService borrowerService,
    ILoanService loanService) : ControllerBase
{
    // Equipment

    [HttpGet("equipment")]
    public async Task<ActionResult<IEnumerable<EquipmentResponse>>> GetAllEquipment()
    {
        var equipment = await equipmentService.GetAllAsync(HttpContext.RequestAborted);
        return Ok(equipment);
    }

    [HttpGet("equipment/{id:int}")]
    public async Task<ActionResult<EquipmentResponse>> GetEquipmentById(int id)
    {
        var item = await equipmentService.GetByIdAsync(id, HttpContext.RequestAborted);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("equipment")]
    public async Task<ActionResult<EquipmentResponse>> CreateEquipment(CreateEquipmentRequest request)
    {
        var item = await equipmentService.CreateAsync(request, HttpContext.RequestAborted);
        return CreatedAtAction(nameof(GetEquipmentById), new { id = item.Id }, item);
    }

    [HttpPut("equipment/{id:int}")]
    public async Task<ActionResult<EquipmentResponse>> UpdateEquipment(int id, UpdateEquipmentRequest request)
    {
        var item = await equipmentService.UpdateAsync(id, request, HttpContext.RequestAborted);
        return item is null ? NotFound() : Ok(item);
    }

    // Borrowers

    [HttpGet("borrowers")]
    public async Task<ActionResult<IEnumerable<BorrowerResponse>>> GetAllBorrowers()
    {
        var borrowers = await borrowerService.GetAllAsync(HttpContext.RequestAborted);
        return Ok(borrowers);
    }

    [HttpGet("borrowers/{id:int}")]
    public async Task<ActionResult<BorrowerResponse>> GetBorrowerById(int id)
    {
        var borrower = await borrowerService.GetByIdAsync(id, HttpContext.RequestAborted);
        return borrower is null ? NotFound() : Ok(borrower);
    }

    [HttpPost("borrowers")]
    public async Task<ActionResult<BorrowerResponse>> CreateBorrower(CreateBorrowerRequest request)
    {
        var borrower = await borrowerService.CreateAsync(request, HttpContext.RequestAborted);
        return CreatedAtAction(nameof(GetBorrowerById), new { id = borrower.Id }, borrower);
    }

    // Loans

    [HttpGet("loans")]
    public async Task<ActionResult<IEnumerable<LoanResponse>>> GetAllLoans()
    {
        var loans = await loanService.GetAllAsync(HttpContext.RequestAborted);
        return Ok(loans);
    }

    [HttpGet("loans/{id:int}")]
    public async Task<ActionResult<LoanResponse>> GetLoanById(int id)
    {
        var loan = await loanService.GetByIdAsync(id, HttpContext.RequestAborted);
        return loan is null ? NotFound() : Ok(loan);
    }

    [HttpPost("loans")]
    public async Task<ActionResult<LoanResponse>> Checkout(CreateLoanRequest request)
    {
        try
        {
            var loan = await loanService.CheckoutAsync(request, HttpContext.RequestAborted);
            return CreatedAtAction(nameof(GetLoanById), new { id = loan.Id }, loan);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("loans/{id:int}/return")]
    public async Task<ActionResult<LoanResponse>> ReturnLoan(int id)
    {
        try
        {
            var loan = await loanService.ReturnAsync(id, HttpContext.RequestAborted);
            return loan is null ? NotFound() : Ok(loan);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}