namespace GotoImgLocation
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
            components = new System.ComponentModel.Container();
            pictureBox1 = new PictureBox();
            LatLon = new Label();
            gotocameraLocationBTN = new Button();
            takenLBL = new Label();
            toolTip1 = new ToolTip(components);
            ImgURL = new Label();
            menuStrip1 = new MenuStrip();
            kMLOptionsToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.Location = new Point(12, 81);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(776, 342);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.LoadCompleted += pictureBox1_LoadCompleted;
            // 
            // LatLon
            // 
            LatLon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            LatLon.Location = new Point(12, 63);
            LatLon.Name = "LatLon";
            LatLon.Size = new Size(776, 15);
            LatLon.TabIndex = 1;
            LatLon.Text = "LatLon";
            LatLon.TextAlign = ContentAlignment.TopCenter;
            toolTip1.SetToolTip(LatLon, "GE style Long Lat not Lat Long!");
            // 
            // gotocameraLocationBTN
            // 
            gotocameraLocationBTN.Location = new Point(12, 27);
            gotocameraLocationBTN.Name = "gotocameraLocationBTN";
            gotocameraLocationBTN.Size = new Size(75, 23);
            gotocameraLocationBTN.TabIndex = 2;
            gotocameraLocationBTN.Text = "Open in GE";
            toolTip1.SetToolTip(gotocameraLocationBTN, "The camera's location");
            gotocameraLocationBTN.UseVisualStyleBackColor = true;
            gotocameraLocationBTN.Click += gotocameraLocationBTN_Click;
            // 
            // takenLBL
            // 
            takenLBL.AutoSize = true;
            takenLBL.Location = new Point(12, 63);
            takenLBL.Name = "takenLBL";
            takenLBL.Size = new Size(59, 15);
            takenLBL.TabIndex = 3;
            takenLBL.Tag = "Taken: {0}";
            takenLBL.Text = "datetaken";
            // 
            // ImgURL
            // 
            ImgURL.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ImgURL.Location = new Point(12, 426);
            ImgURL.Name = "ImgURL";
            ImgURL.Size = new Size(776, 23);
            ImgURL.TabIndex = 4;
            ImgURL.Tag = "ImgURL:";
            ImgURL.TextAlign = ContentAlignment.BottomCenter;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { kMLOptionsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 5;
            menuStrip1.Text = "menuStrip1";
            // 
            // kMLOptionsToolStripMenuItem
            // 
            kMLOptionsToolStripMenuItem.Name = "kMLOptionsToolStripMenuItem";
            kMLOptionsToolStripMenuItem.Size = new Size(97, 20);
            kMLOptionsToolStripMenuItem.Text = "KML Options...";
            kMLOptionsToolStripMenuItem.Click += kMLOptionsToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ImgURL);
            Controls.Add(takenLBL);
            Controls.Add(gotocameraLocationBTN);
            Controls.Add(LatLon);
            Controls.Add(pictureBox1);
            Controls.Add(menuStrip1);
            DoubleBuffered = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            DragDrop += Form1_DragDrop;
            DragEnter += Form1_DragEnter;
            Paint += Form1_Paint;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label LatLon;
        private Button gotocameraLocationBTN;
        private Label takenLBL;
        private ToolTip toolTip1;
        private Label ImgURL;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem kMLOptionsToolStripMenuItem;
    }
}
