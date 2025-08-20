using Microsoft.Data.Sqlite;
using System.Data;

namespace Bai1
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
            var Connect = new SqliteConnection(ConnectionString);
            Connect.Open();

            listView1.Columns.Add("Mã NV");
            listView1.Columns.Add("Họ Tên");
            listView1.Columns.Add("Giới Tính");
            listView1.Columns.Add("Ngày Sinh");
            listView1.Columns.Add("CMND/CCCD");
            listView1.Columns.Add("Ngày Vào Làm");
            listView1.Columns.Add("Hệ Số Lương");
            listView1.Columns.Add("Mã Phòng Ban");
            listView1.Columns.Add("Mã Vai Trò");

            string query = "SELECT * FROM NhanVien";
            SqliteCommand command = new SqliteCommand(query, Connect);
            SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["MaNhanVien"].ToString());
                item.SubItems.Add(reader["HoTen"].ToString());
                string gioiTinh = reader["GioiTinh"].ToString() == "1" ? "Nam" : "Nữ";
                item.SubItems.Add(gioiTinh);
                item.SubItems.Add(reader["NgaySinh"].ToString());
                item.SubItems.Add(reader["SoCMND_CCCD"].ToString());
                item.SubItems.Add(reader["NgayVaoLamViec"].ToString());
                item.SubItems.Add(reader["HeSoLuong"].ToString());
                item.SubItems.Add(reader["MaPhongBan"].ToString());
                item.SubItems.Add(reader["MaVaiTro"].ToString());

                listView1.Items.Add(item);
            }
            reader.Close();
            Connect.Close();
        }

        private void LoadVaiTro()
        {
            var Connect = new SqliteConnection(ConnectionString);
            Connect.Open();

            DataTable dt = new DataTable();
            dt.Columns.Add("MaVaiTro");
            dt.Columns.Add("TenVaiTro");

            string query = "SELECT * FROM VaiTro";
            SqliteCommand command = new SqliteCommand(query, Connect);
            SqliteDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                DataRow row = dt.NewRow();
                row["MaVaiTro"] = reader["MaVaiTro"];
                row["TenVaiTro"] = reader["TenVaiTro"];
                dt.Rows.Add(row);
            }

            reader.Close();
            Connect.Close();

            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "TenVaiTro";
            comboBox1.ValueMember = "MaVaiTro";
        }

        private void LoadPhongBan()
        {
            var Connect = new SqliteConnection(ConnectionString);
            Connect.Open();

            DataTable dt = new DataTable();
            dt.Columns.Add("MaPhongBan");
            dt.Columns.Add("TenPhongBan");

            string query = "SELECT MaPhongBan,TenPhongBan FROM PhongBan";
            SqliteCommand command = new SqliteCommand(query, Connect);
            SqliteDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                DataRow row = dt.NewRow();
                row["MaPhongBan"] = reader["MaPhongBan"];
                row["TenPhongBan"] = reader["TenPhongBan"];
                dt.Rows.Add(row);
            }

            reader.Close();
            Connect.Close();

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
                    listView1.Items.Clear();
                    listView1.Columns.Clear();
                    LoadNhanVien();

                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    radioButton1.Checked = false;
                    radioButton2.Checked = false;
                }

            }
            catch
            {
                MessageBox.Show("Mã nhân viên không được trùng");
            }



        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView1.SelectedItems[0];
                textBox3.Text = selectedItem.SubItems[0].Text;
                textBox1.Text = selectedItem.SubItems[1].Text;
                string gioiTinh = selectedItem.SubItems[2].Text;
                radioButton1.Checked = (gioiTinh == "Nam");
                radioButton2.Checked = (gioiTinh == "Nữ");
                dateTimePicker1.Value = DateTime.ParseExact(selectedItem.SubItems[3].Text, "dd/MM/yyyy", null);
                textBox2.Text = selectedItem.SubItems[4].Text;
                dateTimePicker2.Value = DateTime.ParseExact(selectedItem.SubItems[5].Text, "dd/MM/yyyy", null);
                textBox4.Text = selectedItem.SubItems[6].Text;
                comboBox2.SelectedValue = selectedItem.SubItems[7].Text;
                comboBox1.SelectedValue = selectedItem.SubItems[8].Text;
                textBox3.ReadOnly = true;
            }
            else
            {
                textBox3.ReadOnly = false;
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
                MessageBox.Show("Cập nhật nhân viên thành công.");
                listView1.Items.Clear();
                listView1.Columns.Clear();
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
                    listView1.Items.Clear();
                    listView1.Columns.Clear();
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
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            textBox3.ReadOnly = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                listView1.Items.Clear();
                listView1.Columns.Clear();
                LoadNhanVien();
                return;
            }

            var Connect = new SqliteConnection(ConnectionString);
            Connect.Open();

            listView1.Items.Clear();

            string query = "SELECT * FROM NhanVien WHERE MaNhanVien = @MaNhanVien";
            SqliteCommand command = new SqliteCommand(query, Connect);
            command.Parameters.AddWithValue("@MaNhanVien", textBox5.Text);

            SqliteDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["MaNhanVien"].ToString());
                item.SubItems.Add(reader["HoTen"].ToString());
                string gioiTinh = reader["GioiTinh"].ToString() == "1" ? "Nam" : "Nữ";
                item.SubItems.Add(gioiTinh);
                item.SubItems.Add(reader["NgaySinh"].ToString());
                item.SubItems.Add(reader["SoCMND_CCCD"].ToString());
                item.SubItems.Add(reader["NgayVaoLamViec"].ToString());
                item.SubItems.Add(reader["HeSoLuong"].ToString());
                item.SubItems.Add(reader["MaPhongBan"].ToString());
                item.SubItems.Add(reader["MaVaiTro"].ToString());

                listView1.Items.Add(item);
            }
            else
            {
                MessageBox.Show("Không tìm thấy nhân viên với mã này.");
            }

            reader.Close();
            Connect.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {

            string path = @"C:\Workspace\C2\ps43255_nguyenducbinh_lab6_c2/Bai1/demo.txt";

            using (StreamWriter writer = new StreamWriter(path, false))
            {
                writer.WriteLine("DANH SÁCH NHÂN VIÊN");
                writer.WriteLine("=====================================");
                writer.WriteLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                writer.WriteLine("=====================================");
                writer.WriteLine();

                writer.WriteLine($"{"Mã NV",-10} {"Họ Tên",-25} {"Giới Tính",-10} {"Ngày Sinh",-12} {"CCCD",-15} {"Ngày Vào Làm",-15} {"Hệ Số Lương",-12} {"Mã PB",-8} {"Mã VT",-8}");
                writer.WriteLine(new string('-', 120));

                foreach (ListViewItem item in listView1.Items)
                {
                    string maNV = item.SubItems[0].Text;
                    string hoTen = item.SubItems[1].Text;
                    string gioiTinh = item.SubItems[2].Text;
                    string ngaySinh = item.SubItems[3].Text;
                    string cccd = item.SubItems[4].Text;
                    string ngayVaoLam = item.SubItems[5].Text;
                    string heSoLuong = item.SubItems[6].Text;
                    string maPhongBan = item.SubItems[7].Text;
                    string maVaiTro = item.SubItems[8].Text;

                    writer.WriteLine($"{maNV,-10} {hoTen,-25} {gioiTinh,-10} {ngaySinh,-12} {cccd,-15} {ngayVaoLam,-15} {heSoLuong,-12} {maPhongBan,-8} {maVaiTro,-8}");
                    writer.WriteLine(new string('-', 120));
                }

                writer.WriteLine();
                writer.WriteLine($"Tổng số nhân viên: {listView1.Items.Count}");
            }

            MessageBox.Show($"Xuất danh sách nhân viên thành công!\nFile lưu tại: {path}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
