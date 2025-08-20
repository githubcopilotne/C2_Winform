using BLL.Validators;
using DAL.Repositories;

namespace BLL.Services
{
    public class TaikhoanService
    {
        private readonly TaikhoanReponsitory _taikhoanRepository;
        private readonly TaiKhoanValidator _Validator;
        public TaikhoanService()
        {
            _taikhoanRepository = new TaikhoanReponsitory();
            _Validator = new TaiKhoanValidator();
        }

        public async Task<IEnumerable<object?>> GetTaiKhoan()
        {
            var listaccount = await _taikhoanRepository.GetAllTaiKhoanAsync();

            return listaccount.Select(x => new
            {
                x.MaNhanVien,
                x.HoTen,
                NgaySinh = x.NgaySinh.ToString("dd/MM/yyyy"),
                x.SoDienThoai,
                Vaitro = x.Vaitro ? "Admin" : "Thủ thư",
                x.TenDangNhap,
                x.MatKhau
            });
        }

        public async Task<string> AddAccount(string hoTen, string ngaySinh, string soDienThoai, string tenDangNhap, string matKhau, bool vaitro)
        {
            string Error = _Validator.ValidateTaiKhoan(hoTen, ngaySinh, soDienThoai, tenDangNhap, matKhau);

            if (!string.IsNullOrEmpty(Error))
            {
                return Error;
            }

            try
            {
                bool tenDangNhapExists = await _taikhoanRepository.CheckTenDangNhapExistsAsync(tenDangNhap);
                if (tenDangNhapExists)
                {
                    return "Tên đăng nhập đã tồn tại";
                }
                bool soDienThoaiExists = await _taikhoanRepository.CheckSoDienThoaiExistsAsync(soDienThoai);
                if (soDienThoaiExists)
                {
                    return "Số điện thoại đã tồn tại";
                }
                var taiKhoan = new DAL.Models.TaiKhoan
                {
                    HoTen = hoTen,
                    NgaySinh = DateTime.ParseExact(ngaySinh, "dd/MM/yyyy", null),
                    SoDienThoai = soDienThoai,
                    TenDangNhap = tenDangNhap,
                    MatKhau = matKhau,
                    Vaitro = vaitro
                };

                await _taikhoanRepository.AddTaiKhoanAsync(taiKhoan);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Lỗi hệ thống: {ex.Message}";
            }
        }

        public async Task<string> UpdateAccount(int maNhanVien, string hoTen, string ngaySinh, string soDienThoai, string tenDangNhap, string matKhau, bool vaitro)
        {
            string Error = _Validator.ValidateTaiKhoanForUpdate(maNhanVien, hoTen, ngaySinh, soDienThoai, tenDangNhap, matKhau);

            if (!string.IsNullOrEmpty(Error))
            {
                return Error;
            }

            try
            {
                var existingTaiKhoan = await _taikhoanRepository.GetTaiKhoanByIdAsync(maNhanVien);
                if (existingTaiKhoan == null)
                {
                    return "Không tìm thấy tài khoản cần cập nhật";
                }

                bool tenDangNhapExists = await _taikhoanRepository.CheckTenDangNhapExistsForUpdateAsync(tenDangNhap, maNhanVien);
                if (tenDangNhapExists)
                {
                    return "Tên đăng nhập đã tồn tại";
                }

                bool soDienThoaiExists = await _taikhoanRepository.CheckSoDienThoaiExistsForUpdateAsync(soDienThoai, maNhanVien);
                if (soDienThoaiExists)
                {
                    return "Số điện thoại đã tồn tại";
                }

                existingTaiKhoan.HoTen = hoTen;
                existingTaiKhoan.NgaySinh = DateTime.ParseExact(ngaySinh, "dd/MM/yyyy", null);
                existingTaiKhoan.SoDienThoai = soDienThoai;
                existingTaiKhoan.TenDangNhap = tenDangNhap;
                existingTaiKhoan.MatKhau = matKhau;
                existingTaiKhoan.Vaitro = vaitro;

                await _taikhoanRepository.UpdateTaiKhoanAsync(existingTaiKhoan);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Lỗi hệ thống: {ex.Message}";
            }
        }

        public async Task<string> DeleteAccount(int maNhanVien)
        {
            string Error = _Validator.ValidateTaiKhoanForDelete(maNhanVien);

            if (!string.IsNullOrEmpty(Error))
            {
                return Error;
            }

            try
            {
                var taiKhoan = await _taikhoanRepository.GetTaiKhoanByIdAsync(maNhanVien);
                if (taiKhoan == null)
                {
                    return "Không tìm thấy tài khoản cần xóa";
                }

                await _taikhoanRepository.DeleteTaiKhoanAsync(taiKhoan);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Lỗi hệ thống: {ex.Message}";
            }
        }

        public async Task<(string, IEnumerable<object?>)> SearchAccount(string keyword)
        {
            string Error = _Validator.ValidateSearchTaiKhoan(keyword);

            if (!string.IsNullOrEmpty(Error))
            {
                return (Error, Enumerable.Empty<object?>());
            }

            try
            {
                var searchResults = await _taikhoanRepository.SearchTaiKhoanAsync(keyword);
                if (!searchResults.Any())
                {
                    return ("Không tìm thấy tài khoản nào", Enumerable.Empty<object?>());
                }

                var formattedResults = searchResults.Select(x => new
                {
                    x.MaNhanVien,
                    x.HoTen,
                    NgaySinh = x.NgaySinh.ToString("dd/MM/yyyy"),
                    x.SoDienThoai,
                    Vaitro = x.Vaitro ? "Admin" : "Thủ thư",
                    x.TenDangNhap,
                    x.MatKhau
                });

                return (string.Empty, formattedResults);
            }
            catch (Exception ex)
            {
                return ($"Lỗi hệ thống: {ex.Message}", Enumerable.Empty<object?>());
            }
        }
    }
}
