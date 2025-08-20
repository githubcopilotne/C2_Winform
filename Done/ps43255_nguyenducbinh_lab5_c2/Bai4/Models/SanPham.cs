using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bai4.Models
{
    public class SanPham
    {
        [Key]
        public int MaSP { get; set; }

        public required string TenSP { get; set; }

        public required decimal GiaSP { get; set; }

        public int SoLuong { get; set; }

        public int MaTheLoai { get; set; }


        [ForeignKey("MaTheLoai")]
        public TheLoai? TheLoai { get; set; }

    }
}
