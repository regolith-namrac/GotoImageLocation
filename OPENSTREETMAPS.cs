using MetadataExtractor;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GotoImgLocation
{
    public enum OSMLAYERS
    {
none,//        No suffix or
M,//Standard tile layer
Y,//CyclOSM - CyclOSM
C,//Cyclemap - Cycle Map
T,//Transport Map - Transport Map
P,//Tracestrack Topo - Tracestrack
//O,//ÖPNVKarte - ÖPNVKarte
H,//Humanitarian - Humanitarian
//N,// = Notes - Enables the Notes overlay (this is as an alternative to adding notes = yes in the URL)
//D,// = Data - Enables the Data layer overlay
    }

    /// <summary>
    /// http[s]://www.openstreetmap.org
    //[/node|way|relation/<number>[/history[#<version>]]]
    ///[&mlat=<latitude>&mlon=<longitude>]
    ///[#map=<zoom level>/<latitude>/<longitude>]
    ///[&bbox=<min longitude>,<min latitude>,<max longitude>,<max latitude>]
    ///[&layers=<layer code>]
    /// </summary>
    class OPENSTREETMAPS
    {
        private const string BASEURL = "https://www.openstreetmap.org/?map=";
        public OPENSTREETMAPS(GeoLocation? gpslocation)
        {
            //ZOOM = zoom;
            if (gpslocation != null)
            {
                LATITUDE = gpslocation.Value.Latitude;
                LONGITUDE = gpslocation.Value.Longitude;
                URL = CreateURL(includemarker:KMLOptions.OSMINCLUDEMARKER, zoom: KMLOptions.OSMZOOM, layer: OSMLAYERS.M);
            }
        }


        //http[s]://www.openstreetmap.org
        //[/node|way|relation/<number>[/history[#<version>]]]
        //[#map=<zoom level>/<latitude>/<longitude>]
        //[&mlat=<latitude>&mlon=<longitude>]
        //FRED not supporting the boundingbox feature[&bbox=<min longitude>,<min latitude>,<max longitude>,<max latitude>]
        //[&layers=<layer code>]

        private string CreateURL(bool includemarker=true, OSMLAYERS layer = OSMLAYERS.M, decimal zoom = 0)
        {
            string url = $"{BASEURL}{zoom}/{LATITUDE}/{LONGITUDE}";
            if(includemarker)
                url+= $"&mlat={LATITUDE}&mlon={LONGITUDE}";
            if (layer != OSMLAYERS.none)
            {
                url += $"&layers={layer}";
            }
            return url;
        }

        internal void Goto()
        {
            URL = CreateURL(KMLOptions.OSMINCLUDEMARKER, KMLOptions.OSMLAYER, KMLOptions.OSMZOOM);
            OpenUrl(URL);
        }
        public static void OpenUrl(string url)
        {
            try
            {
                Process.Start(url);
            }
            catch
            {
                // hack because of this: https://github.com/dotnet/corefx/issues/10361
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    url = url.Replace("&", "^&");
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    Process.Start("xdg-open", url);
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    Process.Start("open", url);
                }
                else
                {
                    throw;
                }
            }
        }
        //public int ZOOM { get; private set; }
        public double? LATITUDE { get; }
        public double? LONGITUDE { get; }
        public string URL { get; private set; } = "";
    }

}
