using BLL.Validators;
using DAL.Models;
using DAL.Repositories;

namespace BLL.Services
{
    public class SachService
    {
        private readonly SachReponsitory _sachRepository;
        private readonly SachValidator _Validator;
        public SachService()
        {
            _sachRepository = new SachReponsitory();
            _Validator = new SachValidator();
        }

        public async Task<IEnumerable<TheLoai>> GetTheLoai()
        {
            return await _sachRepository.GetAllTheLoaiAsync();
        }

        public async Task<IEnumerable<Sach>> GetSach()
        {
            return await _sachRepository.GetAllSachAsync();
        }

        public async Task<string> AddSach(string maSach, string tenSach, string tacGia, string nhaXuatBan, string namXuatBan, string maTheLoai)
        {
            var Error = _Validator.ValidateSach(maSach, tenSach, tacGia, nhaXuatBan, namXuatBan, maTheLoai);

            if (!string.IsNullOrEmpty(Error))
            {
                return Error;
            }

            try
            {
                bool maSachExists = await _sachRepository.CheckMaSachExistsAsync(maSach);
                if (maSachExists)
                {
                    return "Mã sách đã tồn tại";
                }

                bool tenSachExists = await _sachRepository.CheckTenSachExistsAsync(tenSach);
                if (tenSachExists)
                {
                    return "Tên sách đã tồn tại";
                }

                var sach = new Sach
                {
                    MaSach = maSach,
                    TenSach = tenSach,
                    TacGia = tacGia,
                    NhaXuatBan = nhaXuatBan,
                    NamXuatBan = int.Parse(namXuatBan),
                    MaTheLoai = int.Parse(maTheLoai)
                };

                await _sachRepository.AddSachAsync(sach);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Lỗi hệ thống: {ex.Message}";
            }
        }

        public async Task<string> UpdateSach(string maSach, string tenSach, string tacGia, string nhaXuatBan, string namXuatBan, string maTheLoai)
        {
            var Error = _Validator.ValidateSachForUpdate(maSach, tenSach, tacGia, nhaXuatBan, namXuatBan, maTheLoai);
            if (!string.IsNullOrEmpty(Error))
            {
                return Error;
            }
            try
            {
                var existingSach = await _sachRepository.GetSachByMaSachAsync(maSach);
                if (existingSach == null)
                {
                    return "Không tìm thấy sách cần cập nhật";
                }

                bool tenSachExists = await _sachRepository.CheckTenSachExistsForUpdateAsync(tenSach, maSach);
                if (tenSachExists)
                {
                    return "Tên sách đã tồn tại";
                }

                existingSach.TenSach = tenSach;
                existingSach.TacGia = tacGia;
                existingSach.NhaXuatBan = nhaXuatBan;
                existingSach.NamXuatBan = int.Parse(namXuatBan);
                existingSach.MaTheLoai = int.Parse(maTheLoai);

                await _sachRepository.UpdateSachAsync(existingSach);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Lỗi hệ thống: {ex.Message}";
            }
        }

        public async Task<string> DeleteSach(string maSach)
        {
            var Error = _Validator.ValidateSachForDelete(maSach);
            if (!string.IsNullOrEmpty(Error))
            {
                return Error;
            }

            try
            {
                var sach = await _sachRepository.GetSachByMaSachAsync(maSach);
                if (sach == null)
                {
                    return "Không tìm thấy sách cần xóa";
                }

                await _sachRepository.DeleteSachAsync(sach);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Lỗi hệ thống: {ex.Message}";
            }
        }

        public async Task<(string, IEnumerable<Sach?>)> SearchSach(string keyword)
        {
            var Error = _Validator.ValidateSearch(keyword);

            if (!string.IsNullOrEmpty(Error))
            {
                return (Error, Enumerable.Empty<Sach?>());
            }
            try
            {
                var listbook = await _sachRepository.SearchSachAsync(keyword);
                if (!listbook.Any())
                {
                    return ("Không tìm thấy sách nào", Enumerable.Empty<Sach?>());
                }

                return (string.Empty, listbook);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi hệ thống: {ex.Message}");
            }
        }


    }
}
