namespace Bai4
{
    public partial class Form1 : Form
    {
        private string currentFilePath = "";
        private bool isModified = false;
        private string baseTitle = "Text Editor";

        public Form1()
        {
            InitializeComponent();
            UpdateTitle();
        }

        private void UpdateTitle()
        {
            string fileName = string.IsNullOrEmpty(currentFilePath) ? "Untitled" : Path.GetFileName(currentFilePath);
            string modifiedIndicator = isModified ? "*" : "";
            this.Text = $"{fileName}{modifiedIndicator} - {baseTitle}";
        }

        private void SetModified(bool modified)
        {
            if (isModified != modified)
            {
                isModified = modified;
                UpdateTitle();
            }
        }

        // save
        private void Save()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Text Files|*.txt|All Files|*.*";
                saveFileDialog.DefaultExt = "txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveFileDialog.FileName;
                    File.WriteAllText(currentFilePath, richTextBox1.Text);
                    SetModified(false);
                    MessageBox.Show("File đã được lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {

                File.WriteAllText(currentFilePath, richTextBox1.Text);
                SetModified(false);
                MessageBox.Show("File đã được lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            Save();
        }

        // new
        private void New()
        {

            if (isModified)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có thay đổi chưa lưu. Bạn có muốn lưu trước khi tạo mới?",
                    "Xác nhận",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    Save();

                    if (!isModified)
                    {
                        richTextBox1.Clear();
                        currentFilePath = "";
                        SetModified(false);
                    }
                }
                else if (result == DialogResult.No)
                {

                    richTextBox1.Clear();
                    currentFilePath = "";
                    SetModified(false);
                }

            }
            else
            {

                richTextBox1.Clear();
                currentFilePath = "";
                SetModified(false);
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            New();
        }

        // open
        private void Open()
        {

            if (isModified)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có thay đổi chưa lưu. Bạn có muốn lưu trước khi mở file khác?",
                    "Xác nhận",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    Save();
                    if (isModified) return;
                }
                else if (result == DialogResult.Cancel)
                {
                    return;
                }
            }

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text Files|*.txt|All Files|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialog.FileName;
                richTextBox1.Text = File.ReadAllText(openFileDialog.FileName);
                SetModified(false);
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            Open();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

            int lines = richTextBox1.Lines.Length;
            string[] words = richTextBox1.Text.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int wordCount = words.Length;

            toolStripStatusLabel1.Text = $"Lines: {lines}";
            toolStripStatusLabel2.Text = $"Words: {wordCount}";

            SetModified(true);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (isModified)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có thay đổi chưa lưu. Bạn có muốn lưu trước khi thoát?",
                    "Xác nhận",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    Save();
                    if (isModified)
                    {
                        e.Cancel = true;
                    }
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }

            base.OnFormClosing(e);
        }
    }
}