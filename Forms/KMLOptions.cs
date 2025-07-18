using System.ComponentModel;
using System.Diagnostics;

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
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public static decimal OSMZOOM { get; private set; } = 16;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public static bool OSMINCLUDEMARKER { get; private set; } = true;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public static OSMLAYERS OSMLAYER { get; private set; } = OSMLAYERS.M;//standard/default layer

        public KMLOptions()
        {
            InitializeComponent();
            SetListItems(LV: Layers);
        }

        private void SetListItems(ListView LV)
        {
            imageList1.Images.Add(Properties.Resources.NOLAYER);          //OSMLAYERS.none
            imageList1.Images.Add(Properties.Resources.defaultlayer);     //OSMLAYERS.M
            imageList1.Images.Add(Properties.Resources.CyclOSM);          //OSMLAYERS.Y
            imageList1.Images.Add(Properties.Resources.Cyclemap);         //OSMLAYERS.C
            imageList1.Images.Add(Properties.Resources.Transport_Map);    //OSMLAYERS.T
            imageList1.Images.Add(Properties.Resources.Tracestrack_Topo); //OSMLAYERS.P
            imageList1.Images.Add(Properties.Resources.Humanitarian);     //OSMLAYERS.H
            
            LV.LargeImageList = imageList1;
            LV.Items.Clear();
            ListViewItem[] listitems = new ListViewItem[]
            {
                new ListViewItem("", 0),
                new ListViewItem(OSMLAYERS.M.ToString(), 1),
                new ListViewItem(OSMLAYERS.Y.ToString(), 2),
                new ListViewItem(OSMLAYERS.C.ToString(), 3),
                new ListViewItem(OSMLAYERS.T.ToString(), 4),
                new ListViewItem(OSMLAYERS.P.ToString(), 5),
                new ListViewItem(OSMLAYERS.H.ToString(), 6),
            };
            LV.Items.AddRange(listitems);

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
            zoomlevelUD.Value = OSMZOOM;
            Includemarker.Checked = OSMINCLUDEMARKER;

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
                OSMZOOM = zoomlevelUD.Value;
                OSMINCLUDEMARKER = Includemarker.Checked;
                OSMLAYER = (OSMLAYERS)Layers.SelectedItems[0].Index;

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

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Layers.SelectedItems.Count > 0)
            {
                OSMLAYERS layer = (OSMLAYERS)Layers.SelectedItems[0].Index;
                layerselectionlbl.Text = $"{layer}@{Layers.SelectedItems[0].Index}";
            }
        }
    }
}
