using Microsoft.EntityFrameworkCore;
using Model;

namespace DAL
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
                optionsBuilder.UseSqlite(@"Data Source=C:\Workspace\Sqlite\Database\Lab8_bai4.db");
            }
        }

        public DbSet<SinhVien> Sinhvien { get; set; }
        public DbSet<Diem> Diem { get; set; }

    }
}
