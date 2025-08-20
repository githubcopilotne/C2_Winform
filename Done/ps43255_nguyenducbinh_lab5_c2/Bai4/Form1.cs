using Bai4.Models;
using Microsoft.EntityFrameworkCore;

namespace Bai4
{
    public partial class Form1 : Form
    {
        private ApplicationDbContext _context = new ApplicationDbContext();
        private List<TheLoai> theLoaiList = new List<TheLoai>();
        public Form1()
        {
            InitializeComponent();
            LoadSanPhan();
            LoadTheLoai();
        }

        private void LoadSanPhan()
        {
            var sanPhamList = _context.SanPham.Include(sp => sp.TheLoai).Select(x =>
            new
            {
                x.MaSP,
                x.TenSP,
                x.GiaSP,
                x.SoLuong,
                TenTheLoai = x.TheLoai!.TenTheLoai!
            })
         .ToList();

            dataGridView1.DataSource = sanPhamList;
            dataGridView1.ClearSelection();
        }

        private void LoadTheLoai()
        {
            theLoaiList = _context.TheLoai.ToList();
            comboBox1.DataSource = theLoaiList;
            comboBox1.DisplayMember = "TenTheLoai";
            comboBox1.ValueMember = "MaTheLoai";
            comboBox1.SelectedIndex = -1;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells["TenSP"].Value!.ToString();
                textBox2.Text = Convert.ToDecimal(row.Cells["GiaSP"].Value).ToString("N0") + " VNĐ";
                textBox3.Text = row.Cells["SoLuong"].Value!.ToString();
                comboBox1.Text = row.Cells["TenTheLoai"].Value!.ToString();
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                return true;
            }
            return false;
        }

        private void ClearForm()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            var newSP = new SanPham
            {
                TenSP = textBox1.Text,
                GiaSP = decimal.Parse(textBox2.Text.Replace(" VNĐ", "").Replace(",", "")),
                SoLuong = int.Parse(textBox3.Text),
                MaTheLoai = (int)comboBox1.SelectedValue!
            };

            _context.SanPham.Add(newSP);
            _context.SaveChanges();

            LoadSanPhan();
            ClearForm();
            MessageBox.Show("Thêm sản phẩm thành công");

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            int maSP = Convert.ToInt32(dataGridView1.CurrentRow!.Cells["MaSP"].Value);

            var sanPham = _context.SanPham.FirstOrDefault(sp => sp.MaSP == maSP);

            if (sanPham != null)
            {
                sanPham.TenSP = textBox1.Text;
                sanPham.GiaSP = decimal.Parse(textBox2.Text.Replace(" VNĐ", "").Replace(",", ""));
                sanPham.SoLuong = int.Parse(textBox3.Text);
                sanPham.MaTheLoai = (int)comboBox1.SelectedValue!;

                _context.SaveChanges();

                LoadSanPhan();
                ClearForm();
                MessageBox.Show("Cập nhật sản phẩm thành công!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sản phẩm này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int maSP = Convert.ToInt32(dataGridView1.CurrentRow!.Cells["MaSP"].Value);

                var sanPham = _context.SanPham.FirstOrDefault(sp => sp.MaSP == maSP);

                if (sanPham != null)
                {
                    _context.SanPham.Remove(sanPham);
                    _context.SaveChanges();

                    LoadSanPhan();
                    ClearForm();
                    MessageBox.Show("Xóa sản phẩm thành công!");
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FormTheLoai formTheLoai = new FormTheLoai(() => LoadTheLoai());
            formTheLoai.ShowDialog();
        }
    }
}
