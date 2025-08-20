namespace Bai2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            int total = 0;
            if (checkBox1.Checked) total += 150000;
            if (checkBox2.Checked) total += 250000;
            if (checkBox3.Checked) total += 100000;
            if (checkBox4.Checked) total += 300000;

            textBox2.Text = total.ToString("N0") + "VNĐ";
        }
    }
}
