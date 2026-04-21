using Microsoft.EntityFrameworkCore;
using StockMarket.Models;

namespace StockMarket
{
    public class StockDbContext : DbContext
    {
        public DbSet<AuditLog> AuditLogs;
        public DbSet<Wallet> Wallets;
        public StockDbContext(DbContextOptions<StockDbContext> options) : base(options) { }
    }
}
