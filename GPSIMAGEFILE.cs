using MetadataExtractor.Formats.Exif;
using MetadataExtractor;

namespace GotoImgLocation
{
    internal class GPSIMAGEFILE : IComparable<GPSIMAGEFILE>
    {
        public DateTime? TAKEN { get; } = null;
        public string EXIFTITLE { get; set; } = Form1.UNTITLEDPHOTO;

        public readonly GeoLocation? GPSLOCATION = null;


        public GPSIMAGEFILE(string file)
        {
            if(file.EndsWithAny(".jpeg", ".jpg", ".png"))
            {
                if (File.Exists(file))
                {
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
                        }
                    }
                }
            }
        }

        public int CompareTo(GPSIMAGEFILE? other)
        {
            int ret = 0;
            if (other != null && TAKEN != null && other.TAKEN != null)
            {
#pragma warning disable CS8629 // Nullable value type may be null.
                ret = (int)(TAKEN?.CompareTo(other.TAKEN));
#pragma warning restore CS8629 // Nullable value type may be null.
            }
            return ret;
        }

#pragma warning disable IDE0060 // Remove unused parameter
        internal string TOKMLPlacemark(int id ,bool imgoverlay= false)
#pragma warning restore IDE0060 // Remove unused parameter
        {
            if (GPSLOCATION == null)
                return "";

            string kml = $@"
<Placemark id=""placemarknumber#{id}"">
		<name>{EXIFTITLE}</name>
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
    }
}