using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace server.Models;

public class CardTransaction
{
    public int Id { get; set; }

    public int CorporateCardId { get; set; }
    public CorporateCard? CorporateCard { get; set; }

    [Required]
    [MaxLength(150)]
    public string Merchant { get; set; } = string.Empty; // Например: "AWS Cloud", "Yandex Taxi"

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal CashbackEarned { get; set; }

    // Purchase (Покупка) или Refund (Возврат)
    [MaxLength(20)]
    public string Type { get; set; } = "Purchase";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
