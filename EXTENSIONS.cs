using MetadataExtractor;

using System.Collections.Generic;

namespace GotoImgLocation
{
    public static class EXTENSIONS
    {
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
                if (tag != null)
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
