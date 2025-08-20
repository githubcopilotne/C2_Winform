using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class PhieuMuon
    {
        [Key]
        public int MaPhieuMuon { get; set; }
        public int MaNhanVien { get; set; }
        [ForeignKey("MaNhanVien")]
        public TaiKhoan? TaiKhoan { get; set; }
        public int MaDocGia { get; set; }
        [ForeignKey("MaDocGia")]
        public DocGia? DocGia { get; set; }
        public required DateTime NgayMuon { get; set; }
        public DateTime NgayHetHan { get; set; }
        public DateTime? NgayTra { get; set; }
        public required string Status { get; set; }
        public string? GhiChu { get; set; }

        //public ICollection<ChiTietPhieuMuon>? ChiTietPhieuMuons { get; set; }
    }
}
