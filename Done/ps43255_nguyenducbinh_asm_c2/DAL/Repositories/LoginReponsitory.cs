using DAL.Context;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class LoginReponsitory
    {
        private readonly AppDbContext _context;
        public LoginReponsitory()
        {
            _context = new AppDbContext();
        }

        public async Task<TaiKhoan?> CheckLogin(string username, string password)
        {
            var user = await _context.TaiKhoan.FirstOrDefaultAsync(u => u.TenDangNhap == username && u.MatKhau == password);

            return user;
        }

    }
}
