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
                               //string outputfile = @"C:\Users\geno\source\repos\GotoImgLocation\ExifHexTagsandEnums.cs";
                               //string tagsfile = @"C:\Users\geno\source\repos\GotoImgLocation\page2parse.html";
                               //ExifHexTagsBuilder test = new(inputfile: tagsfile, outputfile, overwriteexisting: true);
                               //test.WriteCSS();

            //#pragma warning disable IDE0059 // Unnecessary assignment of a value
            //            GPSIMAGEFILE test = new(@"C:\Users\geno\OneDrive\Pictures\Camera imports\2025-07-11\20250531_113047.jpg");
            //#pragma warning restore IDE0059 // Unnecessary assignment of a value

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}