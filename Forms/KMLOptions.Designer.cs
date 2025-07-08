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
            label1 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label5 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ConnectingLineWidthUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconheightrelativetogroundUD).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 32);
            label1.Name = "label1";
            label1.Size = new Size(128, 15);
            label1.TabIndex = 0;
            label1.Text = "KML Document Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 59);
            label2.Name = "label2";
            label2.Size = new Size(91, 15);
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
            groupBox1.Location = new Point(67, 82);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(219, 205);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "icon options:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(17, 142);
            label6.Name = "label6";
            label6.Size = new Size(38, 15);
            label6.TabIndex = 8;
            label6.Text = "label6";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 119);
            label4.Name = "label4";
            label4.Size = new Size(119, 15);
            label4.TabIndex = 6;
            label4.Text = "connecting linecolor:";
            label4.TextAlign = ContentAlignment.TopRight;
            // 
            // connectinglinecolorBTN
            // 
            connectinglinecolorBTN.Location = new Point(137, 115);
            connectinglinecolorBTN.Name = "connectinglinecolorBTN";
            connectinglinecolorBTN.Size = new Size(47, 23);
            connectinglinecolorBTN.TabIndex = 7;
            connectinglinecolorBTN.Text = "...";
            toolTip1.SetToolTip(connectinglinecolorBTN, "Pick the line color");
            connectinglinecolorBTN.UseVisualStyleBackColor = true;
            connectinglinecolorBTN.Click += Picklinecolor_Click;
            // 
            // ConnectingLineWidthUD
            // 
            ConnectingLineWidthUD.Location = new Point(137, 86);
            ConnectingLineWidthUD.Name = "ConnectingLineWidthUD";
            ConnectingLineWidthUD.Size = new Size(47, 23);
            ConnectingLineWidthUD.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 88);
            label3.Name = "label3";
            label3.Size = new Size(125, 15);
            label3.TabIndex = 5;
            label3.Text = "connecting line width:";
            label3.TextAlign = ContentAlignment.TopRight;
            // 
            // ExtendlineToGroundVB
            // 
            ExtendlineToGroundVB.AutoSize = true;
            ExtendlineToGroundVB.Location = new Point(14, 22);
            ExtendlineToGroundVB.Name = "ExtendlineToGroundVB";
            ExtendlineToGroundVB.Size = new Size(136, 19);
            ExtendlineToGroundVB.TabIndex = 4;
            ExtendlineToGroundVB.Text = "Extendline to ground";
            ExtendlineToGroundVB.UseVisualStyleBackColor = true;
            // 
            // iconheightrelativetogroundUD
            // 
            iconheightrelativetogroundUD.Location = new Point(137, 57);
            iconheightrelativetogroundUD.Name = "iconheightrelativetogroundUD";
            iconheightrelativetogroundUD.Size = new Size(47, 23);
            iconheightrelativetogroundUD.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(33, 312);
            label5.Name = "label5";
            label5.Size = new Size(121, 15);
            label5.TabIndex = 8;
            label5.Text = "Placemark Text Color:";
            label5.TextAlign = ContentAlignment.TopRight;
            // 
            // KMLDocumentNameTXTB
            // 
            KMLDocumentNameTXTB.Location = new Point(158, 29);
            KMLDocumentNameTXTB.Name = "KMLDocumentNameTXTB";
            KMLDocumentNameTXTB.Size = new Size(128, 23);
            KMLDocumentNameTXTB.TabIndex = 1;
            KMLDocumentNameTXTB.Text = "YourCameraLocation";
            // 
            // PlacemarkTextColorBTN
            // 
            PlacemarkTextColorBTN.Location = new Point(158, 308);
            PlacemarkTextColorBTN.Name = "PlacemarkTextColorBTN";
            PlacemarkTextColorBTN.Size = new Size(47, 23);
            PlacemarkTextColorBTN.TabIndex = 9;
            PlacemarkTextColorBTN.Text = "...";
            toolTip1.SetToolTip(PlacemarkTextColorBTN, "Pick the line color");
            PlacemarkTextColorBTN.UseVisualStyleBackColor = true;
            PlacemarkTextColorBTN.Click += PickPlacemarkTextColor_Click;
            // 
            // button1
            // 
            button1.DialogResult = DialogResult.OK;
            button1.Location = new Point(411, 58);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 4;
            button1.Text = "&Ok";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.DialogResult = DialogResult.Cancel;
            button2.Location = new Point(418, 112);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 5;
            button2.Text = "&Cancel";
            button2.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(74, 340);
            label7.Name = "label7";
            label7.Size = new Size(38, 15);
            label7.TabIndex = 10;
            label7.Text = "label7";
            // 
            // KMLOptions
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(PlacemarkTextColorBTN);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBox1);
            Controls.Add(KMLDocumentNameTXTB);
            Controls.Add(label1);
            Name = "KMLOptions";
            Text = "KMLOptions";
            FormClosed += KMLOptions_FormClosed;
            Load += KMLOptions_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ConnectingLineWidthUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconheightrelativetogroundUD).EndInit();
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
    }
}