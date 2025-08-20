using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class Sach
    {
        [Key]
        public required string MaSach { get; set; }
        public required string TenSach { get; set; }
        public string TacGia { get; set; } = string.Empty;
        public string NhaXuatBan { get; set; } = string.Empty;
        public int NamXuatBan { get; set; }

        public int MaTheLoai { get; set; }
        [ForeignKey("MaTheLoai")]
        public TheLoai? TheLoai { get; set; }

        //public ICollection<ChiTietPhieuMuon>? ChiTietPhieuMuons { get; set; }
    }
}
