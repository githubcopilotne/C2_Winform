using Microsoft.EntityFrameworkCore;

namespace Bai1.Models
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
                optionsBuilder.UseSqlite(@"Data Source=C:\Workspace\Sqlite\Database\Lab7.db");

            }
        }

        public DbSet<BoMon> BoMon { get; set; }
        public DbSet<Nganh> Nganh { get; set; }
        public DbSet<SinhVien> SinhVien { get; set; }
        public DbSet<Lop> Lop { get; set; }
        public DbSet<HocPhan> HocPhan { get; set; }
        public DbSet<Diem> Diem { get; set; }

    }
}
