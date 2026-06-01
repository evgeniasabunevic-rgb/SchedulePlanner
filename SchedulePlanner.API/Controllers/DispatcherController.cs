using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchedulePlanner.BD.Context;
using SchedulePlanner.Shared.DTOs;
using System.Security.Claims;

namespace SchedulePlanner.API.Controllers;

[ApiController]
[Route("api/dispatcher")]
[Authorize(Roles = "Диспетчер,Администратор")]
public class DispatcherController : ControllerBase
{
    private readonly AppDbContext _context;

    public DispatcherController(AppDbContext context)
    {
        _context = context;
    }

    // Получить все запросы на перенос для диспетчера
    [HttpGet("requests")]
    public async Task<IActionResult> GetRequests()
    {
        try
        {
            var logs = await (
                from l in _context.ScheduleChangeLog
                    .Include(l => l.User)
                    .Where(l => l.ChangeType == "Запрос на перенос")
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
                    UserName = l.User != null ? l.User.FullName : "Неизвестен",
                    ChangeType = l.ChangeType,
                    OldValue = l.OldValue,
                    NewValue = l.NewValue,
                    ChangeDate = l.ChangeDate,
                    Reason = l.Reason,
                    DisciplineName = d != null ? d.DisciplineName : (l.OldValue ?? "Занятие")
                }
            ).ToListAsync();

            return Ok(logs);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    // Одобрить запрос на перенос
    [HttpPost("requests/{changeId}/approve")]
    public async Task<IActionResult> ApproveRequest(int changeId, [FromBody] ProcessRequestDto dto)
    {
        try
        {
            var log = await _context.ScheduleChangeLog.FindAsync(changeId);
            if (log == null) return NotFound(new { message = "Заявка не найдена" });

            // Записываем результат в NewValue (статус обработки)
            log.NewValue = $"Одобрено: {dto.Comment ?? "Без комментария"}";
            await _context.SaveChangesAsync();

            return Ok(new { message = "Заявка одобрена" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    // Отклонить запрос на перенос
    [HttpPost("requests/{changeId}/reject")]
    public async Task<IActionResult> RejectRequest(int changeId, [FromBody] ProcessRequestDto dto)
    {
        try
        {
            var log = await _context.ScheduleChangeLog.FindAsync(changeId);
            if (log == null) return NotFound(new { message = "Заявка не найдена" });

            log.NewValue = $"Отклонено: {dto.Comment ?? "Без причины"}";
            await _context.SaveChangesAsync();

            return Ok(new { message = "Заявка отклонена" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
}

public class ProcessRequestDto
{
    public string? Comment { get; set; }
}