namespace Bai3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                textBox3.Text = "Vui lòng nhập đầy đủ hai số";
                return;
            }

            if (radioButton1.Checked)
            {
                int a = int.Parse(textBox1.Text);
                int b = int.Parse(textBox2.Text);
                textBox3.Text = UCLN(a, b).ToString();

            }
            else if (radioButton2.Checked)
            {
                int a = int.Parse(textBox1.Text);
                int b = int.Parse(textBox2.Text);
                textBox3.Text = BCNN(a, b).ToString();

            }
            else
            {
                textBox3.Text = "Vui lòng chọn phương thức tính";
            }
        }

        private int UCLN(int a, int b)
        {
            while (a != b)
            {
                if (a > b)
                {
                    a -= b;
                }
                else
                {
                    b -= a;
                }
            }
            return a;
        }

        private int BCNN(int a, int b)
        {
            return (a * b) / UCLN(a, b);
        }
    }
}
