using MetadataExtractor;

using System.Collections.Generic;
using System.Runtime.CompilerServices;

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

    public static class EXTENSIONS
    {
        public static bool GetDataPresent(this IDataObject? self, string[] formats)
        {
            bool present = false;
            foreach (string format in formats)
            {
                if(self != null && self.GetDataPresent(format))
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
                dirs = new(self);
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
        public static string GetDescriptionFor(this MetadataExtractor.Directory dir, string tagname)
        {
            string description = "";
            if (dir != null)
            {
                description = $"The tag named {tagname}, not found in the MetadataExtractor.Directory named {dir.Name}!!";
                List<Tag> Tags = new List<Tag>(dir.Tags);
                var tag = Tags.Find(t => t.Name == tagname);
                if (tag != null && !String.IsNullOrEmpty(tag.Description))
                {
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                    description = (string)tag.Description;
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
                }
            }
            return description;
        }
    }
}
