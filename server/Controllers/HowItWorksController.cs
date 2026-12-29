using Microsoft.AspNetCore.Mvc;

namespace server.Controllers;

[ApiController]
[Route("api/how-it-works")]
public class HowItWorksController : ControllerBase
{
    [HttpGet]
    public IActionResult GetSteps()
    {
        var response = new
        {
            Title = "How Besnik Card Works",
            Subtitle = "From online application to instant corporate spending in 4 simple steps.",
            Steps = new[]
            {
                new
                {
                    StepNumber = "01",
                    Title = "Submit Online Application",
                    Description = "Fill out a quick 30-second form with your name, corporate email, and phone number. No paperwork required.",
                    Icon = "i-lucide-file-text",
                    Badge = "30 seconds"
                },
                new
                {
                    StepNumber = "02",
                    Title = "Instant KYC & Approval",
                    Description = "Our automated system verifies your company profile in real time and approves your credit limit immediately.",
                    Icon = "i-lucide-shield-check",
                    Badge = "Automated"
                },
                new
                {
                    StepNumber = "03",
                    Title = "Issue Virtual & Physical Cards",
                    Description = "Generate unlimited virtual cards for your team or order physical VISA cards with custom monthly limits.",
                    Icon = "i-lucide-credit-card",
                    Badge = "Unlimited cards"
                },
                new
                {
                    StepNumber = "04",
                    Title = "Spend & Earn 1.5% Cashback",
                    Description = "Pay for business expenses worldwide, get 30-day interest-free terms, and receive 1.5% cashback automatically.",
                    Icon = "i-lucide-sparkles",
                    Badge = "1.5% Cashback"
                }
            }
        };

        return Ok(response);
    }
}
