using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Context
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
                optionsBuilder.UseSqlite(@"Data Source=C:\Workspace\C2\ps43255_nguyenducbinh_asm_c2\ASM.db");
            }
        }

        public DbSet<TheLoai> TheLoai { get; set; }
        public DbSet<Sach> Sach { get; set; }
        public DbSet<TaiKhoan> TaiKhoan { get; set; }
        public DbSet<DocGia> DocGia { get; set; }
        public DbSet<PhieuMuon> PhieuMuon { get; set; }
        public DbSet<ChiTietPhieuMuon> ChiTietPhieuMuon { get; set; }

    }
}
