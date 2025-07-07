using Microsoft.VisualBasic.ApplicationServices;

using System.Diagnostics;

namespace GotoImgLocation
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //string testhtml = "<table title=\"EXIF Tags\" class=\"consts\" cellspacing=\"1\">";
            //string ttabletag = HTML_TABLE.GetfullOpeningTag("table", html: testhtml);
            //Debug.Assert(ttabletag == testhtml);
            string tagsfile = @"C:\Users\geno\source\repos\GotoImgLocation\page2parse.html";
            ExifHexTagsBuilder builder = new ExifHexTagsBuilder(inputfile: tagsfile, outputfile: @"C:\Users\geno\source\repos\GotoImgLocation\ExifHexTagsandEnums.cs");
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}