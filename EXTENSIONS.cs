using MetadataExtractor;

using System.Diagnostics;
using System.Globalization;

namespace GotoImgLocation
{
    public enum EXIF_ORIENTATIONS : ushort
    {
        Horizontal_normal = 1,
        Mirror_horizontal = 2,
        Rotate_180 = 3,
        Mirror_vertical = 4,
        Mirror_horizontal_and_rotate_270_CW = 5,
        Rotate_90_CW = 6,
        Mirror_horizontal_and_rotate_90_CW = 7,
        Rotate_270_CW = 8,
    }

    public static class StringExtension
    {
        public static bool EndsWithAny(this string self, params string[] endtargets)
        {
            bool endswithone = false;
            foreach (string target in endtargets)
            {
                if (self.EndsWith(target))
                {
                    endswithone = true;
                    break;
                }
            }

            return endswithone;
        }
        public static string ReplaceAllWith(this string self, char[] targets, char replacement)
        {
            string working = self;
            if (self.ContainsAny(targets))
            {
                foreach (char target in targets)
                {
                    if (working.Contains('-') || working.Contains('(') || working.Contains(')'))
                    {
                    }
                    working = working.Replace(target, replacement);
                }
            }

            return working;
        }
        public static bool ContainsAny(this string self, char[] targets)
        {
            bool containsone = false;
            foreach (char target in targets)
            {
                if (self.Contains(target))
                {
                    containsone = true;
                    break;
                }
            }
            return containsone;
        }
        public static int CountOf(this string self, string target)
        {
            int count = 0;
            int pos = 0;
            pos = self.IndexOf(target, pos);
            while (pos >= 0)
            {
                count++;
                pos = self.IndexOf(target, pos + 1);
            }
            return count;
        }

        public static int CountOf(this string self, char target)
        {
            string[] lines = self.Split(target);
            int countof = lines.Length;
            return countof;
        }

        public static string ToKMLcolor(this string self)
        {
            //KML uses aabbggrr not windowsstyle aarrggbb!!
            (int A, int R, int G, int B) = self.GetARGBValues();

            string KMLcolor = $"{A:x2}{B:x2}{G:x2}{R:x2}";
            return KMLcolor;
        }
        public static (int A, int R, int G, int B) GetARGBValues(this string self)
        {
            //ff00ffff
            //AARRGGBB
            Debug.Assert(self.Length == 8);
            int A, R, G, B;

            A = int.Parse(self[..2], NumberStyles.HexNumber);
            R = int.Parse(self.Substring(2, 2), NumberStyles.HexNumber);
            G = int.Parse(self.Substring(4, 2), NumberStyles.HexNumber);
            B = int.Parse(self.Substring(6, 2), NumberStyles.HexNumber);
            return (A, R, G, B);
        }
        internal static string Left(this string self, int numchars)
        {
            string ret = self[..numchars];
            return ret;
        }
        internal static string LeftOf(this string self, string target)
        {
            string ret = self.Trim();
            int pos = self.IndexOf(target);
            if (pos > 0)
            {
                ret = self.Left(pos);
            }

            return ret;
        }

        internal static string LeftOf(this string self, char target)
        {
            string ret = self.Trim();
            int pos = self.IndexOf(target);
            if (pos > 0)
            {
                ret = self.Left(pos);
            }

            return ret;
        }

        internal static string RightOf(this string self, string target)
        {
            string ret = self;
            int pos = self.IndexOf(target);
            if (pos >= 0)
            {
                pos += target.Length;
                ret = ret[pos..];
            }

            return ret;
        }

        internal static string RightOf(this string self, char target)
        {
            string ret = self;
            int pos = self.IndexOf(target);
            if (pos >= 0)
                //#pragma warning disable IDE0057 // Use range operator
                ret = ret[++pos..];
            //#pragma warning restore IDE0057 // Use range operator

            return ret;
        }
    }
    public static class EXTENSIONS
    {
        public static string Longname(this OSMLAYERS self)
        {   
            string longname = "";

            switch (self)
            {
                case OSMLAYERS.none:
                    longname = "None";
                    break;
                case OSMLAYERS.M:
                    longname = "Standard/default";
                    break;
                case OSMLAYERS.Y:
                    longname = "CyclOSM";
                    break;
                case OSMLAYERS.C:
                    longname = "Cycle Map";
                    break;
                case OSMLAYERS.T:
                    longname = "Transport Map";
                    break;
                case OSMLAYERS.P:
                    longname = "Tracestrack";
                    break;
                case OSMLAYERS.H:
                    longname = "Humanitarian";
                    break;
                default:
                    throw new Exception($"{self} not implemented!!");
            }
            return longname;
        }
        public static string GetLeafFolderName(this string path)
        {
            string foldername = path;
            string[] parts = path.Split(Path.DirectorySeparatorChar);
            if (parts.Length > 1)
                foldername = parts[^1].Trim();
            return foldername;
        }
        public static bool GetDataPresent(this IDataObject? self, string[] formats)
        {
            bool present = false;
            foreach (string format in formats)
            {
                if (self != null && self.GetDataPresent(format))
                {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                    string testit = self.GetData(format).ToString();
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                    if (!String.IsNullOrEmpty(testit))
                    {
                        present = true;
                        break;
                    }
                }
            }
            return present;
        }
        public static void RotateFlip(this Image self, EXIF_ORIENTATIONS needed)
        {
            switch (needed)
            {
                case EXIF_ORIENTATIONS.Rotate_90_CW:
                    self.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    break;

            }
        }
        public static List<MetadataExtractor.Directory?> GettheNamedDirs(this IEnumerable<MetadataExtractor.Directory> self, params string[] dirnames)
        {
            List<MetadataExtractor.Directory?> dirs = new(self.Count());
            if (dirnames.Length == 0 || dirnames.Contains("All"))
                dirs = [.. self];
            else
            {
                foreach (MetadataExtractor.Directory dir in self)
                {
                    if (dirnames.Contains(dir.Name))
                    {
                        dirs.Add(dir);
                    }
                }
            }

            return dirs;
        }
        public static MetadataExtractor.Directory? GettheNamedDir(this IEnumerable<MetadataExtractor.Directory> self, string name)
        {
            MetadataExtractor.Directory? found = null;
            foreach (MetadataExtractor.Directory dir in self)
            {
                if (dir.Name == name)
                {
                    found = dir;
                    break;
                }
            }

            return found;
        }
        public static bool ContainsTagsnamed(this MetadataExtractor.Directory dir, params string[] tagnames)
        {
            int yettodiscovered = tagnames.Length;
            foreach (Tag tag in dir.Tags)
            {
                if (tagnames.Contains(tag.Name))
                    yettodiscovered--;
            }

            return yettodiscovered == 0;
        }
        public static int GetTagTypeForNamedTag(this MetadataExtractor.Directory dir, string tagname)
        {
            int tagtype = 1;
            foreach (Tag tag in dir.Tags)
            {
                if (tag.Name == tagname)
                {
                    tagtype = tag.Type;
                    break;
                }
            }

            return tagtype;
        }
        public static string? GetDescriptionFor(this MetadataExtractor.Directory dir, string tagname)
        {
            string? description = null;
            if (dir != null)
            {
                //description = $"The tag named {tagname}, not found in the MetadataExtractor.Directory named {dir.Name}!!";
                List<Tag> Tags = [.. dir.Tags];
                Tag? tag = Tags.Find(t => t.Name == tagname);
                if (tag != null && !String.IsNullOrEmpty(tag.Description))
                {
                    description = (string)tag.Description;
                }
            }
            return description;
        }
    }
}
