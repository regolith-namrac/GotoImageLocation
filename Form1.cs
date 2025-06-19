using System.Diagnostics;
using System.Runtime.InteropServices;

using MetadataExtractor;
using MetadataExtractor.Formats.Exif;

namespace GotoImgLocation
{
    public partial class Form1 : Form
    {
        private string? WorkingImagefile = @"C:\Users\geno\OneDrive\Desktop\Sandia mountains\20250531_113047.jpg";
        private MetadataExtractor.Directory? GPSdir4WorkingImagefile = null;
        public Form1()
        {
            InitializeComponent();
#if DEBUG
            ProcessImageFile(WorkingImagefile);
#endif
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            bool usablefiletype = false;
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            bool isaFile = e.Data.GetDataPresent(DataFormats.FileDrop);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            if (isaFile)
            {
                string[]? files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (files != null)
                {
                    foreach (string file in files)
                    {
                        var ext = Path.GetExtension(file);
                        usablefiletype = (ext == ".png" || ext == ".jpg");
                        if (false == usablefiletype)
                        {
                            Debug.WriteLine($"{file} is nether .jpg || .png");
                            break;
                        }
                    }
                }
            }
            if (usablefiletype)
                e.Effect = DragDropEffects.All;
        }

        private void Form1_DragDrop(object? sender=null, DragEventArgs? e=null)
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            string[]? files = e.Data?.GetData(DataFormats.FileDrop) as string[];
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            if (files != null && files.Length > 0)
            {
                e.Effect = DragDropEffects.All;
                this.WorkingImagefile = files[0];

                ProcessImageFile(this.WorkingImagefile);
            }
        }
        private void ProcessImageFile(string pathname)
        {
            IEnumerable<MetadataExtractor.Directory> dirs = ImageMetadataReader.ReadMetadata(pathname);
            this.GPSdir4WorkingImagefile = dirs.GettheNamedDir("GPS");
            if(GPSdir4WorkingImagefile != null)
            {
                string? latlon = GetLatLon(GPSdir4WorkingImagefile);
                LatLon.Text = latlon;
            };

            MetadataExtractor.Directory? IFDO = dirs.GettheNamedDir("Exif IFD0");
            if (IFDO != null)
            {
                int orientation;
                IFDO.TryGetInt32(ExifDirectoryBase.TagOrientation, out orientation);
                var Orientation = IFDO.GetDescriptionFor("Orientation");
                Image img = Bitmap.FromFile(pathname);
                img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                pictureBox1.Image = img;
            }
            else
                pictureBox1.ImageLocation = pathname;
        }

        private string? GetLatLon(MetadataExtractor.Directory? dir)
        {
            string? latlon = null;
            string LatRef = "", LonRef = "", AltRef="", Latitude = "", Longitude = "", Altitude=""; 
            if (dir?.Name == "GPS" && dir.TagCount>= 6)
            {
                List<Tag> Tags = new List<Tag>(dir.Tags);
                LatRef =  GetDescriptionFor(Tags, tagname: "GPS Latitude Ref");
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
        //private MetadataExtractor.Directory? GettheNamedDir(IEnumerable<MetadataExtractor.Directory> dirs, string target)
        //{
        //    MetadataExtractor.Directory? found = null;
        //    foreach (MetadataExtractor.Directory dir in dirs)
        //    {
        //        if (dir.Name == target)
        //        {
        //            found = dir;
        //            break;
        //        }
        //    }

        //    return found;
        //}
        //private MetadataExtractor.Directory? GettheNamedDir(string imagepathname, string target)
        //{
        //    MetadataExtractor.Directory? found = null;
        //    if (File.Exists(imagepathname))
        //    {
        //        IEnumerable<MetadataExtractor.Directory> dirs = ImageMetadataReader.ReadMetadata(imagepathname);
        //        foreach (MetadataExtractor.Directory dir in dirs)
        //        {
        //            if (dir.Name == target)
        //            {
        //                found = dir;
        //                break;
        //            }
        //        }
        //    }
        //    else
        //    {
        //    }
        //        return found;
        //}
    }
}
