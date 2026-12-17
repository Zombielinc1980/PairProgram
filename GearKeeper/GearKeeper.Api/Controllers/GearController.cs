using Microsoft.AspNetCore.Mvc;
using GearKeeper.Core.DTOs;
using GearKeeper.Core.Interfaces;

namespace GearKeeper.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EquipmentController(IEquipmentService equipmentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EquipmentResponse>>> GetAll()
    {
        var equipment = await equipmentService.GetAllAsync();
        return Ok(equipment);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EquipmentResponse>> GetById(int id)
    {
        var item = await equipmentService.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<EquipmentResponse>> Create(CreateEquipmentRequest request)
    {
        var item = await equipmentService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EquipmentResponse>> Update(int id, UpdateEquipmentRequest request)
    {
        var item = await equipmentService.UpdateAsync(id, request);
        return item is null ? NotFound() : Ok(item);
    }
}