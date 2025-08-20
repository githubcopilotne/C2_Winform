using System.ComponentModel.DataAnnotations;

namespace Bai4.Models
{
    public class TheLoai
    {
        [Key]
        public int MaTheLoai { get; set; }
        public required string TenTheLoai { get; set; }

        public ICollection<SanPham>? SanPhams { get; set; }
    }
}
