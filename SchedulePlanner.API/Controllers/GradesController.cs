using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchedulePlanner.BD.Context;
using SchedulePlanner.Shared.DTOs;

namespace SchedulePlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GradesController : ControllerBase
{
    private readonly AppDbContext _context;

    public GradesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("student/{studentId}")]
    public async Task<ActionResult<List<GradeDto>>> GetStudentGrades(int studentId)
    {
        var grades = await _context.Grades
            .Include(g => g.Schedule)
                .ThenInclude(s => s!.GroupDiscipline)
                    .ThenInclude(gd => gd!.Discipline)
            .Include(g => g.GradeType)
            .Include(g => g.Teacher)
            .Where(g => g.StudentId == studentId)
            .Select(g => new GradeDto
            {
                GradeId = g.GradeId,
                StudentId = g.StudentId,
                ScheduleId = g.ScheduleId,
                TeacherId = g.TeacherId,
                TeacherName = g.Teacher != null ? g.Teacher.FullName : null,
                GradeTypeId = g.GradeTypeId,
                GradeTypeName = g.GradeType != null ? g.GradeType.TypeName : null,
                GradeValue = g.GradeValue,
                Points = g.Points,
                Attendance = g.Attendance,
                Comment = g.Comment,
                Date = g.Date,
                IsFinal = g.IsFinal,
                CreatedAt = g.CreatedAt,
                DisciplineName = g.Schedule != null && g.Schedule.GroupDiscipline != null && g.Schedule.GroupDiscipline.Discipline != null
                    ? g.Schedule.GroupDiscipline.Discipline.DisciplineName
                    : null
            })
            .ToListAsync();

        return Ok(grades);
    }
}