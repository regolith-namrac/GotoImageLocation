using MetadataExtractor.Formats.Exif;
using MetadataExtractor;
using System.Windows.Forms;
using System.Reflection.Metadata;

namespace GotoImgLocation
{
    enum GPSIMAGEFILESORTKINDS
    {
        DATE_TAKEN,
        NONE,
    }
    internal class GPSIMAGEFILE : IComparable<GPSIMAGEFILE>
    {
        public static GPSIMAGEFILESORTKINDS SORTBY = default;
        public DateTime? TAKEN { get; } = null;
        public string EXIFTITLE { get; set; } = Form1.UNTITLEDPHOTO;
        public string? SOURCEFILE { get; }
        public EXIF_ORIENTATIONS ORIENTATION { get; } = EXIF_ORIENTATIONS.Horizontal_normal;

        public readonly GeoLocation? GPSLOCATION = null;


        public GPSIMAGEFILE(string file)
        {
            if(file.EndsWithAny(".jpeg", ".jpg", ".png"))//FRED Hopefully those and only those that contain EXIF metadata
            {
                if (File.Exists(file))
                {
                    this.SOURCEFILE = file;
                    IEnumerable<MetadataExtractor.Directory> dirs = ImageMetadataReader.ReadMetadata(file);
                    if (dirs != null)
                    {
                        GpsDirectory? GPSdir = (GpsDirectory?)dirs.GettheNamedDir("GPS");
                        if (GPSdir != null)
                        {
                            if (GPSdir.TryGetGeoLocation(out GeoLocation gpslocation))
                            {
                                GPSLOCATION = gpslocation;
                                //HASGPS = true;
                            }
                        }
                        MetadataExtractor.Directory? IFDsection = dirs.GettheNamedDir("Exif SubIFD");
                        if (IFDsection != null)
                        {
                            if (IFDsection.TryGetDateTime(ExifDirectoryBase.TagDateTimeOriginal, out DateTime dt))
                            {
                                this.TAKEN = dt;
                            }
                        }

                        MetadataExtractor.Directory? IFD0 = dirs.GettheNamedDir("Exif IFD0");
                        if (IFD0 != null)
                        {
                            string? exifimagedescription = IFD0.GetDescription(ExifDirectoryBase.TagImageDescription);
                            if (!String.IsNullOrEmpty(exifimagedescription))
                                EXIFTITLE = exifimagedescription;

                            if(IFD0.TryGetUInt16(ExifDirectoryBase.TagOrientation, out ushort raworientation))
                                 ORIENTATION = (EXIF_ORIENTATIONS)raworientation;
                        }
                    }
                }
            }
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
        internal string TOKMLPlacemark(int id, int? squaredim=null, bool imgoverlay= false)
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
            string html= @$"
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

        internal string TOKMLGroundOverlay(object overlayid, KMLCOLOR? overlaycolor=null)
        {
            if (!GPSLOCATION.HasValue)
                return "";
            overlaycolor ??= new KMLCOLOR("80FF0000");//50%red
            string name = "";
            KMLANGLE90 north = new((float)GPSLOCATION.Value.Latitude + 15f), south = new((float)GPSLOCATION.Value.Latitude - 15f);
            KMLANGLE180 west = new(GPSLOCATION.Value.Longitude + 15), east = new(GPSLOCATION.Value.Longitude - 15), rotation = new(0.0);
            string kml = $@"
<GroundOverlay id=""{overlayid}"">
  <!-- inherited from Feature element -->
  <name>{name}</name>       
  <visibility>1</visibility>
  <open>0</open>            
  <atom:author>
    <atom:name>Regolith Namrac</atom:name>
    <atom:email>Regolith.Namrac@gmailcom</atom:email>
    <atom:uri>https://diegologic.net/author</atom:uri>
  <atom:author>         

  <!-- inherited from Overlay element -->
  <color>{overlaycolor}</color>                   <!-- kml:color -->
  <drawOrder>0</drawOrder>                  <!-- int -->
  <Icon>...</Icon>

  <!-- specific to GroundOverlay -->
  <altitude>0</altitude>                    <!-- double -->
  <altitudeMode>clampToGround</altitudeMode>
     <!-- kml:altitudeModeEnum: clampToGround or absolute -->
     <!-- or, substitute gx:altitudeMode: clampToSeaFloor or relativeToSeaFloor -->
  <LatLonBox>
    <north>{north}</north>          <! kml:angle90 -->
    <south>{south}</south>          <! kml:angle90 -->
    <east>{east}</east>             <! kml:angle180 -->
    <west>{west}</west>             <! kml:angle180 -->
    <rotation>{rotation}</rotation> <! kml:angle180 -->
  </LatLonBox>
</GroundOverlay>";
            return kml;
        }
    }
}