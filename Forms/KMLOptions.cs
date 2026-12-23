using System.ComponentModel;
using System.Diagnostics;

namespace GotoImgLocation
{
    public partial class KMLOptions : Form
    {

        //private static Dictionary<OSMLAYERS, string> layernames = new Dictionary<OSMLAYERS, string>(){ {OSMLAYERS.none, "NONE"},{OSMLAYERS.M},{"Default/Standard"},{OSMLAYERS.Y,"CyclOSM"},{ OSMLAYERS.C, "Cyclemap" } };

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

            SetListItems(LB: Layers);
        }

        private void SetListItems(ListBox LB)
        {
            LAYERDATUM[] layersatums = CreateLayerDatums();
            LB.DataSource = layersatums;
            LB.DisplayMember = "NAME";
        }

        private LAYERDATUM[] CreateLayerDatums()
        {
            OSMLAYERS[] enumvalues = Enum.GetValues<OSMLAYERS>();
            List<LAYERDATUM> datums = new (enumvalues.Length);
            foreach (OSMLAYERS enumvalue in enumvalues)
            {
                string longname = enumvalue.Longname();
                LAYERDATUM datum = new LAYERDATUM(@enum:enumvalue);
                datums.Add(datum);
            }
            Debug.Assert( enumvalues.Length == datums.Count);
            return [.. datums];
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
                LAYERDATUM? selection = (LAYERDATUM?)Layers.SelectedItems[0]; 
                if(selection != null)
                    OSMLAYER = selection.ENUM;
                else
                    OSMLAYER = OSMLAYERS.M;//default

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

        private void ListView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Layers.SelectedItems.Count > 0)
            {
                LAYERDATUM? selection = (LAYERDATUM?)Layers.SelectedItems[0];
                if (selection != null)
                    layerselectionlbl.Text = $"Selected {selection.ENUM}";
            }
        }
    }

    internal class LAYERDATUM
    {
        public OSMLAYERS ENUM { get; }
        public string NAME { get; }
        public LAYERDATUM(OSMLAYERS @enum)//, string longname)
        {
            this.ENUM = @enum;
            this.NAME = @enum.Longname();
        }
    }
}
