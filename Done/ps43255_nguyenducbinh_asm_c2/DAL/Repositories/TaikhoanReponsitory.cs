using DAL.Context;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class TaikhoanReponsitory
    {
        private readonly AppDbContext _context;
        public TaikhoanReponsitory()
        {
            _context = new AppDbContext();
        }

        public async Task<IEnumerable<TaiKhoan>> GetAllTaiKhoanAsync()
        {
            return await _context.TaiKhoan.ToListAsync();
        }

        public async Task<bool> CheckTenDangNhapExistsAsync(string tenDangNhap)
        {
            return await _context.TaiKhoan.AnyAsync(x => x.TenDangNhap.ToLower() == tenDangNhap.ToLower());
        }

        public async Task<bool> CheckSoDienThoaiExistsAsync(string soDienThoai)
        {
            return await _context.TaiKhoan.AnyAsync(x => x.SoDienThoai == soDienThoai);
        }

        public async Task AddTaiKhoanAsync(TaiKhoan taiKhoan)
        {
            _context.TaiKhoan.Add(taiKhoan);
            await _context.SaveChangesAsync();
        }

        public async Task<TaiKhoan?> GetTaiKhoanByIdAsync(int MaNhanVien)
        {
            return await _context.TaiKhoan.FirstOrDefaultAsync(x => x.MaNhanVien == MaNhanVien);
        }

        public async Task<bool> CheckTenDangNhapExistsForUpdateAsync(string tenDangNhap, int MaNhanVien)
        {
            return await _context.TaiKhoan.AnyAsync(x => x.TenDangNhap.ToLower() == tenDangNhap.ToLower() && x.MaNhanVien != MaNhanVien);
        }

        public async Task<bool> CheckSoDienThoaiExistsForUpdateAsync(string soDienThoai, int MaNhanVien)
        {
            return await _context.TaiKhoan.AnyAsync(x => x.SoDienThoai == soDienThoai && x.MaNhanVien != MaNhanVien);
        }

        public async Task UpdateTaiKhoanAsync(TaiKhoan taiKhoan)
        {
            _context.TaiKhoan.Update(taiKhoan);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTaiKhoanAsync(TaiKhoan taiKhoan)
        {
            _context.TaiKhoan.Remove(taiKhoan);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TaiKhoan>> SearchTaiKhoanAsync(string keyword)
        {
            return await _context.TaiKhoan.Where(x => x.HoTen.ToLower().Contains(keyword.ToLower()) || x.SoDienThoai.Contains(keyword) || x.TenDangNhap.ToLower().Contains(keyword.ToLower())).ToListAsync();
        }
    }
}
