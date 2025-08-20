using Microsoft.EntityFrameworkCore;

namespace Bai4.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public ApplicationDbContext() { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite(@"Data Source=C:\Workspace\Sqlite\Database\Lab5_bai4.db");
            }
        }
        public DbSet<SanPham> SanPham { get; set; }
        public DbSet<TheLoai> TheLoai { get; set; }

    }
}
