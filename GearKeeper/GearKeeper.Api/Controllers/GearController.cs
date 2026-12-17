using Microsoft.AspNetCore.Mvc;
using GearKeeper.Core.DTOs;
using GearKeeper.Core.Interfaces;

namespace GearKeeper.Api.Controllers;

[ApiController]
[Route("api/equipment")]
public class GearController(IEquipmentService equipmentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EquipmentResponse>>> GetAll()
    {
        var equipment = await equipmentService.GetAllAsync(HttpContext.RequestAborted);
        return Ok(equipment);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EquipmentResponse>> GetById(int id)
    {
        var item = await equipmentService.GetByIdAsync(id, HttpContext.RequestAborted);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<EquipmentResponse>> Create(CreateEquipmentRequest request)
    {
        var item = await equipmentService.CreateAsync(request, HttpContext.RequestAborted);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EquipmentResponse>> Update(int id, UpdateEquipmentRequest request)
    {
        var item = await equipmentService.UpdateAsync(id, request, HttpContext.RequestAborted);
        return item is null ? NotFound() : Ok(item);
    }
}