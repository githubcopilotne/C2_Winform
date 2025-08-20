using Bai1_Bai2.Models;

namespace Bai1_Bai2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConnectToDatabase();
        }

        private void ConnectToDatabase()
        {
            var context = new ApplicationDbContext();

            bool isConnected = context.Database.CanConnect();
            if (isConnected)
            {
                MessageBox.Show("Kết nối đến cơ sở dữ liệu thành công!");
            }
            else
            {
                MessageBox.Show("Không thể kết nối đến cơ sở dữ liệu.");
            }
        }
    }
}
