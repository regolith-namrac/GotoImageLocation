using GotoImgLocation.KML;

using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Text;

using Directory = System.IO.Directory;
using File = System.IO.File;
using Image = System.Drawing.Image;
/// <summary>
/// https://exiftool.org/TagNames/EXIF.html#:~:text=0x0112,Orientation
/// the names give the action needed to restore the image to the 'correct' orientation
/// </summary>
namespace GotoImgLocation
{
    enum GMBasemaps
    {
        roadmap,//
        satellite,
        terrain,
    }
    enum GMLAYERS
    {
        none,
        transit,
        traffic,
        bicycling,
    }
    public partial class Form1 : Form
    {
        //string openstreetmap = $"https://www.openstreetmap.org/search?query=38.909833%20N%2C%201.438667%20E#map=13/38.90994/1.43878";
        //https://www.openstreetmap.org/#map={zoom}/{latitude}/{longitude}
        private static readonly HttpClient m_client = new();
        private static readonly string m_tempFolder = Path.GetTempPath();

        private const string KMLTEMPPATHNAME = "GotoPlacemark.kml";
        public const string UNTITLEDPHOTO = "Untitled Photo";
        private const string DATETAKENFORMMATTER = "Taken: {0}";

        private double ImgLat { get; set; }
        private double ImgLon { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public double? Cameraheading { get; private set; } = null;

        private static readonly string[] urlcontainingdfs =
        [
                DataFormats.Text,
               // DataFormats.Html,//Fred could have the url of an image deep in the html, but theothers are the image url...
                DataFormats.OemText,
                DataFormats.Tiff,
                DataFormats.UnicodeText,
        ];
        private string? WorkingImagefile = @"C:\Users\geno\Downloads\Sampl GPSimage.jpg";
        //private MetadataExtractor.Directory? GPSdir = null;
#pragma warning disable IDE0044 // Add readonly modifier
        private COMPASSNEEDLE? CompassNeedle = null;
        #region vars used in KML generation
        private readonly string kmldocumentName = KMLOptions.KmldocumentName;
        private readonly string GEEXE = @"C:\Program Files\Google\Google Earth Pro\client\googleearth.exe";
        private string linetogroundhtmlcolor = KMLOptions.Linetogroundhtmlcolor;
        private string Placemarklablehtmlcolor = KMLOptions.PlacemarkLablehtmlcolor;
        private decimal linetogroundwidth = KMLOptions.Linetogroundwidth;
        private decimal iconheightAGL = KMLOptions.IconheightAGL;
        private string PhotoTitle = UNTITLEDPHOTO;
#pragma warning restore IDE0044 // Add readonly modifier
        private uint? ImageWidth = null;
        private uint? ImageHeight = null;
        private OPENSTREETMAPS? OSM = null;
        private GPSIMAGEFILE? IMGFILE= null;

        //#pragma warning disable IDE0044 // Add readonly modifier
        //        private string? EXIFFIELD_Make = null, EXIFFIELD_MODEL = null, EXIFFIELD_software = null;
        //#pragma warning restore IDE0044 // Add readonly modifier
        #endregion vars used in KML generation


        public Form1()
        {
            InitializeComponent();
#if DEBUG
            ProcessImageFile(WorkingImagefile);
#endif
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data == null)
                return;

            //string[] dfs = 
            //new string[]
            //{
            //    DataFormats.Text,
            //    DataFormats.Serializable,
            //    DataFormats.StringFormat,
            //    DataFormats.CommaSeparatedValue,
            //    DataFormats.Rtf,
            //    DataFormats.Html,
            //    DataFormats.Locale,
            //    DataFormats.FileDrop,
            //    DataFormats.WaveAudio,
            //    DataFormats.Riff,
            //    DataFormats.PenData,
            //    DataFormats.OemText,
            //    DataFormats.Tiff,
            //    DataFormats.Dif,
            //    DataFormats.SymbolicLink,
            //    DataFormats.MetafilePict,
            //    DataFormats.EnhancedMetafile,
            //    DataFormats.Bitmap,
            //    DataFormats.Dib,
            //    DataFormats.UnicodeText,
            //    DataFormats.Palette,
            //}; 
            //foreach (var df in dfs)
            //{
            //    string? data = e.Data.GetData(df, autoConvert: true)?.ToString();
            //    if (data != null)// && !data.Contains("MemoryStream"))
            //        Debug.WriteLine($"DragDrp saw some {df} of {data}");
            //}

            bool usablefiletype = false;
            bool isaFile = e.Data.GetDataPresent(DataFormats.FileDrop);
            bool isWebPageImage = e.Data.GetDataPresent(DataFormats.Html);
            if (isaFile)
            {
                if (e.Data.GetData(DataFormats.FileDrop) is string[] files)
                {
                    foreach (string file in files)
                    {
                        string ext = Path.GetExtension(file);
                        usablefiletype = (ext == ".png" || ext == ".jpg" || ext == ".webp");
                        if (false == usablefiletype)
                        {
                            Debug.WriteLine($"{file} is nether .jpg || .png");
                            break;
                        }
                    }
                }
            }
            else if (isWebPageImage)
            {
                string? html = e.Data.GetData(DataFormats.Html)?.ToString();
                if (html != null)
                {
                    (string ImgURL, _) = ParseHTML(html);
                    if (!String.IsNullOrEmpty(ImgURL))
                    {
                        e.Effect = DragDropEffects.All;
                    }
                }
            }
            if (usablefiletype)
                e.Effect = DragDropEffects.All;
        }

