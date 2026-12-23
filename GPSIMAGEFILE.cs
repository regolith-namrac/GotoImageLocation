using GotoImgLocation.KML;

using MetadataExtractor;
using MetadataExtractor.Formats.Exif;

using System.Diagnostics;

using File = System.IO.File;

namespace GotoImgLocation
{
    enum GPSIMAGEFILESORTKINDS
    {
        DATE_TAKEN,
        NONE,
    }
    /// <summary>
    ///  https://exiftool.org/TagNames/EXIF.html
    /// </summary>
    internal class GPSIMAGEFILE : IComparable<GPSIMAGEFILE>
    {
        public static GPSIMAGEFILESORTKINDS SORTBY = default;
        #region EXIF props
        public DateTime? TAKEN { get; } = null;
        public string EXIFTITLE { get; set; } = Form1.UNTITLEDPHOTO;
        public string? SOURCEFILE { get; }
        public IReadOnlyList<MetadataExtractor.Directory>? METADATA_DIRS { get; }
        public EXIF_ORIENTATIONS ORIENTATION { get; } = EXIF_ORIENTATIONS.Horizontal_normal;
        public uint? WIDTH { get; } = null;
        public uint? HEIGHT { get; } = null;
        public Image? IMG { get; }
        public string? SOFTWARE { get; private set; }
        public string? MAKE { get; }
        public string? MODEL { get; }

        public readonly GeoLocation? GPSLOCATION = null;
        #endregion EXIF props

        public static implicit operator Image?(GPSIMAGEFILE gpsimg)
        {
            if (gpsimg.IMG != null)
                return gpsimg.IMG;
            else if (gpsimg.SOURCEFILE != null)
                return Image.FromFile(gpsimg.SOURCEFILE);
            else
                return null;
        }
        private static readonly string[] EXIFCONTAINING_EXTENTIONS = [".jpeg", ".jpg", ".png"];
        public GPSIMAGEFILE(string file)
        {

            if (file.EndsWithAny(EXIFCONTAINING_EXTENTIONS))//FRED Hopefully those and only those that contain EXIF metadata
            {
                if (File.Exists(file))
                {
                    this.SOURCEFILE = file;
                    try
                    {
                        METADATA_DIRS=ImageMetadataReader.ReadMetadata(file);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    if (METADATA_DIRS != null)
                    {
                        GpsDirectory? GPSdir = (GpsDirectory?)METADATA_DIRS.GettheNamedDir("GPS");
                        if (GPSdir != null)
                        {
                            if (GPSdir.TryGetGeoLocation(out GeoLocation gpslocation))
                            {
                                GPSLOCATION=gpslocation;
                            }
                            else
                            {
                                if (ExifGpsReader.TryGetCoordinates(file, out double latitude, out double longitude))
                                {
                                    GPSLOCATION=new(latitude, longitude);
                                }
                            }
                        }
                        MetadataExtractor.Directory? IFDsection = METADATA_DIRS.GettheNamedDir("Exif SubIFD");
                        if (IFDsection != null)
                        {
                            if (IFDsection.TryGetDateTime(ExifDirectoryBase.TagDateTimeOriginal, out DateTime dt))
                            {
                                this.TAKEN = dt;
                            }
                        }

                        MetadataExtractor.Directory? IFD0 = METADATA_DIRS.GettheNamedDir("Exif IFD0");
                        if (IFD0 != null)
                        {
                            string? exifimagedescription = IFD0.GetDescription(ExifDirectoryBase.TagImageDescription);
                            if (!String.IsNullOrEmpty(exifimagedescription))
                                EXIFTITLE = exifimagedescription;

                            SOFTWARE = IFD0.GetDescription(ExifDirectoryBase.TagSoftware);
                            MAKE = IFD0.GetDescription(ExifDirectoryBase.TagMake);
                            MODEL = IFD0.GetDescription(ExifDirectoryBase.TagModel);

                            if (IFD0.TryGetUInt16(ExifDirectoryBase.TagOrientation, out ushort raworientation))
                                ORIENTATION = (EXIF_ORIENTATIONS)raworientation;

                            if (IFD0.TryGetUInt32(ExifDirectoryBase.TagImageWidth, out UInt32 rawwidth))
                                WIDTH = rawwidth;
                            if (IFD0.TryGetUInt32(ExifDirectoryBase.TagImageHeight, out UInt32 rawheight))
                                HEIGHT = rawheight;
                        }
                    }

                    IMG = RotateAsneeded(file, ORIENTATION);
                    WIDTH = (uint?)IMG.Width;
                    HEIGHT = (uint?)IMG.Height;
                }
            }
        }

        public static Image RotateAsneeded(string file, EXIF_ORIENTATIONS orientation)
        {
            Image img = Image.FromFile(@"C:\Users\geno\source\repos\GotoImgLocation\EXIF Orientations.png");
            if (File.Exists(file))
            {
                try
                {
                    img=Image.FromFile(file);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"trying to rotate the file \"{file}\" resulted in an error {ex.Message}");
                    return img;
                }

                if (orientation>EXIF_ORIENTATIONS.Horizontal_normal)
                {
                    img.RotateFlip(orientation);
                }
            }

            return img;
        }


#pragma warning disable CS8629 // Nullable value type may be null.
        public int CompareTo(GPSIMAGEFILE? other)
        {
            int ret = 0;
            if (SORTBY == GPSIMAGEFILESORTKINDS.DATE_TAKEN && other != null && TAKEN != null && other.TAKEN != null)
            {
                ret = (int)(TAKEN?.CompareTo(other.TAKEN));
            }
            return ret;
        }
#pragma warning restore CS8629 // Nullable value type may be null.

#pragma warning disable IDE0060 // Remove unused parameter
        internal string TOKMLPlacemark(int id, int? squaredim = null, bool imgoverlay = false)
        {
            if (GPSLOCATION == null)
                return "";
            string snippet = GetKMLSnippet();
            //string dims = ""; 
            //if(squaredim != null)
            //    dims = $"width=\"{squaredim}\" height=\"{squaredim}\"";
            string description = GetHTMLDescription(squaredim);

            string kml = $@"
<Placemark id=""placemarknumber#{id}"">
		<name>{EXIFTITLE}</name>
      <Snippet maxLines=""2"">{snippet}</Snippet>
      <description>{description}</description>
	    <styleUrl>#default0</styleUrl>
        <Point>
		<extrude>1</extrude>
		<altitudeMode>relativeToGround</altitudeMode>
            <coordinates>{GPSLOCATION.Value.Longitude},{GPSLOCATION.Value.Latitude}</coordinates>
		</Point>
		<atom:link rel='app' href='https://www.google.com/earth/about/versions/#earth-pro' title='Google Earth Pro 7.3.6.10201'></atom:link>
</Placemark>";
            return kml;
        }

