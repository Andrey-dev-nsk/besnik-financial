using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Models;

namespace server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscribersController : ControllerBase
{
    private readonly AppDbContext _context;

    public SubscribersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/subscribers — список всех подписчиков
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Subscriber>>> GetSubscribers()
    {
        return await _context.Subscribers
            .OrderByDescending(s => s.SubscribedAt)
            .ToListAsync();
    }

    // POST: api/subscribers — подписать с защитой от дубликатов
    [HttpPost]
    public async Task<IActionResult> Subscribe(Subscriber subscriber)
    {
        var normalizedEmail = subscriber.Email.Trim().ToLower();

        var exists = await _context.Subscribers
            .AnyAsync(s => s.Email.ToLower() == normalizedEmail);

        if (exists)
        {
            return Conflict(new { message = "Этот Email уже подписан на рассылку." });
        }

        subscriber.Email = normalizedEmail;
        subscriber.SubscribedAt = DateTime.UtcNow;

        _context.Subscribers.Add(subscriber);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Подписка успешно оформлена!", subscriber });
    }
}
