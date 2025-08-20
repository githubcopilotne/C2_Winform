using System.Globalization;
using System.Text.RegularExpressions;

namespace BLL.Validators
{
    public class TaiKhoanValidator
    {
        public string ValidateTaiKhoan(string hoTen, string ngaySinh, string soDienThoai, string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(hoTen) ||
                string.IsNullOrWhiteSpace(ngaySinh) ||
                string.IsNullOrWhiteSpace(soDienThoai) ||
                string.IsNullOrWhiteSpace(tenDangNhap) ||
                string.IsNullOrWhiteSpace(matKhau))
            {
                return "Vui lòng nhập đủ các thông tin";
            }

            if (hoTen.Length < 2)
            {
                return "Họ tên phải có ít nhất 2 ký tự";
            }
            if (hoTen.Length > 50)
            {
                return "Họ tên không được quá 50 ký tự";
            }

            if (!DateTime.TryParseExact(ngaySinh, "dd/MM/yyyy", null, DateTimeStyles.None, out DateTime ngaySinhDate))
            {
                return "Ngày sinh không hợp lệ (định dạng: dd/MM/yyyy)";
            }
            if (ngaySinhDate >= DateTime.Now)
            {
                return "Ngày sinh phải trước ngày hiện tại";
            }
            if (ngaySinhDate < new DateTime(1900, 1, 1))
            {
                return "Ngày sinh không được trước năm 1900";
            }

            var age = DateTime.Now.Year - ngaySinhDate.Year;
            if (DateTime.Now.DayOfYear < ngaySinhDate.DayOfYear)
                age--;
            if (age < 18)
            {
                return "Nhân viên phải từ 18 tuổi trở lên";
            }

            if (!IsValidPhoneNumber(soDienThoai))
            {
                return "Số điện thoại không hợp lệ (phải có 10 chữ số và bắt đầu bằng 0)";
            }

            if (tenDangNhap.Length < 3)
            {
                return "Tên đăng nhập phải có ít nhất 3 ký tự";
            }
            if (tenDangNhap.Length > 10)
            {
                return "Tên đăng nhập không được quá 10 ký tự";
            }
            if (!IsValidUsername(tenDangNhap))
            {
                return "Tên đăng nhập chỉ được chứa chữ cái, số và dấu gạch dưới";
            }

            if (matKhau.Length < 3)
            {
                return "Mật khẩu phải có ít nhất 3 ký tự";
            }
            if (matKhau.Length > 20)
            {
                return "Mật khẩu không được quá 20 ký tự";
            }

            return string.Empty;
        }

        public string ValidateTaiKhoanForUpdate(int maNhanVien, string hoTen, string ngaySinh, string soDienThoai, string tenDangNhap, string matKhau)
        {
            if (maNhanVien <= 0)
            {
                return "Vui lòng chọn tài khoản để cập nhật";
            }

            return ValidateTaiKhoan(hoTen, ngaySinh, soDienThoai, tenDangNhap, matKhau);
        }

        public string ValidateTaiKhoanForDelete(int maNhanVien)
        {
            if (maNhanVien <= 0)
            {
                return "Vui lòng chọn tài khoản để xóa";
            }
            return string.Empty;
        }

        public string ValidateSearchTaiKhoan(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return "Vui lòng nhập từ khóa tìm kiếm";
            }
            return string.Empty;
        }

        private bool IsValidPhoneNumber(string phoneNumber)
        {
            return Regex.IsMatch(phoneNumber, @"^0\d{9}$");
        }

        private bool IsValidUsername(string username)
        {
            return Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$");
        }
    }
}
