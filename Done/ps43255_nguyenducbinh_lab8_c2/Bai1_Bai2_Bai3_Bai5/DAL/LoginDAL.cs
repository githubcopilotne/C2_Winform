using Model;

namespace DAL
{
    public class LoginDAL
    {
        public bool CheckAdminLogin(string tenDN, string matKhau)
        {
            using (var context = new AppDbContext())
            {
                var admin = context.NhanVien
                    .FirstOrDefault(nv => nv.TenDN == tenDN && nv.VaiTro == "Admin");

                if (admin != null)
                {
                    return BCrypt.Net.BCrypt.Verify(matKhau, admin.MatKhau);
                }
                return false;
            }
        }

        public bool CheckUserExists(string tenDN, string matKhau)
        {
            using (var context = new AppDbContext())
            {
                var user = context.NhanVien
                    .FirstOrDefault(nv => nv.TenDN == tenDN);

                if (user != null)
                {
                    return BCrypt.Net.BCrypt.Verify(matKhau, user.MatKhau);
                }
                return false;
            }
        }

        public bool CheckMaNVExists(string maNV)
        {
            using (var context = new AppDbContext())
            {
                return context.NhanVien.Any(nv => nv.MaNV == maNV);
            }
        }
        public bool CheckTenDNExists(string tenDN)
        {
            using (var context = new AppDbContext())
            {
                return context.NhanVien.Any(nv => nv.TenDN == tenDN);
            }
        }

        public void Create(NhanVien nhanVien)
        {
            using (var context = new AppDbContext())
            {
                nhanVien.MatKhau = BCrypt.Net.BCrypt.HashPassword(nhanVien.MatKhau);
                context.NhanVien.Add(nhanVien);
                context.SaveChanges();
            }
        }

        public string SaveImageFile(string sourcePath, string employeeId)
        {
            try
            {
                string imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "Images");
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                string fileExtension = Path.GetExtension(sourcePath);
                string fileName = $"{employeeId}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                string destinationPath = Path.Combine(imagesFolder, fileName);

                File.Copy(sourcePath, destinationPath, true);
                return destinationPath;
            }
            catch
            {
                return string.Empty;
            }
        }

        public NhanVien GetNhanVienById(string maNV)
        {
            using (var context = new AppDbContext())
            {
                return context.NhanVien.FirstOrDefault(nv => nv.MaNV == maNV)!;
            }
        }

        public void Update(NhanVien nhanVien)
        {
            using (var context = new AppDbContext())
            {
                nhanVien.MatKhau = BCrypt.Net.BCrypt.HashPassword(nhanVien.MatKhau);
                context.NhanVien.Update(nhanVien);
                context.SaveChanges();
            }
        }

        public void Delete(string maNV)
        {
            using (var context = new AppDbContext())
            {
                var nhanVien = context.NhanVien.FirstOrDefault(nv => nv.MaNV == maNV);
                if (nhanVien != null)
                {
                    context.NhanVien.Remove(nhanVien);
                    context.SaveChanges();
                }
            }
        }

        public List<NhanVien> GetAllNhanVien()
        {
            using (var context = new AppDbContext())
            {
                return context.NhanVien.ToList();
            }
        }
    }
}