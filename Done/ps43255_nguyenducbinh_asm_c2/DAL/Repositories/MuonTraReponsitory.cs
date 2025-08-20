using DAL.Context;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class MuonTraReponsitory
    {
        public readonly AppDbContext _context;
        public MuonTraReponsitory()
        {
            _context = new AppDbContext();
        }

        public async Task<IEnumerable<Sach>> GetAllSachAsync()
        {
            return await _context.Sach.Select(x => new Sach
            {
                MaSach = x.MaSach,
                TenSach = x.TenSach
            }).ToListAsync();
        }

        public async Task<int> GetDocGiaIdBySoDienThoaiAsync(string soDienThoai)
        {
            var docGia = await _context.DocGia.FirstOrDefaultAsync(x => x.SoDienThoai == soDienThoai);
            return docGia?.MaDocGia ?? 0;
        }

        public async Task<string> GetSoDienThoaiByDocGiaIdAsync(int maDocGia)
        {
            var docGia = await _context.DocGia.FirstOrDefaultAsync(x => x.MaDocGia == maDocGia);
            return docGia?.SoDienThoai ?? string.Empty;
        }

        public async Task<int> CreatePhieuMuonAsync(PhieuMuon phieuMuon)
        {
            _context.PhieuMuon.Add(phieuMuon);
            await _context.SaveChangesAsync();
            return phieuMuon.MaPhieuMuon;
        }

        public async Task CreateChiTietPhieuMuonAsync(ChiTietPhieuMuon chiTietPhieuMuon)
        {
            _context.ChiTietPhieuMuon.Add(chiTietPhieuMuon);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ChiTietPhieuMuon>> GetChiTietPhieuMuonByMaPhieuMuonAsync(int maPhieuMuon)
        {
            return await _context.ChiTietPhieuMuon
                .Where(x => x.MaPhieuMuon == maPhieuMuon)
                .Include(x => x.Sach)
                .ToListAsync();
        }

        public async Task UpdatePhieuMuonAsync(PhieuMuon phieuMuon)
        {
            var existingPhieuMuon = await _context.PhieuMuon.FindAsync(phieuMuon.MaPhieuMuon);
            if (existingPhieuMuon != null)
            {
                existingPhieuMuon.MaNhanVien = phieuMuon.MaNhanVien;
                existingPhieuMuon.MaDocGia = phieuMuon.MaDocGia;
                existingPhieuMuon.NgayMuon = phieuMuon.NgayMuon;
                existingPhieuMuon.NgayHetHan = phieuMuon.NgayHetHan;
                existingPhieuMuon.NgayTra = phieuMuon.NgayTra;
                existingPhieuMuon.Status = phieuMuon.Status;
                existingPhieuMuon.GhiChu = phieuMuon.GhiChu;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteChiTietPhieuMuonByMaPhieuMuonAsync(int maPhieuMuon)
        {
            var chiTietList = _context.ChiTietPhieuMuon.Where(x => x.MaPhieuMuon == maPhieuMuon);
            _context.ChiTietPhieuMuon.RemoveRange(chiTietList);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePhieuMuonAsync(int maPhieuMuon)
        {
            // Xóa chi tiết trước
            await DeleteChiTietPhieuMuonByMaPhieuMuonAsync(maPhieuMuon);

            // Xóa phiếu mượn
            var phieuMuon = await _context.PhieuMuon.FindAsync(maPhieuMuon);
            if (phieuMuon != null)
            {
                _context.PhieuMuon.Remove(phieuMuon);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<PhieuMuon>> GetAllPhieuMuonAsync()
        {
            return await _context.PhieuMuon.AsNoTracking().Select(x => new PhieuMuon
            {
                MaPhieuMuon = x.MaPhieuMuon,
                MaNhanVien = x.MaNhanVien,
                MaDocGia = x.MaDocGia,
                NgayMuon = x.NgayMuon,
                NgayHetHan = x.NgayHetHan,
                NgayTra = x.NgayTra,
                Status = x.Status,
                GhiChu = x.GhiChu
            }).ToListAsync();
        }

        public async Task<PhieuMuon?> GetPhieuMuonByIdAsync(int maPhieuMuon)
        {
            return await _context.PhieuMuon.FirstOrDefaultAsync(x => x.MaPhieuMuon == maPhieuMuon);
        }
    }
}
