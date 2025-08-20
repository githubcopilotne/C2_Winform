using Microsoft.EntityFrameworkCore;
using Model;

namespace DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public AppDbContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite(@"Data Source=C:\Workspace\Sqlite\Database\Lab8.db");
            }
        }

        public DbSet<NhanVien> NhanVien { get; set; }
    }
}
