using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Policy;
using System.Text;
using System.Windows.Forms;

using MetadataExtractor;
using MetadataExtractor.Formats.Exif;

using Microsoft.VisualBasic.Devices;

using static System.Windows.Forms.LinkLabel;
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
        private const string KMLTEMPPATHNAME = "GotoPlacemark.kml";
        private double ImgLat { get; set; }
        private double ImgLon { get; set; }

        private static string[] urlcontainingdfs = new[]
        {
                DataFormats.Text,
                DataFormats.Html,//Fred could have the url of an image deep in the html, but theothers are the image url...
                DataFormats.OemText,
                DataFormats.Tiff,
                DataFormats.UnicodeText,
        };
        private string? WorkingImagefile = @"C:\Users\geno\OneDrive\Desktop\Sandia mountains\20250531_113047.jpg";
        private MetadataExtractor.Directory? GPSdir = null;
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

            //foreach (var df in urlcontainingdfs)
            //{
            //    string? data = e.Data.GetData(df, autoConvert:true)?.ToString();
            //    if(data!= null && !data.Contains("MemoryStream"))
            //    Debug.WriteLine($"DragDrp saw some {df} of {data}");
            //}

            bool usablefiletype = false;
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            bool isaFile = e.Data.GetDataPresent(DataFormats.FileDrop);
            bool isAnImageURL = e.Data.GetDataPresent(urlcontainingdfs);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            if (isaFile)
            {
                string[]? files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (files != null)
                {
                    foreach (string file in files)
                    {
                        var ext = Path.GetExtension(file); usablefiletype = (ext == ".png" || ext == ".jpg");
                        if (false == usablefiletype)
                        {
                            Debug.WriteLine($"{file} is nether .jpg || .png");
                            break;
                        }
                    }
                }
            }
            else if (isAnImageURL)
            {
                string? ImgURL = e.Data.GetData(DataFormats.Text)?.ToString();
                if (!String.IsNullOrEmpty(ImgURL))
                {
                    e.Effect = DragDropEffects.All;
                }
            }
            if (usablefiletype)
                e.Effect = DragDropEffects.All;
        }

        private void Form1_DragDrop(object? sender = null, DragEventArgs? e = null)
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            string[]? files = e.Data?.GetData(DataFormats.FileDrop) as string[];
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            bool isaFile = (files != null && files.Length > 0);
            bool isAnImageURL = e.Data.GetDataPresent(urlcontainingdfs);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            if (isaFile)
            {
                e.Effect = DragDropEffects.All;
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                this.WorkingImagefile = files[0];
#pragma warning restore CS8602 // Dereference of a possibly null reference.

                ProcessImageFile(this.WorkingImagefile);
            }
            else if (isAnImageURL)
            {
                this.Cursor = Cursors.WaitCursor;
                LatLon.Text = "";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                string? ImgURL = e.Data.GetData(DataFormats.Text).ToString();
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                if (!String.IsNullOrEmpty(ImgURL))
                {
                    e.Effect = DragDropEffects.All;
                    pictureBox1.Image = null;
                    pictureBox1.ImageLocation = ImgURL;
                    Clipboard.SetText(ImgURL);
                }
            }
            gotocameraLocationBTN.Enabled = !String.IsNullOrEmpty(LatLon.Text);
        }
        private void ProcessImageFile(string pathname)
        {
            LatLon.Text = "";
            IEnumerable <MetadataExtractor.Directory> dirs = ImageMetadataReader.ReadMetadata(pathname);
            //var Allofthem = dirs.GettheNamedDirs(new string[] { "All" });
            this.GPSdir = dirs.GettheNamedDir("GPS");
            if (GPSdir != null)
            {
                string? latlon = GetLatLon(GPSdir);
                LatLon.Text = latlon;
                string GMlink = GetGMLink((GpsDirectory)GPSdir);
                gotocameraLocationBTN.Tag = GMlink;
            }
            else
            {
                LatLon.Text = "Image has no GPS metadata (did it come from a FB post?)";
            }
            gotocameraLocationBTN.Enabled = !String.IsNullOrEmpty(LatLon.Text);
            MetadataExtractor.Directory? IFDO = dirs.GettheNamedDir("Exif IFD0");
            if (IFDO != null)
            {
                EXIF_ORIENTATIONS orientation = EXIF_ORIENTATIONS.Horizontal_normal;
                if (IFDO.TryGetUInt16(ExifDirectoryBase.TagOrientation, out ushort raworientation))
                    orientation = (EXIF_ORIENTATIONS)raworientation;
                //var Orientation = IFDO.GetDescriptionFor("Orientation");
                if (orientation > EXIF_ORIENTATIONS.Horizontal_normal)
                {
                    Image img = Bitmap.FromFile(pathname);
                    img.RotateFlip(orientation);
                    //switch (orientation)
                    //{
                    //    case EXIF_ORIENTATIONS.Rotate_90_CW://Right side, top (Rotate 90 CW)
                    //        img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    //        break;
                    //}

                    pictureBox1.Image = img;
                }
            }
            else
            {
                pictureBox1.ImageLocation = pathname;
            }

        }

        private string GetGMLink(GpsDirectory gps, GMLAYERS layer = GMLAYERS.transit, GMBasemaps basemap = GMBasemaps.satellite, int zoom = 15, bool streetview = false)
        {
            string link = string.Empty;
            string parameters = string.Empty;
            gps.TryGetGeoLocation(out GeoLocation geoLocation);
            ImgLat = geoLocation.Latitude;
            ImgLon = geoLocation.Longitude;
            if (!streetview)//https://developers.google.com/maps/documentation/urls/get-started#forming-the-map-url
            {
                //Forming the map URL
                parameters = $"&center={ImgLat}%20{ImgLon}&basemap={basemap}&zoom={zoom}&layer={layer}"; //&basemap=satellite&layer=transit
                link = $"https://www.google.com/maps/@?api=1&map_action=map{parameters}";
                Debug.WriteLine(link);
            }
            else
            {
                //Forming the Street View URL
                //https://www.google.com/maps/@?api=1&map_action=pano&parameters

            }
            return link;
        }

        private string? GetLatLon(MetadataExtractor.Directory? dir)
        {
            string? latlon = null;
            string LatRef = "", LonRef = "", AltRef = "", Latitude = "", Longitude = "", Altitude = "";
            if (dir?.Name == "GPS" && dir.TagCount >= 6)
            {
                List<Tag> Tags = new List<Tag>(dir.Tags);
                LatRef = GetDescriptionFor(Tags, tagname: "GPS Latitude Ref");
                Latitude = GetDescriptionFor(Tags, tagname: "GPS Latitude");
                LonRef = GetDescriptionFor(Tags, tagname: "GPS Longitude Ref");
                Longitude = GetDescriptionFor(Tags, tagname: "GPS Longitude");
                AltRef = GetDescriptionFor(Tags, tagname: "GPS Altitude Ref");
                AltRef = GetDescriptionFor(Tags, tagname: "GPS Altitude Ref");
                Altitude = GetDescriptionFor(Tags, tagname: "GPS Altitude");
            }
            latlon = $"{Latitude}{LatRef}, {Longitude}{LonRef}, {Altitude} {AltRef}";
            return latlon;
        }
        string GetDescriptionFor(List<Tag> tags, string tagname)
        {
            string description = $"Nothing found fortagname:'{tagname}";
            var tag = tags.Find(t => t.Name == tagname);
            if (tag != null)
            {
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                description = (string)tag.Description;
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
            }
            else
            {
            }
#pragma warning disable CS8603 // Possible null reference return.
            return description;
#pragma warning restore CS8603 // Possible null reference return.
        }

        private void pictureBox1_LoadCompleted(object sender, System.ComponentModel.AsyncCompletedEventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void gotocameraLocationBTN_Click(object sender, EventArgs e)
        {
            string kml = Properties.Resources.KMLFILETEMPLATE;// File.ReadAllText("klmlPlacemarktemplate.txt");      //
            kml = kml.Replace("{ImgLon}", ImgLon.ToString("G8")).Replace("{ImgLat}", ImgLat.ToString("G8"));
            File.WriteAllText(KMLTEMPPATHNAME, kml);
            Process.Start(KMLTEMPPATHNAME);
        }
     }

}

