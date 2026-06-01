using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchedulePlanner.BD.Context;
using SchedulePlanner.BD.Entities;
using SchedulePlanner.Shared.DTOs;
using System.Security.Claims;

namespace SchedulePlanner.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SchedulesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SchedulesController(AppDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                return userId;
            return 1;
        }

        // Получить всё расписание
        [HttpGet]
        public async Task<IActionResult> GetAllSchedule([FromQuery] int? groupId = null, [FromQuery] string? weekType = null)
        {
            var query = _context.Schedule
                .Include(s => s.Group)
                .Include(s => s.GroupDiscipline)
                    .ThenInclude(gd => gd.Discipline)
                .Include(s => s.Teacher)
                .Include(s => s.Classroom)
                .Include(s => s.TimeSlot)
                .AsQueryable();

            if (groupId.HasValue && groupId > 0)
                query = query.Where(s => s.GroupId == groupId);

            if (!string.IsNullOrEmpty(weekType) && weekType != "Обе")
                query = query.Where(s => s.WeekType == weekType || s.WeekType == "Обе");

            var schedules = await query.Select(s => new ScheduleDto
            {
                ScheduleId = s.ScheduleId,
                GroupId = s.GroupId,
                GroupName = s.Group != null ? s.Group.GroupName : "",
                GroupDisciplineId = s.GroupDisciplineId,
                DisciplineName = s.GroupDiscipline != null && s.GroupDiscipline.Discipline != null
                    ? s.GroupDiscipline.Discipline.DisciplineName : "Не назначена",
                TeacherId = s.TeacherId,
                TeacherName = s.Teacher != null ? s.Teacher.FullName : "",
                ClassroomId = s.ClassroomId,
                ClassroomNumber = s.Classroom != null ? s.Classroom.RoomNumber : "",
                TimeSlotId = s.TimeSlotId,
                LessonType = s.LessonType,
                WeekType = s.WeekType,
                Status = s.Status,
                SlotNumber = s.TimeSlot != null ? s.TimeSlot.SlotNumber : 0,
                DayOfWeek = s.TimeSlot != null ? s.TimeSlot.DayOfWeek : "",
                StartTime = s.TimeSlot != null ? s.TimeSlot.StartTime.ToString(@"hh\:mm") : "",
                EndTime = s.TimeSlot != null ? s.TimeSlot.EndTime.ToString(@"hh\:mm") : ""
            }).ToListAsync();

            return Ok(schedules);
        }

        // Получить расписание по группе
        [HttpGet("group/{groupId}")]
        public async Task<IActionResult> GetByGroup(int groupId)
        {
            var schedules = await _context.Schedule
                .Include(s => s.Group)
                .Include(s => s.GroupDiscipline)
                    .ThenInclude(gd => gd.Discipline)
                .Include(s => s.Teacher)
                .Include(s => s.Classroom)
                .Include(s => s.TimeSlot)
                .Where(s => s.GroupId == groupId)
                .Select(s => new ScheduleDto
                {
                    ScheduleId = s.ScheduleId,
                    GroupId = s.GroupId,
                    GroupName = s.Group != null ? s.Group.GroupName : "",
                    GroupDisciplineId = s.GroupDisciplineId,
                    DisciplineName = s.GroupDiscipline != null && s.GroupDiscipline.Discipline != null ? s.GroupDiscipline.Discipline.DisciplineName : "",
                    TeacherId = s.TeacherId,
                    TeacherName = s.Teacher != null ? s.Teacher.FullName : "",
                    ClassroomId = s.ClassroomId,
                    ClassroomNumber = s.Classroom != null ? s.Classroom.RoomNumber : "",
                    TimeSlotId = s.TimeSlotId,
                    LessonType = s.LessonType,
                    WeekType = s.WeekType,
                    Status = s.Status,
                    SlotNumber = s.TimeSlot != null ? s.TimeSlot.SlotNumber : 0,
                    DayOfWeek = s.TimeSlot != null ? s.TimeSlot.DayOfWeek : "",
                    StartTime = s.TimeSlot != null ? s.TimeSlot.StartTime.ToString(@"hh\:mm") : "",
                    EndTime = s.TimeSlot != null ? s.TimeSlot.EndTime.ToString(@"hh\:mm") : ""
                })
                .ToListAsync();

            return Ok(schedules);
        }

        // Получить расписание по преподавателю
        [HttpGet("teacher/{teacherId}")]
        public async Task<IActionResult> GetByTeacher(int teacherId)
        {
            var schedules = await _context.Schedule
                .Include(s => s.Group)
                .Include(s => s.GroupDiscipline)
                    .ThenInclude(gd => gd.Discipline)
                .Include(s => s.Teacher)
                .Include(s => s.Classroom)
                .Include(s => s.TimeSlot)
                .Where(s => s.TeacherId == teacherId)
                .Select(s => new ScheduleDto
                {
                    ScheduleId = s.ScheduleId,
                    GroupId = s.GroupId,
                    GroupName = s.Group != null ? s.Group.GroupName : "",
                    GroupDisciplineId = s.GroupDisciplineId,
                    DisciplineName = s.GroupDiscipline != null && s.GroupDiscipline.Discipline != null ? s.GroupDiscipline.Discipline.DisciplineName : "",
                    TeacherId = s.TeacherId,
                    TeacherName = s.Teacher != null ? s.Teacher.FullName : "",
                    ClassroomId = s.ClassroomId,
                    ClassroomNumber = s.Classroom != null ? s.Classroom.RoomNumber : "",
                    TimeSlotId = s.TimeSlotId,
                    LessonType = s.LessonType,
                    WeekType = s.WeekType,
                    Status = s.Status,
                    SlotNumber = s.TimeSlot != null ? s.TimeSlot.SlotNumber : 0,
                    DayOfWeek = s.TimeSlot != null ? s.TimeSlot.DayOfWeek : "",
                    StartTime = s.TimeSlot != null ? s.TimeSlot.StartTime.ToString(@"hh\:mm") : "",
                    EndTime = s.TimeSlot != null ? s.TimeSlot.EndTime.ToString(@"hh\:mm") : ""
                })
                .ToListAsync();

            return Ok(schedules);
        }

        // Получить расписание преподавателя на четверг
        [HttpGet("teacher/{teacherId}/thursday")]
        public async Task<IActionResult> GetTeacherThursdaySchedule(int teacherId)
        {
            var currentWeekType = GetCurrentWeekType();
            var thursdaySlots = new[] { 13, 14, 15, 16 };

            var schedules = await _context.Schedule
                .Include(s => s.Group)
                .Include(s => s.GroupDiscipline)
                    .ThenInclude(gd => gd.Discipline)
                .Include(s => s.Teacher)
                .Include(s => s.Classroom)
                .Include(s => s.TimeSlot)
                .Where(s => s.TeacherId == teacherId &&
                           thursdaySlots.Contains(s.TimeSlotId) &&
                           (s.WeekType == currentWeekType || s.WeekType == "Обе"))
                .OrderBy(s => s.TimeSlot.SlotNumber)
                .Select(s => new ScheduleDto
                {
                    ScheduleId = s.ScheduleId,
                    GroupId = s.GroupId,
                    GroupName = s.Group != null ? s.Group.GroupName : "",
                    DisciplineName = s.GroupDiscipline != null && s.GroupDiscipline.Discipline != null
                        ? s.GroupDiscipline.Discipline.DisciplineName : "",
                    TeacherId = s.TeacherId,
                    TeacherName = s.Teacher != null ? s.Teacher.FullName : "",
                    ClassroomNumber = s.Classroom != null ? s.Classroom.RoomNumber : "",
                    LessonType = s.LessonType,
                    WeekType = s.WeekType,
                    Status = s.Status,
                    SlotNumber = s.TimeSlot != null ? s.TimeSlot.SlotNumber : 0,
                    StartTime = s.TimeSlot != null ? s.TimeSlot.StartTime.ToString(@"hh\:mm") : "",
                    EndTime = s.TimeSlot != null ? s.TimeSlot.EndTime.ToString(@"hh\:mm") : ""
                })
                .ToListAsync();

            return Ok(schedules);
        }

        // ========== ЗАЯВКИ НА ПЕРЕНОС ==========

        // Преподаватель отправляет запрос на перенос
        [HttpPost("request-move")]
        [Authorize(Roles = "Преподаватель")]
        public async Task<IActionResult> RequestMove([FromBody] RequestMoveDto request)
        {
            var userId = GetCurrentUserId();

            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
            if (teacher == null)
                return BadRequest(new { message = "Преподаватель не найден" });

            var schedule = await _context.Schedule.FindAsync(request.ScheduleId);
            if (schedule == null)
                return BadRequest(new { message = "Занятие не найдено" });

            if (schedule.TeacherId != teacher.TeacherId)
                return BadRequest(new { message = "Вы не можете переносить это занятие" });

            var timeSlot = await _context.TimeSlots.FindAsync(schedule.TimeSlotId);
            var classroom = await _context.Classrooms.FindAsync(schedule.ClassroomId);

            var oldValue = $"{timeSlot?.DayOfWeek} {timeSlot?.SlotNumber} пара, ауд. {classroom?.RoomNumber}";

            var log = new ScheduleChangeLog
            {
                ScheduleId = request.ScheduleId,
                UserId = userId,
                ChangeType = "Запрос на перенос",
                OldValue = oldValue,
                NewValue = "Ожидает рассмотрения",
                ChangeDate = DateTime.UtcNow,
                Reason = request.Reason
            };

            _context.ScheduleChangeLog.Add(log);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Запрос отправлен" });
        }

        // Получить запросы для диспетчера
        [HttpGet("dispatcher/requests")]
        [Authorize(Roles = "Диспетчер,Администратор")]
        public async Task<IActionResult> GetDispatcherRequests()
        {
            var requests = await _context.ScheduleChangeLog
                .Include(l => l.User)
                .Include(l => l.Schedule)
                    .ThenInclude(s => s.GroupDiscipline)
                        .ThenInclude(gd => gd.Discipline)
                .Where(l => l.ChangeType == "Запрос на перенос" && l.NewValue == "Ожидает рассмотрения")
                .OrderByDescending(l => l.ChangeDate)
                .Select(l => new ScheduleChangeLogDto
                {
                    ChangeId = l.ChangeId,
                    ScheduleId = l.ScheduleId,
                    UserId = l.UserId,
                    UserName = l.User != null ? l.User.FullName : "Неизвестный",
                    ChangeType = l.ChangeType,
                    OldValue = l.OldValue,
                    NewValue = l.NewValue,
                    ChangeDate = l.ChangeDate,
                    Reason = l.Reason,
                    DisciplineName = l.Schedule != null && l.Schedule.GroupDiscipline != null && l.Schedule.GroupDiscipline.Discipline != null
                        ? l.Schedule.GroupDiscipline.Discipline.DisciplineName : null
                })
                .ToListAsync();

            return Ok(requests);
        }

        // Получить свои запросы для преподавателя
        [HttpGet("teacher/my-requests")]
        [Authorize(Roles = "Преподаватель")]
        public async Task<IActionResult> GetMyRequests()
        {
            var userId = GetCurrentUserId();

            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
            if (teacher == null)
                return Ok(new List<ScheduleChangeLogDto>());

            var myScheduleIds = await _context.Schedule
                .Where(s => s.TeacherId == teacher.TeacherId)
                .Select(s => s.ScheduleId)
                .ToListAsync();

            var requests = await _context.ScheduleChangeLog
                .Include(l => l.User)
                .Include(l => l.Schedule)
                    .ThenInclude(s => s.GroupDiscipline)
                        .ThenInclude(gd => gd.Discipline)
                .Where(l => l.ChangeType == "Запрос на перенос" && myScheduleIds.Contains(l.ScheduleId))
                .OrderByDescending(l => l.ChangeDate)
                .Select(l => new ScheduleChangeLogDto
                {
                    ChangeId = l.ChangeId,
                    ScheduleId = l.ScheduleId,
                    UserId = l.UserId,
                    UserName = l.User != null ? l.User.FullName : "Неизвестный",
                    ChangeType = l.ChangeType,
                    OldValue = l.OldValue,
                    NewValue = l.NewValue,
                    ChangeDate = l.ChangeDate,
                    Reason = l.Reason,
                    DisciplineName = l.Schedule != null && l.Schedule.GroupDiscipline != null && l.Schedule.GroupDiscipline.Discipline != null
                        ? l.Schedule.GroupDiscipline.Discipline.DisciplineName : null
                })
                .ToListAsync();

            return Ok(requests);
        }

        // Одобрить запрос
        [HttpPost("dispatcher/requests/{changeId}/approve")]
        [Authorize(Roles = "Диспетчер,Администратор")]
        public async Task<IActionResult> ApproveRequest(int changeId, [FromBody] ApproveRejectDto dto)
        {
            var log = await _context.ScheduleChangeLog.FindAsync(changeId);

            if (log == null)
                return NotFound(new { message = "Запрос не найден" });

            if (log.NewValue != "Ожидает рассмотрения")
                return BadRequest(new { message = "Запрос уже обработан" });

            log.NewValue = "Одобрено: " + (dto.Comment ?? "Перенос разрешён");

            await _context.SaveChangesAsync();

            return Ok(new { message = "Запрос одобрен" });
        }

        // Отклонить запрос
        [HttpPost("dispatcher/requests/{changeId}/reject")]
        [Authorize(Roles = "Диспетчер,Администратор")]
        public async Task<IActionResult> RejectRequest(int changeId, [FromBody] ApproveRejectDto dto)
        {
            var log = await _context.ScheduleChangeLog.FindAsync(changeId);

            if (log == null)
                return NotFound(new { message = "Запрос не найден" });

            if (log.NewValue != "Ожидает рассмотрения")
                return BadRequest(new { message = "Запрос уже обработан" });

            log.NewValue = "Отклонено: " + (dto.Reason ?? dto.Comment ?? "Причина не указана");

            await _context.SaveChangesAsync();

            return Ok(new { message = "Запрос отклонён" });
        }

        private string GetCurrentWeekType()
        {
            var startDate = new DateTime(2025, 9, 1);
            while (startDate.DayOfWeek != DayOfWeek.Monday)
                startDate = startDate.AddDays(-1);

            var today = DateTime.Now;
            if (today < startDate) return "Нечётная";

            var weeks = (int)((today - startDate).TotalDays / 7);
            return weeks % 2 == 0 ? "Чётная" : "Нечётная";
        }
    }

    public class RequestMoveDto
    {
        public int ScheduleId { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class ApproveRejectDto
    {
        public string? Comment { get; set; }
        public string? Reason { get; set; }
    }
}