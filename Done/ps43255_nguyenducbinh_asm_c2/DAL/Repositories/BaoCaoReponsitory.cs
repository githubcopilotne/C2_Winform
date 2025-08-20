using DAL.Context;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class BaoCaoReponsitory
    {
        private readonly AppDbContext _context;
        public BaoCaoReponsitory()
        {
            _context = new AppDbContext();
        }

        // Thống kê tổng quát
        public async Task<int> GetTotalBooksAsync()
        {
            return await _context.Sach.CountAsync();
        }

        public async Task<int> GetTotalReadersAsync()
        {
            return await _context.DocGia.CountAsync();
        }

        public async Task<int> GetTotalBorrowingRecordsAsync()
        {
            return await _context.PhieuMuon.CountAsync();
        }

        public async Task<int> GetCurrentBorrowingAsync()
        {
            return await _context.PhieuMuon.CountAsync(pm => pm.Status == "Chưa trả");
        }

        public async Task<int> GetOverdueBooksAsync()
        {
            var today = DateTime.Now.Date;
            return await _context.PhieuMuon
                .CountAsync(pm => pm.Status == "Chưa trả" && pm.NgayHetHan < today);
        }

        // Báo cáo sách theo thể loại
        public async Task<IEnumerable<ThongKeTheLoai>> GetBooksByGenreAsync()
        {
            return await _context.Sach
                .Join(_context.TheLoai, s => s.MaTheLoai, tl => tl.MaTheLoai,
                    (s, tl) => new { s.MaSach, s.TenSach, tl.TenTheLoai })
                .GroupBy(x => x.TenTheLoai)
                .Select(g => new ThongKeTheLoai
                {
                    TheLoai = g.Key,
                    SoLuong = g.Count()
                })
                .ToListAsync();
        }

        // Sách được mượn nhiều nhất
        public async Task<IEnumerable<SachPhoBien>> GetMostBorrowedBooksAsync()
        {
            return await _context.ChiTietPhieuMuon
                .Join(_context.Sach, ct => ct.MaSach, s => s.MaSach,
                    (ct, s) => new { ct.MaSach, s.TenSach, s.TacGia })
                .GroupBy(x => new { x.MaSach, x.TenSach, x.TacGia })
                .Select(g => new SachPhoBien
                {
                    MaSach = g.Key.MaSach,
                    TenSach = g.Key.TenSach,
                    TacGia = g.Key.TacGia,
                    SoLanMuon = g.Count()
                })
                .OrderByDescending(x => x.SoLanMuon)
                .Take(10)
                .ToListAsync();
        }

        // Độc giả tích cực
        public async Task<IEnumerable<DocGiaTichCuc>> GetActiveReadersAsync()
        {
            return await _context.PhieuMuon
                .Join(_context.DocGia, pm => pm.MaDocGia, dg => dg.MaDocGia,
                    (pm, dg) => new { pm.MaDocGia, dg.HoTen, dg.SoDienThoai })
                .GroupBy(x => new { x.MaDocGia, x.HoTen, x.SoDienThoai })
                .Select(g => new DocGiaTichCuc
                {
                    MaDocGia = g.Key.MaDocGia,
                    TenDocGia = g.Key.HoTen,
                    SoDienThoai = g.Key.SoDienThoai,
                    SoLanMuon = g.Count()
                })
                .OrderByDescending(x => x.SoLanMuon)
                .Take(10)
                .ToListAsync();
        }

        // Thống kê tình trạng mượn trả
        public async Task<IEnumerable<ThongKeTrangThai>> GetBorrowingStatusAsync()
        {
            return await _context.PhieuMuon
                .GroupBy(pm => pm.Status)
                .Select(g => new ThongKeTrangThai
                {
                    TrangThai = g.Key,
                    SoLuong = g.Count()
                })
                .ToListAsync();
        }

        // Sách quá hạn chưa trả
        public async Task<IEnumerable<SachQuaHan>> GetOverdueBooksDetailAsync()
        {
            var today = DateTime.Now.Date;
            return await _context.PhieuMuon
                .Where(pm => pm.Status == "Chưa trả" && pm.NgayHetHan < today)
                .Join(_context.DocGia, pm => pm.MaDocGia, dg => dg.MaDocGia,
                    (pm, dg) => new { pm, dg })
                .Join(_context.ChiTietPhieuMuon, x => x.pm.MaPhieuMuon, ct => ct.MaPhieuMuon,
                    (x, ct) => new { x.pm, x.dg, ct })
                .Join(_context.Sach, x => x.ct.MaSach, s => s.MaSach,
                    (x, s) => new SachQuaHan
                    {
                        MaPhieuMuon = x.pm.MaPhieuMuon,
                        TenDocGia = x.dg.HoTen,
                        SoDienThoai = x.dg.SoDienThoai,
                        TenSach = s.TenSach,
                        NgayMuon = x.pm.NgayMuon,
                        NgayHetHan = x.pm.NgayHetHan,
                        SoNgayQuaHan = (today - x.pm.NgayHetHan).Days
                    })
                .ToListAsync();
        }
    }
}