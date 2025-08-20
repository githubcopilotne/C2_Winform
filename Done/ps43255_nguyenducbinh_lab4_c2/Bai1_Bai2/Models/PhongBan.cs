using System.ComponentModel.DataAnnotations;

namespace Bai1_Bai2.Models
{
    public class PhongBan
    {
        [Key]
        public required string MaPhongBan { get; set; }

        public required string TenPhongBan { get; set; }

        public required string TruongPhong { get; set; }

        public ICollection<NhanVien>? NhanViens { get; set; }
    }
}
