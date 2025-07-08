using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GotoImgLocation
{
    public partial class KMLOptions : Form
    {

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public static string KmldocumentName { get; set; } = Properties.Settings.Default.KMLDOCUMENTNAME;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public static string Linetogroundhtmlcolor { get; set; } = Properties.Settings.Default.LINETOGROUNDCOLOR.ToLower();
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public static string PlacemarkLablehtmlcolor { get; internal set; } = Properties.Settings.Default.LABLEHTMLCOLOR.ToLower();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public static decimal Linetogroundwidth { get; set; } = Properties.Settings.Default.LINETOGROUNDWIDTH;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public static decimal IconheightAGL { get; set; } = Properties.Settings.Default.ICONHEIGHTAGL;

        public KMLOptions()
        {
            InitializeComponent();
        }

        public KMLOptions(string kmldocumentName, string linetogroundhtmlcolor, string placemarklablehtmlcolor, decimal linetogroundwidth, decimal iconheightAGL) : this()
        {
            KmldocumentName = kmldocumentName;
            Linetogroundhtmlcolor = linetogroundhtmlcolor;
            PlacemarkLablehtmlcolor = placemarklablehtmlcolor;
            Linetogroundwidth = linetogroundwidth;
            IconheightAGL = iconheightAGL;
        }

        private void KMLOptions_Load(object sender, EventArgs e)
        {
            KMLDocumentNameTXTB.Text = KmldocumentName;
            iconheightrelativetogroundUD.Value = IconheightAGL;
            ExtendlineToGroundVB.Checked = IconheightAGL > 0;
            ConnectingLineWidthUD.Value = Linetogroundwidth;
            connectinglinecolorBTN.BackColor = UTILITIES.Fromhtmlcolor(Linetogroundhtmlcolor);
            label6.Text = $"#{Linetogroundhtmlcolor}";
            PlacemarkTextColorBTN.BackColor = UTILITIES.Fromhtmlcolor(PlacemarkLablehtmlcolor);
            label7.Text = $"#{PlacemarkLablehtmlcolor}";
        }

        private void Picklinecolor_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = UTILITIES.Fromhtmlcolor(Linetogroundhtmlcolor);
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                byte A = colorDialog1.Color.A, R = colorDialog1.Color.R, G = colorDialog1.Color.G, B = colorDialog1.Color.B;
                Linetogroundhtmlcolor = $"{A:x2}{R:x2}{G:x2}{B:x2}";
                label6.Text = $"#{Linetogroundhtmlcolor}";
            }
        }

        private void KMLOptions_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (DialogResult == DialogResult.OK)
            {
                Properties.Settings.Default.KMLDOCUMENTNAME = KmldocumentName;
                Properties.Settings.Default.LINETOGROUNDCOLOR = Linetogroundhtmlcolor;
                Properties.Settings.Default.LINETOGROUNDWIDTH = Linetogroundwidth;
                Properties.Settings.Default.ICONHEIGHTAGL = IconheightAGL;
                Properties.Settings.Default.Save();
            }
        }

        private void PickPlacemarkTextColor_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = UTILITIES.Fromhtmlcolor(Linetogroundhtmlcolor);
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                byte A = colorDialog1.Color.A, R = colorDialog1.Color.R, G = colorDialog1.Color.G, B = colorDialog1.Color.B;
                PlacemarkLablehtmlcolor = $"{A:x2}{R:x2}{G:x2}{B:x2}";
                label7.Text = $"#{PlacemarkLablehtmlcolor}";
            }
        }
    }
}
