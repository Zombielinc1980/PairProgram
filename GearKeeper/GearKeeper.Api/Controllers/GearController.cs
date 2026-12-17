using Microsoft.AspNetCore.Mvc;
using GearKeeper.Core.Models;
using GearKeeper.Core.Services;
using GearKeeper.Core.DTOs;
using GearKeeper.Core.Interfaces;

namespace GearKeeper.Api.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class GearController(IEquipmentService equipmentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EquipmentResponse>>> GetAll()
    {
        var equipment = await equipmentService.GetAllAsync(HttpContext.RequestAborted);
        return Ok(equipment);
    }

}