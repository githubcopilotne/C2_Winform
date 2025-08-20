namespace Bai3
{
    public partial class Form1 : Form
    {
        private List<string> playlistPaths = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                axWindowsMediaPlayer1.URL = openFileDialog.FileName;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            string dateTimeText = $"Hôm nay là ngày {now:dd/MM/yyyy} - Bây giờ là {now:HH:mm:ss tt}";
            toolStripStatusLabel1.Text = dateTimeText;
        }

        private void playToolStripMenuItem_Click(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }

        private void pauseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.Ctlcontrols.pause();
        }

        private void stopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.Ctlcontrols.stop();
        }

        private void addPlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!playlistPaths.Contains(openFileDialog.FileName))
                {
                    listBox1.Items.Add(Path.GetFileName(openFileDialog.FileName));
                    playlistPaths.Add(openFileDialog.FileName);
                }
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string filePath = playlistPaths[listBox1.SelectedIndex];
            axWindowsMediaPlayer1.URL = filePath;
        }
    }
}
