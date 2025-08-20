using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bai1.Models
{
    public class HocPhan
    {
        [Key]
        public required string MaHocPhan { get; set; }
        public required string TenHocPhan { get; set; }
        public int SoTinChi { get; set; }
        public int HocKy { get; set; }
        public required string MaNganh { get; set; }
        [ForeignKey("MaNganh")]
        public Nganh? Nganh { get; set; }
    }
}
