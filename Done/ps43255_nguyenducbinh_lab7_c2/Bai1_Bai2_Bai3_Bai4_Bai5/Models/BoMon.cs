using System.ComponentModel.DataAnnotations;

namespace Bai1.Models
{
    public class BoMon
    {
        [Key]
        public required string MaBoMon { get; set; }
        public required string TenBoMon { get; set; }

        public ICollection<Nganh>? Nganhs { get; set; }

    }
}
