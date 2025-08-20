using BLL.Validators;
using DAL.Models;
using DAL.Repositories;

namespace BLL.Services
{
    public class LoginService
    {
        private readonly LoginValidator _validator;
        private readonly LoginReponsitory _loginRepository;
        public TaiKhoan? CurrenAccount;
        public LoginService()
        {
            _validator = new LoginValidator();
            _loginRepository = new LoginReponsitory();
        }

        public async Task<string> Login(string username, string password)
        {
            string Error = _validator.ValidateLogin(username, password);

            if (!string.IsNullOrEmpty(Error))
            {
                return Error;
            }

            try
            {
                var Account = await _loginRepository.CheckLogin(username, password);
                if (Account != null)
                {
                    CurrenAccount = Account;
                    return string.Empty;
                }
                else
                {
                    return "Tên đăng nhập hoặc mật khẩu không đúng";
                }
            }
            catch (Exception ex)
            {
                return $"Lỗi hệ thống: {ex.Message}";
            }
        }

    }
}
