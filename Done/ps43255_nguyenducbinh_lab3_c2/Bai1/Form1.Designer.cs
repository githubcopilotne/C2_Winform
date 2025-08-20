namespace Bai1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            chuyểnĐổiCơSốToolStripMenuItem = new ToolStripMenuItem();
            nhịPhânToolStripMenuItem = new ToolStripMenuItem();
            bátPhânToolStripMenuItem = new ToolStripMenuItem();
            thậpLụcPhânToolStripMenuItem = new ToolStripMenuItem();
            thoátToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { chuyểnĐổiCơSốToolStripMenuItem, thoátToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // chuyểnĐổiCơSốToolStripMenuItem
            // 
            chuyểnĐổiCơSốToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nhịPhânToolStripMenuItem, bátPhânToolStripMenuItem, thậpLụcPhânToolStripMenuItem });
            chuyểnĐổiCơSốToolStripMenuItem.Name = "chuyểnĐổiCơSốToolStripMenuItem";
            chuyểnĐổiCơSốToolStripMenuItem.Size = new Size(111, 20);
            chuyểnĐổiCơSốToolStripMenuItem.Text = "Chuyển đổi cơ số";
            // 
            // nhịPhânToolStripMenuItem
            // 
            nhịPhânToolStripMenuItem.Name = "nhịPhânToolStripMenuItem";
            nhịPhânToolStripMenuItem.Size = new Size(149, 22);
            nhịPhânToolStripMenuItem.Text = "Nhị phân";
            nhịPhânToolStripMenuItem.Click += nhịPhânToolStripMenuItem_Click;
            // 
            // bátPhânToolStripMenuItem
            // 
            bátPhânToolStripMenuItem.Name = "bátPhânToolStripMenuItem";
            bátPhânToolStripMenuItem.Size = new Size(149, 22);
            bátPhânToolStripMenuItem.Text = "Bát phân";
            bátPhânToolStripMenuItem.Click += bátPhânToolStripMenuItem_Click;
            // 
            // thậpLụcPhânToolStripMenuItem
            // 
            thậpLụcPhânToolStripMenuItem.Name = "thậpLụcPhânToolStripMenuItem";
            thậpLụcPhânToolStripMenuItem.Size = new Size(149, 22);
            thậpLụcPhânToolStripMenuItem.Text = "Thập lục phân";
            thậpLụcPhânToolStripMenuItem.Click += thậpLụcPhânToolStripMenuItem_Click;
            // 
            // thoátToolStripMenuItem
            // 
            thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            thoátToolStripMenuItem.Size = new Size(49, 20);
            thoátToolStripMenuItem.Text = "Thoát";
            thoátToolStripMenuItem.Click += thoátToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(114, 146);
            label1.Name = "label1";
            label1.Size = new Size(163, 21);
            label1.TabIndex = 1;
            label1.Text = "Nhập số hệ thập phân";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(114, 202);
            label2.Name = "label2";
            label2.Size = new Size(86, 21);
            label2.TabIndex = 2;
            label2.Text = "Giá trị hệ ...";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(296, 144);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(215, 23);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(296, 200);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(215, 23);
            textBox2.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem chuyểnĐổiCơSốToolStripMenuItem;
        private ToolStripMenuItem nhịPhânToolStripMenuItem;
        private ToolStripMenuItem bátPhânToolStripMenuItem;
        private ToolStripMenuItem thậpLụcPhânToolStripMenuItem;
        private ToolStripMenuItem thoátToolStripMenuItem;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
    }
}
