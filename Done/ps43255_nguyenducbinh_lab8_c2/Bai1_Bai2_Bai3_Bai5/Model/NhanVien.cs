using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model
{

    [Table("NhanVien")]
    public class NhanVien
    {
        [Key]
        [StringLength(10)]
        public string MaNV { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TenNV { get; set; } = string.Empty;

        [StringLength(50)]
        public string TenDN { get; set; } = string.Empty;

        [StringLength(20)]
        public string VaiTro { get; set; } = string.Empty;

        [StringLength(255)]
        public string MatKhau { get; set; } = string.Empty;

        [StringLength(500)]
        public string? ImagePath { get; set; }
    }
}
