using Model;

namespace DAL
{
    public class SinhVienDAL
    {
        ApplicationDbContext db = new ApplicationDbContext();

        public List<SinhVien> GetAll()
        {
            return db.Sinhvien.ToList();
        }

        public bool AddStudent(SinhVien sinhVien)
        {
            try
            {
                db.Sinhvien.Add(sinhVien);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateStudent(SinhVien sinhVien)
        {
            try
            {
                var existingStudent = db.Sinhvien.Find(sinhVien.MaSV);
                if (existingStudent != null)
                {
                    existingStudent.HoTen = sinhVien.HoTen;
                    existingStudent.GioiTinh = sinhVien.GioiTinh;
                    existingStudent.DiaChi = sinhVien.DiaChi;
                    existingStudent.HeDaoTao = sinhVien.HeDaoTao;
                    existingStudent.Nganh = sinhVien.Nganh;
                    existingStudent.Lop = sinhVien.Lop;
                    
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public SinhVien? GetStudentById(string maSV)
        {
            try
            {
                return db.Sinhvien.Find(maSV);
            }
            catch
            {
                return null;
            }
        }

        public bool DeleteStudent(string maSV)
        {
            try
            {
                var student = db.Sinhvien.Find(maSV);
                if (student != null)
                {
                    db.Sinhvien.Remove(student);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
