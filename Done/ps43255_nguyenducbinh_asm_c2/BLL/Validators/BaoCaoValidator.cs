namespace BLL.Validators
{
    public class BaoCaoValidator
    {
        public string ValidateReportType(string reportType)
        {
            if (string.IsNullOrWhiteSpace(reportType))
            {
                return "Vui lòng chọn loại báo cáo";
            }
            return string.Empty;
        }

        public string ValidateReportGeneration()
        {
            // Có thể thêm validation khác như kiểm tra quyền truy cập
            return string.Empty;
        }
    }
}