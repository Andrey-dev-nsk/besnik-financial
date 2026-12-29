using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Models;
using server.Services;

namespace server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CardsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly CardGeneratorService _cardGenerator;

    public CardsController(AppDbContext context, CardGeneratorService cardGenerator)
    {
        _context = context;
        _cardGenerator = cardGenerator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CardApplication>>> GetApplications()
    {
        return await _context.CardApplications
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> CreateApplication(CardApplication application)
    {
        var normalizedEmail = application.Email.Trim().ToLower();

        var exists = await _context.CardApplications
            .AnyAsync(c => c.Email.ToLower() == normalizedEmail && c.Status != "Rejected");

        if (exists)
        {
            return Conflict(new { message = "Заявка с этим Email уже находится в обработке или одобрена." });
        }

        application.Email = normalizedEmail;
        application.Status = "New";
        application.CreatedAt = DateTime.UtcNow;

        _context.CardApplications.Add(application);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetApplications), new { id = application.Id }, application);
    }

    // PATCH: api/cards/1/status — одобрение заявки автоматически выпускает карту в БД!
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] StatusUpdateDto dto)
    {
        var allowedStatuses = new[] { "New", "Approved", "Rejected" };
        if (!allowedStatuses.Contains(dto.Status))
        {
            return BadRequest(new { message = "Недопустимый статус." });
        }

        var application = await _context.CardApplications.FindAsync(id);
        if (application == null)
        {
            return NotFound(new { message = "Заявка не найдена." });
        }

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            application.Status = dto.Status;
            CorporateCard? issuedCard = null;

            // Если заявку одобрили и карта по ней ещё не выпущена — выпускаем!
            if (dto.Status == "Approved")
            {
                var cardAlreadyExists = await _context.CorporateCards
                    .AnyAsync(c => c.ApplicationId == application.Id);

                if (!cardAlreadyExists)
                {
                    issuedCard = _cardGenerator.IssueNewCard(application);
                    _context.CorporateCards.Add(issuedCard);
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                message = dto.Status == "Approved" ? "Заявка одобрена, карта выпущена!" : "Статус обновлён.",
                application,
                issuedCard
            });
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteApplication(int id)
    {
        var application = await _context.CardApplications.FindAsync(id);
        if (application == null)
        {
            return NotFound(new { message = "Заявка не найдена." });
        }

        _context.CardApplications.Remove(application);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

public class StatusUpdateDto
{
    public string Status { get; set; } = string.Empty;
}
