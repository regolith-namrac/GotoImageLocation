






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
        private string OUTPUTFILE;

        public ExifHexTagsBuilder(string inputfile, string outputfile)
        {
            this.OUTPUTFILE = outputfile;
            string html = GetSingleLinefrom(inputfile);

            outputfile = GenerateUniqueFilename(outputfile);
            string css = "";
            List <HTML_TABLE> tables = GetAllTables(html);
            HTML_TABLE? exiftagstable = HTML_TABLE.GetTable(tables, @class: "consts", title: "");
            if (exiftagstable != null)
            {
                css = GetEXIF_TagsCSS(exiftagstable, @namespace:null);
                //tables.Remove(exiftagstable);
            }
             
            foreach (HTML_TABLE enumtable in tables)
            {
                if(enumtable.CLASSATTR == "enum")
                    css +=GetEnumCSS(@namespace: null, enumtable);
            }
            css = css.TrimEnd();
            //if(!css.EndsWith('}'))
            css += Environment.NewLine+'}';//FRED close out the namespace declaration
            
            File.WriteAllText(OUTPUTFILE, css);
        }

        private string GetEnumCSS(string? @namespace,HTML_TABLE enumtable)
        {
            if (@namespace == null)
            {
                Type myType = this.GetType();
                @namespace = myType.Namespace;
            }
            ENUM anemun = new ENUM(enumtable);
            string css = anemun.ToCSS("\t\t");
            return css;
            //File.AppendAllText(OUTPUTFILE, template);
        }

        private string GetEXIF_TagsCSS(HTML_TABLE exiftagstable, string? @namespace)
        {
            if (@namespace == null)
            {
                Type myType = this.GetType();
                @namespace = myType.Namespace;
            }
            List<TAGNAME> tagnames = CreateTagNames(exiftagstable.ROWS);
            string consts = GetClassConsts(tagnames, 2).TrimEnd();
            string css = $@"namespace {@namespace}
{{
    /// <summary>
    /// Taken almost directly from https://exiftool.org/TagNames/EXIF.html
    /// </summary>
    public static class ExifHexTags 
    {{
{consts}
    }}
";
            
            return css;
        }

        private List<TABLEROW> GetAllHTML_RowsContaining(HTML_TABLE? table, string requiredtext)
        {
            List<TABLEROW> tablerows = new List<TABLEROW>(0);
            if (table != null)
            {
                tablerows = GetAllHTML_RowsContaining(table.OUTERHTML, requiredtext);
            }

            return tablerows;
        }

        private List<HTML_TABLE> GetAllTables(string html)
        {
            int numtables = html.CountOf("</table>");
            List<HTML_TABLE> tables = new List<HTML_TABLE>(numtables);
            int startfrom = 0;
            do
            {
                HTML_TABLE table = new HTML_TABLE(html, startfrom);
                if (table.VALID)
                {
                    startfrom = table.ENDPARSE;
                    tables.Add(table);
                }
                else
                {
                    startfrom = html.Length;
                    break;
                }
            }
            while (startfrom < html.Length);
            return tables;
        }
        private void WriteCSharp(string? @namespace, params HTML_TABLE[] tables)
        {
            if (@namespace == null)
            {
                Type myType = this.GetType();
                @namespace = myType.Namespace;
            }

            WriteCSharp(tables[0].ROWS, @namespace, tables);
        }
        private void WriteCSharp(List<TABLEROW> tableRows, string? @namespace = null, params HTML_TABLE[] enumtables)
        {
            if (@namespace == null)
            {
                Type myType = this.GetType();
                @namespace = myType.Namespace;
            }
            List<TAGNAME> tagnames = CreateTagNames(tableRows);
            string consts = GetClassConsts(tagnames,prefixtabcount:2);
            string enumerations = GetEnumerations(enumtables, 2);
            string template = $@"namespace {@namespace}
{{
    /// <summary>
    /// Taken almost directly from https://exiftool.org/TagNames/EXIF.html
    /// </summary>
    public static class ExifHexTags 
    {{
{consts}
    }}

    {enumerations}
}}
    ";
            File.WriteAllText(OUTPUTFILE, template);
        }

        private string GetEnumerations(HTML_TABLE[] enumtables,int prefixtabs)
        {
            string CSS = "";
            string tabs = new string('\t', prefixtabs);
            for (int i = 1; i < enumtables.Length; i++)
            {
                ENUM anemun = new ENUM(enumtables[i]);
                string css = anemun.ToCSS(tabs);
                if (!CSS.Contains(css))
                    CSS += css;
                else
                {
                }
            }
            return CSS;
        }

        private List<TAGNAME> CreateTagNames(List<TABLEROW> tableRows)
        {
            List<TAGNAME> tagnames = new List<TAGNAME>(tableRows.Count);
            foreach (var row in tableRows)
            {
                TAGNAME tagname = new TAGNAME(row.COLUMNS);
                if (tagname.TagName == "JPEGTables")
                {
                }
                if (tagname.VALID)
                {
                    var duplicate = tagnames.Find(e => tagname.TagName == e.TagName);
                    if (duplicate == null)
                        tagnames.Add(tagname);
                    else //skip it
                    {
                        Debug.WriteLine($"skipped Duplicate {duplicate.TagName}");
                    }
                }
            }

            return tagnames;
        }

        private string GetClassConsts(List<TAGNAME> tagnames,int prefixtabcount)
        {
            string consts = "";
            foreach (var tagname in tagnames)
            {
                consts += tagname.ToCSharpString(prefixtabcount);// EOL: Environment.NewLine);
            }

            return consts;
        }

        private List<TABLEROW> GetAllHTML_RowsContaining(string html, string requiedtext)
        {
            List<TABLEROW> rows = GetAllHTML_Rows(html);
            List<TABLEROW> filtered = new List<TABLEROW>(rows.Count);
            foreach (TABLEROW row in rows)
            {
                if (row.Contains(requiedtext, requiredcolindex: TAGNAME.REQUIRED_HEXVALUEROW_IDX))
                    filtered.Add(row);
            }
            return filtered;
        }

        private List<TABLEROW> GetAllHTML_Rows(string html)
        {
            List<TABLEROW> tablerows = new List<TABLEROW>(html.CountOf("</tr>"));
            Regex regex = new Regex(SingleLine_HTMLRowPattern, RegexOptions.Compiled);
            var matches = regex.Matches(html);
            foreach (Match match in matches)
            {
                TABLEROW row = new TABLEROW(match.Value);
                if (row.HASCOLUMNS)
                    tablerows.Add(row);
            }
            return tablerows;
        }

        public static string GetSingleLinefrom(string sourcefile)
        {
            string contents = File.ReadAllText(sourcefile).Replace(Environment.NewLine, "");
            return contents;
        }

        private List<TAGNAME> Parse(string inputfile)
        {
            string html = File.ReadAllText(inputfile).Replace("\r\n", "");
            int startfrom = 0;
            string tablecontainer = GetInnerHTML("<blockquote>", "</td></tr></table></blockquote>", html, ref startfrom);//FRED specific to the file I am curently testing...
            startfrom = 0;
            string Tablecontents = GetOuterHTML(tag: "<table class=inner cellspacing=1>", "</tr></table>", tablecontainer);
            string Tablecontentsnoheader = Tablecontents.RightOf("</th></tr>");//FRED whack the header row...
            List<TAGNAME> tagnames = FromHTML(Tablecontentsnoheader);
            return tagnames;
        }

        private List<TAGNAME> FromHTML(string tablecontents)
        {
            List<string> tablerows = GetTableRowsContaining(target: "<td title='0x", tablecontents);
            List<TAGNAME> tagnames = new List<TAGNAME>(tablerows.Count);
            foreach (string row in tablerows)
            {
                TAGNAME tagname = new TAGNAME(row);
                if (tagname.VALID)
                    tagnames.Add(tagname);
                else
                {
                }
            }
            return tagnames;
        }

        private List<string> GetTableRowsContaining(string target, string tablecontents)
        {
            List<string> rows = new List<string>();
            int startfrom = 0;
            do
            {
                string row = GetInnerHTML("<tr", "</td></tr>", tablecontents.Trim(), ref startfrom).TrimStart();
                if (row.StartsWith(target))
                {
                    Debug.WriteLine(row);
                    rows.Add(row);
                }
                else
                {
                    Debug.WriteLine("Threw away:" + row);
                }
            }
            while (startfrom >= 0 && startfrom < tablecontents.Length);
            return rows;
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
                string looky = html.Substring(tagstart, start - tagstart);
                int end = html.IndexOf(closetag, start);
                if (end > start)
                {
                    innerhtml = html.Substring(start, end - start);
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
                    innerhtml = html.Substring(start, end - start);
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
            private static readonly char[] ILLEGALCHARS = new char[] { '-', ' ', '?', '(', ')', '/', ',' };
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
                    this.VALID = true;
                }
            }

            private string MakeValidName(string rawname)//UNDONE
            {
                string working = rawname.ReplaceAllWith(ILLEGALCHARS, '_');
                return working;

            }

            public static string Innertext(string v)
            {
                string innertext = v;
                // regex which match tags
                System.Text.RegularExpressions.Regex rx = new System.Text.RegularExpressions.Regex("<[^>]*>");
                // replace all matches with empty strin
                innertext = rx.Replace(v, "");
                return innertext.Trim();
            }

            internal string ToCSharpString(int prefixtabcount, string? EOL = null)
            {
                string tabs = new string('\t', prefixtabcount);
                if (EOL == null)
                    EOL = Environment.NewLine;
                string CSS = $"{tabs}public const int {TagName} = 0x{TagValue:x05};{EOL}";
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
        }

        [DebuggerDisplay("{ToString()}")]
        internal class TABLEROW
        {
            public string[] COLUMNS { get; private set; } = new string[0];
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

            private string[] GetCleanedColumns(string html)
            {
                string[] rawcols = html.Split(COLUMNDELIMITER, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                string[] cleanedcolumns = new string[rawcols.Length];
                for (int i = 0; i < rawcols.Length; i++)
                {
                    string cleaned = rawcols[i].Trim().RightOf("<tr").TrimStart("> ".ToCharArray());
                    cleanedcolumns[i] = cleaned;
                }
                return cleanedcolumns;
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
            public List<TABLEROW> ROWS { get; } = new List<TABLEROW>(0);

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

            private List<TABLEROW> GetAllRowsWith(string requiredtext, string outerhtml)
            {
                List<TABLEROW> rows = GetAllHTML_Rows(outerhtml);
                List<TABLEROW> filtered = new List<TABLEROW>(rows.Count);
                foreach (TABLEROW row in rows)
                {
                    if (row.Contains(requiredtext, requiredcolindex: TAGNAME.REQUIRED_HEXVALUEROW_IDX))
                        filtered.Add(row);
                }
                return filtered;
            }

            private List<TABLEROW> GetAllHTML_Rows(string outerhtml)
            {
                List<TABLEROW> tablerows = new List<TABLEROW>(outerhtml.CountOf("</tr>"));
                int rowstart = outerhtml.IndexOf("<tr");
                int startingfrom = 0;
                while (startingfrom >= 0)
                {
                    string rowhtml = GetOuterHTML("<tr", "</tr>", outerhtml, ref startingfrom);
                    TABLEROW row = new TABLEROW(rowhtml);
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
                    int closingbrace = html.IndexOf('>');
                    string tabletag = HTML_TABLE.GetfullOpeningTag(tagname: "table", html);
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
                        //attrvalue = html.Substring(openingquotepos, (closequotepos - openingquotepos));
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

    internal class ENUM
    {
        public string NAME { get; } = "unnamed, so far!";
        private List<ENUMERATION> ENUMDAUMs = new List<ENUMERATION>(0);

        public ENUM(HTML_TABLE html_table)
        {
            NAME = html_table.TITLEATTR.Replace(" ", "_");
            foreach (var tablerow in html_table.ROWS)
            {
                ENUMERATION enumdatum = new ENUMERATION(tablerow);
                if (!ENUMDAUMs.Contains(enumdatum))//FRED already named...
                    ENUMDAUMs.Add(enumdatum);
                else 
                {
                    //var duplicate = ENUMDAUMs.Find(e => e.NAME == enumdatum.NAME && e.INTVALUE == enumdatum.INTVALUE);
                    var duplicate = ENUMDAUMs.Find(e => enumdatum.IdenticalTo(e));
                    if (duplicate == null) //FRED no exact duplicate found so resolve by name, otherwise skip it.
                    {
                        enumdatum.DeconflictName();
                        ENUMDAUMs.Add(enumdatum);
                    }
                    else
                    {
                        Debug.WriteLine($"Skipping {enumdatum} since it exactly duplicates another!");
                    }
                }

            }
        }


        internal string ToCSS(string tabs)
        {
            string enums = "";
            foreach (var enumdatum in this.ENUMDAUMs)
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

        private class ENUMERATION : IEquatable<ENUMERATION>
        {
            private static readonly char[] ILLEGALCHARS = new char[]{ '-', ' ', '?', '(', ')', '/', ','};

            public int INTVALUE { get; private set; }
            public string NAME { get; private set; }
            public ENUMERATION(TABLEROW tablerow)
            {
                this.INTVALUE = this.ToInt(tablerow.COLUMNS[0]);
                string rawname = tablerow.COLUMNS[1];
                rawname = Regex.Replace(rawname, @"<[^>]*>", String.Empty);
                this.NAME = CreatValidName(rawname.Trim("= ".ToCharArray()));
            }

            private string CreatValidName(string v)
            {
                if (v.Contains('-'))
                //if (v.ContainsAny(ILLEGALCHARS))// ((v == "IPTC-NAA" || v == "Opto-ElectricConvFactor" || v == "TIFF-EPStandardID" || v == "SamsungRawUnknown?" || v == "TIFF-EPStandardID" || v == ""))
                {
                }
                string working = v.ReplaceAllWith(ILLEGALCHARS, '_');
                working = working.Replace("&amp;", "_");
                //if (v.ContainsAny(ILLEGALCHARS))
                //{
                //    char legalchar = '_';//FRED could also be ''...
                //    foreach (char illegalchar in ILLEGALCHARS)
                //    {
                //        if(working.Contains(illegalchar))
                //            working = working.Replace(illegalchar, legalchar);
                //    }
                //}
                //if (v != working)
                //{
                //    Debug.WriteLine($"GotoImgLocation.ENUM.ENUMERATION.CreatValidName()::Changed '{v}' to '{working}'");
                //}

                return working;
            }

            private int ToInt(string v)
            {
                String plaintext  = Regex.Replace(v, @"<[^>]*>", String.Empty).Trim();

                int value = -1;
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

            public bool Equals(ENUMERATION? other)
            {
                bool equal =false;//FRED until other is proven != null
                if (((other is not null)))
                {
                    equal = (this.NAME == other.NAME);// || this.IntValue == other.IntValue);
                }

                return equal;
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
        }
    }
}
