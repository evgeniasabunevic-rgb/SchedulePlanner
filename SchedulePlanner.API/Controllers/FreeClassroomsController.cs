using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchedulePlanner.BD.Context;
using SchedulePlanner.Shared.DTOs;

namespace SchedulePlanner.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FreeClassroomsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FreeClassroomsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<ClassroomDto>>> GetFreeClassrooms(
            [FromQuery] string dayOfWeek,
            [FromQuery] int timeSlotId,
            [FromQuery] string weekType)
        {
            // Занятые аудитории
            var occupiedIds = await _context.Schedule
                .Where(s => s.TimeSlotId == timeSlotId && s.Status != "Отменено")
                .Select(s => s.ClassroomId)
                .Distinct()
                .ToListAsync();

            // Свободные аудитории
            var freeClassrooms = await _context.Classrooms
                .Where(c => !occupiedIds.Contains(c.ClassroomId))
                .Select(c => new ClassroomDto
                {
                    ClassroomId = c.ClassroomId,
                    RoomNumber = c.RoomNumber,
                    Building = c.Building,
                    Capacity = c.Capacity,
                    RoomType = c.RoomType,
                    HasProjector = c.HasProjector,
                    HasComputer = c.HasComputer
                })
                .ToListAsync();

            return Ok(freeClassrooms);
        }
    }
}