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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            LatLon = new Label();
            gotocameraLocationBTN = new Button();
            takenLBL = new Label();
            toolTip1 = new ToolTip(components);
            ImgURL = new Label();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator = new ToolStripSeparator();
            createTourFromImagesToolStripMenuItem = new ToolStripMenuItem();
            createAGoogleEarthFolderFromLocalToolStripMenuItem = new ToolStripMenuItem();
            CreateKLFolderOfGroundOverlaysFromImagesInFolderToolStripMenuItem = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            customizeToolStripMenuItem = new ToolStripMenuItem();
            viewInGoogleEarthToolStripMenuItem = new ToolStripMenuItem();
            viewInOpenStreetMapsToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            contentsToolStripMenuItem = new ToolStripMenuItem();
            indexToolStripMenuItem = new ToolStripMenuItem();
            searchToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.ErrorImage = null;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(17, 135);
            pictureBox1.Margin = new Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1109, 570);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.LoadCompleted += PictureBox1_LoadCompleted;
            // 
            // LatLon
            // 
            LatLon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            LatLon.Location = new Point(17, 105);
            LatLon.Margin = new Padding(4, 0, 4, 0);
            LatLon.Name = "LatLon";
            LatLon.Size = new Size(1109, 25);
            LatLon.TabIndex = 1;
            LatLon.Text = "LatLon";
            LatLon.TextAlign = ContentAlignment.TopCenter;
            toolTip1.SetToolTip(LatLon, "GE style Long Lat not Lat Long!");
            // 
            // gotocameraLocationBTN
            // 
            gotocameraLocationBTN.Location = new Point(17, 45);
            gotocameraLocationBTN.Margin = new Padding(4, 5, 4, 5);
            gotocameraLocationBTN.Name = "gotocameraLocationBTN";
            gotocameraLocationBTN.Size = new Size(107, 38);
            gotocameraLocationBTN.TabIndex = 2;
            gotocameraLocationBTN.Text = "Open in GE";
            toolTip1.SetToolTip(gotocameraLocationBTN, "The camera's location");
            gotocameraLocationBTN.UseVisualStyleBackColor = true;
            gotocameraLocationBTN.Click += GotoCameraLocationBTN_Click;
            // 
            // takenLBL
            // 
            takenLBL.AutoSize = true;
            takenLBL.Location = new Point(17, 105);
            takenLBL.Margin = new Padding(4, 0, 4, 0);
            takenLBL.Name = "takenLBL";
            takenLBL.Size = new Size(90, 25);
            takenLBL.TabIndex = 3;
            takenLBL.Tag = "Taken: {0}";
            takenLBL.Text = "datetaken";
            // 
            // ImgURL
            // 
            ImgURL.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ImgURL.Location = new Point(17, 710);
            ImgURL.Margin = new Padding(4, 0, 4, 0);
            ImgURL.Name = "ImgURL";
            ImgURL.Size = new Size(1109, 38);
            ImgURL.TabIndex = 4;
            ImgURL.Tag = "ImgURL:";
            ImgURL.TextAlign = ContentAlignment.BottomCenter;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, toolsToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(9, 3, 0, 3);
            menuStrip1.Size = new Size(1143, 35);
            menuStrip1.TabIndex = 5;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, toolStripSeparator, createTourFromImagesToolStripMenuItem, createAGoogleEarthFolderFromLocalToolStripMenuItem, CreateKLFolderOfGroundOverlaysFromImagesInFolderToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(54, 29);
            fileToolStripMenuItem.Text = "&File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Image = (Image)resources.GetObject("openToolStripMenuItem.Image");
            openToolStripMenuItem.ImageTransparentColor = Color.Magenta;
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openToolStripMenuItem.Size = new Size(618, 34);
            openToolStripMenuItem.Text = "&Open";
            openToolStripMenuItem.Click += OpenToolStripMenuItem_Click;
            // 
            // toolStripSeparator
            // 
            toolStripSeparator.Name = "toolStripSeparator";
            toolStripSeparator.Size = new Size(615, 6);
            // 
            // createTourFromImagesToolStripMenuItem
            // 
            createTourFromImagesToolStripMenuItem.Name = "createTourFromImagesToolStripMenuItem";
            createTourFromImagesToolStripMenuItem.Size = new Size(618, 34);
            createTourFromImagesToolStripMenuItem.Text = "Create Tour from images...";
            createTourFromImagesToolStripMenuItem.Click += CreateTourFromImagesToolStripMenuItem_Click;
            // 
            // createAGoogleEarthFolderFromLocalToolStripMenuItem
            // 
            createAGoogleEarthFolderFromLocalToolStripMenuItem.Name = "createAGoogleEarthFolderFromLocalToolStripMenuItem";
            createAGoogleEarthFolderFromLocalToolStripMenuItem.Size = new Size(618, 34);
            createAGoogleEarthFolderFromLocalToolStripMenuItem.Text = "Create a GoogleEarth Folder from local...";
            createAGoogleEarthFolderFromLocalToolStripMenuItem.Click += CreateAGoogleEarthFolderFromLocalToolStripMenuItem_Click;
            // 
            // CreateKLFolderOfGroundOverlaysFromImagesInFolderToolStripMenuItem
            // 
            CreateKLFolderOfGroundOverlaysFromImagesInFolderToolStripMenuItem.Enabled = false;
            CreateKLFolderOfGroundOverlaysFromImagesInFolderToolStripMenuItem.Name = "CreateKLFolderOfGroundOverlaysFromImagesInFolderToolStripMenuItem";
            CreateKLFolderOfGroundOverlaysFromImagesInFolderToolStripMenuItem.Size = new Size(618, 34);
            CreateKLFolderOfGroundOverlaysFromImagesInFolderToolStripMenuItem.Text = "Create a KmL folder of Ground Overlays from images in folder...";
            CreateKLFolderOfGroundOverlaysFromImagesInFolderToolStripMenuItem.Click += CreateKLFolderOfGroundOverlaysFromImagesInFolderToolStripMenuItem_Click;
            // 
            // toolsToolStripMenuItem
            // 
            toolsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { customizeToolStripMenuItem, viewInGoogleEarthToolStripMenuItem, viewInOpenStreetMapsToolStripMenuItem });
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new Size(69, 29);
            toolsToolStripMenuItem.Text = "&Tools";
            toolsToolStripMenuItem.DropDownOpening += toolsToolStripMenuItem_DropDownOpening;
            // 
            // customizeToolStripMenuItem
            // 
            customizeToolStripMenuItem.Name = "customizeToolStripMenuItem";
            customizeToolStripMenuItem.Size = new Size(320, 34);
            customizeToolStripMenuItem.Text = "KML Output &Options...";
            customizeToolStripMenuItem.Click += CustomizeToolStripMenuItem_Click;
            // 
            // viewInGoogleEarthToolStripMenuItem
            // 
            viewInGoogleEarthToolStripMenuItem.Name = "viewInGoogleEarthToolStripMenuItem";
            viewInGoogleEarthToolStripMenuItem.Size = new Size(320, 34);
            viewInGoogleEarthToolStripMenuItem.Text = "View in Google Earth...";
            viewInGoogleEarthToolStripMenuItem.Click += ViewInGoogleEarthToolStripMenuItem_Click;
            // 
            // viewInOpenStreetMapsToolStripMenuItem
            // 
            viewInOpenStreetMapsToolStripMenuItem.Name = "viewInOpenStreetMapsToolStripMenuItem";
            viewInOpenStreetMapsToolStripMenuItem.Size = new Size(320, 34);
            viewInOpenStreetMapsToolStripMenuItem.Text = "View in OpenStreetMaps...";
            viewInOpenStreetMapsToolStripMenuItem.Click += ViewInOpenStreetMapsToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { contentsToolStripMenuItem, indexToolStripMenuItem, searchToolStripMenuItem, toolStripSeparator5, aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(65, 29);
            helpToolStripMenuItem.Text = "&Help";
            // 
            // contentsToolStripMenuItem
            // 
            contentsToolStripMenuItem.Name = "contentsToolStripMenuItem";
            contentsToolStripMenuItem.Size = new Size(185, 34);
            contentsToolStripMenuItem.Text = "&Contents";
            // 
            // indexToolStripMenuItem
            // 
            indexToolStripMenuItem.Name = "indexToolStripMenuItem";
            indexToolStripMenuItem.Size = new Size(185, 34);
            indexToolStripMenuItem.Text = "&Index";
            // 
            // searchToolStripMenuItem
            // 
            searchToolStripMenuItem.Name = "searchToolStripMenuItem";
            searchToolStripMenuItem.Size = new Size(185, 34);
            searchToolStripMenuItem.Text = "&Search";
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(182, 6);
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(185, 34);
            aboutToolStripMenuItem.Text = "&About...";
            // 
            // Form1
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 750);
            Controls.Add(ImgURL);
            Controls.Add(takenLBL);
            Controls.Add(gotocameraLocationBTN);
            Controls.Add(LatLon);
            Controls.Add(pictureBox1);
            Controls.Add(menuStrip1);
            DoubleBuffered = true;
            KeyPreview = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            DragDrop += Form1_DragDrop;
            DragEnter += Form1_DragEnter;
            Paint += Form1_Paint;
            KeyDown += Form1_KeyDown;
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
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem customizeToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem contentsToolStripMenuItem;
        private ToolStripMenuItem indexToolStripMenuItem;
        private ToolStripMenuItem searchToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem createTourFromImagesToolStripMenuItem;
        private ToolStripMenuItem createAGoogleEarthFolderFromLocalToolStripMenuItem;
        private ToolStripMenuItem CreateKLFolderOfGroundOverlaysFromImagesInFolderToolStripMenuItem;
        private ToolStripMenuItem viewInGoogleEarthToolStripMenuItem;
        private ToolStripMenuItem viewInOpenStreetMapsToolStripMenuItem;
    }
}
