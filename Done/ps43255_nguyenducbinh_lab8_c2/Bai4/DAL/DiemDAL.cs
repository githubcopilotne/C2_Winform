using Model;

namespace DAL
{
    public class DiemDAL
    {
        ApplicationDbContext db = new ApplicationDbContext();

        public List<Diem> GetAll()
        {
            return db.Diem.ToList();
        }

        public bool AddDiem(Diem diem)
        {
            try
            {
                db.Diem.Add(diem);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateDiem(Diem diem)
        {
            try
            {
                var existingDiem = db.Diem.Find(diem.Id);
                if (existingDiem != null)
                {
                    existingDiem.MaSV = diem.MaSV;
                    existingDiem.HocPhan = diem.HocPhan;
                    existingDiem.DiemLab = diem.DiemLab;
                    existingDiem.DiemQuiz = diem.DiemQuiz;
                    existingDiem.DiemThi = diem.DiemThi;
                    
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

        public bool DeleteDiem(int id)
        {
            try
            {
                var diem = db.Diem.Find(id);
                if (diem != null)
                {
                    db.Diem.Remove(diem);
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

        public Diem? GetDiemById(int id)
        {
            try
            {
                return db.Diem.Find(id);
            }
            catch
            {
                return null;
            }
        }
    }
}