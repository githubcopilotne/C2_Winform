using BLL.Services;

namespace GUI
{
    public partial class Login : Form
    {
        private readonly LoginService _loginService;
        public Login()
        {
            InitializeComponent();
            _loginService = new LoginService();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            string result = await _loginService.Login(username, password);

            if (string.IsNullOrEmpty(result))
            {
                Manage manage = new Manage(_loginService.CurrenAccount);
                manage.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
