using BLL;

namespace Bai4
{
    public partial class Form1 : Form
    {
        SinhVienBLL SinhVienBLL = new SinhVienBLL();
        DiemBLL DiemBLL = new DiemBLL();
        public Form1()
        {
            InitializeComponent();
            LoadSinhVien();
            LoadDiem();
        }

        private void LoadSinhVien()
        {
            var list = SinhVienBLL.GetAllStudent();
            dataGridView1.DataSource = list;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string maSV = textBox1.Text.Trim();
                string hoTen = textBox2.Text.Trim();
                bool gioiTinh = radioButton1.Checked;
                string diaChi = textBox3.Text.Trim();
                string heDaoTao = comboBox3.Text;
                string nganh = comboBox1.Text;
                string lop = comboBox2.Text;

                bool result = SinhVienBLL.AddStudent(maSV, hoTen, gioiTinh, diaChi, heDaoTao, nganh, lop);

                if (result)
                {
                    MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadSinhVien();
                }
                else
                {
                    MessageBox.Show("Thêm sinh viên thất bại! Vui lòng kiểm tra thông tin nhập vào.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            radioButton1.Checked = true;
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            textBox1.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maSV = textBox1.Text.Trim();
                string hoTen = textBox2.Text.Trim();
                bool gioiTinh = radioButton1.Checked;
                string diaChi = textBox3.Text.Trim();
                string heDaoTao = comboBox3.Text;
                string nganh = comboBox1.Text;
                string lop = comboBox2.Text;

                bool result = SinhVienBLL.UpdateStudent(maSV, hoTen, gioiTinh, diaChi, heDaoTao, nganh, lop);

                if (result)
                {
                    MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadSinhVien();
                }
                else
                {
                    MessageBox.Show("Cập nhật sinh viên thất bại! Vui lòng kiểm tra thông tin nhập vào.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].Cells[0].Value != null)
                {
                    var selectedRow = dataGridView1.Rows[e.RowIndex];

                    string maSV = selectedRow.Cells["MaSV"].Value?.ToString() ?? "";
                    var student = SinhVienBLL.GetStudentById(maSV);

                    if (student != null)
                    {
                        PopulateForm(student);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateForm(Model.SinhVien student)
        {
            textBox1.Text = student.MaSV;
            textBox2.Text = student.HoTen;
            textBox3.Text = student.DiaChi;

            radioButton1.Checked = student.GioiTinh;
            radioButton2.Checked = !student.GioiTinh;

            comboBox1.Text = student.Nganh;
            comboBox2.Text = student.Lop;
            comboBox3.Text = student.HeDaoTao;

            textBox1.Enabled = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = dataGridView1.SelectedRows[0];
                string maSV = selectedRow.Cells["MaSV"].Value?.ToString() ?? "";
                string hoTen = selectedRow.Cells["HoTen"].Value?.ToString() ?? "";

                var confirmResult = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa sinh viên '{hoTen}' (Mã SV: {maSV}) không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    bool result = SinhVienBLL.DeleteStudent(maSV);

                    if (result)
                    {
                        MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadSinhVien();
                    }
                    else
                    {
                        MessageBox.Show("Xóa sinh viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void LoadDiem()
        {
            var list = DiemBLL.GetAllDiem();
            dataGridView2.DataSource = list;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                string maSV = textBox4.Text.Trim();
                string hocPhan = comboBox4.Text.Trim();
                
                // Validate input fields
                if (string.IsNullOrWhiteSpace(maSV))
                {
                    MessageBox.Show("Vui lòng nhập mã sinh viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(hocPhan))
                {
                    MessageBox.Show("Vui lòng chọn học phần!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!double.TryParse(textBox5.Text.Trim(), out double diemLab) ||
                    !double.TryParse(textBox6.Text.Trim(), out double diemQuiz) ||
                    !double.TryParse(textBox7.Text.Trim(), out double diemThi))
                {
                    MessageBox.Show("Vui lòng nhập điểm hợp lệ (số từ 0-10)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (diemLab < 0 || diemLab > 10 || diemQuiz < 0 || diemQuiz > 10 || diemThi < 0 || diemThi > 10)
                {
                    MessageBox.Show("Điểm phải nằm trong khoảng từ 0 đến 10!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Check if student exists
                var existingStudent = SinhVienBLL.GetStudentById(maSV);
                if (existingStudent == null)
                {
                    MessageBox.Show($"Không tìm thấy sinh viên có mã '{maSV}'!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool result = DiemBLL.AddDiem(maSV, hocPhan, diemLab, diemQuiz, diemThi);

                if (result)
                {
                    MessageBox.Show("Thêm điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearDiemInputs();
                    LoadDiem();
                }
                else
                {
                    MessageBox.Show("Thêm điểm thất bại! Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView2.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn điểm cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = dataGridView2.SelectedRows[0];
                if (!int.TryParse(selectedRow.Cells["Id"].Value?.ToString(), out int id))
                {
                    MessageBox.Show("Không thể xác định ID điểm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string maSV = textBox4.Text.Trim();
                string hocPhan = comboBox4.Text;
                
                if (!double.TryParse(textBox5.Text.Trim(), out double diemLab) ||
                    !double.TryParse(textBox6.Text.Trim(), out double diemQuiz) ||
                    !double.TryParse(textBox7.Text.Trim(), out double diemThi))
                {
                    MessageBox.Show("Vui lòng nhập điểm hợp lệ (số từ 0-10)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool result = DiemBLL.UpdateDiem(id, maSV, hocPhan, diemLab, diemQuiz, diemThi);

                if (result)
                {
                    MessageBox.Show("Cập nhật điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearDiemInputs();
                    LoadDiem();
                }
                else
                {
                    MessageBox.Show("Cập nhật điểm thất bại! Vui lòng kiểm tra thông tin nhập vào.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView2.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn điểm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = dataGridView2.SelectedRows[0];
                if (!int.TryParse(selectedRow.Cells["Id"].Value?.ToString(), out int id))
                {
                    MessageBox.Show("Không thể xác định ID điểm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string maSV = selectedRow.Cells["MaSV"].Value?.ToString() ?? "";
                string hocPhan = selectedRow.Cells["HocPhan"].Value?.ToString() ?? "";

                var confirmResult = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa điểm của sinh viên '{maSV}' môn '{hocPhan}' không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    bool result = DiemBLL.DeleteDiem(id);

                    if (result)
                    {
                        MessageBox.Show("Xóa điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearDiemInputs();
                        LoadDiem();
                    }
                    else
                    {
                        MessageBox.Show("Xóa điểm thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ClearDiemInputs();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && dataGridView2.Rows[e.RowIndex].Cells[0].Value != null)
                {
                    var selectedRow = dataGridView2.Rows[e.RowIndex];
                    
                    if (int.TryParse(selectedRow.Cells["Id"].Value?.ToString(), out int id))
                    {
                        var diem = DiemBLL.GetDiemById(id);
                        
                        if (diem != null)
                        {
                            PopulateDiemForm(diem);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateDiemForm(Model.Diem diem)
        {
            textBox4.Text = diem.MaSV;
            comboBox4.Text = diem.HocPhan;
            textBox5.Text = diem.DiemLab.ToString();
            textBox6.Text = diem.DiemQuiz.ToString();
            textBox7.Text = diem.DiemThi.ToString();
            textBox8.Text = Math.Round((diem.DiemLab + diem.DiemQuiz + diem.DiemThi) / 3, 2).ToString();
        }

        private void ClearDiemInputs()
        {
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            comboBox4.SelectedIndex = -1;
        }
    }
}
