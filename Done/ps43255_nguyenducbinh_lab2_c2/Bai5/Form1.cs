using System.Data;

namespace Bai5
{
    public partial class Form1 : Form
    {
        private DataTable dtSach;

        public Form1()
        {
            InitializeComponent();
            dtSach = new DataTable();
            dtSach.Columns.Add("Mã sách");
            dtSach.Columns.Add("Tên sách");
            dtSach.Columns.Add("Tác giả");
            dtSach.Columns.Add("Thể loại");
            dtSach.Columns.Add("Số lượng");
            dtSach.Columns.Add("Tình trạng");

            dtSach.Rows.Add("S001", "Lập trình C# cơ bản", "Nguyễn Văn A", "Công nghệ", 1, "Còn sách");
            dtSach.Rows.Add("S002", "Cơ sở dữ liệu", "Trần Thị B", "Công nghệ", 5, "Còn sách");
            dtSach.Rows.Add("S003", "Truyện Kiều", "Nguyễn Du", "Văn học", 0, "Hết sách");
            dtSach.Rows.Add("S004", "Toán cao cấp", "Lê Văn C", "Khoa học", 15, "Còn sách");

            dataGridView1.DataSource = dtSach;

            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            CapNhatThongKe();
        }
        private void CapNhatThongKe()
        {
            int tongSoSach = dtSach.Rows.Count;
            int soSachCon = dtSach.Select("[Tình trạng] = 'Còn sách'").Length;
            int soSachHet = dtSach.Select("[Tình trạng] = 'Hết sách'").Length;

            label8.Text = $"Tổng {tongSoSach} sách | Còn: {soSachCon} | Hết: {soSachHet}";
        }

        private void Clearform()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = -1;
            numericUpDown1.Value = 0;
        }

        private bool CheckData()
        {

            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(comboBox1.Text) || numericUpDown1.Value == 0 || (!radioButton1.Checked && !radioButton2.Checked))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            return false;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (CheckData())
            {
                return;
            }
            string tinhTrang = radioButton1.Checked ? "Còn sách" : "Hết sách";

            dtSach.Rows.Add(textBox1.Text, textBox2.Text, textBox3.Text, comboBox1.Text, numericUpDown1.Value, tinhTrang);

            CapNhatThongKe();
            Clearform();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (CheckData())
            {
                return;
            }

            int rowIndex = dataGridView1.SelectedRows[0].Index;
            string tinhTrang = radioButton1.Checked ? "Còn sách" : "Hết sách";

            dtSach.Rows[rowIndex]["Mã sách"] = textBox1.Text;
            dtSach.Rows[rowIndex]["Tên sách"] = textBox2.Text;
            dtSach.Rows[rowIndex]["Tác giả"] = textBox3.Text;
            dtSach.Rows[rowIndex]["Thể loại"] = comboBox1.Text;
            dtSach.Rows[rowIndex]["Số lượng"] = numericUpDown1.Value;
            dtSach.Rows[rowIndex]["Tình trạng"] = tinhTrang;

            CapNhatThongKe();
            Clearform();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dtSach.Rows.Count)
            {
                DataRow row = dtSach.Rows[e.RowIndex];
                textBox1.Text = row["Mã sách"].ToString();
                textBox2.Text = row["Tên sách"].ToString();
                textBox3.Text = row["Tác giả"].ToString();
                comboBox1.SelectedItem = row["Thể loại"].ToString();
                numericUpDown1.Value = Convert.ToDecimal(row["Số lượng"]);
                if (row["Tình trạng"].ToString() == "Còn sách")
                {
                    radioButton1.Checked = true;
                }
                else
                {
                    radioButton2.Checked = true;
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // xóa thông tin sách
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int rowIndex = dataGridView1.SelectedRows[0].Index;
            dtSach.Rows.RemoveAt(rowIndex);
            CapNhatThongKe();
            Clearform();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Clearform();
        }
    }
}
