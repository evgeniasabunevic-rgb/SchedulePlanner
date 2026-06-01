using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchedulePlanner.BD.Context;
using SchedulePlanner.Shared.DTOs;

namespace SchedulePlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GradeTypesController : ControllerBase
{
    private readonly AppDbContext _context;

    public GradeTypesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetGradeTypes()
    {
        var types = await _context.GradeTypes
            .Select(t => new GradeTypeDto
            {
                GradeTypeId = t.GradeTypeId,
                TypeName = t.TypeName,
                Weight = t.Weight,
                MinValue = t.MinValue,
                MaxValue = t.MaxValue
            })
            .ToListAsync();

        return Ok(types);
    }
}