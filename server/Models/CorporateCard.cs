using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace server.Models;

public class CorporateCard
{
    public int Id { get; set; }

    public int ApplicationId { get; set; }
    public CardApplication? Application { get; set; }

    [Required]
    [MaxLength(100)]
    public string HolderName { get; set; } = string.Empty;

    [Required]
    [MaxLength(16)]
    public string CardNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(5)]
    public string ExpiryDate { get; set; } = string.Empty; // Формат MM/YY

    [Required]
    [MaxLength(3)]
    public string Cvv { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal MonthlyLimit { get; set; } = 100000m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal SpentThisMonth { get; set; } = 0m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal CashbackBalance { get; set; } = 0m;

    // Active, Frozen, Blocked
    [MaxLength(20)]
    public string Status { get; set; } = "Active";

    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

    public List<CardTransaction> Transactions { get; set; } = new();
}
