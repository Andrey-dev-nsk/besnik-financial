using System.Security.Cryptography;
using server.Models;

namespace server.Services;

public class CardGeneratorService
{
    public CorporateCard IssueNewCard(CardApplication application, decimal monthlyLimit = 100000m)
    {
        return new CorporateCard
        {
            ApplicationId = application.Id,
            HolderName = application.FullName.ToUpperInvariant(),
            CardNumber = GenerateValidVisaNumber(),
            ExpiryDate = DateTime.UtcNow.AddYears(3).ToString("MM/yy"),
            Cvv = RandomNumberGenerator.GetInt32(100, 1000).ToString(),
            MonthlyLimit = monthlyLimit,
            SpentThisMonth = 0m,
            CashbackBalance = 0m,
            Status = "Active",
            IssuedAt = DateTime.UtcNow
        };
    }

    // Генерация 16-значного номера VISA с проверкой контрольной суммы по алгоритму Луна
    private string GenerateValidVisaNumber()
    {
        int[] digits = new int[16];
        digits[0] = 4; // БИН платёжной системы VISA

        for (int i = 1; i < 15; i++)
        {
            digits[i] = RandomNumberGenerator.GetInt32(0, 10);
        }

        // Вычисляем 16-ю контрольную цифру по алгоритму Луна
        int sum = 0;
        for (int i = 0; i < 15; i++)
        {
            int digit = digits[14 - i];
            if (i % 2 == 0)
            {
                digit *= 2;
                if (digit > 9) digit -= 9;
            }
            sum += digit;
        }

        digits[15] = (10 - (sum % 10)) % 10;
        return string.Concat(digits);
    }
}
