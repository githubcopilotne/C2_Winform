namespace Bai2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadGoogle();
        }


        private async void LoadGoogle()
        {
            await webView21.EnsureCoreWebView2Async(null);

            webView21.CoreWebView2.Navigate("https://www.google.com");
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            NavigateToWebsite();
        }

        private void NavigateToWebsite()
        {
            string url = toolStripTextBox1.Text.Trim();

            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ website!", "Thông báo");
                return;
            }

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                if (url.Contains(".") && !url.Contains(" "))
                {
                    url = "https://" + url;
                }
                else
                {
                    url = "https://www.google.com/search?q=" + Uri.EscapeDataString(url);
                }
            }

            try
            {
                webView21.CoreWebView2.Navigate(url);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể truy cập: {url}\nLỗi: {ex.Message}", "Lỗi");
            }
        }

        private void toolStripTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                NavigateToWebsite();
            }

        }
    }
}