        private static (string ImgURL, string ImgDescription) ParseHTML(string html)
        {
            string ImgURL = UTILITIES.GetImgUrl(html);
            string ImgDescription = UTILITIES.GetDescriptionFor(html);

            return (ImgURL, ImgDescription);
        }

        private void Form1_DragDrop(object? sender = null, DragEventArgs? e = null)
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            string[]? files = e.Data?.GetData(DataFormats.FileDrop) as string[];
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            bool isaFile = (files != null && files.Length > 0);
            bool isAnImageURL = e.Data.GetDataPresent(urlcontainingdfs);
            bool isbase64imgURL = isAnImageURL && IsBase64ImgURL(e.Data.GetData(DataFormats.Text).ToString());
            if (isbase64imgURL)
                isAnImageURL = false;
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            if (isaFile)
            {
                e.Effect = DragDropEffects.All;
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                this.WorkingImagefile = files[0];
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                //if (Path.GetExtension(WorkingImagefile) == ".webp")
                //{
                //    using (WebP webp = new WebP())
                //    {
                //        var testwebp = webp.Load(WorkingImagefile);
                //        var saveas = Path.ChangeExtension(WorkingImagefile, ".bmp");
                //        testwebp.Save(saveas, ImageFormat.Bmp);
                //        return;
                //    }
                //}
                ProcessImageFile(this.WorkingImagefile);
            }
            else if (isAnImageURL)
            {
                this.Cursor = Cursors.WaitCursor;
                LatLon.Text = "";
                string? ImgURL = e?.Data?.GetData(DataFormats.Text)?.ToString();
                if (Path.GetExtension(ImgURL) == ".webp")
                {
#if DEBUG                    
                    throw new Exception("Image format .webp not supported");
#else
                    return;
#endif
                    //using (WebP webp = new WebP())
                    //{
                    //    var testwebp = webp.Load(ImgURL);
                    //}
                }
                if (!String.IsNullOrEmpty(ImgURL) && e != null)
                {
                    e.Effect = DragDropEffects.All;
                    pictureBox1.Image = null;
                    pictureBox1.LoadAsync(ImgURL);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                    string thisfunctionname = System.Reflection.MethodBase.GetCurrentMethod().Name;
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                    Debug.WriteLine($"{thisfunctionname} is waiting for Pictuebox1 to finish loading {ImgURL}");
                }
            }
            else if (isbase64imgURL)
            {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                string? theb64url = e.Data.GetData(DataFormats.Text).ToString();
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                BASE64IMAGE IMG = new(theb64url);
                Image decodedbase64 = IMG.ToImg();
                this.WorkingImagefile = UTILITIES.GetTempFileName(desiredextension: ".jpeg");
                decodedbase64.Save(this.WorkingImagefile);
                //pictureBox1.Image = decodedbase64;
                ProcessImageFile(WorkingImagefile);
            }
            //gotocameraLocationBTN.Enabled = !String.IsNullOrEmpty(LatLon.Text);
        }

