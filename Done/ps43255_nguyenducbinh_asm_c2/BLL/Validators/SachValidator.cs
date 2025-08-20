namespace BLL.Validators
{
    public class SachValidator
    {
        public string ValidateSach(string maSach, string tenSach, string tacGia, string nhaXuatBan, string namXuatBan, string maTheLoai)
        {
            if (string.IsNullOrWhiteSpace(maSach) ||
                string.IsNullOrWhiteSpace(tenSach) ||
                string.IsNullOrWhiteSpace(tacGia) ||
                string.IsNullOrWhiteSpace(nhaXuatBan) ||
                string.IsNullOrWhiteSpace(namXuatBan) ||
                maTheLoai == "0")
            {
                return "Vui lòng nhập đủ các thông tin";
            }
            if (maSach.Length > 10) return "Mã sách không được quá 10 ký tự";
            if (tenSach.Length > 100) return "Tên sách không được quá 100 ký tự";
            if (tacGia.Length > 50) return "Tác giả không được quá 50 ký tự";
            if (nhaXuatBan.Length > 50) return "Nhà xuất bản không được quá 50 ký tự";

            if (!int.TryParse(namXuatBan, out int nam))
            {
                return "Năm xuất bản phải là số";
            }
            if (nam < 1900 || nam > DateTime.Now.Year)
            {
                return $"Năm xuất bản phải từ 1900 đến {DateTime.Now.Year}";
            }

            return string.Empty;
        }

        public string ValidateSachForUpdate(string maSach, string tenSach, string tacGia, string nhaXuatBan, string namXuatBan, string maTheLoai)
        {
            if (string.IsNullOrWhiteSpace(maSach))
            {
                return "Vui lòng chọn sách để cập nhật";
            }
            return ValidateSach(maSach, tenSach, tacGia, nhaXuatBan, namXuatBan, maTheLoai);
        }

        public string ValidateSachForDelete(string maSach)
        {
            if (string.IsNullOrWhiteSpace(maSach))
            {
                return "Vui lòng chọn sách để xóa";
            }
            return string.Empty;
        }

        public string ValidateSearch(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return "Vui lòng nhập từ khóa tìm kiếm";
            }
            return string.Empty;
        }
    }
}
