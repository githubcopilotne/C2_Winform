using Bai1.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Bai1
{
    public partial class Form1 : Form
    {
        ApplicationDbContext db = new ApplicationDbContext();
        public Form1()
        {
            InitializeComponent();
            LoadBoMon();
            LoadNganh();
            LoadLop();
            LoadHocPhan();
            RefreshAllComboBoxes();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            comboBox5.SelectedIndex = -1;
            comboBox6.SelectedIndex = -1;
            LoadSinhVien();
            LoadDiem();
            LoadThongke();
        }

        private void RefreshAllComboBoxes()
        {
            LoadComboboxBoMon();
            LoadNganhToComboBox();
            LoadNganhToComboBoxofHocPhan();
            LoadComboboxNganhOfSinhVien();
            LoadComboboxLopOfSinhVien();
        }

        // ============= Form quản lý bôn môn =============
        private bool ValidateBoMon()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ");
                return true;
            }
            return false;
        }

        private void ClearFormBoMon()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Enabled = true;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (ValidateBoMon())
            {
                return;
            }

            var newBoMon = new BoMon
            {
                MaBoMon = textBox1.Text,
                TenBoMon = textBox2.Text
            };

            db.BoMon.Add(newBoMon);
            db.SaveChanges();
            MessageBox.Show("Thêm thành công");
            ClearFormBoMon();
            LoadBoMon();
            RefreshAllComboBoxes();
        }

        private void LoadBoMon()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Mã bộ môn");
            dt.Columns.Add("Tên bộ môn");

            db.BoMon.ToList().ForEach(bomon => dt.Rows.Add(bomon.MaBoMon, bomon.TenBoMon));

            dataGridView1.DataSource = dt;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.Columns["Mã bộ môn"]!.FillWeight = 30;
            dataGridView1.Columns["Tên bộ môn"]!.FillWeight = 70;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value!.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value!.ToString();
                textBox1.Enabled = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (ValidateBoMon())
            {
                return;
            }

            var boMonToUpdate = db.BoMon.FirstOrDefault(bm => bm.MaBoMon == textBox1.Text);
            if (boMonToUpdate != null)
            {
                boMonToUpdate.TenBoMon = textBox2.Text;
                db.SaveChanges();
                MessageBox.Show("Cập nhật thành công");
                ClearFormBoMon();
                LoadBoMon();
                RefreshAllComboBoxes();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ValidateBoMon())
            {
                return;
            }
            var boMonToDelete = db.BoMon.FirstOrDefault(bm => bm.MaBoMon == textBox1.Text);
            if (boMonToDelete != null)
            {
                db.BoMon.Remove(boMonToDelete);
                db.SaveChanges();
                MessageBox.Show("Xóa thành công");
                ClearFormBoMon();
                LoadBoMon();
                RefreshAllComboBoxes();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ClearFormBoMon();
        }

        // ============= Form quản lý ngành =============
        private void LoadComboboxBoMon()
        {
            comboBox1.DataSource = db.BoMon.ToList();
            comboBox1.DisplayMember = "TenBoMon";
            comboBox1.ValueMember = "MaBoMon";
        }

        private bool ValidateNganh()
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text) || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng điền đầy đủ");
                return true;
            }
            return false;
        }

        private void ClearFormNganh()
        {
            textBox3.Clear();
            textBox4.Clear();
            comboBox1.SelectedIndex = -1;
            textBox4.Enabled = true;
        }

        private void LoadNganh()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Mã ngành");
            dt.Columns.Add("Tên ngành");
            dt.Columns.Add("Mã bộ môn");

            db.Nganh.ToList().ForEach(nganh => dt.Rows.Add(nganh.MaNganh, nganh.TenNganh, nganh.MaBoMon));

            dataGridView2.DataSource = dt;

            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView2.Columns["Mã ngành"]!.FillWeight = 30;
            dataGridView2.Columns["Tên ngành"]!.FillWeight = 50;
            dataGridView2.Columns["Mã bộ môn"]!.FillWeight = 20;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (ValidateNganh())
            {
                return;
            }
            var newNganh = new Nganh
            {
                MaNganh = textBox4.Text.Trim(),
                TenNganh = textBox3.Text.Trim(),
                MaBoMon = comboBox1.SelectedValue!.ToString()!
            };
            db.Nganh.Add(newNganh);
            db.SaveChanges();
            MessageBox.Show("Thêm thành công");
            ClearFormNganh();
            LoadNganh();
            RefreshAllComboBoxes();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox4.Text = dataGridView2.Rows[e.RowIndex].Cells[0].Value!.ToString();
                textBox3.Text = dataGridView2.Rows[e.RowIndex].Cells[1].Value!.ToString();
                comboBox1.SelectedValue = dataGridView2.Rows[e.RowIndex].Cells[2].Value!.ToString()!;
                textBox4.Enabled = false;
            }
        }
        private void button6_Click(object sender, EventArgs e)
        {
            if (ValidateNganh())
            {
                return;
            }
            var nganhToUpdate = db.Nganh.FirstOrDefault(n => n.MaNganh == textBox4.Text);
            if (nganhToUpdate != null)
            {
                nganhToUpdate.TenNganh = textBox3.Text;
                nganhToUpdate.MaBoMon = comboBox1.SelectedValue!.ToString()!;
                db.SaveChanges();
                MessageBox.Show("Cập nhật thành công");
                ClearFormNganh();
                LoadNganh();
                RefreshAllComboBoxes();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (ValidateNganh())
            {
                return;
            }
            var nganhToDelete = db.Nganh.FirstOrDefault(n => n.MaNganh == textBox4.Text);
            if (nganhToDelete != null)
            {
                db.Nganh.Remove(nganhToDelete);
                db.SaveChanges();
                MessageBox.Show("Xóa thành công");
                ClearFormNganh();
                LoadNganh();
                RefreshAllComboBoxes();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ClearFormNganh();
        }

        // ============= Form quản lý lớp =============

        private void LoadNganhToComboBox()
        {
            comboBox2.DataSource = db.Nganh.ToList();
            comboBox2.DisplayMember = "TenNganh";
            comboBox2.ValueMember = "MaNganh";
        }

        private bool ValidateLop()
        {
            if (string.IsNullOrWhiteSpace(textBox5.Text) || string.IsNullOrWhiteSpace(textBox6.Text) || comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng điền đầy đủ");
                return true;
            }
            return false;
        }

        private void ClearFormLop()
        {
            textBox5.Clear();
            textBox6.Clear();
            comboBox2.SelectedIndex = -1;
            textBox5.Enabled = true;
        }

        private void LoadLop()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Mã lớp");
            dt.Columns.Add("Tên lớp");
            dt.Columns.Add("Mã ngành");
            db.Lop.ToList().ForEach(lop => dt.Rows.Add(lop.MaLop, lop.TenLop, lop.MaNganh));
            dataGridView3.DataSource = dt;
            dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView3.Columns["Mã lớp"]!.FillWeight = 30;
            dataGridView3.Columns["Tên lớp"]!.FillWeight = 50;
            dataGridView3.Columns["Mã ngành"]!.FillWeight = 20;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (ValidateLop())
            {
                return;
            }

            var newLop = new Lop
            {
                MaLop = textBox5.Text.Trim(),
                TenLop = textBox6.Text.Trim(),
                MaNganh = comboBox2.SelectedValue!.ToString()!
            };
            db.Lop.Add(newLop);
            db.SaveChanges();
            MessageBox.Show("Thêm thành công");
            ClearFormLop();
            LoadLop();
            RefreshAllComboBoxes();
        }
        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox5.Text = dataGridView3.Rows[e.RowIndex].Cells[0].Value!.ToString();
                textBox6.Text = dataGridView3.Rows[e.RowIndex].Cells[1].Value!.ToString();
                comboBox2.SelectedValue = dataGridView3.Rows[e.RowIndex].Cells[2].Value!.ToString()!;
                textBox5.Enabled = false;
            }

        }
        private void button10_Click(object sender, EventArgs e)
        {
            if (ValidateLop())
            {
                return;
            }

            var lopUpdate = db.Lop.FirstOrDefault(xuanly => xuanly.MaLop == textBox5.Text);
            if (lopUpdate != null)
            {
                lopUpdate.TenLop = textBox6.Text.Trim();
                lopUpdate.MaNganh = comboBox2.SelectedValue!.ToString()!;
                db.SaveChanges();
                MessageBox.Show("Cập nhật thành công");
                ClearFormLop();
                LoadLop();
                RefreshAllComboBoxes();
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (ValidateLop())
            {
                return;
            }

            var lopDelete = db.Lop.FirstOrDefault(xuanly => xuanly.MaLop == textBox5.Text);
            if (lopDelete != null)
            {
                db.Lop.Remove(lopDelete);
                db.SaveChanges();
                MessageBox.Show("Xóa thành công");
                ClearFormLop();
                LoadLop();
                RefreshAllComboBoxes();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ClearFormLop();
        }

        // ============= Form quản lý học phần =============
        private void LoadNganhToComboBoxofHocPhan()
        {
            comboBox3.DataSource = db.Nganh.ToList();
            comboBox3.DisplayMember = "TenNganh";
            comboBox3.ValueMember = "MaNganh";
        }

        private bool validateformHocPhan()
        {
            if (string.IsNullOrWhiteSpace(textBox7.Text) || string.IsNullOrWhiteSpace(textBox8.Text) || comboBox3.SelectedIndex == -1 || string.IsNullOrWhiteSpace(textBox9.Text) || comboBox4.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng điền đầy đủ");
                return true;
            }
            return false;
        }

        private void clearnformhocphan()
        {
            textBox7.Clear();
            textBox8.Clear();
            comboBox3.SelectedValue = -1;
            textBox9.Clear();
            comboBox4.SelectedIndex = -1;
            textBox7.Enabled = true;
        }

        private void LoadHocPhan()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("Mã học phần");
            dt.Columns.Add("Tên học phần");
            dt.Columns.Add("Mã ngành");
            dt.Columns.Add("Tín chỉ");
            dt.Columns.Add("Học kỳ");

            db.HocPhan.ToList().ForEach(hocphan => dt.Rows.Add(hocphan.MaHocPhan, hocphan.TenHocPhan, hocphan.MaNganh, hocphan.SoTinChi, hocphan.HocKy));

            dataGridView4.DataSource = dt;

            dataGridView4.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView4.Columns["Mã học phần"]!.FillWeight = 15;
            dataGridView4.Columns["Tên học phần"]!.FillWeight = 50;
            dataGridView4.Columns["Mã ngành"]!.FillWeight = 15;
            dataGridView4.Columns["Tín chỉ"]!.FillWeight = 10;
            dataGridView4.Columns["Học kỳ"]!.FillWeight = 10;

        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (validateformHocPhan())
            {
                return;
            }

            var newHocPhan = new HocPhan
            {
                MaHocPhan = textBox7.Text.Trim(),
                TenHocPhan = textBox8.Text.Trim(),
                SoTinChi = int.Parse(textBox9.Text),
                HocKy = int.Parse(comboBox4.Text),
                MaNganh = comboBox3.SelectedValue!.ToString()!
            };
            db.HocPhan.Add(newHocPhan);
            db.SaveChanges();
            MessageBox.Show("Thêm học phần thành công");
            clearnformhocphan();
            LoadHocPhan();
            RefreshAllComboBoxes();

        }

        private void dataGridView4_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox7.Text = dataGridView4.Rows[e.RowIndex].Cells[0].Value!.ToString();
                textBox8.Text = dataGridView4.Rows[e.RowIndex].Cells[1].Value!.ToString();
                comboBox3.SelectedValue = dataGridView4.Rows[e.RowIndex].Cells[2].Value!.ToString()!;
                textBox9.Text = dataGridView4.Rows[e.RowIndex].Cells[3].Value!.ToString();
                comboBox4.Text = dataGridView4.Rows[e.RowIndex].Cells[4].Value!.ToString();
                textBox7.Enabled = false;
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (validateformHocPhan())
            {
                return;
            }
            var hocPhanToUpdate = db.HocPhan.FirstOrDefault(hp => hp.MaHocPhan == textBox7.Text);
            if (hocPhanToUpdate != null)
            {
                hocPhanToUpdate.TenHocPhan = textBox8.Text.Trim();
                hocPhanToUpdate.SoTinChi = int.Parse(textBox9.Text);
                hocPhanToUpdate.HocKy = int.Parse(comboBox4.Text);
                db.SaveChanges();
                MessageBox.Show("Cập nhật học phần thành công");
                clearnformhocphan();
                LoadHocPhan();
                RefreshAllComboBoxes();
            }

        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (validateformHocPhan())
            {
                return;
            }

            var hocPhanToDelete = db.HocPhan.FirstOrDefault(hp => hp.MaHocPhan == textBox7.Text);
            if (hocPhanToDelete != null)
            {
                db.HocPhan.Remove(hocPhanToDelete);
                db.SaveChanges();
                MessageBox.Show("Xóa học phần thành công");
                clearnformhocphan();
                LoadHocPhan();
                RefreshAllComboBoxes();
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            clearnformhocphan();
        }

        // ============= Form quản lý sinh viên =============

        private void LoadComboboxNganhOfSinhVien()
        {
            comboBox5.DataSource = db.Nganh.ToList();
            comboBox5.DisplayMember = "TenNganh";
            comboBox5.ValueMember = "MaNganh";
        }

        private void LoadComboboxLopOfSinhVien()
        {
            comboBox6.DataSource = db.Lop.ToList();
            comboBox6.DisplayMember = "TenLop";
            comboBox6.ValueMember = "MaLop";
        }

        private void ClearformSinhVien()
        {
            textBox10.Clear();
            textBox11.Clear();
            textBox12.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            comboBox5.SelectedIndex = -1;
            comboBox6.SelectedIndex = -1;
            comboBox7.SelectedIndex = -1;
        }

        private void LoadSinhVien()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("Mã SV");
            dt.Columns.Add("Họ tên");
            dt.Columns.Add("Giới tính");
            dt.Columns.Add("Địa chỉ");
            dt.Columns.Add("Mã Lớp");
            dt.Columns.Add("Mã Ngành");
            dt.Columns.Add("Hệ đào tạo");

            db.SinhVien.ToList().ForEach(xuanly => dt.Rows.Add(xuanly.MaSV, xuanly.HoTen, xuanly.GioiTinh ? "Nam" : "Nữ", xuanly.DiaChi, xuanly.MaNganh, xuanly.MaLop, xuanly.HeDaoTao));

            dataGridView5.DataSource = dt;

            dataGridView5.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private bool ValidateFormSinhVien()
        {
            if (string.IsNullOrWhiteSpace(textBox10.Text) || string.IsNullOrWhiteSpace(textBox11.Text) || string.IsNullOrWhiteSpace(textBox12.Text) ||
                (!radioButton1.Checked && !radioButton2.Checked) ||
                comboBox5.SelectedIndex == -1 ||
                comboBox6.SelectedIndex == -1 ||
                comboBox7.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!");
                return true;
            }
            return false;

        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (ValidateFormSinhVien())
            {
                return;
            }
            var newSinhVien = new SinhVien
            {
                MaSV = textBox10.Text.Trim(),
                HoTen = textBox11.Text.Trim(),
                GioiTinh = radioButton1.Checked ? true : false,
                DiaChi = textBox12.Text.Trim(),
                HeDaoTao = comboBox7.Text,
                MaNganh = comboBox5.SelectedValue!.ToString()!,
                MaLop = comboBox6.SelectedValue!.ToString()!,
            };
            db.SinhVien.Add(newSinhVien);
            db.SaveChanges();
            MessageBox.Show("Thêm sinh viên thành công");
            LoadSinhVien();
            ClearformSinhVien();
        }

        private void dataGridView5_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox10.Enabled = false;
                textBox10.Text = dataGridView5.Rows[e.RowIndex].Cells[0].Value!.ToString();
                textBox11.Text = dataGridView5.Rows[e.RowIndex].Cells[1].Value!.ToString();

                string gioiTinh = dataGridView5.Rows[e.RowIndex].Cells[2].Value!.ToString()!;
                if (gioiTinh == "Nam")
                {
                    radioButton1.Checked = true;
                    radioButton2.Checked = false;
                }
                else
                {
                    radioButton1.Checked = false;
                    radioButton2.Checked = true;
                }
                textBox12.Text = dataGridView5.Rows[e.RowIndex].Cells[3].Value!.ToString();
                comboBox5.SelectedValue = dataGridView5.Rows[e.RowIndex].Cells[4].Value!.ToString()!;
                comboBox6.SelectedValue = dataGridView5.Rows[e.RowIndex].Cells[5].Value!.ToString()!;
                comboBox7.Text = dataGridView5.Rows[e.RowIndex].Cells[6].Value!.ToString();

            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            if (ValidateFormSinhVien())
            {
                return;
            }

            var sinhVienToUpdate = db.SinhVien.FirstOrDefault(sv => sv.MaSV == textBox10.Text);

            if (sinhVienToUpdate != null)
            {
                sinhVienToUpdate.HoTen = textBox11.Text.Trim();
                sinhVienToUpdate.GioiTinh = radioButton1.Checked ? true : false;
                sinhVienToUpdate.DiaChi = textBox12.Text.Trim();
                sinhVienToUpdate.HeDaoTao = comboBox7.Text;
                sinhVienToUpdate.MaNganh = comboBox5.SelectedValue!.ToString()!;
                sinhVienToUpdate.MaLop = comboBox6.SelectedValue!.ToString()!;
                db.SaveChanges();
                MessageBox.Show("Cập nhật thông tin sinh viên thành công");
                LoadSinhVien();
                ClearformSinhVien();
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (ValidateFormSinhVien())
            {
                return;
            }
            var sinhVienToDelete = db.SinhVien.FirstOrDefault(sv => sv.MaSV == textBox10.Text);
            if (sinhVienToDelete != null)
            {
                db.SinhVien.Remove(sinhVienToDelete);
                db.SaveChanges();
                MessageBox.Show("Xóa sinh viên thành công");
                LoadSinhVien();
                ClearformSinhVien();
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            ClearformSinhVien();
        }


        // ============= Form quản lý điểm học phần =============

        private void textBox13_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox13.Text.Trim()))
            {
                comboBox8.DataSource = null;
                return;
            }

            var sinhVien = db.SinhVien.FirstOrDefault(sv => sv.MaSV == textBox13.Text.Trim());

            if (sinhVien != null)
            {
                var hocPhan = db.HocPhan
                    .Where(hp => hp.MaNganh == sinhVien.MaNganh)
                    .ToList();

                comboBox8.DataSource = hocPhan;
                comboBox8.DisplayMember = "TenHocPhan";
                comboBox8.ValueMember = "MaHocPhan";

            }
            else
            {
                MessageBox.Show("Không tìm thấy sinh viên với mã: " + textBox13.Text.Trim());
                comboBox8.DataSource = null;
            }
        }

        private bool ValidateFormDiem()
        {
            if (string.IsNullOrWhiteSpace(textBox13.Text) || comboBox8.SelectedIndex == -1 || string.IsNullOrWhiteSpace(textBox14.Text) || string.IsNullOrWhiteSpace(textBox15.Text) || string.IsNullOrWhiteSpace(textBox16.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!");
                return true;
            }
            return false;
        }

        private void ClearFormDiem()
        {
            textBox13.Clear();
            comboBox8.DataSource = null;
            textBox14.Clear();
            textBox15.Clear();
            textBox16.Clear();
            textBox17.Clear();
            textBox13.Enabled = true;
        }

        private void textBox14_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
            if (e.KeyChar == '.' && textBox14.Text.Contains('.'))
            {
                e.Handled = true;
            }

        }

        private void textBox15_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
            if (e.KeyChar == '.' && textBox15.Text.Contains('.'))
            {
                e.Handled = true;
            }
        }

        private void textBox16_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
            if (e.KeyChar == '.' && textBox16.Text.Contains('.'))
            {
                e.Handled = true;
            }
        }

        private void textBox17_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
            if (e.KeyChar == '.' && textBox17.Text.Contains('.'))
            {
                e.Handled = true;
            }
        }

        private void LoadDiem()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Mã SV");
            dt.Columns.Add("Tên SV");
            dt.Columns.Add("MaHP");
            dt.Columns.Add("Học phần");
            dt.Columns.Add("Điểm Lab");
            dt.Columns.Add("Điểm Quiz");
            dt.Columns.Add("Điểm Thi");
            dt.Columns.Add("Điểm tổng");

            var diems = db.Diem
                .Include(d => d.HocPhan)
                .Include(d => d.SinhVien)
                .ToList();

            diems.ForEach(diem =>
            {
                double diemTong = diem.DiemLab * 0.2 + diem.DiemQuiz * 0.3 + diem.DiemThi * 0.5;
                dt.Rows.Add(
                    diem.MaSV,
                    diem.SinhVien!.HoTen,
                    diem.MaHocPhan,
                    diem.HocPhan!.TenHocPhan,
                    diem.DiemLab,
                    diem.DiemQuiz,
                    diem.DiemThi,
                    Math.Round(diemTong, 2)
                );
            });

            dataGridView6.DataSource = dt;
            dataGridView6.Columns["MaHP"]!.Visible = false;
            dataGridView6.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void button24_Click(object sender, EventArgs e)
        {
            if (ValidateFormDiem())
            {
                return;
            }

            double diemLab = double.Parse(textBox14.Text);
            double diemQuiz = double.Parse(textBox15.Text);
            double diemThi = double.Parse(textBox16.Text);

            if (diemLab < 0 || diemLab > 10 ||
                diemQuiz < 0 || diemQuiz > 10 ||
                diemThi < 0 || diemThi > 10)
            {
                MessageBox.Show("Tất cả điểm phải từ 0 đến 10!");
                return;
            }

            var newDiem = new Diem
            {
                MaSV = textBox13.Text.Trim(),
                MaHocPhan = comboBox8.SelectedValue!.ToString()!,
                DiemLab = diemLab,
                DiemQuiz = diemQuiz,
                DiemThi = diemThi
            };

            db.Diem.Add(newDiem);
            db.SaveChanges();
            MessageBox.Show("Thêm điểm thành công!");
            LoadDiem();
            ClearFormDiem();

        }

        private void button21_Click(object sender, EventArgs e)
        {
            ClearFormDiem();
        }

        private void dataGridView6_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maSV = dataGridView6.Rows[e.RowIndex].Cells[0].Value!.ToString()!;
                textBox13.Text = maSV;
                textBox13.Enabled = false;
                textBox13_Leave(sender, e);
                comboBox8.SelectedValue = dataGridView6.Rows[e.RowIndex].Cells[2].Value!.ToString()!;
                textBox14.Text = dataGridView6.Rows[e.RowIndex].Cells[4].Value!.ToString();
                textBox15.Text = dataGridView6.Rows[e.RowIndex].Cells[5].Value!.ToString();
                textBox16.Text = dataGridView6.Rows[e.RowIndex].Cells[6].Value!.ToString();
                textBox17.Text = dataGridView6.Rows[e.RowIndex].Cells[7].Value!.ToString();
            }
        }

        private void button22_Click(object sender, EventArgs e)
        {
            if (ValidateFormDiem())
            {
                return;
            }

            double diemLab = double.Parse(textBox14.Text);
            double diemQuiz = double.Parse(textBox15.Text);
            double diemThi = double.Parse(textBox16.Text);

            if (diemLab < 0 || diemLab > 10 ||
                diemQuiz < 0 || diemQuiz > 10 ||
                diemThi < 0 || diemThi > 10)
            {
                MessageBox.Show("Tất cả điểm phải từ 0 đến 10!");
                return;
            }

            var diemUpdate = db.Diem.FirstOrDefault(d => d.MaSV == textBox13.Text && d.MaHocPhan == comboBox8.SelectedValue!.ToString()!);
            if (diemUpdate != null)
            {
                diemUpdate.DiemLab = diemLab;
                diemUpdate.DiemQuiz = diemQuiz;
                diemUpdate.DiemThi = diemThi;
                db.SaveChanges();
                MessageBox.Show("Cập nhật điểm thành công!");
                LoadDiem();
                ClearFormDiem();
            }
        }

        private void button23_Click(object sender, EventArgs e)
        {
            if (ValidateFormDiem())
            {
                return;
            }

            double diemLab = double.Parse(textBox14.Text);
            double diemQuiz = double.Parse(textBox15.Text);
            double diemThi = double.Parse(textBox16.Text);

            if (diemLab < 0 || diemLab > 10 ||
                diemQuiz < 0 || diemQuiz > 10 ||
                diemThi < 0 || diemThi > 10)
            {
                MessageBox.Show("Tất cả điểm phải từ 0 đến 10!");
                return;
            }

            var diemDelete = db.Diem.FirstOrDefault(d => d.MaSV == textBox13.Text && d.MaHocPhan == comboBox8.SelectedValue!.ToString()!);
            if (diemDelete != null)
            {
                db.Diem.Remove(diemDelete);
                db.SaveChanges();
                MessageBox.Show("Xóa điểm thành công!");
                LoadDiem();
                ClearFormDiem();
            }
        }

        // ============= Form thống kế =============

        private void LoadThongke()
        {
            int tongSinhVien = db.SinhVien.Count();
            int tongLop = db.Lop.Count();
            int tongNganh = db.Nganh.Count();
            int tongHocPhan = db.BoMon.Count();

            label36.Text = tongSinhVien.ToString();
            label37.Text = tongLop.ToString();
            label38.Text = tongNganh.ToString();
            label39.Text = tongHocPhan.ToString();

            DataTable dt = new DataTable();
            dt.Columns.Add("Ngành");
            dt.Columns.Add("Số lượng");
            dt.Columns.Add("Tỷ lệ");

            var thongKeNganh = (from nganh in db.Nganh
                                join sv in db.SinhVien on nganh.MaNganh equals sv.MaNganh into svGroup
                                select new
                                {
                                    nganh.TenNganh,
                                    SoLuong = svGroup.Count()
                                }).OrderByDescending(x => x.SoLuong);

            foreach (var item in thongKeNganh)
            {
                double tyLe = 0;
                if (tongSinhVien > 0)
                {
                    tyLe = Math.Round((double)item.SoLuong * 100 / tongSinhVien, 2);
                }

                dt.Rows.Add(
                    item.TenNganh,
                    item.SoLuong,
                    tyLe.ToString() + "%"
                );
            }

            dataGridView7.DataSource = dt;
            dataGridView7.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView7.Columns["Ngành"]!.FillWeight = 60;
            dataGridView7.Columns["Số lượng"]!.FillWeight = 20;
            dataGridView7.Columns["Tỷ lệ"]!.FillWeight = 20;

            int soSVChinhQuy = db.SinhVien.Count(sv => sv.HeDaoTao == "Chính quy");
            label41.Text = soSVChinhQuy.ToString();
            int soSVLienThong = db.SinhVien.Count(sv => sv.HeDaoTao == "Liên thông");
            label43.Text = soSVLienThong.ToString();

            DataTable dtTop10 = new DataTable();
            dtTop10.Columns.Add("STT");
            dtTop10.Columns.Add("Mã SV");
            dtTop10.Columns.Add("Họ tên");
            dtTop10.Columns.Add("Lớp");
            dtTop10.Columns.Add("Ngành");
            dtTop10.Columns.Add("Điểm TB");

            var top10SinhVien = (from sv in db.SinhVien
                                 join d in db.Diem on sv.MaSV equals d.MaSV into diemGroup
                                 where diemGroup.Any()
                                 select new
                                 {
                                     MaSV = sv.MaSV,
                                     HoTen = sv.HoTen,
                                     MaLop = sv.MaLop,
                                     MaNganh = sv.MaNganh,
                                     DiemTB = diemGroup.Average(d => d.DiemLab * 0.2 + d.DiemQuiz * 0.3 + d.DiemThi * 0.5)
                                 })
                                 .OrderByDescending(x => x.DiemTB)
                                 .Take(10)
                                 .ToList();

            int stt = 1;
            foreach (var sv in top10SinhVien)
            {
                var lop = db.Lop.FirstOrDefault(l => l.MaLop == sv.MaLop);
                string tenLop = lop != null ? lop.TenLop : "";

                var nganh = db.Nganh.FirstOrDefault(n => n.MaNganh == sv.MaNganh);
                string tenNganh = nganh != null ? nganh.TenNganh : "";

                dtTop10.Rows.Add(
                    stt++,
                    sv.MaSV,
                    sv.HoTen,
                    tenLop,
                    tenNganh,
                    sv.DiemTB.ToString("F2")
                );
            }

            dataGridView8.DataSource = dtTop10;
        }

        private void button25_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt",
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(saveFileDialog.FileName))
                {
                    for (int i = 0; i < dataGridView8.Columns.Count; i++)
                    {
                        sw.Write(dataGridView8.Columns[i].HeaderText);
                        if (i < dataGridView8.Columns.Count - 1) sw.Write("\t");
                    }
                    sw.WriteLine();

                    foreach (DataGridViewRow row in dataGridView8.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dataGridView8.Columns.Count; i++)
                            {
                                sw.Write(row.Cells[i].Value?.ToString());
                                if (i < dataGridView8.Columns.Count - 1) sw.Write("\t");
                            }
                            sw.WriteLine();
                        }
                    }
                }

                MessageBox.Show("Lưu file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}
