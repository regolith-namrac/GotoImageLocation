
using MetadataExtractor;

namespace GotoImgLocation
{
    internal static class UTILITIES
    {
        public static string GetTempFileName(string desiredextension)
        {
            string tempfile = Path.GetTempFileName();
            tempfile = Path.ChangeExtension(tempfile, desiredextension);

            return tempfile;
        }

        internal static string GetDescriptionFor(string html)
        {
            // <img height="513" width="720" alt="May be an image of 4 people, the Oval Office and text" class="x15mokao x1ga7v0g x16uus16 xbiv7yw x1ey2m1c xtijo5x x5yr21d x10l6tqk x1o0tod x13vifvy xh8yej3 xl1xv1r" referrerpolicy="origin-when-cross-origin" src="https://scontent-phx1-1.xx.fbcdn.net/v/t39.30808-6/510481814_2139695933169475_3934402068525085210_n.jpg?stp=dst-jpg_s720x720_tt6&amp;_nc_cat=104&amp;ccb=1-7&amp;_nc_sid=127cfc&amp;_nc_ohc=LP0-E9QMuDMQ7kNvwHDJ95Z&amp;_nc_oc=AdlhCypvNmXyCTAw4jX0IuoSZ0anArlUlR_EP9DcpmRwhc3S0EpbEuxO1u_EHOHkPXM&amp;_nc_zt=23&amp;_nc_ht=scontent-phx1-1.xx&amp;_nc_gid=yjqFe6NaV5OlGdLFhE8v4w&amp;oh=00_AfNF3tiVTQgWlU-YSBznFwG0lGDo_uQd7AdTsT7PcYYKQQ&amp;oe=685DCFF1">
            string imgtag = GetInnerHTML(html, tag: "img", unbreak: true);
            string alt = GetAttribute(imgtag, "alt", dequote: true);

            return alt;
        }

        internal static string GetImgUrl(string html)
        {
            // <img height="513" width="720" alt="May be an image of 4 people, the Oval Office and text" class="x15mokao x1ga7v0g x16uus16 xbiv7yw x1ey2m1c xtijo5x x5yr21d x10l6tqk x1o0tod x13vifvy xh8yej3 xl1xv1r" referrerpolicy="origin-when-cross-origin" src="https://scontent-phx1-1.xx.fbcdn.net/v/t39.30808-6/510481814_2139695933169475_3934402068525085210_n.jpg?stp=dst-jpg_s720x720_tt6&amp;_nc_cat=104&amp;ccb=1-7&amp;_nc_sid=127cfc&amp;_nc_ohc=LP0-E9QMuDMQ7kNvwHDJ95Z&amp;_nc_oc=AdlhCypvNmXyCTAw4jX0IuoSZ0anArlUlR_EP9DcpmRwhc3S0EpbEuxO1u_EHOHkPXM&amp;_nc_zt=23&amp;_nc_ht=scontent-phx1-1.xx&amp;_nc_gid=yjqFe6NaV5OlGdLFhE8v4w&amp;oh=00_AfNF3tiVTQgWlU-YSBznFwG0lGDo_uQd7AdTsT7PcYYKQQ&amp;oe=685DCFF1">
            string imgtag = GetInnerHTML(html, tag:"img", unbreak:true);
            string url = GetAttribute(imgtag, "src", dequote:true);
            
            return url;
        }
        internal static string GetInnerHTML(string html, string tag, bool unbreak, bool hasattrs=false, string attr="")
        {
            string ret = html;
            string opener = $"<{tag}>", closer = $"</{tag}>";
            if (hasattrs)
            {
                opener = $"<{tag} {attr}";
                closer = ">";
            }

            int start = html.IndexOf(opener);
            if (start >= 0)
            {
                start += opener.Length;
                int end = html.IndexOf(closer, start);
                if (end > start)
                {
                    int length = end - start;
                    ret = html.Substring(start, length).Trim();
                }
            }
            if (unbreak)
            {
                ret = ret.Replace("\r\n", "");// Winders
                ret = ret.Replace("\n", "");//  Linus
            }
            return ret;
        }
        internal static string GetAttribute(string element, string attribute, bool dequote)
        {
            string attr = "";
            attribute = $" {attribute}=\"";
            int start = element.IndexOf(attribute);
            if (start > 0)
            {
                start += attribute.Length;
                int end = element.IndexOf('\"', start);
                if (end > start)
                {
                    int length = end - start;
                    attr = element.Substring(start, length);
                }
            }
            if (dequote && !String.IsNullOrEmpty(attr))
                attr = attr.Replace("\"", "").Trim();
            return attr;
        }

        internal static Color Fromhtmlcolor(string lhtmlcolor)
        {
            (int A, int R, int G, int B) = lhtmlcolor.GetARGBValues();
            Color ret = Color.FromArgb(A, R, G, B);
            return ret;
        }
    }
}