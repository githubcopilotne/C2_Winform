using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class ChiTietPhieuMuon
    {
        [Key]
        public int Id { get; set; }
        public int MaPhieuMuon { get; set; }
        [ForeignKey("MaPhieuMuon")]
        public PhieuMuon? PhieuMuon { get; set; }

        public required string MaSach { get; set; }
        [ForeignKey("MaSach")]
        public Sach? Sach { get; set; }

        public int SoLuong { get; set; }

    }
}
