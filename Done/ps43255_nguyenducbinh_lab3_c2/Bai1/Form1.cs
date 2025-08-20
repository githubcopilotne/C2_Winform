namespace Bai1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void nhịPhânToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label2.Text = "Giá trị hệ nhị phân";
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                try
                {
                    int number = int.Parse(textBox1.Text);
                    textBox2.Text = Convert.ToString(number, 2);
                }
                catch
                {
                    textBox2.Text = "Nhập số không hợp lệ!";
                }
            }
            else
            {
                textBox2.Text = "";
            }
        }

        private void bátPhânToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label2.Text = "Giá trị hệ bát phân";
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                try
                {
                    int number = int.Parse(textBox1.Text);
                    textBox2.Text = Convert.ToString(number, 8);
                }
                catch
                {
                    textBox2.Text = "Nhập số không hợp lệ!";
                }
            }
            else
            {
                textBox2.Text = "";
            }
        }

        private void thậpLụcPhânToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label2.Text = "Giá trị hệ thập lục phân";
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                try
                {
                    int number = int.Parse(textBox1.Text);
                    textBox2.Text = Convert.ToString(number, 16).ToUpper();
                }
                catch
                {
                    textBox2.Text = "Nhập số không hợp lệ!";
                }
            }
            else
            {
                textBox2.Text = "";
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
