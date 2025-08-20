using System.Data;

namespace Bai4
{
    public partial class Form1 : Form
    {
        private DataTable dataSinhVien;
        public Form1()
        {
            InitializeComponent();

            dataSinhVien = new DataTable();
            dataSinhVien.Columns.Add("Mã Sinh viên");
            dataSinhVien.Columns.Add("Tên sinh viên");
            dataSinhVien.Columns.Add("Môn");
            dataSinhVien.Columns.Add("Điểm");

            dataGridView1.DataSource = dataSinhVien;

            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            textBox4.Clear();
            dataGridView1.ClearSelection();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(comboBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin");
                return;
            }

            dataSinhVien.Rows.Add(textBox1.Text, textBox2.Text, comboBox1.Text, textBox4.Text);

            ClearInputs();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;

                dataSinhVien.Rows[index]["Mã Sinh viên"] = textBox1.Text;
                dataSinhVien.Rows[index]["Tên sinh viên"] = textBox2.Text;
                dataSinhVien.Rows[index]["Môn"] = comboBox1.Text;
                dataSinhVien.Rows[index]["Điểm"] = textBox4.Text;

                ClearInputs();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một hàng để cập nhật");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;

                dataSinhVien.Rows.RemoveAt(index);

                ClearInputs();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một hàng để xóa");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells[0].Value?.ToString();
                textBox2.Text = row.Cells[1].Value?.ToString();
                comboBox1.Text = row.Cells[2].Value?.ToString();
                textBox4.Text = row.Cells[3].Value?.ToString();
            }
        }
    }
}
