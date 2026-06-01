using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchedulePlanner.BD.Context;
using SchedulePlanner.Shared.DTOs;

namespace SchedulePlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ImportantDatesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ImportantDatesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<ImportantDateDto>>> GetImportantDates()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("=== GET ImportantDates called ===");

            var dates = await _context.ImportantDates
                .Where(d => d.IsActive == true)
                .Select(d => new ImportantDateDto
                {
                    DateId = d.DateId,
                    Title = d.Title,
                    DateType = d.DateType,
                    StartDate = d.StartDate,
                    EndDate = d.EndDate,
                    GroupId = d.GroupId,
                    Description = d.Description,
                    Color = d.Color,
                    IsActive = d.IsActive
                })
                .OrderBy(d => d.StartDate)
                .ToListAsync();

            System.Diagnostics.Debug.WriteLine($"Found {dates.Count} dates");

            return Ok(dates);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<ImportantDateDto>> CreateImportantDate([FromBody] ImportantDateDto dto)
    {
        try
        {
            var entity = new SchedulePlanner.BD.Entities.ImportantDate
            {
                Title = dto.Title,
                DateType = dto.DateType,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                GroupId = dto.GroupId,
                Description = dto.Description,
                Color = dto.Color,
                IsActive = true
            };

            _context.ImportantDates.Add(entity);
            await _context.SaveChangesAsync();

            dto.DateId = entity.DateId;
            return Ok(dto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateImportantDate(int id, [FromBody] ImportantDateDto dto)
    {
        try
        {
            var date = await _context.ImportantDates.FindAsync(id);
            if (date == null)
                return NotFound();

            date.Title = dto.Title;
            date.DateType = dto.DateType;
            date.StartDate = dto.StartDate;
            date.EndDate = dto.EndDate;
            date.GroupId = dto.GroupId;
            date.Description = dto.Description;
            date.Color = dto.Color;
            date.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return Ok(dto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteImportantDate(int id)
    {
        try
        {
            var date = await _context.ImportantDates.FindAsync(id);
            if (date == null)
                return NotFound();

            _context.ImportantDates.Remove(date);
            await _context.SaveChangesAsync();
            return Ok();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}