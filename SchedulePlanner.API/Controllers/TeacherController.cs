using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchedulePlanner.BD.Context;
using SchedulePlanner.BD.Entities;
using SchedulePlanner.Shared.DTOs;
using System.Security.Claims;

namespace SchedulePlanner.API.Controllers;

[ApiController]
[Route("api/teacher")]
[Authorize(Roles = "Преподаватель")]
public class TeacherController : ControllerBase
{
    private readonly AppDbContext _context;

    public TeacherController(AppDbContext context)
    {
        _context = context;
    }

    // Получить свободные часы преподавателя
    [HttpGet("free-hours/{teacherId}")]
    public async Task<IActionResult> GetFreeHours(int teacherId)
    {
        var freeHours = await _context.TeacherFreeHours
            .Where(f => f.TeacherId == teacherId)
            .Select(f => new TeacherFreeHourDto
            {
                FreeHourId = f.FreeHourId,
                TeacherId = f.TeacherId,
                DayOfWeek = f.DayOfWeek,
                TimeSlotId = f.TimeSlotId,
                IsPreferred = f.IsPreferred,
                IsBlocked = f.IsBlocked
            })
            .ToListAsync();

        return Ok(freeHours);
    }

    // Добавить/обновить свободный час
    [HttpPost("free-hours")]
    public async Task<IActionResult> SetFreeHour([FromBody] TeacherFreeHourDto dto)
    {
        try
        {
            var existing = await _context.TeacherFreeHours
                .FirstOrDefaultAsync(f => f.TeacherId == dto.TeacherId
                    && f.DayOfWeek == dto.DayOfWeek
                    && f.TimeSlotId == dto.TimeSlotId);

            if (existing != null)
            {
                if (!dto.IsPreferred && !dto.IsBlocked)
                    _context.TeacherFreeHours.Remove(existing);
                else
                {
                    existing.IsPreferred = dto.IsPreferred;
                    existing.IsBlocked = dto.IsBlocked;
                }
            }
            else if (dto.IsPreferred || dto.IsBlocked)
            {
                var newFreeHour = new TeacherFreeHour
                {
                    TeacherId = dto.TeacherId,
                    DayOfWeek = dto.DayOfWeek,
                    TimeSlotId = dto.TimeSlotId,
                    IsPreferred = dto.IsPreferred,
                    IsBlocked = dto.IsBlocked
                };
                _context.TeacherFreeHours.Add(newFreeHour);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    // Получить студентов группы
    [HttpGet("group/{groupId}/students")]
    public async Task<IActionResult> GetGroupStudents(int groupId)
    {
        var students = await _context.Users
            .Where(u => u.Role == "Студент" && u.GroupId == groupId && u.IsActive)
            .Select(u => new TeacherStudentDto
            {
                UserId = u.UserId,
                FullName = u.FullName,
                GroupId = u.GroupId,
                GroupName = u.Group != null ? u.Group.GroupName : ""
            })
            .ToListAsync();

        return Ok(students);
    }

    // Получить группы преподавателя
    [HttpGet("groups/{teacherId}")]
    public async Task<IActionResult> GetTeacherGroups(int teacherId)
    {
        var scheduleGroups = await _context.Schedule
            .Where(s => s.TeacherId == teacherId)
            .Select(s => s.GroupId)
            .Distinct()
            .ToListAsync();

        var groups = await _context.Groups
            .Where(g => scheduleGroups.Contains(g.GroupId))
            .Select(g => new GroupDto
            {
                GroupId = g.GroupId,
                GroupName = g.GroupName,
                Course = g.Course,
                Specialization = g.Specialization,
                StudentCount = g.StudentCount
            })
            .ToListAsync();

        return Ok(groups);
    }

    // Выставить оценку
    [HttpPost("grade")]
    public async Task<IActionResult> AddGrade([FromBody] GradeDto dto)
    {
        try
        {
            var existing = await _context.Grades
                .FirstOrDefaultAsync(g => g.StudentId == dto.StudentId && g.ScheduleId == dto.ScheduleId);

            if (existing != null)
            {
                existing.GradeValue = dto.GradeValue;
                existing.Attendance = dto.Attendance;
                existing.Comment = dto.Comment;
                existing.Date = dto.Date;
                existing.GradeTypeId = dto.GradeTypeId;
                if (dto.TeacherId > 0)
                    existing.TeacherId = dto.TeacherId;
            }
            else
            {
                var grade = new Grade
                {
                    StudentId = dto.StudentId,
                    ScheduleId = dto.ScheduleId,
                    TeacherId = dto.TeacherId,
                    GradeTypeId = dto.GradeTypeId,
                    GradeValue = dto.GradeValue,
                    Attendance = dto.Attendance,
                    Comment = dto.Comment,
                    Date = dto.Date,
                    IsFinal = dto.IsFinal,
                    CreatedAt = DateTime.Now
                };
                _context.Grades.Add(grade);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    // Отметить посещаемость одного студента
    [HttpPost("attendance")]
    public async Task<IActionResult> MarkAttendance([FromBody] MarkAttendanceRequest request)
    {
        try
        {
            var grade = await _context.Grades
                .FirstOrDefaultAsync(g => g.StudentId == request.StudentId && g.ScheduleId == request.ScheduleId);

            if (grade != null)
            {
                grade.Attendance = request.Attendance;
            }
            else
            {
                // Получаем teacherId из расписания
                var schedule = await _context.Schedule.FindAsync(request.ScheduleId);
                grade = new Grade
                {
                    StudentId = request.StudentId,
                    ScheduleId = request.ScheduleId,
                    TeacherId = schedule?.TeacherId ?? 0,
                    GradeTypeId = 1,
                    Attendance = request.Attendance,
                    Date = DateTime.Now,
                    CreatedAt = DateTime.Now
                };
                _context.Grades.Add(grade);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    // Запрос на перенос занятия
    [HttpPost("request-move")]
    public async Task<IActionResult> RequestMove([FromBody] MoveRequestRequest request)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var schedule = await _context.Schedule
                .Include(s => s.GroupDiscipline)
                    .ThenInclude(gd => gd.Discipline)
                .Include(s => s.Group)
                .Include(s => s.TimeSlot)
                .FirstOrDefaultAsync(s => s.ScheduleId == request.ScheduleId);

            if (schedule == null)
                return NotFound("Занятие не найдено");

            var disciplineName = schedule.GroupDiscipline?.Discipline?.DisciplineName ?? $"Занятие ID:{request.ScheduleId}";
            var groupName = schedule.Group?.GroupName ?? "";
            var dayTime = $"{schedule.TimeSlot?.DayOfWeek} {schedule.TimeSlot?.StartTime}";

            var log = new ScheduleChangeLog
            {
                ScheduleId = request.ScheduleId,
                UserId = userId,
                ChangeType = "Запрос на перенос",
                OldValue = $"{disciplineName} - {groupName} ({dayTime})",
                NewValue = $"Запрос на перенос",
                ChangeDate = DateTime.Now,
                Reason = request.Reason
            };

            _context.ScheduleChangeLog.Add(log);
            await _context.SaveChangesAsync();

            return Ok();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    // *** НОВЫЙ ЭНДПОИНТ: получить собственные запросы преподавателя ***
    [HttpGet("my-requests")]
    public async Task<IActionResult> GetMyRequests()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var logs = await _context.ScheduleChangeLog
                .Where(l => l.UserId == userId && l.ChangeType == "Запрос на перенос")
                .OrderByDescending(l => l.ChangeDate)
                .Select(l => new ScheduleChangeLogDto
                {
                    ChangeId = l.ChangeId,
                    ScheduleId = l.ScheduleId,
                    UserId = l.UserId,
                    ChangeType = l.ChangeType,
                    OldValue = l.OldValue,
                    NewValue = l.NewValue,
                    ChangeDate = l.ChangeDate,
                    Reason = l.Reason
                })
                .ToListAsync();

            return Ok(logs);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
}

public class MarkAttendanceRequest
{
    public int StudentId { get; set; }
    public int ScheduleId { get; set; }
    public string Attendance { get; set; } = string.Empty;
}

public class MoveRequestRequest
{
    public int ScheduleId { get; set; }
    public string Reason { get; set; } = string.Empty;
}