using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchedulePlanner.BD.Context;
using SchedulePlanner.BD.Entities;
using SchedulePlanner.Shared.DTOs;
using System.Security.Claims;

namespace SchedulePlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Администратор")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    // ========== ПОЛЬЗОВАТЕЛИ ==========

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Users
            .Select(u => new UserDto
            {
                UserId = u.UserId,
                Username = u.Username,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                Role = u.Role,
                GroupId = u.GroupId,
                IsActive = u.IsActive
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] UserDto dto)
    {
        var user = new User
        {
            Username = dto.Username,
            Password = dto.Password ?? "123456",
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            Role = dto.Role,
            GroupId = dto.GroupId,
            IsActive = true,
            RegistrationDate = DateTime.Now
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(user);
    }

    [HttpPut("users/{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UserDto dto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.FullName = dto.FullName;
        user.Email = dto.Email;
        user.Phone = dto.Phone;
        user.Role = dto.Role;
        user.GroupId = dto.GroupId;
        user.IsActive = dto.IsActive;

        if (!string.IsNullOrEmpty(dto.Password))
            user.Password = dto.Password;

        await _context.SaveChangesAsync();
        return Ok(user);
    }

    [HttpDelete("users/{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.IsActive = false;
        await _context.SaveChangesAsync();

        return Ok();
    }

    // ========== ГРУППЫ ==========

    [HttpGet("groups")]
    public async Task<IActionResult> GetGroups()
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

    [HttpPost("groups")]
    public async Task<IActionResult> CreateGroup([FromBody] GroupDto dto)
    {
        var group = new Group
        {
            GroupName = dto.GroupName,
            Course = dto.Course,
            Specialization = dto.Specialization,
            StudentCount = dto.StudentCount ?? 0,
            CuratorId = dto.CuratorId
        };

        _context.Groups.Add(group);
        await _context.SaveChangesAsync();

        return Ok(group);
    }

    [HttpPut("groups/{id}")]
    public async Task<IActionResult> UpdateGroup(int id, [FromBody] GroupDto dto)
    {
        var group = await _context.Groups.FindAsync(id);
        if (group == null) return NotFound();

        group.GroupName = dto.GroupName;
        group.Course = dto.Course;
        group.Specialization = dto.Specialization;
        group.StudentCount = dto.StudentCount ?? 0;
        group.CuratorId = dto.CuratorId;

        await _context.SaveChangesAsync();
        return Ok(group);
    }

    [HttpDelete("groups/{id}")]
    public async Task<IActionResult> DeleteGroup(int id)
    {
        var group = await _context.Groups.FindAsync(id);
        if (group == null) return NotFound();

        _context.Groups.Remove(group);
        await _context.SaveChangesAsync();

        return Ok();
    }

    // ========== ПРЕПОДАВАТЕЛИ ==========

    [HttpGet("teachers")]
    public async Task<IActionResult> GetTeachers()
    {
        var teachers = await (from t in _context.Teachers
                              join d in _context.Departments on t.DepartmentId equals d.DepartmentId into tDep
                              from d in tDep.DefaultIfEmpty()
                              select new TeacherDto
                              {
                                  TeacherId = t.TeacherId,
                                  UserId = t.UserId,
                                  FullName = t.FullName,
                                  DepartmentId = t.DepartmentId,
                                  DepartmentName = d != null ? d.DepartmentName : "",
                                  AcademicDegree = t.AcademicDegree,
                                  Position = t.Position,
                                  Phone = t.Phone,
                                  Email = t.Email,
                                  MaxWeeklyHours = t.MaxWeeklyHours
                              }).ToListAsync();

        return Ok(teachers);
    }

    [HttpPost("teachers")]
    public async Task<IActionResult> CreateTeacher([FromBody] TeacherDto dto)
    {
        var teacher = new Teacher
        {
            UserId = dto.UserId,
            FullName = dto.FullName,
            DepartmentId = dto.DepartmentId,
            AcademicDegree = dto.AcademicDegree,
            Position = dto.Position,
            Phone = dto.Phone,
            Email = dto.Email,
            MaxWeeklyHours = dto.MaxWeeklyHours
        };

        _context.Teachers.Add(teacher);
        await _context.SaveChangesAsync();

        return Ok(teacher);
    }

    [HttpPut("teachers/{id}")]
    public async Task<IActionResult> UpdateTeacher(int id, [FromBody] TeacherDto dto)
    {
        var teacher = await _context.Teachers.FindAsync(id);
        if (teacher == null) return NotFound();

        teacher.FullName = dto.FullName;
        teacher.DepartmentId = dto.DepartmentId;
        teacher.AcademicDegree = dto.AcademicDegree;
        teacher.Position = dto.Position;
        teacher.Phone = dto.Phone;
        teacher.Email = dto.Email;
        teacher.MaxWeeklyHours = dto.MaxWeeklyHours;

        await _context.SaveChangesAsync();
        return Ok(teacher);
    }

    [HttpDelete("teachers/{id}")]
    public async Task<IActionResult> DeleteTeacher(int id)
    {
        var teacher = await _context.Teachers.FindAsync(id);
        if (teacher == null) return NotFound();

        _context.Teachers.Remove(teacher);
        await _context.SaveChangesAsync();

        return Ok();
    }

    // ========== ДИСПЕТЧЕРЫ ==========

    [HttpGet("dispatchers")]
    public async Task<IActionResult> GetDispatchers()
    {
        var dispatchers = await _context.Users
            .Where(u => u.Role == "Диспетчер")
            .Select(u => new UserDto
            {
                UserId = u.UserId,
                Username = u.Username,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                Role = u.Role,
                IsActive = u.IsActive
            })
            .ToListAsync();

        return Ok(dispatchers);
    }

    // ========== СТАТИСТИКА ==========

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var stats = new
        {
            UsersCount = await _context.Users.CountAsync(),
            GroupsCount = await _context.Groups.CountAsync(),
            TeachersCount = await _context.Teachers.CountAsync(),
            DispatchersCount = await _context.Users.CountAsync(u => u.Role == "Диспетчер"),
            StudentsCount = await _context.Users.CountAsync(u => u.Role == "Студент"),
            DisciplinesCount = await _context.Disciplines.CountAsync()
        };

        return Ok(stats);
    }

    // ========== КАФЕДРЫ ==========

    [HttpGet("departments")]
    public async Task<IActionResult> GetDepartments()
    {
        var departments = await _context.Departments
            .Select(d => new DepartmentDto
            {
                DepartmentId = d.DepartmentId,
                DepartmentName = d.DepartmentName,
                Description = d.Description,
                HeadOfDepartment = d.HeadOfDepartment
            })
            .ToListAsync();

        return Ok(departments);
    }

    [HttpPost("departments")]
    public async Task<IActionResult> CreateDepartment([FromBody] DepartmentDto dto)
    {
        var department = new Department
        {
            DepartmentName = dto.DepartmentName,
            Description = dto.Description,
            HeadOfDepartment = dto.HeadOfDepartment
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        return Ok(department);
    }

    [HttpPut("departments/{id}")]
    public async Task<IActionResult> UpdateDepartment(int id, [FromBody] DepartmentDto dto)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null) return NotFound();

        department.DepartmentName = dto.DepartmentName;
        department.Description = dto.Description;
        department.HeadOfDepartment = dto.HeadOfDepartment;

        await _context.SaveChangesAsync();
        return Ok(department);
    }

    [HttpDelete("departments/{id}")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null) return NotFound();

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        return Ok();
    }

    // ========== АУДИТОРИИ ==========

    [HttpGet("classrooms")]
    public async Task<IActionResult> GetClassrooms()
    {
        var classrooms = await _context.Classrooms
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

        return Ok(classrooms);
    }

    [HttpPost("classrooms")]
    public async Task<IActionResult> CreateClassroom([FromBody] ClassroomDto dto)
    {
        var classroom = new Classroom
        {
            RoomNumber = dto.RoomNumber,
            Building = dto.Building,
            Capacity = dto.Capacity,
            RoomType = dto.RoomType,
            HasProjector = dto.HasProjector,
            HasComputer = dto.HasComputer
        };

        _context.Classrooms.Add(classroom);
        await _context.SaveChangesAsync();

        return Ok(classroom);
    }

    [HttpPut("classrooms/{id}")]
    public async Task<IActionResult> UpdateClassroom(int id, [FromBody] ClassroomDto dto)
    {
        var classroom = await _context.Classrooms.FindAsync(id);
        if (classroom == null) return NotFound();

        classroom.RoomNumber = dto.RoomNumber;
        classroom.Building = dto.Building;
        classroom.Capacity = dto.Capacity;
        classroom.RoomType = dto.RoomType;
        classroom.HasProjector = dto.HasProjector;
        classroom.HasComputer = dto.HasComputer;

        await _context.SaveChangesAsync();
        return Ok(classroom);
    }

    [HttpDelete("classrooms/{id}")]
    public async Task<IActionResult> DeleteClassroom(int id)
    {
        var classroom = await _context.Classrooms.FindAsync(id);
        if (classroom == null) return NotFound();

        _context.Classrooms.Remove(classroom);
        await _context.SaveChangesAsync();

        return Ok();
    }

    // ========== ДИСЦИПЛИНЫ ==========

    [HttpGet("disciplines")]
    public async Task<IActionResult> GetDisciplines()
    {
        var disciplines = await _context.Disciplines
            .Include(d => d.Department)
            .Select(d => new DisciplineDto
            {
                DisciplineId = d.DisciplineId,
                DisciplineCode = d.DisciplineCode,
                DisciplineName = d.DisciplineName,
                DepartmentId = d.DepartmentId,
                DepartmentName = d.Department != null ? d.Department.DepartmentName : "",
                TotalHours = d.TotalHours,
                LectureHours = d.LectureHours,
                PracticalHours = d.PracticalHours,
                LabHours = d.LabHours,
                ControlForm = d.ControlForm,
                Semester = d.Semester
            })
            .ToListAsync();

        return Ok(disciplines);
    }

    [HttpPost("disciplines")]
    public async Task<IActionResult> CreateDiscipline([FromBody] DisciplineDto dto)
    {
        var discipline = new Discipline
        {
            DisciplineCode = dto.DisciplineCode,
            DisciplineName = dto.DisciplineName,
            DepartmentId = dto.DepartmentId,
            TotalHours = dto.TotalHours,
            LectureHours = dto.LectureHours,
            PracticalHours = dto.PracticalHours,
            LabHours = dto.LabHours,
            ControlForm = dto.ControlForm,
            Semester = dto.Semester
        };

        _context.Disciplines.Add(discipline);
        await _context.SaveChangesAsync();

        return Ok(discipline);
    }

    [HttpPut("disciplines/{id}")]
    public async Task<IActionResult> UpdateDiscipline(int id, [FromBody] DisciplineDto dto)
    {
        var discipline = await _context.Disciplines.FindAsync(id);
        if (discipline == null) return NotFound();

        discipline.DisciplineCode = dto.DisciplineCode;
        discipline.DisciplineName = dto.DisciplineName;
        discipline.DepartmentId = dto.DepartmentId;
        discipline.TotalHours = dto.TotalHours;
        discipline.LectureHours = dto.LectureHours;
        discipline.PracticalHours = dto.PracticalHours;
        discipline.LabHours = dto.LabHours;
        discipline.ControlForm = dto.ControlForm;
        discipline.Semester = dto.Semester;

        await _context.SaveChangesAsync();
        return Ok(discipline);
    }

    [HttpDelete("disciplines/{id}")]
    public async Task<IActionResult> DeleteDiscipline(int id)
    {
        var discipline = await _context.Disciplines.FindAsync(id);
        if (discipline == null) return NotFound();

        _context.Disciplines.Remove(discipline);
        await _context.SaveChangesAsync();

        return Ok();
    }

    // ========== ВРЕМЕННЫЕ СЛОТЫ ==========

    [HttpGet("timeslots")]
    public async Task<IActionResult> GetTimeSlots()
    {
        var timeSlots = await _context.TimeSlots
            .OrderBy(t => t.DayOfWeek)
            .ThenBy(t => t.SlotNumber)
            .ToListAsync();

        var result = timeSlots.Select(t => new TimeSlotDto
        {
            TimeSlotId = t.TimeSlotId,
            SlotNumber = t.SlotNumber,
            StartTime = t.StartTime.ToString(@"hh\:mm"),
            EndTime = t.EndTime.ToString(@"hh\:mm"),
            DayOfWeek = t.DayOfWeek
        }).ToList();

        return Ok(result);
    }

    [HttpPost("timeslots")]
    public async Task<IActionResult> CreateTimeSlot([FromBody] TimeSlotDto dto)
    {
        var timeSlot = new TimeSlot
        {
            SlotNumber = dto.SlotNumber,
            StartTime = TimeSpan.Parse(dto.StartTime),
            EndTime = TimeSpan.Parse(dto.EndTime),
            DayOfWeek = dto.DayOfWeek
        };

        _context.TimeSlots.Add(timeSlot);
        await _context.SaveChangesAsync();

        return Ok(timeSlot);
    }

    [HttpPut("timeslots/{id}")]
    public async Task<IActionResult> UpdateTimeSlot(int id, [FromBody] TimeSlotDto dto)
    {
        var timeSlot = await _context.TimeSlots.FindAsync(id);
        if (timeSlot == null) return NotFound();

        timeSlot.SlotNumber = dto.SlotNumber;
        timeSlot.StartTime = TimeSpan.Parse(dto.StartTime);
        timeSlot.EndTime = TimeSpan.Parse(dto.EndTime);
        timeSlot.DayOfWeek = dto.DayOfWeek;

        await _context.SaveChangesAsync();
        return Ok(timeSlot);
    }

    [HttpDelete("timeslots/{id}")]
    public async Task<IActionResult> DeleteTimeSlot(int id)
    {
        var timeSlot = await _context.TimeSlots.FindAsync(id);
        if (timeSlot == null) return NotFound();

        _context.TimeSlots.Remove(timeSlot);
        await _context.SaveChangesAsync();

        return Ok();
    }

    // ========== ЛОГИ ИЗМЕНЕНИЙ ==========

    [HttpGet("logs")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> GetLogs(
        [FromQuery] int? scheduleId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        var logsQuery = _context.ScheduleChangeLog
            .Include(l => l.User)
            .AsQueryable();

        if (scheduleId.HasValue)
            logsQuery = logsQuery.Where(l => l.ScheduleId == scheduleId.Value);

        if (from.HasValue)
            logsQuery = logsQuery.Where(l => l.ChangeDate >= from.Value);

        if (to.HasValue)
            logsQuery = logsQuery.Where(l => l.ChangeDate <= to.Value);

        var logs = await (
            from l in logsQuery
            join s in _context.Schedule on l.ScheduleId equals s.ScheduleId into ls
            from s in ls.DefaultIfEmpty()
            join gd in _context.GroupDisciplines on (s != null ? s.GroupDisciplineId : 0) equals gd.GroupDisciplineId into sgd
            from gd in sgd.DefaultIfEmpty()
            join d in _context.Disciplines on (gd != null ? gd.DisciplineId : 0) equals d.DisciplineId into gdd
            from d in gdd.DefaultIfEmpty()
            orderby l.ChangeDate descending
            select new ScheduleChangeLogDto
            {
                ChangeId = l.ChangeId,
                ScheduleId = l.ScheduleId,
                UserId = l.UserId,
                UserName = l.User != null ? l.User.FullName : "",
                ChangeType = l.ChangeType,
                OldValue = l.OldValue,
                NewValue = l.NewValue,
                ChangeDate = l.ChangeDate,
                Reason = l.Reason,
                DisciplineName = d != null ? d.DisciplineName : "Занятие"
            }
        ).ToListAsync();

        return Ok(logs);
    }

    [HttpGet("logs/stats")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> GetLogStats()
    {
        var stats = new
        {
            TotalChanges = await _context.ScheduleChangeLog.CountAsync(),
            ChangesByType = await _context.ScheduleChangeLog
                .GroupBy(l => l.ChangeType)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToListAsync(),
            LastWeekChanges = await _context.ScheduleChangeLog
                .CountAsync(l => l.ChangeDate >= DateTime.Now.AddDays(-7))
        };

        return Ok(stats);
    }

    // ========== ВАЖНЫЕ ДАТЫ ==========

    [HttpGet("importantdates")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> GetImportantDates()
    {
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

        return Ok(dates);
    }

    [HttpPost("importantdates")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> CreateImportantDate([FromBody] ImportantDateDto dto)
    {
        try
        {
            var entity = new ImportantDate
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

    [HttpPut("importantdates/{id}")]
    [Authorize(Roles = "Администратор,Диспетчер")]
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

            await _context.SaveChangesAsync();
            return Ok(dto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpDelete("importantdates/{id}")]
    [Authorize(Roles = "Администратор,Диспетчер")]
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

    // ========== РАСПИСАНИЕ ==========

    [HttpGet("schedule")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> GetSchedule(
        [FromQuery] int? groupId = null,
        [FromQuery] string? weekType = null)
    {
        try
        {
            var query = _context.Schedule.AsQueryable();

            if (groupId.HasValue)
                query = query.Where(s => s.GroupId == groupId.Value);

            var schedules = await query.ToListAsync();

            var result = new List<ScheduleDto>();

            foreach (var s in schedules)
            {
                var group = await _context.Groups.FindAsync(s.GroupId);
                var teacher = await _context.Teachers.FindAsync(s.TeacherId);
                var classroom = await _context.Classrooms.FindAsync(s.ClassroomId);
                var timeSlot = await _context.TimeSlots.FindAsync(s.TimeSlotId);
                var groupDiscipline = await _context.GroupDisciplines.FindAsync(s.GroupDisciplineId);
                var discipline = groupDiscipline != null
                    ? await _context.Disciplines.FindAsync(groupDiscipline.DisciplineId)
                    : null;

                if (!string.IsNullOrEmpty(weekType) && weekType != "Обе"
                    && s.WeekType != weekType && s.WeekType != "Обе")
                    continue;

                result.Add(new ScheduleDto
                {
                    ScheduleId = s.ScheduleId,
                    GroupId = s.GroupId,
                    GroupName = group?.GroupName ?? "",
                    GroupDisciplineId = s.GroupDisciplineId,
                    DisciplineName = discipline?.DisciplineName ?? "",
                    TeacherId = s.TeacherId,
                    TeacherName = teacher?.FullName ?? "",
                    ClassroomId = s.ClassroomId,
                    ClassroomNumber = classroom?.RoomNumber ?? "",
                    TimeSlotId = s.TimeSlotId,
                    TimeSlotDisplay = timeSlot != null
                        ? $"{timeSlot.DayOfWeek} {timeSlot.SlotNumber} пара ({timeSlot.StartTime}-{timeSlot.EndTime})"
                        : "",
                    LessonType = s.LessonType,
                    WeekType = s.WeekType,
                    Status = s.Status,
                    CreatedAt = s.CreatedAt,
                    CreatedBy = s.CreatedBy
                });
            }

            return Ok(result.OrderBy(s => s.TimeSlotDisplay));
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("schedule/check-conflict")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> CheckConflict([FromBody] CreateScheduleDto dto)
    {
        var hasConflict = await _context.Schedule
            .AnyAsync(s => s.TimeSlotId == dto.TimeSlotId &&
                           s.WeekType == dto.WeekType &&
                           (s.TeacherId == dto.TeacherId
                            || s.ClassroomId == dto.ClassroomId
                            || s.GroupId == dto.GroupId));

        if (hasConflict)
            return Ok(new ScheduleConflictDto
            {
                HasConflict = true,
                ConflictMessage = "Обнаружен конфликт! Преподаватель, аудитория или группа уже заняты в это время."
            });

        return Ok(new ScheduleConflictDto { HasConflict = false });
    }

    [HttpPost("schedule")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> CreateSchedule([FromBody] CreateScheduleDto dto)
    {
        var schedule = new Schedule
        {
            GroupId = dto.GroupId,
            GroupDisciplineId = dto.GroupDisciplineId,
            TeacherId = dto.TeacherId,
            ClassroomId = dto.ClassroomId,
            TimeSlotId = dto.TimeSlotId,
            LessonType = dto.LessonType,
            WeekType = dto.WeekType,
            Status = "Запланировано",
            CreatedAt = DateTime.Now,
            CreatedBy = GetUserId()
        };

        _context.Schedule.Add(schedule);
        await _context.SaveChangesAsync();

        var log = new ScheduleChangeLog
        {
            ScheduleId = schedule.ScheduleId,
            UserId = GetUserId(),
            ChangeType = "Создание",
            NewValue = $"Добавлено занятие для группы {dto.GroupId}",
            ChangeDate = DateTime.Now,
            Reason = "Создание занятия"
        };
        _context.ScheduleChangeLog.Add(log);
        await _context.SaveChangesAsync();

        return Ok(schedule);
    }

    [HttpPut("schedule/{id}")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> UpdateSchedule(int id, [FromBody] UpdateScheduleRequest request)
    {
        var schedule = await _context.Schedule.FindAsync(id);
        if (schedule == null) return NotFound();

        var oldValue = $"Группа:{schedule.GroupId}, Преп:{schedule.TeacherId}, Ауд:{schedule.ClassroomId}";

        schedule.GroupDisciplineId = request.GroupDisciplineId;
        schedule.TeacherId = request.TeacherId;
        schedule.ClassroomId = request.ClassroomId;
        schedule.TimeSlotId = request.TimeSlotId;
        schedule.LessonType = request.LessonType;
        schedule.WeekType = request.WeekType;

        await _context.SaveChangesAsync();

        var log = new ScheduleChangeLog
        {
            ScheduleId = id,
            UserId = GetUserId(),
            ChangeType = "Редактирование",
            OldValue = oldValue,
            NewValue = $"Группа:{schedule.GroupId}, Преп:{schedule.TeacherId}, Ауд:{schedule.ClassroomId}",
            ChangeDate = DateTime.Now,
            Reason = request.Reason ?? "Редактирование занятия"
        };
        _context.ScheduleChangeLog.Add(log);
        await _context.SaveChangesAsync();

        return Ok(schedule);
    }

    [HttpDelete("schedule/{id}")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> DeleteSchedule(int id, [FromQuery] string? reason)
    {
        var schedule = await _context.Schedule.FindAsync(id);
        if (schedule == null) return NotFound();

        var log = new ScheduleChangeLog
        {
            ScheduleId = id,
            UserId = GetUserId(),
            ChangeType = "Отмена",
            OldValue = $"Занятие для группы {schedule.GroupId}",
            ChangeDate = DateTime.Now,
            Reason = reason ?? "Не указана"
        };
        _context.ScheduleChangeLog.Add(log);

        _context.Schedule.Remove(schedule);
        await _context.SaveChangesAsync();

        return Ok();
    }

    // ========== АКАДЕМИЧЕСКИЙ КАЛЕНДАРЬ ==========

    [HttpGet("academic-calendar")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> GetAcademicCalendar([FromQuery] int? year = null)
    {
        try
        {
            var query = _context.AcademicCalendars.AsQueryable();

            if (year.HasValue)
                query = query.Where(c => c.StartDate.Year == year.Value || c.EndDate.Year == year.Value);

            var calendar = await query
                .OrderBy(c => c.StartDate)
                .Select(c => new AcademicCalendarDto
                {
                    CalendarId = c.CalendarId,
                    WeekNumber = c.WeekNumber,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    WeekType = c.WeekType,
                    IsHoliday = c.IsHoliday,
                    Notes = c.Notes
                })
                .ToListAsync();

            return Ok(calendar);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("academic-calendar/years")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> GetAcademicCalendarYears()
    {
        var years = await _context.AcademicCalendars
            .Select(c => c.StartDate.Year)
            .Distinct()
            .OrderBy(y => y)
            .ToListAsync();

        if (!years.Any())
            years = new List<int> { DateTime.Now.Year, DateTime.Now.Year + 1 };

        return Ok(years);
    }

    [HttpPost("academic-calendar")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> CreateAcademicWeek([FromBody] AcademicCalendarDto dto)
    {
        var week = new AcademicCalendar
        {
            WeekNumber = dto.WeekNumber,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            WeekType = dto.WeekType,
            IsHoliday = dto.IsHoliday,
            Notes = dto.Notes
        };

        _context.AcademicCalendars.Add(week);
        await _context.SaveChangesAsync();

        var log = new ScheduleChangeLog
        {
            ScheduleId = 0,
            UserId = GetUserId(),
            ChangeType = "Создание",
            NewValue = $"Добавлена неделя {dto.WeekNumber} ({dto.StartDate:dd.MM.yyyy} - {dto.EndDate:dd.MM.yyyy})",
            ChangeDate = DateTime.Now,
            Reason = "Добавление в академический календарь"
        };
        _context.ScheduleChangeLog.Add(log);
        await _context.SaveChangesAsync();

        return Ok(week);
    }

    [HttpPut("academic-calendar/{id}")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> UpdateAcademicWeek(int id, [FromBody] AcademicCalendarDto dto)
    {
        var week = await _context.AcademicCalendars.FindAsync(id);
        if (week == null) return NotFound();

        var oldValue = $"Неделя {week.WeekNumber}: {week.StartDate:dd.MM.yyyy} - {week.EndDate:dd.MM.yyyy}, {week.WeekType}, Каникулы: {week.IsHoliday}";

        week.WeekNumber = dto.WeekNumber;
        week.StartDate = dto.StartDate;
        week.EndDate = dto.EndDate;
        week.WeekType = dto.WeekType;
        week.IsHoliday = dto.IsHoliday;
        week.Notes = dto.Notes;

        await _context.SaveChangesAsync();

        var log = new ScheduleChangeLog
        {
            ScheduleId = 0,
            UserId = GetUserId(),
            ChangeType = "Редактирование",
            OldValue = oldValue,
            NewValue = $"Неделя {week.WeekNumber}: {week.StartDate:dd.MM.yyyy} - {week.EndDate:dd.MM.yyyy}, {week.WeekType}, Каникулы: {week.IsHoliday}",
            ChangeDate = DateTime.Now,
            Reason = "Редактирование академического календаря"
        };
        _context.ScheduleChangeLog.Add(log);
        await _context.SaveChangesAsync();

        return Ok(week);
    }

    [HttpDelete("academic-calendar/{id}")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> DeleteAcademicWeek(int id)
    {
        var week = await _context.AcademicCalendars.FindAsync(id);
        if (week == null) return NotFound();

        var log = new ScheduleChangeLog
        {
            ScheduleId = 0,
            UserId = GetUserId(),
            ChangeType = "Отмена",
            OldValue = $"Неделя {week.WeekNumber}: {week.StartDate:dd.MM.yyyy} - {week.EndDate:dd.MM.yyyy}",
            ChangeDate = DateTime.Now,
            Reason = "Удаление из академического календаря"
        };
        _context.ScheduleChangeLog.Add(log);

        _context.AcademicCalendars.Remove(week);
        await _context.SaveChangesAsync();

        return Ok();
    }

    // ========== ДОПОЛНИТЕЛЬНЫЕ МЕТОДЫ ДЛЯ РАСПИСАНИЯ ==========

    [HttpGet("schedule/groups")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> GetScheduleGroups()
    {
        var groups = await _context.Groups
            .Select(g => new { g.GroupId, g.GroupName, g.Course })
            .ToListAsync();

        return Ok(groups);
    }

    [HttpGet("schedule/disciplines/{groupId}")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> GetGroupDisciplines(int groupId)
    {
        var disciplines = await _context.GroupDisciplines
            .Where(gd => gd.GroupId == groupId)
            .Select(gd => new { gd.GroupDisciplineId, gd.DisciplineId })
            .ToListAsync();

        var result = new List<object>();
        foreach (var item in disciplines)
        {
            var discipline = await _context.Disciplines.FindAsync(item.DisciplineId);
            result.Add(new { item.GroupDisciplineId, DisciplineName = discipline?.DisciplineName ?? "" });
        }

        return Ok(result);
    }

    [HttpGet("schedule/teachers")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> GetTeachersForSchedule()
    {
        var teachers = await _context.Teachers
            .Select(t => new { t.TeacherId, t.FullName })
            .ToListAsync();
        return Ok(teachers);
    }

    [HttpGet("schedule/classrooms")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> GetClassroomsForSchedule()
    {
        var classrooms = await _context.Classrooms
            .Select(c => new { c.ClassroomId, c.RoomNumber })
            .ToListAsync();
        return Ok(classrooms);
    }

    [HttpGet("schedule/timeslots")]
    [Authorize(Roles = "Администратор,Диспетчер")]
    public async Task<IActionResult> GetTimeSlotsForSchedule()
    {
        var timeSlots = await _context.TimeSlots
            .OrderBy(t => t.DayOfWeek)
            .ThenBy(t => t.SlotNumber)
            .ToListAsync();

        var result = timeSlots.Select(t => new
        {
            t.TimeSlotId,
            Display = $"{t.DayOfWeek} {t.SlotNumber} пара ({t.StartTime}-{t.EndTime})"
        }).ToList();

        return Ok(result);
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            return userId;

        var defaultAdmin = _context.Users.FirstOrDefault(u => u.Role == "Администратор");
        return defaultAdmin?.UserId ?? 1;
    }
}

// КЛАСС ДЛЯ ОБНОВЛЕНИЯ РАСПИСАНИЯ
public class UpdateScheduleRequest
{
    public int GroupDisciplineId { get; set; }
    public int TeacherId { get; set; }
    public int ClassroomId { get; set; }
    public int TimeSlotId { get; set; }
    public string LessonType { get; set; } = string.Empty;
    public string WeekType { get; set; } = string.Empty;
    public string? Reason { get; set; }
}