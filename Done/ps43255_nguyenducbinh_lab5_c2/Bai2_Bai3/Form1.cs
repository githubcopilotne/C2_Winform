using Microsoft.Data.Sqlite;
using System.Data;

namespace Bai2
{
    public partial class Form1 : Form
    {
        private string ConnectionString = @"Data Source=C:\Workspace\Sqlite\Database\lab4_bai3.db";
        public Form1()
        {
            InitializeComponent();
            LoadNhanVien();
            LoadVaiTro();
            LoadPhongBan();

        }



        private void LoadNhanVien()
        {

            var connect = new SqliteConnection(ConnectionString);
            connect.Open();

            string query = @"SELECT 
                                MaNhanVien AS 'Mã Nhân Viên',
                                HoTen AS 'Họ Tên',
                                CASE WHEN GioiTinh = 1 THEN 'Nam' ELSE 'Nữ' END AS 'Giới Tính',
                                NgaySinh AS 'Ngày Sinh',
                                SoCMND_CCCD AS 'Số CMND/CCCD',
                                NgayVaoLamViec AS 'Ngày Vào Làm',
                                HeSoLuong AS 'Hệ Số Lương',
                                MaPhongBan AS 'Mã Phòng Ban',
                                MaVaiTro AS 'Mã Vai Trò'
                            FROM NhanVien";
            SqliteCommand command = new SqliteCommand(query, connect);

            DataTable dt = new DataTable();

            SqliteDataReader reader = command.ExecuteReader();

            dt.Load(reader);

            reader.Close();
            connect.Close();

            dataGridView1.DataSource = dt;

        }

        private void LoadVaiTro()
        {
            var connect = new SqliteConnection(ConnectionString);
            connect.Open();

            string query = @"SELECT * FROM VaiTro";
            SqliteCommand command = new SqliteCommand(query, connect);
            DataTable dt = new DataTable();
            SqliteDataReader reader = command.ExecuteReader();
            dt.Load(reader);
            reader.Close();
            connect.Close();
            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "TenVaiTro";
            comboBox1.ValueMember = "MaVaiTro";
        }