        private string GetHTMLDescription(int? squaredim)
        {
            string line2 = "";
            string dims = "";
            if (squaredim != null)
            {
                dims = $"width=\"{squaredim}\" height=\"{squaredim}\"";
                line2 = $"< p > click image to toggle between native size and {squaredim}x{squaredim}</ p >";
            }
            string html = @$"
    <![CDATA[
      <p>This is the <b>photo</b>associated with this placemark.</p>
       {line2}
      <img src=""file:///{SOURCEFILE}"" alt=""the photo"" {dims} style=""imageorientation=from-image"" onclick=""ToggleSize(this,500)"">
      <script type=""text/javascript"">
        function ToggleSize(element, desireddimension)
        {{
            const actualWidth = element.naturalWidth;
            const actualHeight = element.naturalHeight;
            var existingeimension = element.style.width;
            if (existingeimension == """")
            {{
                existingeimension = desireddimension;
                window.alert(""Changing the image size to "" + existingeimension + ""X"" + existingeimension);
            }}
            else
            {{
                existingeimension = """";//whacks it
                window.alert(""Changing the image size back to "" + actualWidth + ""X"" + actualHeight);
            }}

            element.style.width = existingeimension;
            element.style.height = existingeimension;
            FitWindowtoElement(contentElement);
        }}
        function FitWindowtoElement(contentElement)
        {{
            var contentWidth = contentElement.offsetWidth;
            var contentHeight = contentElement.offsetHeight;
            var decorationWidth = window.outerWidth - window.innerWidth;
            var decorationHeight = window.outerHeight - window.innerHeight;
            window.resizeTo(contentWidth + decorationWidth, contentHeight + decorationHeight);
        }}
      </script >      
    ]]>";
            return html;

        }

        private string GetKMLSnippet()
        {
            string snippet = $"Source Image File = {SOURCEFILE}{Environment.NewLine}Title = {EXIFTITLE}{Environment.NewLine}GPS Location = {GPSLOCATION}{Environment.NewLine}EXIF Orientation = {ORIENTATION}{Environment.NewLine}";
            return snippet;
        }

        internal string TOKMLGroundOverlay(object overlayid, KMLCOLOR? overlaycolor = null)
        {
            if (!GPSLOCATION.HasValue)
                return "";
            string imgurl = $"file:///{SOURCEFILE}";
            overlaycolor ??= new KMLCOLOR("80FF0000");//50%red
            string name = this.EXIFTITLE;
            KMLANGLE90 north = new((float)GPSLOCATION.Value.Latitude + 5f), south = new((float)GPSLOCATION.Value.Latitude - 5f);
            KMLANGLE180 west = new(GPSLOCATION.Value.Longitude - 5), east = new(GPSLOCATION.Value.Longitude + 5), rotation = new(0.0);
            string kml = $@"
<GroundOverlay id=""{overlayid}"">
  <name>{name}</name>       
  <visibility>0</visibility>
  <open>0</open>            
  <!--<color>{overlaycolor}</color>-->
  <drawOrder>0</drawOrder>                  
  <Icon>
    <href>{imgurl}</href>
  </Icon>
  
  <altitude>0</altitude>                    
  <altitudeMode>clampToGround</altitudeMode>
  <LatLonBox>
    <north>{north}</north>          
    <south>{south}</south>          
    <east>{east}</east>             
    <west>{west}</west>             
    <rotation>{rotation}</rotation> 
  </LatLonBox> 
</GroundOverlay>";
            return kml;
        }

        internal string ToToolTipText()
        {
            string text = $"{WIDTH}px x{HEIGHT} px{Environment.NewLine}{Environment.NewLine}software: {SOFTWARE}{Environment.NewLine}Make: {MAKE}{Environment.NewLine}Model: {MODEL}";
            return text;
        }

        internal string? GetOpenstreetMapsURL(int zoom= 16)
        {
            string? url = null;
            if (GPSLOCATION.HasValue)
            {
                url = $"https://www.openstreetmap.org/#map={zoom}/{GPSLOCATION.Value.Latitude}/{GPSLOCATION.Value.Longitude}";
            }

            return url;
        }
    }
}