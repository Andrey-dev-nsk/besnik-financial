using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Models;

namespace server.Controllers;

[ApiController]
[Route("api/issued-cards")]
public class IssuedCardsController : ControllerBase
{
    private readonly AppDbContext _context;
    private const decimal CashbackRate = 0.015m; // 1.5% кэшбэка по условиям тарифа

    public IssuedCardsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/issued-cards — все выпущенные карты вместе с последними транзакциями
    [HttpGet]
    public async Task<IActionResult> GetIssuedCards()
    {
        var cards = await _context.CorporateCards
            .Include(c => c.Transactions.OrderByDescending(t => t.CreatedAt))
            .OrderByDescending(c => c.IssuedAt)
            .ToListAsync();

        return Ok(cards);
    }

    // POST: api/issued-cards/1/pay — провести оплату по карте и начислить 1.5% кэшбэка
    [HttpPost("{id}/pay")]
    public async Task<IActionResult> ProcessPayment(int id, [FromBody] PaymentRequestDto request)
    {
        if (request.Amount <= 0)
        {
            return BadRequest(new { message = "Сумма платежа должна быть больше нуля." });
        }

        using var dbTransaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var card = await _context.CorporateCards.FindAsync(id);
            if (card == null)
            {
                return NotFound(new { message = "Карта не найдена." });
            }

            if (card.Status != "Active")
            {
                return BadRequest(new { message = $"Операция отклонена: карта имеет статус '{card.Status}'." });
            }

            if (card.SpentThisMonth + request.Amount > card.MonthlyLimit)
            {
                var remaining = card.MonthlyLimit - card.SpentThisMonth;
                return BadRequest(new { message = $"Превышен месячный лимит. Доступный остаток: {remaining:F2}." });
            }

            // Точный банковский расчёт кэшбэка 1.5%
            var cashback = Math.Round(request.Amount * CashbackRate, 2, MidpointRounding.AwayFromZero);

            card.SpentThisMonth += request.Amount;
            card.CashbackBalance += cashback;

            var transactionRecord = new CardTransaction
            {
                CorporateCardId = card.Id,
                Merchant = request.Merchant.Trim(),
                Amount = request.Amount,
                CashbackEarned = cashback,
                Type = "Purchase",
                CreatedAt = DateTime.UtcNow
            };

            _context.CardTransactions.Add(transactionRecord);
            await _context.SaveChangesAsync();
            await dbTransaction.CommitAsync();

            return Ok(new
            {
                message = "Платёж успешно проведён!",
                transaction = transactionRecord,
                remainingLimit = card.MonthlyLimit - card.SpentThisMonth,
                totalCashback = card.CashbackBalance
            });
        }
        catch
        {
            await dbTransaction.RollbackAsync();
            throw;
        }
    }

    // PATCH: api/issued-cards/1/status — заморозить (Frozen) или активировать (Active) карту
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ToggleCardStatus(int id, [FromBody] StatusUpdateDto dto)
    {
        var allowed = new[] { "Active", "Frozen", "Blocked" };
        if (!allowed.Contains(dto.Status))
        {
            return BadRequest(new { message = "Допустимые статусы: Active, Frozen, Blocked." });
        }

        var card = await _context.CorporateCards.FindAsync(id);
        if (card == null) return NotFound();

        card.Status = dto.Status;
        await _context.SaveChangesAsync();

        return Ok(new { message = $"Статус карты изменён на {dto.Status}", card });
    }

    // PATCH: api/issued-cards/1/limit — изменить месячный лимит
    [HttpPatch("{id}/limit")]
    public async Task<IActionResult> UpdateMonthlyLimit(int id, [FromBody] LimitUpdateDto dto)
    {
        if (dto.MonthlyLimit < 0)
        {
            return BadRequest(new { message = "Лимит не может быть отрицательным." });
        }

        var card = await _context.CorporateCards.FindAsync(id);
        if (card == null) return NotFound();

        card.MonthlyLimit = dto.MonthlyLimit;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Месячный лимит обновлён", card });
    }
}

public class PaymentRequestDto
{
    public string Merchant { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class LimitUpdateDto
{
    public decimal MonthlyLimit { get; set; }
}