        private static bool IsBase64ImgURL(string? v)
        {
            bool isbase64url = false;
            if (!String.IsNullOrEmpty(v))
            {
                string domain = v.LeftOf(',');
                //data: image / jpeg; base64
                if (domain.StartsWith("data:image/") && domain.EndsWith("base64"))
                    isbase64url = true;
            }
            return isbase64url;
        }

        private void ProcessImageFile(string pathname)
        {
            toolTip1.SetToolTip(pictureBox1, "");
            PhotoTitle = UNTITLEDPHOTO;
            this.ImageWidth = this.ImageHeight = null;
            String? prefix = "ImageURL: ";
            if (ImgURL.Tag != null)
                prefix = ImgURL.Tag?.ToString();
            ImgURL.Text = $"{prefix} {pathname}";

            gotocameraLocationBTN.Enabled = false;
            takenLBL.Text = LatLon.Text = "";
            IMGFILE = new(pathname);
            pictureBox1.Image = IMGFILE;
            //if (IMGFILE.WIDTH.HasValue)
                ImageWidth = IMGFILE.WIDTH;
            ImageHeight = IMGFILE.HEIGHT;
            if (IMGFILE.GPSLOCATION.HasValue)
            {
                ImgLon = IMGFILE.GPSLOCATION.Value.Longitude;
                ImgLat = IMGFILE.GPSLOCATION.Value.Latitude;
                LatLon.Text = $"{ImgLat},{ImgLon}"; 
                gotocameraLocationBTN.Enabled = true;
                this.OSM = new OPENSTREETMAPS(IMGFILE.GPSLOCATION);
            }
            else
            {
                LatLon.Text = "Image has no GPS metadata (did it come from a SocialMedia post?)";
            }

            //string? formater = takenLBL.Tag == null ? DATETAKENFORMMATTER : takenLBL.Tag.ToString();
            if (IMGFILE.TAKEN.HasValue)
            {
                string datetaken = IMGFILE.TAKEN.Value.ToString();
                takenLBL.Text = string.Format(DATETAKENFORMMATTER, datetaken);
            }
            else
            {
                takenLBL.Text = string.Format(DATETAKENFORMMATTER, "not available");
            }

            string tooltiptext = IMGFILE.ToToolTipText();
            toolTip1.SetToolTip(pictureBox1, tooltiptext);
        }

