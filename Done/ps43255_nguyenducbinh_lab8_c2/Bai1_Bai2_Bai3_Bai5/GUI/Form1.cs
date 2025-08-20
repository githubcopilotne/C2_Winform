using BLL;

namespace GUI
{
    public partial class Form1 : Form
    {
        LoginBLL LoginBLL = new LoginBLL();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string taiKhoan = textBox1.Text;
            string matKhau = textBox2.Text;

            string result = LoginBLL.AdminLogin(taiKhoan, matKhau);
            if (result == "Login thành công")
            {
                QuanLyNhanVien quanLyNhanVien = new QuanLyNhanVien();
                quanLyNhanVien.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show(result);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
