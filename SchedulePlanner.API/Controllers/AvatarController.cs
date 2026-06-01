using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchedulePlanner.BD.Context;
using SchedulePlanner.BD.Entities;
using System.Security.Claims;

namespace SchedulePlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AvatarController : ControllerBase
{
    private readonly AppDbContext _context;

    public AvatarController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadAvatar(IFormFile file)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Пользователь не авторизован" });
            }

            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Файл не выбран" });

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return BadRequest(new { message = "Неподдерживаемый формат. Используйте JPG, PNG, GIF или WEBP" });

            if (file.Length > 5 * 1024 * 1024)
                return BadRequest(new { message = "Файл слишком большой. Максимальный размер 5 МБ" });

            var wwwrootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var avatarsDir = Path.Combine(wwwrootPath, "avatars");

            if (!Directory.Exists(avatarsDir))
                Directory.CreateDirectory(avatarsDir);

            var fileName = $"user_{userId}_{DateTime.Now.Ticks}{extension}";
            var filePath = Path.Combine(avatarsDir, fileName);

            Console.WriteLine($"=== СОХРАНЕНИЕ ФАЙЛА ===");
            Console.WriteLine($"Текущая директория: {Directory.GetCurrentDirectory()}");
            Console.WriteLine($"Полный путь: {filePath}");
            Console.WriteLine($"Папка существует: {Directory.Exists(avatarsDir)}");

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var avatarPath = $"/avatars/{fileName}";

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound(new { message = "Пользователь не найден" });

            if (!string.IsNullOrEmpty(user.Avatar))
            {
                var oldPath = Path.Combine(wwwrootPath, user.Avatar.TrimStart('/'));
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            user.Avatar = avatarPath;
            await _context.SaveChangesAsync();

            return Ok(new { avatarUrl = avatarPath, message = "Аватар успешно загружен" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"Ошибка: {ex.Message}" });
        }
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetAvatar(int userId)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.Avatar))
                return NotFound();

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", user.Avatar.TrimStart('/'));

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            var contentType = extension switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };

            return File(fileBytes, contentType);
        }
        catch
        {
            return NotFound();
        }
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAvatar()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Пользователь не авторизован" });
            }

            var user = await _context.Users.FindAsync(userId);
            if (user != null && !string.IsNullOrEmpty(user.Avatar))
            {
                var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", user.Avatar.TrimStart('/'));
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);

                user.Avatar = null;
                await _context.SaveChangesAsync();
                return Ok(new { message = "Аватар удален" });
            }

            return Ok(new { message = "Аватар не был установлен" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"Ошибка: {ex.Message}" });
        }
    }
}