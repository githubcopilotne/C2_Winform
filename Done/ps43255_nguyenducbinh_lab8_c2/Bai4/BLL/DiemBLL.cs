using DAL;
using Model;

namespace BLL
{
    public class DiemBLL
    {
        DiemDAL diemDAL = new DiemDAL();
        SinhVienDAL sinhVienDAL = new SinhVienDAL();

        public List<object> GetAllDiem()
        {
            var list = diemDAL.GetAll();
            return list.Select(x => new
            {
                x.Id,
                x.MaSV,
                x.HocPhan,
                x.DiemLab,
                x.DiemQuiz,
                x.DiemThi,
                DiemTong = Math.Round((x.DiemLab + x.DiemQuiz + x.DiemThi) / 3, 2)
            }).Cast<object>().ToList();
        }

        public bool AddDiem(string maSV, string hocPhan, double diemLab, double diemQuiz, double diemThi)
        {
            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(hocPhan))
            {
                return false;
            }

            if (diemLab < 0 || diemLab > 10 || diemQuiz < 0 || diemQuiz > 10 || diemThi < 0 || diemThi > 10)
            {
                return false;
            }

            // Kiểm tra mã sinh viên có tồn tại không
            var existingStudent = sinhVienDAL.GetStudentById(maSV);
            if (existingStudent == null)
            {
                return false;
            }

            var diem = new Diem
            {
                MaSV = maSV,
                HocPhan = hocPhan,
                DiemLab = diemLab,
                DiemQuiz = diemQuiz,
                DiemThi = diemThi
            };

            return diemDAL.AddDiem(diem);
        }

        public bool UpdateDiem(int id, string maSV, string hocPhan, double diemLab, double diemQuiz, double diemThi)
        {
            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(hocPhan) ||
                diemLab < 0 || diemLab > 10 || diemQuiz < 0 || diemQuiz > 10 || 
                diemThi < 0 || diemThi > 10)
            {
                return false;
            }

            var diem = new Diem
            {
                Id = id,
                MaSV = maSV,
                HocPhan = hocPhan,
                DiemLab = diemLab,
                DiemQuiz = diemQuiz,
                DiemThi = diemThi
            };

            return diemDAL.UpdateDiem(diem);
        }

        public bool DeleteDiem(int id)
        {
            return diemDAL.DeleteDiem(id);
        }

        public Diem? GetDiemById(int id)
        {
            return diemDAL.GetDiemById(id);
        }
    }
}