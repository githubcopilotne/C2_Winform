using Microsoft.Data.Sqlite;
using System.Data;

namespace Bai2
{
    public partial class VaiTro : Form
    {
        private string ConnectionString = @"Data Source=C:\Workspace\Sqlite\Database\lab4_bai3.db";
        private Action action;
        public VaiTro(Action action)
        {
            InitializeComponent();
            LoadVaiTro();
            this.action = action;
        }

        private void LoadVaiTro()
        {
            using (var connect = new SqliteConnection(ConnectionString))
            {
                connect.Open();
                using (var command = connect.CreateCommand())
                {
                    command.CommandText = "SELECT * FROM VaiTro";
                    using (var reader = command.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
        }

        private void ClearInputFields()
        {
            textBox1.Clear();
            textBox2.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var connect = new SqliteConnection(ConnectionString))
            {
                connect.Open();
                using (var command = connect.CreateCommand())
                {
                    command.CommandText = "UPDATE VaiTro SET MaVaiTro = @MaVaiTro, TenVaiTro = @TenVaiTro WHERE MaVaiTro = @MaVaiTro";
                    command.Parameters.AddWithValue("@MaVaiTro", textBox1.Text);
                    command.Parameters.AddWithValue("@TenVaiTro", textBox2.Text);
                    int result = command.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Cập nhật vai trò thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadVaiTro();
                        action?.Invoke();
                        ClearInputFields();

                    }
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells["MaVaiTro"].Value?.ToString();
                textBox2.Text = row.Cells["TenVaiTro"].Value?.ToString();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var connect = new SqliteConnection(ConnectionString))
            {
                connect.Open();
                using (var commnad = connect.CreateCommand())
                {
                    commnad.CommandText = "INSERT INTO VaiTro (MaVaiTro, TenVaiTro) VALUES (@MaVaiTro, @TenVaiTro)";
                    commnad.Parameters.AddWithValue("@MaVaiTro", textBox1.Text);
                    commnad.Parameters.AddWithValue("@TenVaiTro", textBox2.Text);
                    int result = commnad.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Thêm vai trò thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadVaiTro();
                        action?.Invoke();
                        ClearInputFields();
                    }
                }
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Vui lòng chọn thông tin để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var connect = new SqliteConnection(ConnectionString))
            {
                connect.Open();
                using (var command = connect.CreateCommand())
                {
                    command.CommandText = "DELETE FROM VaiTro WHERE MaVaiTro = @MaVaiTro";
                    command.Parameters.AddWithValue("@MaVaiTro", textBox1.Text);
                    int result = command.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Xóa vai trò thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadVaiTro();
                        action?.Invoke();
                        ClearInputFields();
                    }
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }
    }
}
