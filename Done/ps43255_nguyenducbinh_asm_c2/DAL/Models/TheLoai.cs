using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class TheLoai
    {
        [Key]
        public int MaTheLoai { get; set; }
        public required string TenTheLoai { get; set; }

        public ICollection<Sach>? Sach { get; set; }
    }
}