        private void LoadPhongBan()
        {
            var connect = new SqliteConnection(ConnectionString);
            connect.Open();
            string query = @"SELECT * FROM PhongBan";
            SqliteCommand command = new SqliteCommand(query, connect);
            DataTable dt = new DataTable();
            SqliteDataReader reader = command.ExecuteReader();
            dt.Load(reader);
            reader.Close();
            connect.Close();
            comboBox2.DataSource = dt;
            comboBox2.DisplayMember = "TenPhongBan";
            comboBox2.ValueMember = "MaPhongBan";
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
               string.IsNullOrWhiteSpace(textBox2.Text) ||
               string.IsNullOrWhiteSpace(textBox3.Text) ||
               string.IsNullOrWhiteSpace(textBox4.Text) ||
               (!radioButton1.Checked && !radioButton2.Checked))


            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return true;
            }
            return false;
        }


        private void Clearform()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
        }



        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            if (ValidateForm()) return;


            var Connect = new SqliteConnection(ConnectionString);
            Connect.Open();

            string gioiTinh = radioButton1.Checked ? "1" : "0";
            string ngaySinh = dateTimePicker1.Value.ToString("dd/MM/yyyy");
            string ngayVaoLam = dateTimePicker2.Value.ToString("dd/MM/yyyy");

            string query = @"UPDATE NhanVien SET 
                                 HoTen = @HoTen, 
                                 GioiTinh = @GioiTinh, 
                                 NgaySinh = @NgaySinh, 
                                 SoCMND_CCCD = @SoCMND_CCCD, 
                                 NgayVaoLamViec = @NgayVaoLamViec, 
                                 HeSoLuong = @HeSoLuong, 
                                 MaPhongBan = @MaPhongBan, 
                                 MaVaiTro = @MaVaiTro 
                             WHERE MaNhanVien = @MaNhanVien";

            SqliteCommand command = new SqliteCommand(query, Connect);

            command.Parameters.AddWithValue("@MaNhanVien", textBox3.Text);
            command.Parameters.AddWithValue("@HoTen", textBox1.Text);
            command.Parameters.AddWithValue("@GioiTinh", gioiTinh);
            command.Parameters.AddWithValue("@NgaySinh", ngaySinh);
            command.Parameters.AddWithValue("@SoCMND_CCCD", textBox2.Text);
            command.Parameters.AddWithValue("@NgayVaoLamViec", ngayVaoLam);
            command.Parameters.AddWithValue("@HeSoLuong", textBox4.Text);
            command.Parameters.AddWithValue("@MaPhongBan", comboBox2.SelectedValue);
            command.Parameters.AddWithValue("@MaVaiTro", comboBox1.SelectedValue);

            int result = command.ExecuteNonQuery();
            Connect.Close();

            if (result > 0)
            {
                using (var connect = new SqliteConnection(ConnectionString))
                {
                    connect.Open();
                    using (var command2 = connect.CreateCommand())
                    {
                        command2.CommandText = "UPDATE PhongBan SET TruongPhong = @TenMoi WHERE MaPhongBan IN (SELECT MaPhongBan FROM NhanVien WHERE MaNhanVien = @MaNhanVien)";
                        command2.Parameters.AddWithValue("@TenMoi", textBox1.Text);
                        command2.Parameters.AddWithValue("@MaNhanVien", textBox3.Text);
                        command2.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Cập nhật nhân viên thành công.");

                LoadNhanVien();

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                radioButton1.Checked = false;
                radioButton2.Checked = false;
            }
            else
            {
                MessageBox.Show("Mã nhân viên không tồn tại");
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa.");
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?",
                                                 "Xác nhận xóa",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                var Connect = new SqliteConnection(ConnectionString);
                Connect.Open();

                string query = "DELETE FROM NhanVien WHERE MaNhanVien = @MaNhanVien";
                SqliteCommand command = new SqliteCommand(query, Connect);
                command.Parameters.AddWithValue("@MaNhanVien", textBox3.Text);

                int deleteResult = command.ExecuteNonQuery();
                Connect.Close();

                if (deleteResult > 0)
                {
                    MessageBox.Show("Xóa nhân viên thành công.");
                    LoadNhanVien();

                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    radioButton1.Checked = false;
                    radioButton2.Checked = false;
                    textBox3.ReadOnly = false;
                }
                else
                {
                    MessageBox.Show("Mã nhân viên không tồn tại");
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Clearform();
            textBox3.Enabled = true;
            textBox3.ReadOnly = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox5.Text))
            {

                LoadNhanVien();
                return;
            }
            var connect = new SqliteConnection(ConnectionString);
            connect.Open();
            string query = @"SELECT 
                        MaNhanVien AS 'Mã Nhân Viên',
                        HoTen AS 'Họ Tên',
                        CASE WHEN GioiTinh = 1 THEN 'Nam' ELSE 'Nữ' END AS 'Giới Tính',
                        NgaySinh AS 'Ngày Sinh',
                        SoCMND_CCCD AS 'Số CMND/CCCD',
                        NgayVaoLamViec AS 'Ngày Vào Làm',
                        HeSoLuong AS 'Hệ Số Lương',
                        MaPhongBan AS 'Mã Phòng Ban',
                        MaVaiTro AS 'Mã Vai Trò'
                    FROM NhanVien
                    WHERE HoTen LIKE @keyword 
                       OR MaPhongBan LIKE @exactKeyword 
                       OR MaVaiTro LIKE @exactKeyword
                       OR MaNhanVien LIKE @exactKeyword";

            SqliteCommand command = new SqliteCommand(query, connect);
            command.Parameters.AddWithValue("@keyword", "%" + textBox5.Text + "%");
            command.Parameters.AddWithValue("@exactKeyword", textBox5.Text);

            DataTable dt = new DataTable();
            SqliteDataReader reader = command.ExecuteReader();
            dt.Load(reader);
            reader.Close();
            connect.Close();

            dataGridView1.DataSource = dt;

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show($"Không tìm thấy nhân viên nào có thông tin chứa: '{textBox5.Text}'");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells["Họ Tên"].Value?.ToString();
                textBox2.Text = row.Cells["Số CMND/CCCD"].Value?.ToString();
                textBox3.Text = row.Cells["Mã Nhân Viên"].Value?.ToString();
                textBox4.Text = row.Cells["Hệ Số Lương"].Value?.ToString();
                dateTimePicker1.Value = DateTime.ParseExact(row.Cells["Ngày Sinh"].Value?.ToString() ?? "", "dd/MM/yyyy", null);
                dateTimePicker2.Value = DateTime.ParseExact(row.Cells["Ngày Vào Làm"].Value?.ToString() ?? "", "dd/MM/yyyy", null);
                string gioiTinh = row.Cells["Giới Tính"].Value?.ToString()!;
                radioButton1.Checked = gioiTinh == "Nam";
                radioButton2.Checked = gioiTinh == "Nữ";
                comboBox1.SelectedValue = row.Cells["Mã Vai Trò"].Value!;
                comboBox2.SelectedValue = row.Cells["Mã Phòng Ban"].Value!;
                textBox3.Enabled = false;
            }
            else
            {
                textBox3.Enabled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (ValidateForm()) return;

            try
            {
                var Connect = new SqliteConnection(ConnectionString);
                Connect.Open();

                string gioiTinh = radioButton1.Checked ? "1" : "0";
                string ngaySinh = dateTimePicker1.Value.ToString("dd/MM/yyyy");
                string ngayVaoLam = dateTimePicker2.Value.ToString("dd/MM/yyyy");

                string query = @"INSERT INTO NhanVien (MaNhanVien, HoTen, GioiTinh, NgaySinh, SoCMND_CCCD, NgayVaoLamViec, HeSoLuong, MaPhongBan, MaVaiTro) 
                                           VALUES (@MaNhanVien, @HoTen, @GioiTinh, @NgaySinh, @SoCMND_CCCD, @NgayVaoLamViec, @HeSoLuong, @MaPhongBan, @MaVaiTro)";

                SqliteCommand command = new SqliteCommand(query, Connect);
                command.Parameters.AddWithValue("@MaNhanVien", textBox3.Text);
                command.Parameters.AddWithValue("@HoTen", textBox1.Text);
                command.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                command.Parameters.AddWithValue("@NgaySinh", ngaySinh);
                command.Parameters.AddWithValue("@SoCMND_CCCD", textBox2.Text);
                command.Parameters.AddWithValue("@NgayVaoLamViec", ngayVaoLam);
                command.Parameters.AddWithValue("@HeSoLuong", textBox4.Text);
                command.Parameters.AddWithValue("@MaPhongBan", comboBox2.SelectedValue);
                command.Parameters.AddWithValue("@MaVaiTro", comboBox1.SelectedValue);

                int result = command.ExecuteNonQuery();
                Connect.Close();

                if (result > 0)
                {
                    MessageBox.Show("Thêm nhân viên thành công.");

                    LoadNhanVien();

                    Clearform();
                }

            }
            catch
            {
                MessageBox.Show("Mã nhân viên không được trùng");
            }
        }

        private void phòngBanToolStripMenuItem_Click(object sender, EventArgs e)
        {

            PhongBan phongBan = new PhongBan(() => LoadPhongBan());
            phongBan.ShowDialog();
        }

        private void vaiTròToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VaiTro vaiTro = new VaiTro(() => LoadVaiTro());
            vaiTro.ShowDialog();
        }
    }
}
