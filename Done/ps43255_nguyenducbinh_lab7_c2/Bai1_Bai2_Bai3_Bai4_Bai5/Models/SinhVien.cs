using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bai1.Models
{
    public class SinhVien
    {
        [Key]
        public required string MaSV { get; set; }
        public required string HoTen { get; set; }
        public bool GioiTinh { get; set; }
        public required string DiaChi { get; set; }
        public required string HeDaoTao { get; set; }

        public required string MaNganh { get; set; }
        [ForeignKey("MaNganh")]
        public Nganh? Nganh { get; set; }

        public required string MaLop { get; set; }
        [ForeignKey("MaLop")]
        public Lop? Lop { get; set; }

    }
}
