






using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

using XmpCore.Options;

using static GotoImgLocation.ExifHexTagsBuilder;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GotoImgLocation
{
    internal class ExifHexTagsBuilder
    {
        private const string SingleLine_HTMLRowPattern = @"\s*<tr\b[^>]*>(.*?)<\/tr>";
        private const string HTML_ElementsPattern = @"<[^>]*>";
        private readonly string OUTPUTFILE="", INPUTFILE="";

        public static bool SKIPCONFLICTIONS { get; private set; } = true;

        public ExifHexTagsBuilder(string inputfile, string outputfile, bool overwriteexisting)
        {
            if(!overwriteexisting)
                this.OUTPUTFILE = GenerateUniqueFilename(outputfile);
            else
                OUTPUTFILE = outputfile;

            INPUTFILE = inputfile;
        }
        public void WriteCSS()
        {
            string html = GetSingleLinefrom(INPUTFILE);
            Type myType = this.GetType();
            string Namespace = myType.Namespace ?? "GotoImgLocation";

            string css = "";
            List<HTML_TABLE> tables = GetAllTables(html);
            HTML_TABLE? exiftagstable = HTML_TABLE.GetTable(tables, @class: "consts", title: "");
            if (exiftagstable != null)
            {
                css = GetEXIF_TagsCSS(exiftagstable, Namespace);
            }

            foreach (HTML_TABLE enumtable in tables)
            {
                if (enumtable.CLASSATTR == "enum")
                    css += GetEnumCSS(enumtable);
            }
            css = css.TrimEnd();
            //if(!css.EndsWith('}'))
            css += Environment.NewLine + '}';//FRED close out the namespace declaration

            File.WriteAllText(OUTPUTFILE, css);
        }
        private static string GetEnumCSS(HTML_TABLE enumtable)
        {
            ENUM anemun = new(enumtable, ExifHexTagsBuilder.SKIPCONFLICTIONS);
            string css = anemun.ToCSS("\t\t");
            return css;
        }

        private static string GetEXIF_TagsCSS(HTML_TABLE exiftagstable, string @namespace)
        {
            //if (@namespace == null)
            //{
            //    Type myType = this.GetType();
            //    @namespace = myType.Namespace;
            //}
            EXIFCLASSCONSTS exif = new(exiftagstable);
            string CSS = exif.ToCSS(prefixtabs: 2, @namespace);
            return CSS;
        }

        private static List<HTML_TABLE> GetAllTables(string html)
        {
            int numtables = html.CountOf("</table>");
            List<HTML_TABLE> tables = new(numtables);
            int startfrom = 0;
            do
            {
                HTML_TABLE table = new(html, startfrom);
                if (table.VALID)
                {
                    startfrom = table.ENDPARSE;
                    tables.Add(table);
                }
                else
                {
#pragma warning disable IDE0059 // Unnecessary assignment of a value. Actually it is the loop exit condition
                    startfrom = html.Length;
#pragma warning restore IDE0059 // Unnecessary assignment of a value
                    break;
                }
            }
            while (startfrom < html.Length);
            return tables;
        }






        public static string GetSingleLinefrom(string sourcefile)
        {
            string contents = File.ReadAllText(sourcefile).Replace(Environment.NewLine, "");
            return contents;
        }

        public static string GetOuterHTML(string tag, string closetag, string html, int startingfrom = 0)
        {
            string outerhtml = "";
            int startpos = html.IndexOf(tag, startingfrom);
            if (startpos >= 0)
            {
                int endpos = html.IndexOf(closetag, startpos);
                if (endpos >= startpos)
                {
                    endpos += closetag.Length;
                    int length = endpos - startpos;
                    outerhtml = html.Substring(startpos, length);
                }
            }

            return outerhtml;
        }
        public static string GetOuterHTML(string tag, string closetag, string html, ref int startingfrom)
        {
            string outerhtml = "";
            int startpos = html.IndexOf(tag, startingfrom);
            if (startpos >= 0)
            {
                //                int tagstart = startpos;
                //                if (tag.EndsWith('>'))
                //                    startpos += tag.Length;
                //                //FRED advance to the terminal brace '>'.
                //                else
                //                {
                //                    while (html[startpos] != '>')
                //                        startpos++;

                //                    startpos++;//FRED skip that '>'
                //                }
                //#if DEBUG
                //                string looky = html.Substring(tagstart, (startpos - tagstart));
                //#endif
                int endpos = html.IndexOf(closetag, startpos);
                if (endpos >= startpos)
                {
                    endpos += closetag.Length;
                    int length = endpos - startpos;
                    outerhtml = html.Substring(startpos, length);
                }

                startingfrom = startpos + outerhtml.Length;

            }
            else
                startingfrom = -1;
            return outerhtml;
        }

        public static string GetInnerHTML(string tag, string closetag, string html, ref int startfrom)
        {
            string innerhtml = "";
            int start = html.IndexOf(tag, startfrom);
            if (start >= 0)
            {
                int tagstart = start;
                if (tag.EndsWith('>'))
                    start += tag.Length;
                //FRED advance to the terminal brace '>'.
                else
                {
                    while (html[start] != '>')
                        start++;

                    start++;//FRED skip that '>'
                }
#if DEBUG
                string looky = html[tagstart..start];
#endif
                int end = html.IndexOf(closetag, start);
                if (end > start)
                {
                    innerhtml = html[start..end];
                }
                startfrom = end + closetag.Length - 1;
            }
            else
                startfrom = -1;

            return innerhtml;
        }

        public static string GetInnerHTML(string tag, string closetag, string html)
        {
            string innerhtml = "";
            int startfrom = 0;
            int start = html.IndexOf(tag, startfrom);
            if (start >= startfrom)
            {
                //FRED since this is getting INNERHTML, it is critical to skip over the opening tag and its attributes
                start = SkiptoEndofOpeningTag(tag, html, start);
                int end = html.IndexOf(closetag, start);
                if (end > start)
                {
                    innerhtml = html[start..end];
                }
            }

            return innerhtml;
        }

        private static int SkiptoEndofOpeningTag(string tag, string html, int start)
        {
            if (tag.EndsWith('>'))
                start += tag.Length;
            //FRED advance to the terminal brace '>'.
            else
            {
                while (html[start] != '>')
                    start++;

                start++;//FRED skip that '>'
            }

            return start;
        }

        public static string GenerateUniqueFilename(string outputfile)
        {
            string uniquename = outputfile;
            if (File.Exists(uniquename))
            {
                uniquename = EnumerateFilename(existingfilename: uniquename, startenum: 0);
            }
            return uniquename;
        }

        private static string EnumerateFilename(string existingfilename, int startenum = 0)
        {
            string enumeratedname = existingfilename;
            while (File.Exists(enumeratedname))
            {
                string ext = Path.GetExtension(existingfilename);
                string pathname_noextension = enumeratedname.Replace(ext, "");
                enumeratedname = $"{pathname_noextension}({startenum}){ext}";
                startenum++;
            }
            return enumeratedname;
        }

        internal class TAGNAME
        {
            private static readonly char[] ILLEGALCHARS = ['-', ' ', '?', '(', ')', '/', ','];
            private const int TAGNAMECOLUMN = 1;
            private const int NUMBEROFCOLUMNSBEINGUSED = 2;
            internal static readonly int REQUIRED_HEXVALUEROW_IDX = 0;

            public TAGNAME(string row)
            {
                string[] tds = row.Split("</td>");
                if (tds.Length >= 4 && tds[0].Contains(" title="))
                {
                    this.TagName = Innertext(tds[1]);
                    string tagvalue = Innertext(tds[0]);
                    tagvalue = tagvalue.Replace("0x", "");
                    this.TagValue = int.Parse(tagvalue, style: System.Globalization.NumberStyles.HexNumber);
                    this.VALID = true;
                }
            }

            public TAGNAME(string[] tds)
            {
                if (tds.Length >= NUMBEROFCOLUMNSBEINGUSED)//FRED Already, elsewhere, ensured this condition:tds[REQUIRED_HEXVALUEROW_IDX].Contains(" title="))
                {
                    this.TagName = MakeValidName(Innertext(tds[TAGNAMECOLUMN]));
                    string tagvalue = Innertext(tds[REQUIRED_HEXVALUEROW_IDX]);
                    tagvalue = tagvalue.Replace("0x", "");
                    this.TagValue = int.Parse(tagvalue, style: System.Globalization.NumberStyles.HexNumber);
                    if (tds.Length >= 3)
                    {
                        this.SECTION = Innertext(tds[2]);
                    }
                    this.VALID = true;
                }
            }

            private static string MakeValidName(string rawname)//UNDONE
            {
                string working = rawname.ReplaceAllWith(ILLEGALCHARS, '_');
                return working;

            }

            public static string Innertext(string v)
            {
                // regex which match tags
#pragma warning disable IDE0079 // Remove unnecessary suppression
#pragma warning disable SYSLIB1045 // Convert to 'GeneratedRegexAttribute'.
                Regex rx = new("<[^>]*>");
#pragma warning restore SYSLIB1045 // Convert to 'GeneratedRegexAttribute'.
#pragma warning restore IDE0079 // Remove unnecessary suppression
                // replace all matches with empty strin
                string innertext = rx.Replace(v, "");
                return innertext.Trim();
            }

            internal string ToCSharpString(int prefixtabcount, string? EOL = null)
            {
                string tabs = new('\t', prefixtabcount);
                EOL ??= Environment.NewLine;
                string CSS = $"{tabs}public const int {TagName} = 0x{TagValue:x05};//{SECTION}{EOL}";
                return CSS;
            }

            internal bool IdenticalTo(TAGNAME other)
            {
                bool identical = this.TagName == other.TagName && this.TagValue == other.TagValue;
                return identical;
            }

            public string TagName { get; private set; } = "";
            public int TagValue { get; private set; } = 0x0000;
            public bool VALID { get; private set; } = false;
            public string? SECTION { get; private set; } = null;
        }

        [DebuggerDisplay("{ToString()}")]
        internal class TABLEROW
        {
            public string[] COLUMNS { get; private set; } = [];
            //public string OUTERHTML { get; }
            public string INNERHTML { get; } = "";
            public bool HASCOLUMNS { get; internal set; }

            private const string COLUMNDELIMITER = "</td>";
            public override string ToString()
            {
                return HASCOLUMNS ? COLUMNS[TAGNAME.REQUIRED_HEXVALUEROW_IDX] : $"HASCOLUMNS == {HASCOLUMNS}";
            }
            public bool Contains(string target)
            {
                bool contains = this.COLUMNS.Contains(target);
                if (!contains)
                {
                    foreach (string column in COLUMNS)
                    {
                        if (column.Contains(target))
                        {
                            contains = true;
                            break;
                        }
                    }
                }
                return contains;
            }
            public TABLEROW(string outerhtml)
            {
                if (outerhtml.Contains(COLUMNDELIMITER))
                {
                    INNERHTML = GetInnerHTML("<tr", "</tr>", outerhtml).Trim();
                    COLUMNS = INNERHTML.Split(COLUMNDELIMITER, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries); 

                    HASCOLUMNS = COLUMNS.Length >= 2;//FRED the TagValue && TagName not currently using the EXIF Section ID
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name = "requiedtext" ></ param >
            /// < param name="requiredcolindex"></param>
            /// <returns>true iff COLUMS[requiredcolindex] exists && COLUMS[requiredcolindex] contains the requiedtext</returns>
            internal bool Contains(string requiedtext, int requiredcolindex = -1)
            {
                bool contains = (requiredcolindex >= 0 && requiredcolindex < COLUMNS.Length && COLUMNS[requiredcolindex].Contains(requiedtext));
                if (!contains && requiredcolindex < 0)
                {
                    for (int columnidx = 0; columnidx < COLUMNS.Length; columnidx++)
                    {
                        if ((requiredcolindex >= 0 && columnidx == requiredcolindex) && COLUMNS[columnidx].Contains(requiedtext))
                        {
                            contains = true;
                            break;
                        }
                    }
                }

                return contains;
            }
        }
        internal class HTML_TABLE
        {
            public int ENDPARSE { get; internal set; }
            public string OUTERHTML { get; } = "";
            public bool VALID { get; } = false;
            public string CLASSATTR { get; private set; } = "";
            public string TITLEATTR { get; private set; } = "";
            public List<TABLEROW> ROWS { get; } = [];

            public HTML_TABLE(string html, int startfrom)
            {
                if (startfrom < html.Length)
                {
                    string outerhtml = ExifHexTagsBuilder.GetOuterHTML("<table", "</table>", html, startfrom);
                    if (outerhtml.Length > 0)
                    {
                        CLASSATTR = HTML_TABLE.GettAttr(name: "class", outerhtml);
                        TITLEATTR = HTML_TABLE.GettAttr(name: "title", outerhtml);
                        ROWS = GetAllHTML_Rows(outerhtml);
                        OUTERHTML = outerhtml;
                        VALID = true;
                        ENDPARSE = startfrom + OUTERHTML.Length;
                    }
                }
            }

            private static List<TABLEROW> GetAllHTML_Rows(string outerhtml)
            {
                List<TABLEROW> tablerows = new(outerhtml.CountOf("</tr>"));
                //int rowstart = outerhtml.IndexOf("<tr");
                int startingfrom = 0;
                while (startingfrom >= 0)
                {
                    string rowhtml = GetOuterHTML("<tr", "</tr>", outerhtml, ref startingfrom);
                    TABLEROW row = new(rowhtml);
                    if (row.HASCOLUMNS)
                        tablerows.Add(row);
                }
                return tablerows;
            }

            internal static string GettAttr(string name, string html)
            {
                string attrvalue = "";
                if (html.StartsWith("<table "))
                {
                    string key = name + "=";
                    int attrstart = html.IndexOf(key);
                    if (attrstart > 0)//alway if found; since it must come after "<table" if it is present
                    {
                        int openingquotepos = attrstart + key.Length;
                        char quotekind = html[openingquotepos];
                        int closequotepos = openingquotepos + 1;
                        //HTML 5 requires attrs are quoted by "|'...
                        //do
                        while (html[closequotepos] != quotekind)
                        {
                            attrvalue += html[closequotepos];
                            closequotepos++;
                        }
                    }
                }
                return attrvalue;
            }

            internal static string GetfullOpeningTag(string tagname, string html)
            {
                string tag = $"<{tagname}>";
                int pos = html.IndexOf("<" + tagname);
                if (pos >= 0)
                {
                    tag = "";
                    while (pos < html.Length && html[pos] != '>')
                    {
                        tag += html[pos];
                        pos++;
                    }
                    if (pos < html.Length)//capture the terminal '>'
                    {
                        tag += html[pos];
                    }
                    else
                        tag += '>';
                }
                return tag;
            }

            internal static HTML_TABLE? GetTable(List<HTML_TABLE> tables, string @class, string title)
            {
                HTML_TABLE? found = null;
                foreach (HTML_TABLE table in tables)
                {
                    if (table.CLASSATTR == @class || table.TITLEATTR == title)
                    {
                        found = table;
                        break;
                    }
                }
                return found;
            }
        }
    }

    internal class EXIFCLASSCONSTS
    {
        private List<TAGNAME> TAGNAMES = [];

        public EXIFCLASSCONSTS(HTML_TABLE exiftagstable)
        {
            CreateTagNames(exiftagstable.ROWS);
        }

        internal string ToCSS(int prefixtabs, string @namespace)
        {
            string consts = "";
            foreach (TAGNAME tagname in TAGNAMES)
            {
                consts += tagname.ToCSharpString(prefixtabs);
            }
            string css = $@"namespace {@namespace}
{{
    /// <summary>
    /// Taken almost directly from https://exiftool.org/TagNames/EXIF.html
    /// </summary>
    public static class ExifHexTags 
    {{
        //					NAME		HEXVALUE  SECTION
{consts}
    }}
";

            return css;
        }

        private void CreateTagNames(List<TABLEROW> rows)
        {
            TAGNAMES = new List<TAGNAME>(rows.Count);
            foreach (TABLEROW row in rows)
            {
                TAGNAME tagname = new(row.COLUMNS);
                //if (tagname.TagName == "JPEGTables")
                //{
                //}
                if (tagname.VALID)
                {
                    TAGNAME? duplicate = TAGNAMES.Find(e => tagname.TagName == e.TagName);
                    if (duplicate == null)
                        TAGNAMES.Add(tagname);
                }
            }
        }
    }

    internal class ENUM
    {
        public string NAME { get; } = "unnamed, so far!";
        private readonly List<ENUMERATION> ENUMDAUMs = [];

        public ENUM(HTML_TABLE html_table, bool skipconflictions)
        {
            //string existingenums = "";
            if (html_table.TITLEATTR == "EXIF Compression Values")
            {
            }
            NAME = html_table.TITLEATTR.Replace(" ", "_");
            foreach (TABLEROW tablerow in html_table.ROWS)
            {
                ENUMERATION enumdatum = new(tablerow);
                if (!ENUMDAUMs.Contains(enumdatum))//FRED Looks only @NAME not INTVALUE already named...
                    ENUMDAUMs.Add(enumdatum);
                else if(!skipconflictions)//FRED if same as an existing name, then resolve the confliction below. If identical to existing then skip it.
                {
                    //var duplicate = ENUMDAUMs.Find(e => e.NAME == enumdatum.NAME && e.INTVALUE == enumdatum.INTVALUE);
                    ENUMERATION? exactduplicate = ENUMDAUMs.Find(enumdatum.IdenticalTo);
                    if (exactduplicate == null) //FRED no exact duplicate found so resolve by name, otherwise skip it.
                    {
                        enumdatum.DeconflictName();
                        ENUMDAUMs.Add(enumdatum);
                    }
                    else
                    {
                        Debug.WriteLine($"Skipping {enumdatum} since it exactly duplicates another!");
                    }
                }
                else
                {
                    Debug.WriteLine($"Skipping {enumdatum.NAME} since it isalready used!");
                }
            }
        }


        internal string ToCSS(string tabs)
        {
            string enums = "";
            foreach (ENUMERATION enumdatum in this.ENUMDAUMs)
            {
                enums += enumdatum.ToCSS(tabs);
            }
            enums = enums.TrimEnd();
string ret = $@"

    enum {NAME}
    {{
{enums}
    }}
";

            return ret;
        }
        [DebuggerDisplay("{NAME}={INTVALUE},")]
        private class ENUMERATION : IEquatable<ENUMERATION>
        {
            //public override bool Equals(object? obj) => Equals(obj as ENUMERATION);
            private static readonly char[] ILLEGALCHARS =
            [
                '-',
                ' ',
                '?',
                '(',
                ')',
                '/',
                ','
            ];
            public override string ToString()
            {
                string str = $"{this.NAME}={INTVALUE},{Environment.NewLine}";
                return str;
            }
            public int INTVALUE { get; private set; }
            public string NAME { get; private set; }
            public ENUMERATION(TABLEROW tablerow)
            {
                this.INTVALUE = ToInt(tablerow.COLUMNS[0]);
                string rawname = tablerow.COLUMNS[1];
                rawname = Regex.Replace(rawname, @"<[^>]*>", String.Empty);
                this.NAME = CreatValidName(rawname.Trim("= ".ToCharArray()));
            }

            private static string CreatValidName(string v)
            {
                string working = v.ReplaceAllWith(ILLEGALCHARS, '_');
                working = working.Replace("&amp;", "_");

                return working;
            }

            private static int ToInt(string v)
            {
                String plaintext  = Regex.Replace(v, @"<[^>]*>", String.Empty).Trim();
                int value;
                if (plaintext.StartsWith("0x"))
                    value = int.Parse(plaintext.Replace("0x", ""), System.Globalization.NumberStyles.HexNumber);
                else
                    value = int.Parse(plaintext);
                
                return value;
            }

            internal string ToCSS(string tabs)
            {
                string name = NAME.Replace(' ', '_');
                string ret = $"{tabs}{name}={this.INTVALUE},{Environment.NewLine}";
                return ret;
            }


            internal void DeconflictName()
            {
                this.NAME = $"{NAME}_{INTVALUE}";
            }

            internal bool IdenticalTo(ENUMERATION e)
            {
                bool identical = NAME == e.NAME && INTVALUE == e.INTVALUE;
                return identical;
            }


            public override int GetHashCode()
            {
                int hc = ToString().GetHashCode();
                return hc;
            }

            public bool Equals(ENUMERATION? other)
            {
                bool equal = false;//FRED until other is proven != null
                if (((other is not null)))
                {
                    equal = (this.NAME == other.NAME);// || this.IntValue == otherenum.IntValue);
                }

                return equal;
            }

            public override bool Equals(object? obj) => base.Equals(obj as ENUMERATION);
        }
    }
}
