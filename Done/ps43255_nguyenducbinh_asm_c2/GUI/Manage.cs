using BLL.Services;
using DAL.Models;
using System.Data;

namespace GUI
{

    public partial class Manage : Form
    {
        private TaiKhoan? _currentAccount;
        private SachService _sachService;

        private TaikhoanService? _taikhoanService;
        private int _selectedMaNhanVien = 0;

        private DocGiaService? _docGiaService;
        private int _selectedMaDocGia = 0;

        private MuonTraService? _muonTraService;
        private int _selectedMaPhieuMuon = 0;

        private BaoCaoService? _baoCaoService;


        public Manage(TaiKhoan? user)
        {
            InitializeComponent();
            _currentAccount = user;
            SetupPermissions();

            _sachService = new SachService();
            LoadTheLoai();
            LoadSach();

            if (_currentAccount != null && _currentAccount.Vaitro)
            {
                _taikhoanService = new TaikhoanService();
                LoadTaiKhoan();
            }

            _docGiaService = new DocGiaService();
            LoadDocGia();

            _muonTraService = new MuonTraService();
            LoadSachToSelect();
            textBox13.Text = _currentAccount!.MaNhanVien.ToString();
            LoadPhieuMuon();

            dataGridView4.CellClick += DataGridView4_CellClick!;

            _baoCaoService = new BaoCaoService();
            _ = LoadGeneralStats();
            button26.Click += Button26_Click!;
            tabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged!;
        }


        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var tab = tabControl1.SelectedTab;
            this.Text = tab!.Text;
        }

