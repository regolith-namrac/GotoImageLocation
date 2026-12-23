using System.Globalization;
using System.Security.Cryptography.X509Certificates;

namespace GotoImgLocation.KML
{
    internal enum FLYTOMODES
    {
        /// <summary>
        /// an unbroken flight from point to point to point (and on). 
        /// An unbroken series of smooth FlyTos will begin and end at zero velocity, and will not slow at each point.
        /// </summary>
        smooth,
        /// <summary>
        /// FlyTos each begin and end at zero velocity
        /// </summary>
        bounce,
    }
    /// <summary>
    /// https://developers.google.com/kml/documentation/kmlreference#gx:tourprimitive
    /// base for:
    /// gx:AnimatedUpdate
    /// gx:FlyTo::KMLFLYTO
    /// gx:TourControl
    /// gx:SoundCue
    /// gx:Wait
    /// </summary>
    internal abstract class KML_TOURPRIMITIVE{}

    /// <summary>
    /// https://developers.google.com/kml/documentation/kmlreference#gx:flyto
    /// </summary>
    internal class KMLFLYTO: KML_TOURPRIMITIVE
    {
        /// <summary>
        /// the time it takes to fly to the defined point from the current point
        /// </summary>
        public double DURATION { get; private set; }
        public KMLLOOKAT LOOKAT { get; private set; }
        /// <summary>
        /// the method of flight
        /// </summary>
        public FLYTOMODES FLYTOMODE { get; private set; }
        public object? ID { get; private set; }
        public KMLFLYTO(double duration, KMLLOOKAT lookat, FLYTOMODES flytomode,object? id=null)
        {
            DURATION = duration;
            LOOKAT = lookat ?? throw new ArgumentNullException(nameof(lookat));
            FLYTOMODE = flytomode;
            ID = id;
        }


        public string ToKML(string tabs)
        {
            string lookat = LOOKAT.ToKML(tabs + "\t"); ;
            string kml = $@"
{tabs}<gx:FlyTo id=""{ID}"">
{tabs}    <gx:duration>{DURATION::F2}</gx:duration>         <!-- double -->
{tabs}    <gx:flyToMode>{FLYTOMODE}</gx:flyToMode>    <!-- smooth or bounce -->
{lookat}
{tabs}</gx:FlyTo>
";
            return kml;
        }

    }



    /// <summary>
    /// https://developers.google.com/kml/documentation/kmlreference#gx:tour
    /// </summary>
    internal class KML_TOUR
    {
        List<KML_TOURPRIMITIVE> playlist = new List<KML_TOURPRIMITIVE>(); 
        public object? ID { get; private set; }
        public object NAME { get; private set; } = "";
        public string DESCRIPTION { get; private set; } = "";
        public KML_TOUR(object name, string description, object? id=null)
        {
            ID = id;
            NAME = name ?? throw new ArgumentNullException(nameof(name));
            DESCRIPTION = description ?? throw new ArgumentNullException(nameof(description));
        }


        public string ToKML(string tabs)
        {
            string playlist = GetPlaylist();
            string kml = $@"
{tabs}<gx:Tour id=""{ID}"">
<name>{NAME}</name>
<description>{DESCRIPTION}</description>
<gx:Playlist>
<!-- any number of gx:TourPrimitive elements -->
{playlist}
</gx:Playlist>
</gx:Tour>
";
            return kml;
        }

        private string GetPlaylist()
        {
            throw new NotImplementedException();
        }
    }
    internal abstract class KMLANGLE
    {
        public abstract override string ToString();
    }
    internal class KMLANGLE90 : KMLANGLE//(float v)
    {
        internal KMLANGLE90(float v)
        {
            ANGLE = Range(v, min: 0, max: 90f);
        }
        public override string ToString()
        {
            return $"{ANGLE:N8}";
        }

        public float ANGLE { get; private set; }

        public static float Range(float v, float min = 0f, float max = 90f)
        {
            int vsign = Math.Sign(v);
            float constrained = Math.Abs(v);
            if (constrained < min)
                constrained = min;
            if (constrained > max)
                constrained = max;
            if (vsign < 0)
                constrained *= vsign;
            return constrained;
        }
    }


    /// <summary>
    /// a value ≥−180 and ≤180
    /// </summary>
    internal class KMLANGLE180 : KMLANGLE
    {
        public override string ToString()
        {
            return $"{ANGLE:N8}";
        }
        public double ANGLE { get; }

        public KMLANGLE180(double v)
        {
            ANGLE = Range(v, min: -180.0, max: 180.0);
        }
        public KMLANGLE180(float v)
        {
            ANGLE = KMLANGLE90.Range(v, -180f, 180f);
        }

        public static double Range(double v, double min, double max)
        {
            int vsign = Math.Sign(v);
            double constrained = Math.Abs(v);
            if (constrained < min)
                constrained = min;
            if (constrained > max)
                constrained = max;
            if (vsign < 0)
                constrained *= vsign;
            return constrained;
        }
    }

    /// <summary>
    /// https://developers.google.com/kml/documentation/kmlreference#groundoverlay:~:text=to%20ColorStyle-,%3Ccolor%3E,-Color%20and%20opacity
    /// The order of expression is aabbggrr
    /// </summary>
    internal class KMLCOLOR
    {
        public byte A { get; }
        public byte B { get; }
        public byte G { get; }
        public byte R { get; }
        internal KMLCOLOR(Color clr)
        {
            A = clr.A;
            B = clr.B;
            G = clr.G;
            R = clr.R;
        }

        public KMLCOLOR(string v)
        {
            //"7fff0000"
            if (v.Length >= 8)
                A = byte.Parse(v[..2], NumberStyles.HexNumber);
            B = byte.Parse(v[2..4], NumberStyles.HexNumber);
            G = byte.Parse(v[4..6], NumberStyles.HexNumber);
            R = byte.Parse(v[6..8], NumberStyles.HexNumber);
        }

        public override string ToString()
        {
            return $"{A:x02}{B:x2}{G:x2}{R:x2}";
        }
        public static implicit operator KMLCOLOR(Color clr)
        {
            return new KMLCOLOR(clr);
        }


    }
}