using BLL.Validators;
using DAL.Models;
using DAL.Repositories;

namespace BLL.Services
{
    public class DocGiaService
    {
        private readonly DocGiaReponsitory _docGiaReponsitory;
        private readonly DocGiaValidator _Validator;
        public DocGiaService()
        {
            _docGiaReponsitory = new DocGiaReponsitory();
            _Validator = new DocGiaValidator();
        }

        public async Task<IEnumerable<DocGia>> GetDocGia()
        {
            return await _docGiaReponsitory.GetAllDocGiaAsync();
        }

        public async Task<string> AddDocGia(string tenDocGia, string soDienThoai)
        {
            string Error = _Validator.ValidateDocGia(tenDocGia, soDienThoai);
            if (!string.IsNullOrEmpty(Error))
            {
                return Error;
            }

            try
            {
                if (await _docGiaReponsitory.CheckSoDienThoaiExistsAsync(soDienThoai))
                {
                    return "Số điện thoại đã tồn tại trong hệ thống";
                }
                var newDocGia = new DocGia
                {
                    HoTen = tenDocGia,
                    SoDienThoai = soDienThoai
                };

                await _docGiaReponsitory.AddDocGiaAsync(newDocGia);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Lỗi khi thêm độc giả: {ex.Message}";

            }
        }

        public async Task<string> UpdateDocGia(int maDocGia, string tenDocGia, string soDienThoai)
        {
            string Error = _Validator.ValidateDocGiaForUpdate(maDocGia, tenDocGia, soDienThoai);
            if (!string.IsNullOrWhiteSpace(Error))
            {
                return Error;
            }
            try
            {
                var docGiaUpdate = await _docGiaReponsitory.GetDocGiaByIdAsync(maDocGia);
                if (docGiaUpdate == null)
                {
                    return "Không tìm thấy độc giả";
                }
                if (await _docGiaReponsitory.CheckSoDienThoaiExistsForUpdateAsync(soDienThoai, maDocGia))
                {
                    return "Số điện thoại đã tồn tại";
                }

                docGiaUpdate.HoTen = tenDocGia;
                docGiaUpdate.SoDienThoai = soDienThoai;

                await _docGiaReponsitory.UpdateDocGiaAsync(docGiaUpdate);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Lỗi khi thêm độc giả: {ex.Message}";
            }
        }

        public async Task<string> DeleteDocGia(int maDocGia)
        {
            string Error = _Validator.ValidateDocGiaForDelete(maDocGia);
            if (!string.IsNullOrWhiteSpace(Error))
            {
                return Error;
            }

            try
            {
                var docGia = await _docGiaReponsitory.GetDocGiaByIdAsync(maDocGia);
                if (docGia == null)
                {
                    return "Không tìm thấy độc giả";
                }

                await _docGiaReponsitory.DeleteDocGiaAsync(docGia);

                return string.Empty;

            }
            catch (Exception ex)
            {
                return $"Lỗi khi xóa độc giả: {ex.Message}";
            }
        }

        public async Task<(string, IEnumerable<DocGia>)> SearchDocGia(string keyword)
        {
            string Error = _Validator.ValidateDocGiaForSearch(keyword);
            if (!string.IsNullOrEmpty(Error))
            {
                return (Error, Enumerable.Empty<DocGia>());
            }

            try
            {
                var listDocgia = await _docGiaReponsitory.SearchDocGiaAsync(keyword);
                if (!listDocgia.Any())
                {
                    return ("Độc giả không tồn tại", Enumerable.Empty<DocGia>());
                }

                return (string.Empty, listDocgia);


            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi hệ thống: {ex.Message}");
            }
        }
    }
}
