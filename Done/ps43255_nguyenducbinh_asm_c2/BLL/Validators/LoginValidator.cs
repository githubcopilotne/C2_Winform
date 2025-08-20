namespace BLL.Validators
{
    public class LoginValidator
    {
        public string ValidateLogin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return "Vui lòng nhập tài khoản và mật khẩu";
            }

            if (username.Length > 10 || password.Length > 20)
            {
                return "Tài khoản và mật khẩu không tồn tại";
            }

            return string.Empty;
        }
    }
}
