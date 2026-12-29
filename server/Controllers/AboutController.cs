using Microsoft.AspNetCore.Mvc;

namespace server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AboutController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAboutInfo()
    {
        var companyInfo = new
        {
            Title = "О платформе Besnik Financial",
            Subtitle = "Умное управление корпоративными расходами и мгновенный выпуск карт для бизнеса",
            Description = "Мы создали финансовую экосистему нового поколения, которая избавляет компании от бумажной волокиты с авансовыми отчётами. Выпускайте виртуальные и физические карты для сотрудников за 30 секунд, задавайте индивидуальные лимиты и получайте 1.5% кэшбэка на все бизнес-покупки.",
            FoundedYear = 2024,
            Headquarters = "Новосибирск / Москва, Россия",
            License = "Лицензия Банка России на осуществление банковских операций № 3524-К",
            Metrics = new[]
            {
                new { Label = "Активных карт", Value = "12 400+" },
                new { Label = "Средний кэшбэк", Value = "1.5%" },
                new { Label = "Время выпуска карты", Value = "30 сек" },
                new { Label = "Поддержка 24/7", Value = "99.9% SLA" }
            },
            Values = new[]
            {
                new { Title = "Прозрачность", Text = "Все транзакции видны в реальном времени без скрытых комиссий." },
                new { Title = "Безопасность PCI DSS", Text = "Мгновенная заморозка карт и защита каждого платежа." },
                new { Title = "Автоматизация", Text = "Прямая выгрузка чеков и закрывающих документов в бухгалтерию." }
            }
        };

        return Ok(companyInfo);
    }
}
