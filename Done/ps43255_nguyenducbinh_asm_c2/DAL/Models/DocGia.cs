using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class DocGia
    {
        [Key]
        public int MaDocGia { get; set; }
        public required string HoTen { get; set; }
        public required string SoDienThoai { get; set; }

        //public ICollection<PhieuMuon>? PhieuMuons { get; set; }
    }
}
