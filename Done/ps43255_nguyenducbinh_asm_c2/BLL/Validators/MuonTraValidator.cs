namespace BLL.Validators
{
    public class MuonTraValidator
    {

        public string ValidateSoDienThoai(string soDienThoai)
        {
            if (string.IsNullOrEmpty(soDienThoai))
            {
                return "Vui lòng nhập số điện thoại độc giả";
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(soDienThoai, @"^\d{10}$"))
            {
                return "Số điện thoại không hợp lệ";
            }

            return string.Empty;
        }

        public string ValidatePhieuMuon(DateTime ngayMuon, DateTime ngayHenTra, string trangThai)
        {

            if (string.IsNullOrEmpty(trangThai))
            {
                return "Trạng thái không được để trống";
            }

            if (ngayHenTra.Date <= ngayMuon.Date)
            {
                return "Ngày hết hạn phải lớn hơn ngày mượn";
            }

            return string.Empty;
        }



    }
}
