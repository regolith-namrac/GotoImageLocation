namespace GotoImgLocation
{
    partial class KMLOptions
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Label label1;
            Label label2;
            GroupBox groupBox1;
            Label label4;
            Label label3;
            Label label5;
            Label label8;
            label6 = new Label();
            connectinglinecolorBTN = new Button();
            ConnectingLineWidthUD = new NumericUpDown();
            ExtendlineToGroundVB = new CheckBox();
            iconheightrelativetogroundUD = new NumericUpDown();
            KMLDocumentNameTXTB = new TextBox();
            toolTip1 = new ToolTip(components);
            PlacemarkTextColorBTN = new Button();
            colorDialog1 = new ColorDialog();
            button1 = new Button();
            button2 = new Button();
            label7 = new Label();
            groupBox2 = new GroupBox();
            Layers = new ListView();
            imageList1 = new ImageList(components);
            Includemarker = new CheckBox();
            zoomlevelUD = new NumericUpDown();
            layerselectionlbl = new Label();
            label1 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label5 = new Label();
            label8 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ConnectingLineWidthUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconheightrelativetogroundUD).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)zoomlevelUD).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 53);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(190, 25);
            label1.TabIndex = 0;
            label1.Text = "KML Document Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 98);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(136, 25);
            label2.TabIndex = 2;
            label2.Text = "Icon Hight AGL:";
            label2.TextAlign = ContentAlignment.TopRight;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(connectinglinecolorBTN);
            groupBox1.Controls.Add(ConnectingLineWidthUD);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(ExtendlineToGroundVB);
            groupBox1.Controls.Add(iconheightrelativetogroundUD);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(96, 137);
            groupBox1.Margin = new Padding(4, 5, 4, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 5, 4, 5);
            groupBox1.Size = new Size(313, 342);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "icon options:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(24, 237);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(59, 25);
            label6.TabIndex = 8;
            label6.Text = "label6";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 198);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(175, 25);
            label4.TabIndex = 6;
            label4.Text = "connecting linecolor:";
            label4.TextAlign = ContentAlignment.TopRight;
            // 
            // connectinglinecolorBTN
            // 
            connectinglinecolorBTN.Location = new Point(196, 192);
            connectinglinecolorBTN.Margin = new Padding(4, 5, 4, 5);
            connectinglinecolorBTN.Name = "connectinglinecolorBTN";
            connectinglinecolorBTN.Size = new Size(67, 38);
            connectinglinecolorBTN.TabIndex = 7;
            connectinglinecolorBTN.Text = "...";
            toolTip1.SetToolTip(connectinglinecolorBTN, "Pick the line color");
            connectinglinecolorBTN.UseVisualStyleBackColor = true;
            connectinglinecolorBTN.Click += Picklinecolor_Click;
            // 
            // ConnectingLineWidthUD
            // 
            ConnectingLineWidthUD.Location = new Point(196, 143);
            ConnectingLineWidthUD.Margin = new Padding(4, 5, 4, 5);
            ConnectingLineWidthUD.Name = "ConnectingLineWidthUD";
            ConnectingLineWidthUD.Size = new Size(67, 31);
            ConnectingLineWidthUD.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 147);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(184, 25);
            label3.TabIndex = 5;
            label3.Text = "connecting line width:";
            label3.TextAlign = ContentAlignment.TopRight;
            // 
            // ExtendlineToGroundVB
            // 
            ExtendlineToGroundVB.AutoSize = true;
            ExtendlineToGroundVB.Location = new Point(20, 37);
            ExtendlineToGroundVB.Margin = new Padding(4, 5, 4, 5);
            ExtendlineToGroundVB.Name = "ExtendlineToGroundVB";
            ExtendlineToGroundVB.Size = new Size(204, 29);
            ExtendlineToGroundVB.TabIndex = 4;
            ExtendlineToGroundVB.Text = "Extendline to ground";
            ExtendlineToGroundVB.UseVisualStyleBackColor = true;
            // 
            // iconheightrelativetogroundUD
            // 
            iconheightrelativetogroundUD.Location = new Point(196, 95);
            iconheightrelativetogroundUD.Margin = new Padding(4, 5, 4, 5);
            iconheightrelativetogroundUD.Name = "iconheightrelativetogroundUD";
            iconheightrelativetogroundUD.Size = new Size(67, 31);
            iconheightrelativetogroundUD.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(47, 520);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(179, 25);
            label5.TabIndex = 8;
            label5.Text = "Placemark Text Color:";
            label5.TextAlign = ContentAlignment.TopRight;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(29, 42);
            label8.Name = "label8";
            label8.Size = new Size(62, 25);
            label8.TabIndex = 0;
            label8.Text = "zoom:";
            label8.TextAlign = ContentAlignment.TopRight;
            // 
            // KMLDocumentNameTXTB
            // 
            KMLDocumentNameTXTB.Location = new Point(226, 48);
            KMLDocumentNameTXTB.Margin = new Padding(4, 5, 4, 5);
            KMLDocumentNameTXTB.Name = "KMLDocumentNameTXTB";
            KMLDocumentNameTXTB.Size = new Size(181, 31);
            KMLDocumentNameTXTB.TabIndex = 1;
            KMLDocumentNameTXTB.Text = "YourCameraLocation";
            // 
            // PlacemarkTextColorBTN
            // 
            PlacemarkTextColorBTN.Location = new Point(226, 513);
            PlacemarkTextColorBTN.Margin = new Padding(4, 5, 4, 5);
            PlacemarkTextColorBTN.Name = "PlacemarkTextColorBTN";
            PlacemarkTextColorBTN.Size = new Size(67, 38);
            PlacemarkTextColorBTN.TabIndex = 9;
            PlacemarkTextColorBTN.Text = "...";
            toolTip1.SetToolTip(PlacemarkTextColorBTN, "Pick the line color");
            PlacemarkTextColorBTN.UseVisualStyleBackColor = true;
            PlacemarkTextColorBTN.Click += PickPlacemarkTextColor_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom;
            button1.DialogResult = DialogResult.OK;
            button1.Location = new Point(448, 698);
            button1.Margin = new Padding(4, 5, 4, 5);
            button1.Name = "button1";
            button1.Size = new Size(107, 38);
            button1.TabIndex = 4;
            button1.Text = "&Ok";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom;
            button2.DialogResult = DialogResult.Cancel;
            button2.Location = new Point(563, 698);
            button2.Margin = new Padding(4, 5, 4, 5);
            button2.Name = "button2";
            button2.Size = new Size(107, 38);
            button2.TabIndex = 5;
            button2.Text = "&Cancel";
            button2.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(106, 567);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(59, 25);
            label7.TabIndex = 10;
            label7.Text = "label7";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(layerselectionlbl);
            groupBox2.Controls.Add(Layers);
            groupBox2.Controls.Add(Includemarker);
            groupBox2.Controls.Add(zoomlevelUD);
            groupBox2.Controls.Add(label8);
            groupBox2.Location = new Point(663, 77);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(408, 474);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            groupBox2.Text = "OpenStreetMaps:";
            // 
            // Layers
            // 
            Layers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Layers.Location = new Point(29, 97);
            Layers.MultiSelect = false;
            Layers.Name = "Layers";
            Layers.Size = new Size(359, 281);
            Layers.SmallImageList = imageList1;
            Layers.TabIndex = 12;
            Layers.UseCompatibleStateImageBehavior = false;
            Layers.View = View.SmallIcon;
            Layers.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(384, 212);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // Includemarker
            // 
            Includemarker.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Includemarker.AutoSize = true;
            Includemarker.Location = new Point(29, 439);
            Includemarker.Name = "Includemarker";
            Includemarker.Size = new Size(307, 29);
            Includemarker.TabIndex = 2;
            Includemarker.Text = "Include marker @ camera location";
            Includemarker.UseVisualStyleBackColor = true;
            // 
            // zoomlevelUD
            // 
            zoomlevelUD.Location = new Point(91, 40);
            zoomlevelUD.Maximum = new decimal(new int[] { 21, 0, 0, 0 });
            zoomlevelUD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            zoomlevelUD.Name = "zoomlevelUD";
            zoomlevelUD.Size = new Size(180, 31);
            zoomlevelUD.TabIndex = 1;
            zoomlevelUD.Value = new decimal(new int[] { 16, 0, 0, 0 });
            // 
            // layerselectionlbl
            // 
            layerselectionlbl.AutoSize = true;
            layerselectionlbl.Location = new Point(32, 395);
            layerselectionlbl.Name = "layerselectionlbl";
            layerselectionlbl.Size = new Size(59, 25);
            layerselectionlbl.TabIndex = 13;
            layerselectionlbl.Text = "label9";
            // 
            // KMLOptions
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 750);
            Controls.Add(groupBox2);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(PlacemarkTextColorBTN);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBox1);
            Controls.Add(KMLDocumentNameTXTB);
            Controls.Add(label1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "KMLOptions";
            Text = "KMLOptions";
            FormClosed += KMLOptions_FormClosed;
            Load += KMLOptions_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ConnectingLineWidthUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconheightrelativetogroundUD).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)zoomlevelUD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox KMLDocumentNameTXTB;
        private ToolTip toolTip1;
        private CheckBox ExtendlineToGroundVB;
        private NumericUpDown iconheightrelativetogroundUD;
        private NumericUpDown ConnectingLineWidthUD;
        private Button connectinglinecolorBTN;
        private ColorDialog colorDialog1;
        private Button button1;
        private Button button2;
        private Button PlacemarkTextColorBTN;
        private Label label6;
        private Label label7;
        private GroupBox groupBox2;
        private CheckBox Includemarker;
        private NumericUpDown zoomlevelUD;
        private ImageList imageList1;
        private ListView Layers;
        private Label layerselectionlbl;
    }
}