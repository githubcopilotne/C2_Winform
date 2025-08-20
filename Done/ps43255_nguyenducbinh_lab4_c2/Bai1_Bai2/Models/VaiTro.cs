using System.ComponentModel.DataAnnotations;

namespace Bai1_Bai2.Models
{
    public class VaiTro
    {
        [Key]
        public required string MaVaiTro { get; set; }

        public required string TenVaiTro { get; set; }

        public ICollection<NhanVien>? NhanViens { get; set; }

    }
}
