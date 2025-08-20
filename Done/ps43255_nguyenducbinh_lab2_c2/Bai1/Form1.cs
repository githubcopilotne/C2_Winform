namespace Bai1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                listBox1.Items.Add(textBox1.Text);
                textBox1.Clear();

                comboBox1.Items.Add(listBox1.Items.Count);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox2.Text))
            {
                if (comboBox1.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn một mục trong danh sách để sửa.");
                    return;
                }
                int viTri = Convert.ToInt32(comboBox1.SelectedItem) - 1;

                listBox1.Items.Insert(viTri, textBox2.Text);
                textBox2.Clear();
                comboBox1.Items.Add(listBox1.Items.Count);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox3.Text))
            {
                int index = listBox1.FindString(textBox3.Text);
                if (index != -1)
                {
                    MessageBox.Show($"Tìm thấy: {listBox1.Items[index]} tại vị trí {index + 1}");
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm.");
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            comboBox1.Items.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);

                // Xóa item cuối cùng trong ComboBox (xóa dồn)
                if (comboBox1.Items.Count > 0)
                {
                    comboBox1.Items.RemoveAt(comboBox1.Items.Count - 1);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để xóa!");
            }
        }
    }
}
