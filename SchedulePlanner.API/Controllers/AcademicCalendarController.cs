using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchedulePlanner.BD.Context;
using SchedulePlanner.Shared.DTOs;

namespace SchedulePlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AcademicCalendarController : ControllerBase
{
    private readonly AppDbContext _context;

    public AcademicCalendarController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<AcademicCalendarDto>>> GetAcademicCalendar(int? year = null)
    {
        var query = _context.AcademicCalendars.AsQueryable();

        if (year.HasValue)
        {
            query = query.Where(w => w.StartDate.Year == year.Value || w.EndDate.Year == year.Value);
        }

        var weeks = await query
            .OrderBy(w => w.StartDate)
            .Select(w => new AcademicCalendarDto
            {
                CalendarId = w.CalendarId,
                WeekNumber = w.WeekNumber,
                StartDate = w.StartDate,
                EndDate = w.EndDate,
                WeekType = w.WeekType,
                IsHoliday = w.IsHoliday,
                Notes = w.Notes
            })
            .ToListAsync();

        return Ok(weeks);
    }
}