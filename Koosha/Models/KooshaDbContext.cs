using Microsoft.EntityFrameworkCore;

namespace Koosha.Models
{
    public class KooshaDbContext : DbContext
    {
        public KooshaDbContext(DbContextOptions<KooshaDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<TransactionHistory> TransactionHistories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
       

    }
}
