using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bai1.Models
{
    public class Lop
    {
        [Key]
        public required string MaLop { get; set; }
        public required string TenLop { get; set; }
        public required string MaNganh { get; set; }
        [ForeignKey("MaNganh")]
        public Nganh? Nganh { get; set; }
        public ICollection<SinhVien>? SinhViens { get; set; }

    }
}
