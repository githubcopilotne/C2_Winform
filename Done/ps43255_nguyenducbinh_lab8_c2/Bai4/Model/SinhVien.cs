using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class SinhVien
    {
        [Key]
        public required string MaSV { get; set; }
        public required string HoTen { get; set; }
        public bool GioiTinh { get; set; }
        public required string DiaChi { get; set; }
        public required string HeDaoTao { get; set; }
        public required string Nganh { get; set; }
        public required string Lop { get; set; }


    }
}
