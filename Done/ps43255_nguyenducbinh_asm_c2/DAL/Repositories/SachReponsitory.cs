using DAL.Context;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class SachReponsitory
    {
        private readonly AppDbContext _context;
        public SachReponsitory()
        {
            _context = new AppDbContext();
        }

        public async Task<IEnumerable<TheLoai>> GetAllTheLoaiAsync()
        {
            return await _context.TheLoai.ToListAsync();
        }

        public async Task<IEnumerable<Sach>> GetAllSachAsync()
        {
            return await _context.Sach.ToListAsync();
        }

        public async Task<bool> CheckMaSachExistsAsync(string maSach)
        {
            return await _context.Sach.AnyAsync(s => s.MaSach == maSach);
        }

        public async Task<bool> CheckTenSachExistsAsync(string tenSach)
        {
            return await _context.Sach.AnyAsync(s => s.TenSach.ToLower() == tenSach.ToLower());
        }

        public async Task AddSachAsync(Sach sach)
        {
            _context.Sach.Add(sach);
            await _context.SaveChangesAsync();
        }

        public async Task<Sach?> GetSachByMaSachAsync(string maSach)
        {
            return await _context.Sach.FirstOrDefaultAsync(s => s.MaSach == maSach);
        }

        public async Task<bool> CheckTenSachExistsForUpdateAsync(string tenSach, string maSach)
        {
            return await _context.Sach.AnyAsync(s => s.TenSach.ToLower() == tenSach.ToLower() && s.MaSach != maSach);
        }

        public async Task UpdateSachAsync(Sach sach)
        {
            _context.Sach.Update(sach);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSachAsync(Sach sach)
        {
            _context.Sach.Remove(sach);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Sach>> SearchSachAsync(string keyword)
        {
            return await _context.Sach.Where(s => s.MaSach.ToLower().Contains(keyword.ToLower()) || s.TenSach.ToLower().Contains(keyword.ToLower())).ToListAsync();
        }

    }
}
