using DAL;
using Model;

namespace BLL
{
    public class LoginBLL
    {
        LoginDAL LoginDAL = new LoginDAL();

        public string AdminLogin(string tenDN, string matKhau)
        {
            if (string.IsNullOrEmpty(tenDN.Trim()) || string.IsNullOrEmpty(matKhau.Trim()))
            {
                return "Vui lòng nhập tài khoản, mật khẩu.";
            }
            if (LoginDAL.CheckAdminLogin(tenDN, matKhau))
            {
                return "Login thành công";
            }

            if (LoginDAL.CheckUserExists(tenDN, matKhau))
            {
                return "Chỉ có Admin mới login được";
            }

            return "Tài khoản hoặc mật khẩu không đúng.";
        }

        public string AddNhanVien(string maNV, string tenNV, string tenDN, string vaiTro, string matKhau, string imagePath = "")
        {
            if (string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(tenNV) ||
                string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(vaiTro) ||
                string.IsNullOrEmpty(matKhau))
            {
                return "Vui lòng nhập đầy đủ thông tin";
            }
            if (LoginDAL.CheckMaNVExists(maNV))
            {
                return "Mã nhân viên đã tồn tại";
            }
            if (LoginDAL.CheckTenDNExists(tenDN))
            {
                return "Tên tài khoản đã tồn tại";
            }

            string finalImagePath = "";
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                finalImagePath = LoginDAL.SaveImageFile(imagePath, maNV);
            }

            var nhanVien = new NhanVien
            {
                MaNV = maNV,
                TenNV = tenNV,
                TenDN = tenDN,
                VaiTro = vaiTro,
                MatKhau = matKhau,
                ImagePath = finalImagePath
            };
            LoginDAL.Create(nhanVien);
            return string.Empty;
        }

        public string UpdateNhanVien(string maNV, string tenNV, string tenDN, string vaiTro, string matKhau, string imagePath = "")
        {
            if (string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(tenNV) ||
                string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(vaiTro) ||
                string.IsNullOrEmpty(matKhau))
            {
                return "Vui lòng nhập đầy đủ thông tin";
            }

            var existingNV = LoginDAL.GetNhanVienById(maNV);
            if (existingNV == null)
            {
                return "Không tìm thấy nhân viên";
            }

            string finalImagePath = existingNV.ImagePath ?? "";
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                finalImagePath = LoginDAL.SaveImageFile(imagePath, maNV);
            }

            var nhanVien = new NhanVien
            {
                MaNV = maNV,
                TenNV = tenNV,
                TenDN = tenDN,
                VaiTro = vaiTro,
                MatKhau = matKhau,
                ImagePath = finalImagePath
            };

            LoginDAL.Update(nhanVien);
            return string.Empty;
        }

        public string DeleteNhanVien(string maNV)
        {
            if (string.IsNullOrEmpty(maNV))
            {
                return "Vui lòng chọn nhân viên cần xóa";
            }

            var existingNV = LoginDAL.GetNhanVienById(maNV);
            if (existingNV == null)
            {
                return "Không tìm thấy nhân viên";
            }

            LoginDAL.Delete(maNV);
            return string.Empty;
        }

        public List<NhanVien> GetAllNhanVien()
        {
            return LoginDAL.GetAllNhanVien();
        }
    }
}
