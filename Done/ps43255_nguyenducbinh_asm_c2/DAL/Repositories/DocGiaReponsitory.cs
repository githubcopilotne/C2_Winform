using DAL.Context;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class DocGiaReponsitory
    {
        private readonly AppDbContext _context;
        public DocGiaReponsitory()
        {
            _context = new AppDbContext();
        }

        public async Task<IEnumerable<DocGia>> GetAllDocGiaAsync()
        {
            return await _context.DocGia.ToListAsync();
        }

        public async Task<bool> CheckSoDienThoaiExistsAsync(string soDienThoai)
        {
            return await _context.DocGia.AnyAsync(x => x.SoDienThoai == soDienThoai);
        }

        public async Task AddDocGiaAsync(DocGia docGia)
        {
            _context.DocGia.Add(docGia);
            await _context.SaveChangesAsync();
        }

        public async Task<DocGia?> GetDocGiaByIdAsync(int maDocGia)
        {
            return await _context.DocGia.FirstOrDefaultAsync(x => x.MaDocGia == maDocGia);
        }

        public async Task<bool> CheckSoDienThoaiExistsForUpdateAsync(string soDienThoai, int maDocGia)
        {
            return await _context.DocGia.AnyAsync(x => x.SoDienThoai == soDienThoai && x.MaDocGia != maDocGia);
        }

        public async Task UpdateDocGiaAsync(DocGia docgia)
        {
            _context.DocGia.Update(docgia);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteDocGiaAsync(DocGia docgia)
        {
            _context.DocGia.Remove(docgia);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<DocGia>> SearchDocGiaAsync(string keyword)
        {
            return await _context.DocGia.Where(x => x.HoTen.ToLower().Contains(keyword.ToLower()) || x.SoDienThoai.ToLower().Contains(keyword.ToLower())).ToListAsync();
        }
    }
}
