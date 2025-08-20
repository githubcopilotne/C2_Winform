using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class TaiKhoan
    {
        [Key]
        public int MaNhanVien { get; set; }
        public required string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public required string SoDienThoai { get; set; }
        public bool Vaitro { get; set; }
        public required string TenDangNhap { get; set; }
        public required string MatKhau { get; set; }

        //public ICollection<PhieuMuon>? PhieuMuons { get; set; }

    }
}
