using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchedulePlanner.BD.Context;
using SchedulePlanner.Shared.DTOs;

namespace SchedulePlanner.API.Controllers;

[Authorize]
[ApiController]
[Route("api/student")]
public class StudentController : ControllerBase
{
    private readonly AppDbContext _context;

    public StudentController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/student/grades/{studentId}
    [HttpGet("grades/{studentId}")]
    public async Task<ActionResult<List<GradeDto>>> GetStudentGrades(int studentId)
    {
        var grades = await _context.Grades
            .Include(g => g.Schedule)
                .ThenInclude(s => s.GroupDiscipline)
                    .ThenInclude(gd => gd.Discipline)
            .Include(g => g.GradeType)
            .Where(g => g.StudentId == studentId)
            .Select(g => new GradeDto
            {
                GradeId = g.GradeId,
                StudentId = g.StudentId,
                ScheduleId = g.ScheduleId,
                TeacherId = g.TeacherId,
                GradeTypeId = g.GradeTypeId,
                GradeTypeName = g.GradeType != null ? g.GradeType.TypeName : null,
                GradeValue = g.GradeValue,
                Points = g.Points,
                Attendance = g.Attendance,
                Comment = g.Comment,
                Date = g.Date,
                IsFinal = g.IsFinal,
                DisciplineName = g.Schedule != null && g.Schedule.GroupDiscipline != null && g.Schedule.GroupDiscipline.Discipline != null
                    ? g.Schedule.GroupDiscipline.Discipline.DisciplineName
                    : null
            })
            .ToListAsync();

        return Ok(grades);
    }

    // GET: api/student/timeslots
    [HttpGet("timeslots")]
    [AllowAnonymous]
    public async Task<ActionResult<List<TimeSlotDto>>> GetTimeSlots()
    {
        var timeSlots = await _context.TimeSlots
            .OrderBy(t => t.DayOfWeek)
            .ThenBy(t => t.SlotNumber)
            .Select(t => new TimeSlotDto
            {
                TimeSlotId = t.TimeSlotId,
                SlotNumber = t.SlotNumber,
                StartTime = t.StartTime.ToString(@"hh\:mm"),
                EndTime = t.EndTime.ToString(@"hh\:mm"),
                DayOfWeek = t.DayOfWeek
                // Display не присваиваем — он вычисляется автоматически в DTO
            })
            .ToListAsync();

        return Ok(timeSlots);
    }

    // GET: api/student/groups
    [HttpGet("groups")]
    [AllowAnonymous]  // временно для теста, потом можно убрать или оставить
    public async Task<ActionResult<List<GroupDto>>> GetGroups()
    {
        var groups = await _context.Groups
            .Select(g => new GroupDto
            {
                GroupId = g.GroupId,
                GroupName = g.GroupName,
                Course = g.Course,
                Specialization = g.Specialization,
                StudentCount = g.StudentCount,
                CuratorId = g.CuratorId
            })
            .ToListAsync();

        return Ok(groups);
    }

    // GET: api/student/teachers
    [HttpGet("teachers")]
    [AllowAnonymous]  // временно для теста
    public async Task<ActionResult<List<TeacherDto>>> GetTeachers()
    {
        var teachers = await _context.Teachers
            .Include(t => t.Department)
            .Select(t => new TeacherDto
            {
                TeacherId = t.TeacherId,
                UserId = t.UserId,
                FullName = t.FullName,
                DepartmentId = t.DepartmentId,
                DepartmentName = t.Department != null ? t.Department.DepartmentName : "",
                AcademicDegree = t.AcademicDegree,
                Position = t.Position,
                Phone = t.Phone,
                Email = t.Email,
                MaxWeeklyHours = t.MaxWeeklyHours
            })
            .ToListAsync();

        return Ok(teachers);
    }
}