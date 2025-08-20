using System.Text.RegularExpressions;

namespace BLL.Validators
{
    public class DocGiaValidator
    {
        public string ValidateDocGia(string tenDocGia, string soDienThoai)
        {
            if (string.IsNullOrWhiteSpace(tenDocGia) || string.IsNullOrWhiteSpace(soDienThoai))
            {
                return "Vui lòng nhập đủ các thông tin";
            }

            if (tenDocGia.Length < 2)
            {
                return "Họ tên phải có ít nhất 2 ký tự";
            }
            if (tenDocGia.Length > 50)
            {
                return "Họ tên không được quá 50 ký tự";
            }

            if (!IsValidPhoneNumber(soDienThoai))
            {
                return "Số điện thoại không hợp lệ (phải có 10 chữ số và bắt đầu bằng 0)";
            }

            return string.Empty;
        }

        public string ValidateDocGiaForUpdate(int maDocGia, string hoTen, string SoDienThoai)
        {
            if (maDocGia <= 0)
            {
                return "Vui lòng chọn độc giả để cập nhật";
            }
            return ValidateDocGia(hoTen, SoDienThoai);
        }

        public string ValidateDocGiaForDelete(int maDocGia)
        {
            if (maDocGia <= 0)
            {
                return "Vui lòng chọn độc giả để xóa";
            }
            return string.Empty;
        }

        public string ValidateDocGiaForSearch(string keyword)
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
    }
}