        private void PictureBox1_LoadCompleted(object sender, System.ComponentModel.AsyncCompletedEventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                this.Cursor = Cursors.Default;
                string tempimagefile = "tempimage.jpg";
                pictureBox1.Image?.Save(tempimagefile, ImageFormat.Jpeg);
                ProcessImageFile(tempimagefile);
            }
        }

        private void GotoCameraLocationBTN_Click(object? sender = null, EventArgs? e = null)
        {
            string kml = Insertallvariables(PhotoTitle, PhotoTitle, linetogroundhtmlcolor, Placemarklablehtmlcolor, linetogroundwidth, iconheightAGL, ImgLon, ImgLat);
            kml = kml.Replace("{ImgLon}", ImgLon.ToString("G8")).Replace("{ImgLat}", ImgLat.ToString("G8"));
            System.IO.File.WriteAllText(KMLTEMPPATHNAME, kml);
            Process.Start(GEEXE, Path.GetFullPath(KMLTEMPPATHNAME));
        }

        private static string Insertallvariables(string kmldocumentName, string PhotoTitle, string linetogroundhtmlcolor, string lablehtmlcolor, decimal linetogroundwidth, decimal iconheightAGL, double imglon, double imglat)
        {
            //KML uses aabbggrr not windowsstyle aarrggbb!!
            linetogroundhtmlcolor = linetogroundhtmlcolor.ToKMLcolor();
            lablehtmlcolor = lablehtmlcolor.ToKMLcolor();
            string tempplate = $@"<?xml version='1.0' encoding='UTF-8'?>
<kml xmlns='http://www.opengis.net/kml/2.2' xmlns:gx='http://www.google.com/kml/ext/2.2' xmlns:kml='http://www.opengis.net/kml/2.2' xmlns:atom='http://www.w3.org/2005/Atom'>
<Document>
	<name>{kmldocumentName}</name>
	<open>1</open>
	<atom:link rel=""app"" href=""https://www.google.com/earth/about/versions/#earth-pro"" title=""Google Earth Pro 7.3.6.10201""></atom:link>
	<Style id='default'>
		<LabelStyle>
			<color>{lablehtmlcolor}</color>
		</LabelStyle>
		<LineStyle>
			<color>{linetogroundhtmlcolor}</color>
			<width>{linetogroundwidth}</width>
		</LineStyle>
	</Style>
	<StyleMap id='default0'>
		<Pair>
			<key>normal</key>
			<styleUrl>#default</styleUrl>
		</Pair>
		<Pair>
			<key>highlight</key>
			<styleUrl>#hl</styleUrl>
		</Pair>
	</StyleMap>
	<Style id='hl'>
		<IconStyle>
			<scale>1.2</scale>
		</IconStyle>
		<LabelStyle>
			<color>{lablehtmlcolor}</color>
		</LabelStyle>
		<LineStyle>
			<color>{linetogroundhtmlcolor}</color>
			<width>{linetogroundwidth}</width>
		</LineStyle>
	</Style>
	<Placemark>
		<name>{PhotoTitle}</name>
	    <styleUrl>#default0</styleUrl>
        <Point>
		<extrude>1</extrude>
		<altitudeMode>relativeToGround</altitudeMode>
            <coordinates>{imglon},{imglat},{iconheightAGL}</coordinates>
		</Point>
		<atom:link rel='app' href='https://www.google.com/earth/about/versions/#earth-pro' title='Google Earth Pro 7.3.6.10201'></atom:link>
	</Placemark>
</Document>
</kml>
";

            return tempplate;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (Cameraheading.HasValue)
            {
                this.CompassNeedle?.Paint(g: e.Graphics, heading: Cameraheading.Value, color: Color.Red);
            }
        }


        private void CustomizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KMLOptions test = new(kmldocumentName, linetogroundhtmlcolor, Placemarklablehtmlcolor, linetogroundwidth, iconheightAGL);
            if(test.ShowDialog() == DialogResult.OK)
            {
            }
        }

        private void OpenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog fod = new()
            {
                RestoreDirectory = false,
                Filter = "Image Files(*.BMP;*.JPG;*.TIFF)|*.BMP;*.JPG;*.tif|All files (*.*)|*.*",
                FilterIndex = 1
            };
            if (fod.ShowDialog() == DialogResult.OK)
            {
                ProcessImageFile(fod.FileName);
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5 && !String.IsNullOrEmpty(WorkingImagefile))
                ProcessImageFile(WorkingImagefile);
        }

        private void CreateTourFromImagesToolStripMenuItem_Click(object? sender = null, EventArgs? e = null)
        {
            string imagefolder = "";
#if DEBUG
            imagefolder = @"C:\Users\geno\OneDrive\Pictures\Camera imports\2025-07-11";
#endif
            if (String.IsNullOrEmpty(imagefolder))
            {
                FolderBrowserDialog dlg = new()
                {
                    Description = "Select the directory with the GPSMetaData containing imagefile to use for a Google Earth Tour."
                };
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    imagefolder = dlg.SelectedPath;
                }
            }
            List<GPSIMAGEFILE> gpsimages = GetQualifyingImages(imagefolder);
            SortImageFiles(gpsimages);
            List<string> PMs = CreatePlacemarks(gpsimages);
        }

        private static List<string> CreatePlacemarks(List<GPSIMAGEFILE> gpsimages)
        {
            List<string> PMs = new(gpsimages.Count);
            int pmid = 0;
            foreach (GPSIMAGEFILE gpsimage in gpsimages)
            {
                PMs.Add(gpsimage.TOKMLPlacemark(++pmid, squaredim: null, imgoverlay: false));
            }

            return PMs;
        }

        /// <summary>
        /// sorts by the datetaked
        /// </summary>
        /// <param name="gpsimages"></param>
        /// <exception cref="NotImplementedException"></exception>
        private static void SortImageFiles(List<GPSIMAGEFILE> gpsimages)
        {
            gpsimages.Sort();// (left,  right) => left.TAKEN?.CompareTo(right.TAKEN));
        }

        private static List<GPSIMAGEFILE> GetQualifyingImages(string sourceDirectory)
        {
            List<GPSIMAGEFILE> qaulifieds = [];
            IEnumerable<string> files = Directory.EnumerateFiles(sourceDirectory, "*.*");
            foreach (string file in files)
            {
                GPSIMAGEFILE imagefile = new(file);
                if (imagefile.GPSLOCATION != null)
                    qaulifieds.Add(imagefile);
                //else
                //{
                //    Debug.WriteLine($"{file} does not contain GPSdata!!");
                //}
            }

            return qaulifieds;
        }

        private void CreateAGoogleEarthFolderFromLocalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string imagefolder = "";
