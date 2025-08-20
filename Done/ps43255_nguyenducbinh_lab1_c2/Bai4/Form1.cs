namespace Bai4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
                {
                    textBox4.Text = "Vui lòng nhập số";
                    return;
                }

                double a = double.Parse(textBox1.Text);
                double b = double.Parse(textBox2.Text);
                if (a == 0)
                {
                    if (b == 0)
                    {
                        textBox4.Text = "Phương trình vô số nghiệm";
                    }
                    else
                    {
                        textBox4.Text = "Phương trình vô nghiệm";
                    }
                }
                else
                {
                    double x = -b / a;
                    textBox4.Text = x.ToString();
                }
            }
            else if (radioButton2.Checked)
            {
                if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text))
                {
                    textBox4.Text = "Vui lòng nhập số";
                    return;
                }
                double a = double.Parse(textBox1.Text);
                double b = double.Parse(textBox2.Text);
                double c = double.Parse(textBox3.Text);
                double delta = b * b - 4 * a * c;
                if (delta < 0)
                {
                    textBox4.Text = "Phương trình vô nghiệm";
                }
                else if (delta == 0)
                {
                    double x = -b / (2 * a);
                    textBox4.Text = x.ToString();
                }
                else
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                    textBox4.Text = "x1= " + x1.ToString("F2") + ", x2 = " + x2.ToString("F2");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            textBox3.Enabled = false;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            textBox3.Enabled = true;
        }


    }
}
