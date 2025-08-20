using BLL.Validators;
using DAL.Repositories;

namespace BLL.Services
{
    public class BaoCaoService
    {
        private readonly BaoCaoReponsitory _baoCaoRepository;
        private readonly BaoCaoValidator _validator;

        public BaoCaoService()
        {
            _baoCaoRepository = new BaoCaoReponsitory();
            _validator = new BaoCaoValidator();
        }

        // Lấy thống kê tổng quát
        public async Task<(string error, Dictionary<string, int> stats)> GetGeneralStatsAsync()
        {
            try
            {
                var stats = new Dictionary<string, int>
                {
                    ["TotalBooks"] = await _baoCaoRepository.GetTotalBooksAsync(),
                    ["TotalReaders"] = await _baoCaoRepository.GetTotalReadersAsync(),
                    ["TotalBorrowingRecords"] = await _baoCaoRepository.GetTotalBorrowingRecordsAsync(),
                    ["CurrentBorrowing"] = await _baoCaoRepository.GetCurrentBorrowingAsync(),
                    ["OverdueBooks"] = await _baoCaoRepository.GetOverdueBooksAsync()
                };

                return (string.Empty, stats);
            }
            catch (Exception ex)
            {
                return ($"Lỗi hệ thống: {ex.Message}", new Dictionary<string, int>());
            }
        }

        // Tạo báo cáo theo loại
        public async Task<(string error, IEnumerable<object> data)> GenerateReportAsync(string reportType)
        {
            var error = _validator.ValidateReportType(reportType);
            if (!string.IsNullOrEmpty(error))
            {
                return (error, Enumerable.Empty<object>());
            }

            try
            {
                IEnumerable<object> data = reportType switch
                {
                    "Thống kê sách theo thể loại" => (await _baoCaoRepository.GetBooksByGenreAsync()).Cast<object>(),
                    "Danh sách sách được mượn nhiều nhất" => (await _baoCaoRepository.GetMostBorrowedBooksAsync()).Cast<object>(),
                    "Danh sách độc giả tích cực" => (await _baoCaoRepository.GetActiveReadersAsync()).Cast<object>(),
                    "Thống kê tình trạng mượn trả" => (await _baoCaoRepository.GetBorrowingStatusAsync()).Cast<object>(),
                    "Sách quá hạn chưa trả" => (await _baoCaoRepository.GetOverdueBooksDetailAsync()).Cast<object>(),
                    _ => Enumerable.Empty<object>()
                };

                if (!data.Any())
                {
                    return ("Không có dữ liệu để hiển thị", Enumerable.Empty<object>());
                }

                return (string.Empty, data);
            }
            catch (Exception ex)
            {
                return ($"Lỗi hệ thống: {ex.Message}", Enumerable.Empty<object>());
            }
        }

        // Lấy tên cột cho từng loại báo cáo
        public Dictionary<string, string> GetColumnHeaders(string reportType)
        {
            return reportType switch
            {
                "Thống kê sách theo thể loại" => new Dictionary<string, string>
                {
                    ["TheLoai"] = "Thể loại",
                    ["SoLuong"] = "Số lượng"
                },
                "Danh sách sách được mượn nhiều nhất" => new Dictionary<string, string>
                {
                    ["MaSach"] = "Mã sách",
                    ["TenSach"] = "Tên sách",
                    ["TacGia"] = "Tác giả",
                    ["SoLanMuon"] = "Số lần mượn"
                },
                "Danh sách độc giả tích cực" => new Dictionary<string, string>
                {
                    ["MaDocGia"] = "Mã độc giả",
                    ["TenDocGia"] = "Tên độc giả",
                    ["SoDienThoai"] = "Số điện thoại",
                    ["SoLanMuon"] = "Số lần mượn"
                },
                "Thống kê tình trạng mượn trả" => new Dictionary<string, string>
                {
                    ["TrangThai"] = "Trạng thái",
                    ["SoLuong"] = "Số lượng"
                },
                "Sách quá hạn chưa trả" => new Dictionary<string, string>
                {
                    ["MaPhieuMuon"] = "Mã phiếu mượn",
                    ["TenDocGia"] = "Tên độc giả",
                    ["SoDienThoai"] = "Số điện thoại",
                    ["TenSach"] = "Tên sách",
                    ["NgayMuon"] = "Ngày mượn",
                    ["NgayHetHan"] = "Ngày hết hạn",
                    ["SoNgayQuaHan"] = "Số ngày quá hạn"
                },
                _ => new Dictionary<string, string>()
            };
        }
    }
}