using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bai1_Bai2.Models
{
    public class NhanVien
    {
        [Key]
        public required string MaNhanVien { get; set; }

        public string? HoTen { get; set; }

        public bool GioiTinh { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgaySinh { get; set; }

        public string? SoCMND_CCCD { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgayVaoLamViec { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal HeSoLuong { get; set; }

        public string? MaPhongBan { get; set; }

        [ForeignKey("MaPhongBan")]
        public PhongBan? PhongBan { get; set; }

        public string? MaVaiTro { get; set; }

        [ForeignKey("MaVaiTro")]
        public VaiTro? VaiTro { get; set; }
    }
}
