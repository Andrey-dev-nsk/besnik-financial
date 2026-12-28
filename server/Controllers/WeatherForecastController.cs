using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Models;

namespace server.Controllers;

[ApiController]
[Route("api/[controller]")] // Адрес будет: /api/cards
public class CardsController : ControllerBase
{
    private readonly AppDbContext _db;

    // C# сам передаст сюда подключение к PostgreSQL (Dependency Injection)
    public CardsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /api/cards — получить все заявки из базы
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _db.CardApplications
            .OrderByDescending(x => x.Id)
            .ToListAsync();
        return Ok(list);
    }

    // POST: /api/cards — создать новую заявку (кнопка "Get your card")
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CardApplication application)
    {
        _db.CardApplications.Add(application);
        await _db.SaveChangesAsync(); // Сохраняем в PostgreSQL

        return Ok(new { message = "Заявка успешно принята!", data = application });
    }
}
