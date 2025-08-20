using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bai1.Models
{
    public class Nganh
    {
        [Key]
        public required string MaNganh { get; set; }
        public required string TenNganh { get; set; }

        public required string MaBoMon { get; set; }

        [ForeignKey("MaBoMon")]
        public BoMon? BoMon { get; set; }
        public ICollection<HocPhan>? HocPhan { get; set; }
    }
}
