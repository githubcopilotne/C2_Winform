using Microsoft.Data.Sqlite;
using System.Data;

namespace Bai2
{
    public partial class PhongBan : Form
    {
        private string ConnectionString = @"Data Source=C:\Workspace\Sqlite\Database\lab4_bai3.db";

        private Action action;

        public PhongBan(Action action)
        {
            InitializeComponent();
            LoadPhongBan();
            LoadNhanVien();
            this.action = action;
        }

        private void LoadPhongBan()
        {
            using (var connect = new SqliteConnection(ConnectionString))
            {
                connect.Open();
                using (var command = connect.CreateCommand())
                {
                    command.CommandText = "SELECT * FROM PhongBan";
                    using (var reader = command.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
        }

        private void LoadNhanVien()
        {
            using (var connect = new SqliteConnection(ConnectionString))
            {
                connect.Open();
                using (var command = connect.CreateCommand())
                {
                    command.CommandText = "SELECT MaNhanVien,HoTen FROM NhanVien";
                    using (var reader = command.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        DataRow emptyRow = dt.NewRow();
                        emptyRow["MaNhanVien"] = "";
                        emptyRow["HoTen"] = "Chưa có";
                        dt.Rows.InsertAt(emptyRow, 0);

                        comboBox1.DataSource = dt;
                        comboBox1.DisplayMember = "HoTen";
                        comboBox1.ValueMember = "HoTen";
                    }
                }
            }
        }

        private void ClearInputFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var connect = new SqliteConnection(ConnectionString))
            {
                connect.Open();
                using (var command = connect.CreateCommand())
                {
                    command.CommandText = "INSERT INTO PhongBan (MaPhongBan, TenPhongBan, TruongPhong) VALUES (@MaPhongBan, @TenPhongBan, @TruongPhong)";
                    command.Parameters.AddWithValue("@MaPhongBan", textBox1.Text);
                    command.Parameters.AddWithValue("@TenPhongBan", textBox2.Text);
                    string truongPhong = comboBox1.SelectedValue?.ToString() ?? "Chưa có";
                    command.Parameters.AddWithValue("@TruongPhong", truongPhong);
                    int result = command.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Thêm phòng ban thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Thêm phòng ban thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            LoadPhongBan();
            action?.Invoke();
            ClearInputFields();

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
                    command.CommandText = "UPDATE PhongBan SET TenPhongBan = @TenPhongBan, TruongPhong = @TruongPhong WHERE MaPhongBan = @MaPhongBan";
                    command.Parameters.AddWithValue("@MaPhongBan", textBox1.Text);
                    command.Parameters.AddWithValue("@TenPhongBan", textBox2.Text);
                    string truongPhong = comboBox1.SelectedValue?.ToString() ?? "Chưa có";
                    command.Parameters.AddWithValue("@TruongPhong", truongPhong);

                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Cập nhật phòng ban thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPhongBan();
                        action?.Invoke();
                        ClearInputFields();
                    }

                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Vui lòng chọn phòng ban để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var connect = new SqliteConnection(ConnectionString))
            {
                connect.Open();
                using (var command = connect.CreateCommand())
                {
                    command.CommandText = "DELETE FROM PhongBan WHERE MaPhongBan = @MaPhongBan";
                    command.Parameters.AddWithValue("@MaPhongBan", textBox1.Text);
                    int result = command.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Xóa phòng ban thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPhongBan();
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // binding data to input fields when a row is clicked
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells["MaPhongBan"].Value?.ToString();
                textBox2.Text = row.Cells["TenPhongBan"].Value?.ToString();
                comboBox1.SelectedValue = row.Cells["TruongPhong"].Value?.ToString()!;
            }
        }
    }
}


