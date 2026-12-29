using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server.Data;

namespace server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalyticsController : ControllerBase
{
    private readonly AppDbContext _context;

    public AnalyticsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/analytics/summary — живая финансовая сводка из PostgreSQL
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var totalApplications = await _context.CardApplications.CountAsync();
        var approvedApplications = await _context.CardApplications.CountAsync(a => a.Status == "Approved");

        var activeCardsCount = await _context.CorporateCards.CountAsync(c => c.Status == "Active");
        var totalCardsCount = await _context.CorporateCards.CountAsync();

        var totalSpent = await _context.CardTransactions.SumAsync(t => (decimal?)t.Amount) ?? 0m;
        var totalCashback = await _context.CardTransactions.SumAsync(t => (decimal?)t.CashbackEarned) ?? 0m;
        var transactionsCount = await _context.CardTransactions.CountAsync();

        var subscribersCount = await _context.Subscribers.CountAsync();
        var messagesCount = await _context.ContactMessages.CountAsync();

        return Ok(new
        {
            Applications = new
            {
                Total = totalApplications,
                Approved = approvedApplications,
                Pending = totalApplications - approvedApplications
            },
            Cards = new
            {
                Total = totalCardsCount,
                Active = activeCardsCount
            },
            Finances = new
            {
                TotalTurnover = totalSpent,
                TotalCashbackPaid = totalCashback,
                TransactionsCount = transactionsCount
            },
            Marketing = new
            {
                Subscribers = subscribersCount,
                ContactMessages = messagesCount
            }
        });
    }
}