#if DEBUG
            imagefolder = @"C:\Users\geno\OneDrive\Pictures\Camera imports\2025-07-11";
#endif
            if (String.IsNullOrEmpty(imagefolder))
            {
                FolderBrowserDialog dlg = new()
                {
                    Description = "Select the directory with the GPSMetaData containing imagefile to use for a Google Earth Tour."
                };
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    imagefolder = dlg.SelectedPath;
                }
            }
            List<GPSIMAGEFILE> gpsimages = GetQualifyingImages(imagefolder);
            GPSIMAGEFILE.SORTBY = GPSIMAGEFILESORTKINDS.DATE_TAKEN;
            SortImageFiles(gpsimages);

            string folder = CreatePlacemarksFolder(gpsimages, folderid: imagefolder.GetLeafFolderName(), foldername: null);
            string kml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<kml xmlns='http://www.opengis.net/kml/2.2' xmlns:gx='http://www.google.com/kml/ext/2.2' xmlns:kml='http://www.opengis.net/kml/2.2' xmlns:atom='http://www.w3.org/2005/Atom'>
{folder}
</kml>";
            string kmlfile = Path.Combine(imagefolder, "KMLFolder.kml");
            File.WriteAllText(kmlfile, kml);
            Thread.Sleep(10_000);
            Process.Start(GEEXE, kmlfile);
        }

        private static string CreatePlacemarksFolder(List<GPSIMAGEFILE> gpsimages, object folderid, object? foldername = null)
        {
            foldername ??= folderid;

            List<string> PMs = CreatePlacemarks(gpsimages);
            string features = string.Join(Environment.NewLine, PMs);
            string folder =
$@"<Folder id=""{folderid}"">
  <name>{foldername}</name> 
  <visibility>1</visibility>
  <open>1</open>            
 <!-- <atom:author>Regolith.Namrac@gmail.com</atom:author>
  <atom:link href="" ""/> >
  <address>...</address>  
  <xal:AddressDetails>...</xal:AddressDetails> 
  <phoneNumber>...</phoneNumber>        
  <Snippet maxLines=""2"">...</Snippet> 
  <description>...</description>        
  <AbstractView>...</AbstractView>      
  <TimePrimitive>...</TimePrimitive>
  <styleUrl>...</styleUrl>              
  <StyleSelector>...</StyleSelector>
  <Region>...</Region>
  <Metadata>...</Metadata>              
  <ExtendedData>...</ExtendedData>   -->

  {features}
</Folder>
";
            return folder;
        }

        private void CreateKLFolderOfGroundOverlaysFromImagesInFolderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string imagefolder = "";
#if DEBUG
            imagefolder = @"C:\Users\geno\OneDrive\Pictures\Camera imports\2025-07-11";
