using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bai1.Models
{
    public class Diem
    {
        [Key]
        public int Id { get; set; }
        public required string MaSV { get; set; }

        [ForeignKey("MaSV")]
        public SinhVien? SinhVien { get; set; }

        public required string MaHocPhan { get; set; }
        [ForeignKey("MaHocPhan")]
        public HocPhan? HocPhan { get; set; }

        public double DiemLab { get; set; }
        public double DiemQuiz { get; set; }
        public double DiemThi { get; set; }

    }
}
