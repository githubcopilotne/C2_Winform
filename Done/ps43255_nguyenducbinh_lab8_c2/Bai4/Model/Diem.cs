using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model
{
    public class Diem
    {
        [Key]
        public int Id { get; set; }
        public required string MaSV { get; set; }

        [ForeignKey("MaSV")]
        public SinhVien? SinhVien { get; set; }

        public required string HocPhan { get; set; }
        public double DiemLab { get; set; }
        public double DiemQuiz { get; set; }
        public double DiemThi { get; set; }

    }
}