#endif
            if (String.IsNullOrEmpty(imagefolder))
            {
                FolderBrowserDialog dlg = new()
                {
                    Description = "Select the directory with the GPSMetaData containing imagefile to use for a Google Earth Tour."
                };
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    imagefolder = dlg.SelectedPath;
                }
            }
            List<GPSIMAGEFILE> gpsimages = GetQualifyingImages(imagefolder);
            GPSIMAGEFILE.SORTBY = GPSIMAGEFILESORTKINDS.NONE;
            SortImageFiles(gpsimages);

            string folder = CreateOverlaysFolder(gpsimages, folderid: $"GroundOverlays from({imagefolder.GetLeafFolderName()})", foldername: null);
            string kml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<kml xmlns='http://www.opengis.net/kml/2.2' xmlns:gx='http://www.google.com/kml/ext/2.2' xmlns:kml='http://www.opengis.net/kml/2.2' xmlns:atom='http://www.w3.org/2005/Atom'>
{folder}
</kml>";
            string kmlfile = Path.Combine(imagefolder, "KMLFolder.kml");
            File.WriteAllText(kmlfile, kml);
            Thread.Sleep(10_000);
            Process.Start(GEEXE, kmlfile);
        }

        private static string CreateOverlaysFolder(List<GPSIMAGEFILE> gpsimages, string folderid, object? foldername)
        {
            foldername ??= folderid;
            string overlays = "";
            for (int i = 0; i < gpsimages.Count; i++)
            {
                overlays += gpsimages[i].TOKMLGroundOverlay($"overlay#{i}", new KMLCOLOR("d1ffffff"));
            }

            string folder = $@"
<Folder id=""{folderid}"">
  <!-- inherited from Feature element -->
  <name>{foldername}</name>                      <!-- string -->
  <visibility>1</visibility>            <!-- boolean -->
  <open>1</open>                        <!-- boolean -->
  <!-- specific to Folder -->
  {overlays}
</Folder>";
            return folder;
        }

        private void ViewInGoogleEarthToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GotoCameraLocationBTN_Click();
        }

        private void ViewInOpenStreetMapsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OSM?.Goto();
        }

        private void ToolsToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            viewInOpenStreetMapsToolStripMenuItem.Enabled = OSM != null;
            viewInGoogleEarthToolStripMenuItem.Enabled = (IMGFILE != null && IMGFILE.GPSLOCATION != null);
        }
    }


public static class ExifGpsReader
    {
        private const int TagGpsLatitudeRef = 0x0001;
        private const int TagGpsLatitude = 0x0002;
        private const int TagGpsLongitudeRef = 0x0003;
        private const int TagGpsLongitude = 0x0004;

        public static bool TryGetCoordinates(
            string filePath,
            out double latitude,
            out double longitude)
        {
            latitude=0;
            longitude=0;
            if (File.Exists(filePath))
            {
                using Image image = Image.FromFile(filePath);
                PropertyItem[] items = image.PropertyItems;

                PropertyItem? latRefItem = items.FirstOrDefault(p => p.Id==TagGpsLatitudeRef);
                PropertyItem? latItem = items.FirstOrDefault(p => p.Id==TagGpsLatitude);
                PropertyItem? lonRefItem = items.FirstOrDefault(p => p.Id==TagGpsLongitudeRef);
                PropertyItem? lonItem = items.FirstOrDefault(p => p.Id==TagGpsLongitude);

                if (latRefItem?.Value is null||latItem?.Value is null||
                    lonRefItem?.Value is null||lonItem?.Value is null)
                {
                    return false;
                }

                string latRef = Encoding.ASCII.GetString(latRefItem.Value).Trim('\0', ' ');
                string lonRef = Encoding.ASCII.GetString(lonRefItem.Value).Trim('\0', ' ');

                if (!TryDecodeDms(latItem.Value, latRef, "S", out latitude)||
                    !TryDecodeDms(lonItem.Value, lonRef, "W", out longitude))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool TryDecodeDms(
            byte[] bytes,
            string hemisphere,
            string negativeSign,
            out double decimalDegrees)
        {
            decimalDegrees=0;
            if (bytes.Length<24)
                return false;

            double degrees = ReadRational(bytes, 0);
            double minutes = ReadRational(bytes, 8);
            double seconds = ReadRational(bytes, 16);

            if (double.IsNaN(degrees)||double.IsNaN(minutes)||double.IsNaN(seconds))
                return false;

            double value = degrees+(minutes/60.0)+(seconds/3600.0);
            if (string.Equals(hemisphere, negativeSign, StringComparison.OrdinalIgnoreCase))
                value=-value;

            decimalDegrees=value;
            return true;
        }

        private static double ReadRational(byte[] bytes, int offset)
        {
            uint numerator = BitConverter.ToUInt32(bytes, offset);
            uint denominator = BitConverter.ToUInt32(bytes, offset+4);
            return denominator==0 ? double.NaN : (double)numerator/denominator;
        }
    }

}

