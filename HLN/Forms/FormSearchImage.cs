using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HLN.Classes;
using System.IO;
using System.Text.RegularExpressions;

namespace HLN.Forms
{
    public partial class FormSearchImage : Form
    {
        List<string> ImageSources = null;
        Word CurrentWord = new Word();
        int CurrentIndex = 0;
        Dictionary<int, List<byte>> ImageCache = null;
        public FormSearchImage(int wordId)
        {
            InitializeComponent();
            this.ImageCache = new Dictionary<int, List<byte>>();
            this.CurrentWord = this.CurrentWord.Load(wordId);
            this.GetImageSource();
            this.ShowCurrentImage();            
        }

        private void GetImageSource()
        {
            List<string> imageSources = new List<string>();
            imageSources.Add("http://hoclanho.com/images/layout/ajax_indicator1.gif");
            imageSources.Add("http://hoclanho.com/images/layout/ajax_indicator.gif");
            imageSources.Add("http://hoclanho.com/images/layout/ajax_loader.gif");
            imageSources.Add("http://hoclanho.com/images/layout/logo_heartlink.gif");
            this.ImageSources = imageSources;
        }                              

        private void ShowCurrentImage()
        {
            List<byte> imageBytes = this.GetImageData(this.CurrentIndex);
            byte[] bytes = imageBytes.ToArray();
            if (bytes.Length != 0)
            {
                pictureBox.Image = Utils.ImageFromBytes(bytes);
            }
            else
            {
                pictureBox.ImageLocation = "no_image.gif";
            }
        }

        private List<byte> GetImageData(int index)
        {         
            if( !this.ImageCache.ContainsKey(index) )
            {                
                this.ImageCache[index] = Utils.GetUrlContent(this.ImageSources[index], new ASCIIEncoding()); 
            }
            return ImageCache[index];
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            this.CurrentIndex++;
            if (this.CurrentIndex >= this.ImageSources.Count)
            {
                this.CurrentIndex = 0;
            }
            this.ShowCurrentImage();
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            this.CurrentIndex--;
            if (this.CurrentIndex < 0)
            {
                this.CurrentIndex = this.ImageSources.Count - 1;
            }
            this.ShowCurrentImage();
        }

        private void buttonChoose_Click(object sender, EventArgs e)
        {
            string imagePath = Path.Combine(Path.Combine(Common.LiveDataPath, "images"), this.CurrentWord.CategoryId.ToString());
            if (!Directory.Exists(imagePath))
            {
                Directory.CreateDirectory(imagePath);
            }
            //
            Uri uri = new Uri(this.ImageSources[this.CurrentIndex]);
            string fileName = Path.GetFileName(uri.LocalPath);
            FileInfo fileInfo = new FileInfo(fileName);
            string extension = fileInfo.Extension;            
            // Delete old image
            string oldImage = Path.Combine(Common.LiveDataPath, this.CurrentWord.Image);
            if (File.Exists(oldImage))
            {
                File.Delete(oldImage);
            }
            // Write new image data
            Regex reg = new Regex(@"[^a-zA-Z0-9]");
            string file = reg.Replace(Utils.RemoveDiacritics(this.CurrentWord.EnglishWord), "_") + extension;
            string filePath = Path.Combine(imagePath, file);
            File.WriteAllBytes(filePath, this.ImageCache[this.CurrentIndex].ToArray());
            this.CurrentWord.Image = Path.Combine(Path.Combine("images",this.CurrentWord.CategoryId.ToString()), file);
            this.CurrentWord.Save();
            this.Close();
        }
    }
}
