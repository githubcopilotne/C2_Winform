using Bai4.Models;

namespace Bai4
{
    public partial class FormTheLoai : Form
    {
        private ApplicationDbContext _context = new ApplicationDbContext();
        private Action action;
        public FormTheLoai(Action action)
        {
            InitializeComponent();
            this.action = action;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Vui lòng viết thể loại");
                return;
            }
            var theLoai = new TheLoai
            {
                TenTheLoai = textBox1.Text.Trim()
            };
            _context.TheLoai.Add(theLoai);
            _context.SaveChanges();
            action.Invoke();
            MessageBox.Show("Thêm thể loại thành công");
            this.Close();
        }
    }
}
