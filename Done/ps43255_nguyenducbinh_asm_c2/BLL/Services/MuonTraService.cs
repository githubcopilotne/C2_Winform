using BLL.Validators;
using DAL.Models;
using DAL.Repositories;

namespace BLL.Services
{

    public class SelectedBook
    {
        public string? MaSach { get; set; }
        public string TenSach { get; set; } = string.Empty;
        public int SoLuong { get; set; } = 1;
    }

    public class MuonTraService
    {
        private readonly MuonTraReponsitory _muonTraReponsitory;
        private readonly MuonTraValidator _validator;
        private List<SelectedBook> _selectedBooks;
        public MuonTraService()
        {
            _muonTraReponsitory = new MuonTraReponsitory();
            _validator = new MuonTraValidator();
            _selectedBooks = new List<SelectedBook>();
        }

        public async Task<IEnumerable<Sach>> GetAllSach()
        {
            return await _muonTraReponsitory.GetAllSachAsync();
        }

        public async Task<IEnumerable<PhieuMuon>> GetPhieuMuon()
        {
            return await _muonTraReponsitory.GetAllPhieuMuonAsync();
        }

        public async Task<string> GetDocGiaIdBySoDienThoai(string soDienThoai)
        {
            var error = _validator.ValidateSoDienThoai(soDienThoai);
            if (!string.IsNullOrEmpty(error))
            {
                return error;
            }
            var maDocGia = await _muonTraReponsitory.GetDocGiaIdBySoDienThoaiAsync(soDienThoai);
            if (maDocGia == 0)
            {
                return "Không tìm thấy độc giả với số điện thoại này";
            }
            return maDocGia.ToString();
        }

        public async Task<string> GetSoDienThoaiByDocGiaId(int maDocGia)
        {
            return await _muonTraReponsitory.GetSoDienThoaiByDocGiaIdAsync(maDocGia);
        }

        public async Task<string> CreatePhieuMuon(int maNhanVien, string soDienThoaiDocGia, DateTime ngayMuon, DateTime ngayHenTra, string trangThai, string? ghiChu)
        {


            var Error = _validator.ValidatePhieuMuon(ngayMuon, ngayHenTra, trangThai);
            if (!string.IsNullOrEmpty(Error))
            {
                return Error;
            }

            try
            {
                string soDienThoai = await GetDocGiaIdBySoDienThoai(soDienThoaiDocGia);

                if (!int.TryParse(soDienThoai, out int maDocGia))
                {
                    return soDienThoai;
                }
                if (!_selectedBooks.Any())
                {
                    return "Vui lòng chọn sách cần mượn";
                }
                var phieuMuon = new PhieuMuon
                {
                    MaNhanVien = maNhanVien,
                    MaDocGia = maDocGia,
                    NgayMuon = ngayMuon,
                    NgayHetHan = ngayHenTra,
                    Status = trangThai,
                    GhiChu = ghiChu ?? string.Empty
                };

                int maPhieuMuon = await _muonTraReponsitory.CreatePhieuMuonAsync(phieuMuon);

                // Tạo chi tiết phiếu mượn từ selected books
                foreach (var selectedBook in _selectedBooks)
                {
                    var chiTiet = new ChiTietPhieuMuon
                    {
                        MaPhieuMuon = maPhieuMuon,
                        MaSach = selectedBook.MaSach!,
                        SoLuong = selectedBook.SoLuong
                    };
                    await _muonTraReponsitory.CreateChiTietPhieuMuonAsync(chiTiet);
                }

                // Clear selected books sau khi tạo thành công
                _selectedBooks.Clear();

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Lỗi khi tạo phiếu mượn: {ex.Message}";

            }
        }

        public string AddSelectedBook(string maSach, string tenSach, int soLuong)
        {

            var existingBook = _selectedBooks.FirstOrDefault(b => b.MaSach == maSach);
            if (existingBook != null)
            {
                existingBook.SoLuong += soLuong;
            }
            else
            {
                _selectedBooks.Add(new SelectedBook
                {
                    MaSach = maSach,
                    TenSach = tenSach,
                    SoLuong = soLuong
                });
            }
            return string.Empty;
        }

        public IEnumerable<SelectedBook> GetSelectedBooks()
        {
            return _selectedBooks.ToList();
        }

