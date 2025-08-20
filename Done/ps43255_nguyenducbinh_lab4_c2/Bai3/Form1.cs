using Microsoft.Data.Sqlite;

namespace Bai3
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
            string connectionString = @"Data Source=C:\Workspace\Sqlite\Database\lab4_bai3.db";

            try
            {
                using (SqliteConnection connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    MessageBox.Show("Kết nối thành công");
                }
            }
            catch
            {
                MessageBox.Show($"Kết nối thất bại");
            }
        }
    }
}