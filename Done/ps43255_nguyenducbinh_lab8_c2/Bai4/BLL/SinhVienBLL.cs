using DAL;
using Model;

namespace BLL
{
    public class SinhVienBLL
    {
        SinhVienDAL SV = new SinhVienDAL();

        public List<object> GetAllStudent()
        {
            var list = SV.GetAll();
            return list.Select(x => new
            {
                x.MaSV,
                x.HoTen,
                GioiTinh = x.GioiTinh ? "Nam" : "Nữ",
                x.DiaChi,
                x.HeDaoTao,
                x.Nganh,
                x.Lop
            }).Cast<object>().ToList();
        }

        public bool AddStudent(string maSV, string hoTen, bool gioiTinh, string diaChi, string heDaoTao, string nganh, string lop)
        {
            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(hoTen) || 
                string.IsNullOrWhiteSpace(diaChi) || string.IsNullOrWhiteSpace(heDaoTao) ||
                string.IsNullOrWhiteSpace(nganh) || string.IsNullOrWhiteSpace(lop))
            {
                return false;
            }

            var sinhVien = new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen,
                GioiTinh = gioiTinh,
                DiaChi = diaChi,
                HeDaoTao = heDaoTao,
                Nganh = nganh,
                Lop = lop
            };

            return SV.AddStudent(sinhVien);
        }

        public bool UpdateStudent(string maSV, string hoTen, bool gioiTinh, string diaChi, string heDaoTao, string nganh, string lop)
        {
            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(hoTen) || 
                string.IsNullOrWhiteSpace(diaChi) || string.IsNullOrWhiteSpace(heDaoTao) ||
                string.IsNullOrWhiteSpace(nganh) || string.IsNullOrWhiteSpace(lop))
            {
                return false;
            }

            var sinhVien = new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen,
                GioiTinh = gioiTinh,
                DiaChi = diaChi,
                HeDaoTao = heDaoTao,
                Nganh = nganh,
                Lop = lop
            };

            return SV.UpdateStudent(sinhVien);
        }

        public SinhVien? GetStudentById(string maSV)
        {
            return SV.GetStudentById(maSV);
        }

        public bool DeleteStudent(string maSV)
        {
            if (string.IsNullOrWhiteSpace(maSV))
            {
                return false;
            }

            return SV.DeleteStudent(maSV);
        }
    }
}
