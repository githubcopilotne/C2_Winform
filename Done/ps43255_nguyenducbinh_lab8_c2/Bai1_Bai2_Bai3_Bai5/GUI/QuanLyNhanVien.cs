using BLL;

namespace GUI
{
    public partial class QuanLyNhanVien : Form
    {
        LoginBLL loginBLL = new LoginBLL();
        private string selectedImagePath = "";

        public QuanLyNhanVien()
        {
            InitializeComponent();
            dataGridView1.DataSource = loginBLL.GetAllNhanVien();
        }

        private void QuanLyNhanVien_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string maNV = textBox1.Text.Trim();
            string tenNV = textBox2.Text.Trim();
            string tenDN = textBox3.Text.Trim();
            string matKhau = textBox4.Text.Trim();
            string vaiTro = comboBox1.Text;

            string result = loginBLL.AddNhanVien(maNV, tenNV, tenDN, vaiTro, matKhau, selectedImagePath);

            if (string.IsNullOrEmpty(result))
            {
                MessageBox.Show("Thêm nhân viên thành công");
                dataGridView1.DataSource = loginBLL.GetAllNhanVien();
                ClearForm();
            }
            else
            {
                MessageBox.Show(result);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells["MaNV"].Value?.ToString();
                textBox2.Text = row.Cells["TenNV"].Value?.ToString();
                textBox3.Text = row.Cells["TenDN"].Value?.ToString();
                textBox4.Text = row.Cells["MatKhau"].Value?.ToString();
                comboBox1.Text = row.Cells["VaiTro"].Value?.ToString();

                string imagePath = row.Cells["ImagePath"].Value?.ToString()!;
                LoadImageToPictureBox(imagePath);
                selectedImagePath = imagePath ?? "";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string maNV = textBox1.Text.Trim();
            string tenNV = textBox2.Text.Trim();
            string tenDN = textBox3.Text.Trim();
            string matKhau = textBox4.Text.Trim();
            string vaiTro = comboBox1.Text;

            string result = loginBLL.UpdateNhanVien(maNV, tenNV, tenDN, vaiTro, matKhau, selectedImagePath);

            if (string.IsNullOrEmpty(result))
            {
                MessageBox.Show("Cập nhật nhân viên thành công");
                dataGridView1.DataSource = loginBLL.GetAllNhanVien();
                ClearForm();
            }
            else
            {
                MessageBox.Show(result);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string maNV = textBox1.Text.Trim();

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string result = loginBLL.DeleteNhanVien(maNV);

                if (string.IsNullOrEmpty(result))
                {
                    MessageBox.Show("Xóa nhân viên thành công");
                    dataGridView1.DataSource = loginBLL.GetAllNhanVien();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show(result);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.png, *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = openFileDialog.FileName;
                    LoadImageToPictureBox(selectedImagePath);
                }
            }
        }

        private void LoadImageToPictureBox(string? imagePath)
        {
            try
            {
                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                {
                    pictureBox1.Image = Image.FromFile(imagePath);
                }
                else
                {
                    pictureBox1.Image = null;
                }
            }
            catch
            {
                pictureBox1.Image = null;
            }
        }

        private void ClearForm()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            comboBox1.SelectedIndex = -1;
            pictureBox1.Image = null;
            selectedImagePath = "";
        }
    }
}
