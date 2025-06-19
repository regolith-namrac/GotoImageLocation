using System.Diagnostics;

namespace GotoImgLocation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            bool usablefiletype = false;
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            bool isaFile = e.Data.GetDataPresent(DataFormats.FileDrop);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            if (isaFile)
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                foreach (string file in files)
                {
                    var ext = Path.GetExtension(file);
                    usablefiletype = (ext == ".png" || ext == ".jpg");
                    if (false == usablefiletype)
                    {
                        Debug.WriteLine($"{file} is nether .jpg || .png");
                        break;
                    }
                }
            }
            if(usablefiletype)
                e.Effect = DragDropEffects.All;
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {

        }
    }
}
