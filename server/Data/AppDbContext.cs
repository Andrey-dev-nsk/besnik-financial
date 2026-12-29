using Microsoft.EntityFrameworkCore;
using server.Models;

namespace server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Указываем, какую таблицу создавать в базе данных
    public DbSet<CardApplication> CardApplications { get; set; }
    public DbSet<ContactMessage> ContactMessages { get; set; }
    public DbSet<Subscriber> Subscribers { get; set; }
    public DbSet<CorporateCard> CorporateCards { get; set; }
    public DbSet<CardTransaction> CardTransactions { get; set; }


}