        private async void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab?.Name == "tabPage5")
            {
                await LoadGeneralStats();
            }
        }

        private void Manage_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        private void SetupPermissions()
        {
            if (!_currentAccount!.Vaitro)
            {
                tabControl1.TabPages.RemoveAt(1);
            }
        }
        /// <summary>
        /// Manager book
        /// </summary>
        private async void LoadTheLoai()
        {
            try
            {
                var theLoaiList = await _sachService.GetTheLoai();
                var listWithEmpty = theLoaiList.ToList();

                listWithEmpty.Insert(0, new TheLoai { MaTheLoai = 0, TenTheLoai = "-- Chọn thể loại --" });

                comboBox1.DataSource = listWithEmpty;
                comboBox1.DisplayMember = "TenTheLoai";
                comboBox1.ValueMember = "MaTheLoai";
                comboBox1.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu thể loại: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void LoadSach()
        {
            try
            {
                var sachList = await _sachService.GetSach();
                dataGridView1.DataSource = sachList.ToList();

                dataGridView1.Columns["MaSach"]!.HeaderText = "Mã sách";
                dataGridView1.Columns["TenSach"]!.HeaderText = "Tên sách";
                dataGridView1.Columns["TacGia"]!.HeaderText = "Tác giả";
                dataGridView1.Columns["NamXuatBan"]!.HeaderText = "Năm XB";
                dataGridView1.Columns["NhaXuatBan"]!.HeaderText = "Nhà XB";
                dataGridView1.Columns["MaTheLoai"]!.Visible = false;
                dataGridView1.Columns["TheLoai"]!.Visible = false;


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                var selectedRow = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = selectedRow.Cells["MaSach"].Value?.ToString() ?? string.Empty;
                textBox2.Text = selectedRow.Cells["TenSach"].Value?.ToString() ?? string.Empty;
                textBox3.Text = selectedRow.Cells["TacGia"].Value?.ToString() ?? string.Empty;
                textBox4.Text = selectedRow.Cells["NamXuatBan"].Value?.ToString() ?? string.Empty;
                textBox5.Text = selectedRow.Cells["NhaXuatBan"].Value?.ToString() ?? string.Empty;

                var maTheLoai = selectedRow.Cells["MaTheLoai"].Value?.ToString();
                if (!string.IsNullOrEmpty(maTheLoai) && int.TryParse(maTheLoai, out int theLoaiId))
                {
                    comboBox1.SelectedValue = theLoaiId;
                }
                else
                {
                    comboBox1.SelectedIndex = 0;
                }
                textBox1.Enabled = false;
            }
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            string maSach = textBox1.Text.Trim();
            string tenSach = textBox2.Text.Trim();
            string tacGia = textBox3.Text.Trim();
            string namXuatBan = textBox4.Text.Trim();
            string nhaXuatBan = textBox5.Text.Trim();
            string maTheLoai = comboBox1.SelectedValue?.ToString() ?? "0";

            string result = await _sachService.AddSach(maSach, tenSach, tacGia, nhaXuatBan, namXuatBan, maTheLoai);

            if (string.IsNullOrEmpty(result))
            {
                MessageBox.Show("Thêm sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSach();
                clearFields();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void clearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            comboBox1.SelectedIndex = 0;
            textBox1.Enabled = true;
        }

        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode != Keys.Back && !char.IsDigit((char)e.KeyCode) && e.KeyCode != Keys.Delete)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private async void button4_Click(object sender, EventArgs e)
        {
            string maSach = textBox1.Text.Trim();
            string tenSach = textBox2.Text.Trim();
            string tacGia = textBox3.Text.Trim();
            string namXuatBan = textBox4.Text.Trim();
            string nhaXuatBan = textBox5.Text.Trim();
            string maTheLoai = comboBox1.SelectedValue?.ToString() ?? "0";

            string result = await _sachService.UpdateSach(maSach, tenSach, tacGia, nhaXuatBan, namXuatBan, maTheLoai);

            if (string.IsNullOrEmpty(result))
            {
                MessageBox.Show("Cập nhật sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSach();
                clearFields();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button5_Click(object sender, EventArgs e)
        {
            string maSach = textBox1.Text.Trim();

            string result = await _sachService.DeleteSach(maSach);

            if (string.IsNullOrEmpty(result))
            {
                MessageBox.Show("Xóa sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSach();
                clearFields();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string keyword = textBox6.Text.Trim().ToLower();

            var (error, result) = await _sachService.SearchSach(keyword);

            if (result.Any())
            {
                dataGridView1.DataSource = result.ToList();
            }
            else
            {
                MessageBox.Show(error, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = await _sachService.GetSach();
            textBox6.Clear();
        }

        /// <summary>
        /// Manager account
        /// </summary>

        private async void LoadTaiKhoan()
        {
            dataGridView2.DataSource = (await _taikhoanService!.GetTaiKhoan()).ToList();

            dataGridView2.Columns["MaNhanVien"]!.Visible = false;
            dataGridView2.Columns["HoTen"]!.HeaderText = "Họ tên";
            dataGridView2.Columns["NgaySinh"]!.HeaderText = "Ngày sinh";
            dataGridView2.Columns["SoDienThoai"]!.HeaderText = "SĐT";
            dataGridView2.Columns["Vaitro"]!.HeaderText = "Vai trò";
            dataGridView2.Columns["TenDangNhap"]!.HeaderText = "Tên ĐN";
            dataGridView2.Columns["MatKhau"]!.HeaderText = "Mật khẩu";
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView2.Rows.Count)
            {
                var selectedRow = dataGridView2.Rows[e.RowIndex];

                _selectedMaNhanVien = int.Parse(selectedRow.Cells["MaNhanVien"].Value?.ToString() ?? "0");
                textBox12.Text = selectedRow.Cells["HoTen"].Value?.ToString() ?? string.Empty;
                textBox11.Text = selectedRow.Cells["SoDienThoai"].Value?.ToString() ?? string.Empty;
                textBox9.Text = selectedRow.Cells["TenDangNhap"].Value?.ToString() ?? string.Empty;
                textBox8.Text = selectedRow.Cells["MatKhau"].Value?.ToString() ?? string.Empty;
                comboBox2.SelectedIndex = selectedRow.Cells["Vaitro"].Value?.ToString() == "Admin" ? 0 : 1;
                string ngaySinhStr = selectedRow.Cells["NgaySinh"].Value?.ToString() ?? "";
                if (DateTime.TryParseExact(ngaySinhStr, "dd/MM/yyyy",
                    null, System.Globalization.DateTimeStyles.None, out DateTime ngaySinh))
                {
                    dateTimePicker1.Value = ngaySinh;
                }
                else
                {
                    dateTimePicker1.Value = DateTime.Now;
                }
            }
        }

        private void ClearAccountFields()
        {
            textBox12.Clear();
            textBox11.Clear();
            textBox9.Clear();
            textBox8.Clear();
            comboBox2.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
            _selectedMaNhanVien = 0;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ClearAccountFields();
        }

        private async void button10_Click(object sender, EventArgs e)
        {
            string hoTen = textBox12.Text.Trim();
            string ngaySinh = dateTimePicker1.Value.ToString("dd/MM/yyyy");
            string soDienThoai = textBox11.Text.Trim();
            string tenDangNhap = textBox9.Text.Trim();
            string matKhau = textBox8.Text.Trim();
            bool vaitro = comboBox2.SelectedIndex == 0;

            string result = await _taikhoanService!.AddAccount(hoTen, ngaySinh, soDienThoai, tenDangNhap, matKhau, vaitro);

            if (string.IsNullOrEmpty(result))
            {
                MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTaiKhoan();
                ClearAccountFields();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async void button9_Click(object sender, EventArgs e)
        {
            string hoTen = textBox12.Text.Trim();
            string ngaySinh = dateTimePicker1.Value.ToString("dd/MM/yyyy");
            string soDienThoai = textBox11.Text.Trim();
            string tenDangNhap = textBox9.Text.Trim();
            string matKhau = textBox8.Text.Trim();
            bool vaitro = comboBox2.SelectedIndex == 0;

            string result = await _taikhoanService!.UpdateAccount(_selectedMaNhanVien, hoTen, ngaySinh, soDienThoai, tenDangNhap, matKhau, vaitro);

            if (string.IsNullOrEmpty(result))
            {
                MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTaiKhoan();
                ClearAccountFields();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button8_Click(object sender, EventArgs e)
        {
            string result = await _taikhoanService!.DeleteAccount(_selectedMaNhanVien);

            if (string.IsNullOrEmpty(result))
            {
                MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTaiKhoan();
                ClearAccountFields();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button12_Click(object sender, EventArgs e)
        {
            string keyword = textBox7.Text.Trim().ToLower();
            var (error, result) = await _taikhoanService!.SearchAccount(keyword);
            if (result.Any())
            {
                dataGridView2.DataSource = result.ToList();
            }
            else
            {
                MessageBox.Show(error, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void button11_Click(object sender, EventArgs e)
        {
            dataGridView2.DataSource = (await _taikhoanService!.GetTaiKhoan()).ToList();
            textBox7.Clear();
        }

        /// <summary>
        /// Manager Reader
        /// </summary>
        /// 

        private async void LoadDocGia()
        {
            dataGridView3.DataSource = await _docGiaService!.GetDocGia();

            dataGridView3.Columns["MaDocGia"]!.Visible = false;
            dataGridView3.Columns["HoTen"]!.HeaderText = "Họ tên";
            dataGridView3.Columns["SoDienThoai"]!.HeaderText = "Số điện thoại";
        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView3.Rows.Count)
            {
                var selectedRow = dataGridView3.Rows[e.RowIndex];
                _selectedMaDocGia = int.Parse(selectedRow.Cells["MaDocGia"].Value?.ToString() ?? "0");
                textBox16.Text = selectedRow.Cells["HoTen"].Value?.ToString() ?? string.Empty;
                textBox15.Text = selectedRow.Cells["SoDienThoai"].Value?.ToString() ?? string.Empty;
            }
        }

        private void ClearDocGiaFields()
        {
            textBox16.Clear();
            textBox15.Clear();
            _selectedMaDocGia = 0;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            ClearDocGiaFields();
        }

        private async void button16_Click(object sender, EventArgs e)
        {
            string hoTen = textBox16.Text.Trim();
            string soDienThoai = textBox15.Text.Trim();

            string result = await _docGiaService!.AddDocGia(hoTen, soDienThoai);

            if (string.IsNullOrEmpty(result))
            {
                MessageBox.Show("Thêm độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDocGia();
                ClearDocGiaFields();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button15_Click(object sender, EventArgs e)
        {
            string hoTen = textBox16.Text.Trim();
            string soDienThoai = textBox15.Text.Trim();

            string result = await _docGiaService!.UpdateDocGia(_selectedMaDocGia, hoTen, soDienThoai);

            if (string.IsNullOrEmpty(result))
            {
                MessageBox.Show("Cập nhật độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDocGia();
                ClearDocGiaFields();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button14_Click(object sender, EventArgs e)
        {
            string result = await _docGiaService!.DeleteDocGia(_selectedMaDocGia);

            if (string.IsNullOrEmpty(result))
            {
                MessageBox.Show("Xóa độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDocGia();
                ClearDocGiaFields();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button18_Click(object sender, EventArgs e)
        {
            string keyword = textBox10.Text.Trim().ToLower();
            var (error, result) = await _docGiaService!.SearchDocGia(keyword);
            if (result.Any())
            {
                dataGridView3.DataSource = result.ToList();
            }
            else
            {
                MessageBox.Show(error, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void button17_Click(object sender, EventArgs e)
        {
            textBox10.Clear();
            dataGridView3.DataSource = await _docGiaService!.GetDocGia();
        }

        /// <summary>
        /// Manager mượn/trả sách
        /// </summary>
        /// 

        private async void LoadSachToSelect()
        {
            var listSach = await _muonTraService!.GetAllSach();
            comboBox4.DataSource = listSach.ToList();

            comboBox4.DisplayMember = "TenSach";
            comboBox4.ValueMember = "MaSach";
            comboBox4.SelectedIndex = -1;
        }

        private async void button22_Click(object sender, EventArgs e)
        {
            if (_selectedMaPhieuMuon > 0)
            {
                MessageBox.Show("Vui lòng nhấn 'Làm mới' để tạo phiếu mướn mới", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNV = textBox13.Text;
            string soDienThoaiDocGia = textBox14.Text;
            DateTime ngayMuon = dateTimePicker2.Value;
            DateTime ngayHenTra = dateTimePicker3.Value;
            string trangThai = comboBox3.SelectedItem?.ToString()!;
            string ghiChu = richTextBox1.Text.Trim();

            string result = await _muonTraService!.CreatePhieuMuon(int.Parse(maNV), soDienThoaiDocGia, ngayMuon, ngayHenTra, trangThai, ghiChu);

            if (string.IsNullOrEmpty(result))
            {
                MessageBox.Show("Tạo phiếu mượn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPhieuMuon();
                LoadSelectedBooks(); // Clear selected books display
                ClearMuonTraFields();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearMuonTraFields()
        {
            textBox14.Clear();
            dateTimePicker2.Value = DateTime.Now;
            dateTimePicker3.Value = DateTime.Now;
            dateTimePicker4.Value = DateTime.Now;
            comboBox3.SelectedIndex = -1;
            textBox17.Clear();
            comboBox4.SelectedIndex = -1;
            richTextBox1.Clear();
            _selectedMaPhieuMuon = 0;
        }

        private async void LoadPhieuMuon()
        {
            dataGridView4.DataSource = await _muonTraService!.GetPhieuMuon();

            dataGridView4.Columns["MaPhieuMuon"]!.HeaderText = "Mã phiếu";
            dataGridView4.Columns["MaNhanVien"]!.HeaderText = "Mã NV";
            dataGridView4.Columns["MaDocGia"]!.HeaderText = "Mã ĐG";
            dataGridView4.Columns["NgayMuon"]!.HeaderText = "Ngày mượn";
            dataGridView4.Columns["NgayMuon"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView4.Columns["NgayHetHan"]!.HeaderText = "Ngày hết hạn";
            dataGridView4.Columns["NgayHetHan"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView4.Columns["Status"]!.HeaderText = "Trạng thái";
            dataGridView4.Columns["NgayTra"]!.HeaderText = "Ngày trả";
            dataGridView4.Columns["NgayTra"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView4.Columns["GhiChu"]!.HeaderText = "Ghi chú";
            dataGridView4.Columns["DocGia"]!.Visible = false;
            dataGridView4.Columns["TaiKhoan"]!.Visible = false;
        }

        private void button25_Click(object sender, EventArgs e)
        {
            if (comboBox4.SelectedIndex == -1 || comboBox4.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sách cần mượn", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedSach = (Sach)comboBox4.SelectedItem!;
            string maSach = selectedSach.MaSach;
            string tenSach = selectedSach.TenSach;

            string result = _muonTraService!.AddSelectedBook(maSach, tenSach, 1);
            if (!string.IsNullOrEmpty(result))
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadSelectedBooks();
        }

        private void LoadSelectedBooks()
        {
            dataGridView5.DataSource = null;
            dataGridView5.DataSource = _muonTraService!.GetSelectedBooks().ToList();

            if (dataGridView5.Columns.Count > 0)
            {
                dataGridView5.Columns["MaSach"]!.Visible = false;
                dataGridView5.Columns["TenSach"]!.HeaderText = "Tên sách";
                dataGridView5.Columns["TenSach"]!.DisplayIndex = 0;

                dataGridView5.Columns["SoLuong"]!.HeaderText = "Số lượng";
                dataGridView5.Columns["SoLuong"]!.DisplayIndex = 1;

                // Thêm column button xóa nếu chưa có
                if (dataGridView5.Columns["Delete"] == null)
                {
                    var deleteColumn = new DataGridViewButtonColumn
                    {
                        Name = "Delete",
                        HeaderText = "Thao tác",
                        Text = "Xóa",
                        UseColumnTextForButtonValue = true,
                        DisplayIndex = 2
                    };
                    dataGridView5.Columns.Add(deleteColumn);
                    dataGridView5.CellClick += DataGridView5_CellClick!;
                }
                else
                {
                    dataGridView5.Columns["Delete"]!.DisplayIndex = 2;
                }
            }
        }

        private void DataGridView5_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (dataGridView5.Columns[e.ColumnIndex].Name == "Delete")
                {
                    var maSach = dataGridView5.Rows[e.RowIndex].Cells["MaSach"].Value?.ToString();
                    if (!string.IsNullOrEmpty(maSach))
                    {
                        string result = _muonTraService!.RemoveSelectedBook(maSach);
                        if (!string.IsNullOrEmpty(result))
                        {
                            MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            LoadSelectedBooks();
                        }
                    }
                }
            }
        }

        private async void DataGridView4_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView4.Rows.Count)
            {
                var selectedRow = dataGridView4.Rows[e.RowIndex];

                // Bind thông tin phiếu mượn lên controls
                textBox13.Text = selectedRow.Cells["MaNhanVien"].Value?.ToString() ?? "";

                string maDocGiaStr = selectedRow.Cells["MaDocGia"].Value?.ToString() ?? "";
                if (int.TryParse(maDocGiaStr, out int maDocGia))
                {
                    string soDienThoai = await _muonTraService!.GetSoDienThoaiByDocGiaId(maDocGia);
                    textBox14.Text = soDienThoai;
                }

                DateTime.TryParse(selectedRow.Cells["NgayMuon"].Value?.ToString(), out DateTime ngayMuon);
                dateTimePicker2.Value = ngayMuon == default ? DateTime.Now : ngayMuon;

                DateTime.TryParse(selectedRow.Cells["NgayHetHan"].Value?.ToString(), out DateTime ngayHetHan);
                dateTimePicker3.Value = ngayHetHan == default ? DateTime.Now : ngayHetHan;

                DateTime.TryParse(selectedRow.Cells["NgayTra"].Value?.ToString(), out DateTime ngayTra);
                if (ngayTra != default)
                    dateTimePicker4.Value = ngayTra;

                string trangThai = selectedRow.Cells["Status"].Value?.ToString() ?? "";
                for (int i = 0; i < comboBox3.Items.Count; i++)
                {
                    if (comboBox3.Items[i]?.ToString() == trangThai)
                    {
                        comboBox3.SelectedIndex = i;
                        break;
                    }
                }

                richTextBox1.Text = selectedRow.Cells["GhiChu"].Value?.ToString() ?? "";

                // Load chi tiết phiếu mượn
                int maPhieuMuon = int.Parse(selectedRow.Cells["MaPhieuMuon"].Value?.ToString() ?? "0");
                _selectedMaPhieuMuon = maPhieuMuon;
                if (maPhieuMuon > 0)
                {
                    var chiTietList = await _muonTraService!.GetChiTietPhieuMuon(maPhieuMuon);
                    _muonTraService.LoadChiTietToSelectedBooks(chiTietList);
                    LoadSelectedBooks();
                }
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            // Clear fields
            ClearMuonTraFields();

            // Clear selected books
            _muonTraService!.ClearSelectedBooks();
            LoadSelectedBooks();

            // Reset selected PhieuMuon
            _selectedMaPhieuMuon = 0;
        }

        private async void button21_Click(object sender, EventArgs e)
        {
            if (_selectedMaPhieuMuon <= 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn cần cập nhật", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNV = textBox13.Text;
            string soDienThoaiDocGia = textBox14.Text;
            DateTime ngayMuon = dateTimePicker2.Value;
            DateTime ngayHenTra = dateTimePicker3.Value;
            string trangThai = comboBox3.SelectedItem?.ToString()!;
            string ghiChu = richTextBox1.Text.Trim();

            // Nếu trạng thái là "Đã trả" thì set ngày trả = hiện tại
            DateTime? ngayTra = null;
            if (trangThai == "Đã trả")
            {
                ngayTra = DateTime.Now;
            }

            string result = await _muonTraService!.UpdatePhieuMuon(_selectedMaPhieuMuon, int.Parse(maNV), soDienThoaiDocGia, ngayMuon, ngayHenTra, ngayTra, trangThai, ghiChu);

            if (string.IsNullOrEmpty(result))
            {
                MessageBox.Show("Cập nhật phiếu mượn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPhieuMuon();
                ClearMuonTraFields();
                _muonTraService.ClearSelectedBooks();
                LoadSelectedBooks();
                _selectedMaPhieuMuon = 0;
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button20_Click(object sender, EventArgs e)
        {
            if (_selectedMaPhieuMuon <= 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmResult = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa phiếu mượn này?\nViệc này sẽ xóa cả chi tiết phiếu mượn và không thể hoàn tác.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmResult == DialogResult.Yes)
            {
                string result = await _muonTraService!.DeletePhieuMuon(_selectedMaPhieuMuon);

                if (string.IsNullOrEmpty(result))
                {
                    MessageBox.Show("Xóa phiếu mượn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPhieuMuon();
                    ClearMuonTraFields();
                    _muonTraService.ClearSelectedBooks();
                    LoadSelectedBooks();
                    _selectedMaPhieuMuon = 0;
                }
                else
                {
                    MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void button24_Click(object sender, EventArgs e)
        {
            string maPhieuMuonStr = textBox17.Text.Trim();

            var (error, phieuMuon) = await _muonTraService!.SearchPhieuMuonById(maPhieuMuonStr);

            if (!string.IsNullOrEmpty(error))
            {
                MessageBox.Show(error, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (phieuMuon != null)
            {
                var phieuMuonList = new List<PhieuMuon> { phieuMuon };
                dataGridView4.DataSource = phieuMuonList;

                dataGridView4.Columns["MaPhieuMuon"]!.HeaderText = "Mã phiếu";
                dataGridView4.Columns["MaNhanVien"]!.HeaderText = "Mã NV";
                dataGridView4.Columns["MaDocGia"]!.HeaderText = "Mã ĐG";
                dataGridView4.Columns["NgayMuon"]!.HeaderText = "Ngày mượn";
                dataGridView4.Columns["NgayMuon"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
                dataGridView4.Columns["NgayHetHan"]!.HeaderText = "Ngày hết hạn";
                dataGridView4.Columns["NgayHetHan"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
                dataGridView4.Columns["Status"]!.HeaderText = "Trạng thái";
                dataGridView4.Columns["NgayTra"]!.HeaderText = "Ngày trả";
                dataGridView4.Columns["NgayTra"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
                dataGridView4.Columns["GhiChu"]!.HeaderText = "Ghi chú";

                if (dataGridView4.Columns["DocGia"] != null)
                    dataGridView4.Columns["DocGia"]!.Visible = false;
                if (dataGridView4.Columns["TaiKhoan"] != null)
                    dataGridView4.Columns["TaiKhoan"]!.Visible = false;
            }
        }

        private void button23_Click(object sender, EventArgs e)
        {
            LoadPhieuMuon();
            textBox17.Clear();
        }

        /// <summary>
        /// Báo cáo thống kê
        /// </summary>

        private async Task LoadGeneralStats()
        {
            try
            {
                var (error, stats) = await _baoCaoService!.GetGeneralStatsAsync();

                if (string.IsNullOrEmpty(error))
                {
                    label27.Text = stats["TotalBooks"].ToString();
                    label28.Text = stats["TotalReaders"].ToString();
                    label29.Text = stats["TotalBorrowingRecords"].ToString();
                    label30.Text = stats["CurrentBorrowing"].ToString();
                    label31.Text = stats["OverdueBooks"].ToString();
                }
                else
                {
                    MessageBox.Show(error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thống kê: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void Button26_Click(object sender, EventArgs e)
        {
            if (comboBox5.SelectedIndex == -1 || comboBox5.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại báo cáo", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string reportType = comboBox5.SelectedItem.ToString()!;
                var (error, data) = await _baoCaoService!.GenerateReportAsync(reportType);

                if (string.IsNullOrEmpty(error))
                {
                    if (data.Any())
                    {
                        // Tạo DataTable từ dynamic data
                        var dataTable = CreateDataTableFromDynamic(data, reportType);
                        dataGridView6.DataSource = dataTable;

                        // Set header text theo loại báo cáo
                        SetColumnHeaders(reportType);
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu để hiển thị", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dataGridView6.DataSource = null;
                    }
                }
                else
                {
                    MessageBox.Show(error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dataGridView6.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable CreateDataTableFromDynamic(IEnumerable<object> data, string reportType)
        {
            var dataTable = new DataTable();
            var columnHeaders = _baoCaoService!.GetColumnHeaders(reportType);

            // Tạo columns
            foreach (var header in columnHeaders)
            {
                dataTable.Columns.Add(header.Key, typeof(object));
            }

            // Thêm dữ liệu
            foreach (var item in data)
            {
                var row = dataTable.NewRow();

                // Convert dynamic object to dictionary để dễ truy cập
                var properties = item.GetType().GetProperties();

                foreach (var column in columnHeaders.Keys)
                {
                    var property = properties.FirstOrDefault(p => p.Name == column);
                    if (property != null)
                    {
                        var value = property.GetValue(item);
                        row[column] = value ?? DBNull.Value;
                    }
                }
                dataTable.Rows.Add(row);
            }

            return dataTable;
        }

        private void SetColumnHeaders(string reportType)
        {
            var columnHeaders = _baoCaoService!.GetColumnHeaders(reportType);

            foreach (var header in columnHeaders)
            {
                if (dataGridView6.Columns.Contains(header.Key))
                {
                    dataGridView6.Columns[header.Key]!.HeaderText = header.Value;
                }
            }

            // Format ngày tháng cho các column date
            if (reportType == "Sách quá hạn chưa trả")
            {
                if (dataGridView6.Columns.Contains("NgayMuon"))
                    dataGridView6.Columns["NgayMuon"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
                if (dataGridView6.Columns.Contains("NgayHetHan"))
                    dataGridView6.Columns["NgayHetHan"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }
    }
}
