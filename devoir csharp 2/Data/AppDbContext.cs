using Microsoft.EntityFrameworkCore;
using ComptesApp.Models;

namespace ComptesApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }
        public DbSet<Compte> Comptes { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }
}
