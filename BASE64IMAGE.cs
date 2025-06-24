using System.Drawing.Imaging;

using static System.Runtime.InteropServices.JavaScript.JSType;

using String = System.String;

namespace GotoImgLocation
{
    internal class BASE64IMAGE
    {
        private byte[] bytes=new byte[0];

        public BASE64IMAGE(string? v)
        {
            if (!String.IsNullOrEmpty(v))
            {
                // Convert Base64URL to Base64 by replacing “-” with “+” and “_” with “/”
                v = v.Replace('-', '_');
                v = v.Replace('+', '/');
                string b64data = v.RightOf(',');
                this.bytes = Convert.FromBase64String(b64data);
            }
        }

        internal Image ToImg(ImageFormat? fmt=null)
        {
            Image img = Properties.Resources.ERRORIMAGE;
            if (fmt == null)
                fmt = ImageFormat.Jpeg;
            if (this.bytes != null && bytes.Length > 0)
            {
                img = Image.FromStream(new MemoryStream(this.bytes));
            }

                return img;
        }
    }
}