        public string RemoveSelectedBook(string maSach)
        {
            var book = _selectedBooks.FirstOrDefault(b => b.MaSach == maSach);
            if (book == null)
            {
                return "Không tìm thấy sách trong danh sách";
            }

            _selectedBooks.Remove(book);
            return string.Empty;
        }

        public async Task<IEnumerable<ChiTietPhieuMuon>> GetChiTietPhieuMuon(int maPhieuMuon)
        {
            return await _muonTraReponsitory.GetChiTietPhieuMuonByMaPhieuMuonAsync(maPhieuMuon);
        }

        public void LoadChiTietToSelectedBooks(IEnumerable<ChiTietPhieuMuon> chiTietList)
        {
            _selectedBooks.Clear();
            foreach (var chiTiet in chiTietList)
            {
                _selectedBooks.Add(new SelectedBook
                {
                    MaSach = chiTiet.MaSach,
                    TenSach = chiTiet.Sach?.TenSach ?? "",
                    SoLuong = chiTiet.SoLuong
                });
            }
        }

        public void ClearSelectedBooks()
        {
            _selectedBooks.Clear();
        }

        public async Task<string> UpdatePhieuMuon(int maPhieuMuon, int maNhanVien, string soDienThoaiDocGia, DateTime ngayMuon, DateTime ngayHenTra, DateTime? ngayTra, string trangThai, string? ghiChu)
        {
            if (maPhieuMuon <= 0)
            {
                return "Mã phiếu mượn không hợp lệ";
            }

            if (!_selectedBooks.Any())
            {
                return "Vui lòng chọn sách cần mượn";
            }

            var Error = _validator.ValidatePhieuMuon(ngayMuon, ngayHenTra, trangThai);
            if (!string.IsNullOrEmpty(Error))
            {
                return Error;
            }

            try
            {
                string soDienThoai = await GetDocGiaIdBySoDienThoai(soDienThoaiDocGia);

                if (!int.TryParse(soDienThoai, out int maDocGia))
                {
                    return soDienThoai;
                }

                var phieuMuon = new PhieuMuon
                {
                    MaPhieuMuon = maPhieuMuon,
                    MaNhanVien = maNhanVien,
                    MaDocGia = maDocGia,
                    NgayMuon = ngayMuon,
                    NgayHetHan = ngayHenTra,
                    NgayTra = ngayTra,
                    Status = trangThai,
                    GhiChu = ghiChu
                };

                await _muonTraReponsitory.UpdatePhieuMuonAsync(phieuMuon);

                // Xóa chi tiết cũ và thêm chi tiết mới
                await _muonTraReponsitory.DeleteChiTietPhieuMuonByMaPhieuMuonAsync(maPhieuMuon);

                foreach (var selectedBook in _selectedBooks)
                {
                    var chiTiet = new ChiTietPhieuMuon
                    {
                        MaPhieuMuon = maPhieuMuon,
                        MaSach = selectedBook.MaSach!,
                        SoLuong = selectedBook.SoLuong
                    };
                    await _muonTraReponsitory.CreateChiTietPhieuMuonAsync(chiTiet);
                }

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Lỗi khi cập nhật phiếu mượn: {ex.Message}";
            }
        }

        public async Task<string> DeletePhieuMuon(int maPhieuMuon)
        {
            if (maPhieuMuon <= 0)
            {
                return "Mã phiếu mượn không hợp lệ";
            }

            try
            {
                await _muonTraReponsitory.DeletePhieuMuonAsync(maPhieuMuon);
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Lỗi khi xóa phiếu mượn: {ex.Message}";
            }
        }

        public async Task<(string error, PhieuMuon? phieuMuon)> SearchPhieuMuonById(string maPhieuMuonStr)
        {
            if (string.IsNullOrWhiteSpace(maPhieuMuonStr))
            {
                return ("Vui lòng nhập mã phiếu mượn", null);
            }

            if (!int.TryParse(maPhieuMuonStr, out int maPhieuMuon))
            {
                return ("Mã phiếu mượn không hợp lệ", null);
            }

            try
            {
                var phieuMuon = await _muonTraReponsitory.GetPhieuMuonByIdAsync(maPhieuMuon);
                if (phieuMuon == null)
                {
                    return ("Không tìm thấy phiếu mượn", null);
                }

                return (string.Empty, phieuMuon);
            }
            catch (Exception ex)
            {
                return ($"Lỗi khi tìm kiếm: {ex.Message}", null);
            }
        }
    }
}