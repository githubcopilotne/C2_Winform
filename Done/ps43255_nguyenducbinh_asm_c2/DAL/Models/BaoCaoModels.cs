namespace DAL.Models
{
    public class ThongKeTheLoai
    {
        public string TheLoai { get; set; } = string.Empty;
        public int SoLuong { get; set; }
    }

    public class SachPhoBien
    {
        public string MaSach { get; set; } = string.Empty;
        public string TenSach { get; set; } = string.Empty;
        public string TacGia { get; set; } = string.Empty;
        public int SoLanMuon { get; set; }
    }

    public class DocGiaTichCuc
    {
        public int MaDocGia { get; set; }
        public string TenDocGia { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public int SoLanMuon { get; set; }
    }

    public class ThongKeTrangThai
    {
        public string TrangThai { get; set; } = string.Empty;
        public int SoLuong { get; set; }
    }

    public class SachQuaHan
    {
        public int MaPhieuMuon { get; set; }
        public string TenDocGia { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string TenSach { get; set; } = string.Empty;
        public DateTime NgayMuon { get; set; }
        public DateTime NgayHetHan { get; set; }
        public int SoNgayQuaHan { get; set; }
    }
}