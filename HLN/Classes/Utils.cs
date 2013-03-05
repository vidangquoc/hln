using System;
using System.Net;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Drawing.Drawing2D;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;

namespace HLN.Classes
{
    class Utils
    {
        public static String RemoveDiacritics(String s)
        {
            String normalizedString = s.Normalize(NormalizationForm.FormD);
            StringBuilder stringBuilder = new StringBuilder();

            for (int i = 0; i < normalizedString.Length; i++)
            {
                Char c = normalizedString[i];
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    stringBuilder.Append(c);
            }

            return stringBuilder.ToString();
        }

        public static Font ChangeFontSize(Font font, float fontSize)
        {
            if (font != null)
            {
                float currentSize = font.Size;
                if (currentSize != fontSize)
                {
                    font = new Font(font.Name, fontSize,
                        font.Style, font.Unit,
                        font.GdiCharSet, font.GdiVerticalFont);
                }
            }
            return font;
        }

        public static List<byte> GetUrlContent(string url, Encoding encoding, int timeOut = 0)
        {
            WebRequest request = WebRequest.Create(url);
            if (timeOut != 0) request.Timeout = timeOut;
            WebResponse response = null;
            List<byte> list = new List<byte>();
            Byte b;

            try
            {
                response = request.GetResponse();
            }
            catch (WebException e)
            {
                //cannot access url
                return list;
            }
            BinaryReader r = new BinaryReader(response.GetResponseStream(), encoding);
            try
            {
                while (true)
                {
                    b = r.ReadByte();
                    list.Add(b);
                }
            }
            catch (EndOfStreamException ex)
            {
                //do nothing
            }
            return list;
        }

        public static void WriteBytesToFile(byte[] bytes, string filePath)
        {
            FileStream fileStream = new FileStream(filePath, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(fileStream);
            foreach (Byte b in bytes)
            {
                writer.Write(b);
            }
            fileStream.Close();
            writer.Close();            
        }

        public static byte[] GetBytesFromFile(string fullPath)
        {
            if (File.Exists(fullPath))
            {
                FileStream fs = File.OpenRead(fullPath);
                byte[] bytes = new byte[fs.Length];
                fs.Read(bytes, 0, Convert.ToInt32(fs.Length));
                fs.Close();
                return bytes;
            }
            else
            {
                return new byte[0];
            }
        }

        public static Color GetShadowColor(Color textColor)
        {
            if (textColor.ToArgb() == Color.White.ToArgb())
            {
                return Color.Gray;
            }
            else 
            {
                return Color.LightGray;
            }
        }

        public static void Draw3DText( Graphics graphics, SolidBrush shadowBrush, SolidBrush textBrush, Font font, string text, int x, int y, int textStyle = 1, bool effect = false, int effectCenterColor = -1, int effectEdgeColor = -1, bool transparentBackground = false) 
        {            
            if (transparentBackground)
            {
                graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit; // Other choices may by TextRenderingHint.ClearTypeGridFit, TextRenderingHint.SingleBitPerPixel                
            }

            if (text == "") text = " ";// prevent error if text is empty
            if (font.Size <= 15) textStyle = 0; // if font is too small, disable shadow effect

            if (textStyle == 1)// draw shadow text
            {
                if (effect) // if background effect is enabled
                {
                    // Create a path that consists of a single ellipse.
                    SizeF size = graphics.MeasureString(text, font);
                    int deltaX = Convert.ToInt32(size.Width / 2);
                    int deltaY = Convert.ToInt32(size.Height / 2);
                    Rectangle rect = new Rectangle(x - deltaX, y - deltaY, 2 * Convert.ToInt32(size.Width), 2 * Convert.ToInt32(size.Height));
                    GraphicsPath path = new GraphicsPath();
                    path.AddEllipse(rect);
                    // Use the path to construct a brush.
                    PathGradientBrush pthGrBrush = new PathGradientBrush(path);
                    // Set the color at the center of the path to white.
                    pthGrBrush.CenterColor = Color.FromArgb(effectCenterColor);
                    // Set the color along the entire boundary of the path to aqua.
                    Color[] colors = { Color.FromArgb(effectEdgeColor) };
                    pthGrBrush.SurroundColors = colors;
                    graphics.FillEllipse(pthGrBrush, rect);
                }
                int sharp = 20;
                for (int j = 1; j <= sharp; j++)
                {
                    graphics.DrawString(text, font, shadowBrush, x - (1.2f + j / sharp), y - (1.2f + j / sharp));
                }
            }
            graphics.DrawString(text, font, textBrush, x, y); // draw text

        }        
        public static void Shuffle<T>( IList<T> list)  
        {  
            Random rng = new Random();  
            int n = list.Count;  
            while (n > 1) {  
                n--;  
                int k = rng.Next(n + 1);  
                T value = list[k];  
                list[k] = list[n];  
                list[n] = value;  
            }  
        }

        public static string CreateMediaFileName(string soundPath, string baseFileName, string extention, int startIndex = 0)
        {
            string fileName = "";
            string filePath = "";
            int i = startIndex;
            do
            {
                fileName = baseFileName + (i != 0 ? "_" + i.ToString() : "") + extention;
                filePath = Path.Combine(soundPath, fileName);
                i++;
            } while (File.Exists(filePath));
            return fileName;
        }

        public static DateTime StringToDateTime(string str)
        {
            return DateTime.ParseExact(str, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        }

        public static Image ImageFromBytes(byte[] bytes)
        {                       
            MemoryStream ms = new MemoryStream(bytes, 0, bytes.Length);
            ms.Write(bytes, 0, bytes.Length);
            Image image = Image.FromStream(ms,true);
            return image;
        }

        public static bool IsExpression( string text )
        {
            return Regex.Match(text, @"\s").Success;
        }

        public static void LogException( Exception ex )
        {
            string filePath = Path.Combine(Path.Combine(Common.AppPath, "Log"), "Error.log");
            FileInfo fileInfo = new FileInfo(filePath);            
            if (!File.Exists(filePath) || fileInfo.Length > 1000000)
            {
                FileStream stream = File.Create(filePath);                
                stream.Dispose();
            }            
            StreamWriter writer = File.AppendText(filePath);
            writer.WriteLine();
            writer.WriteLine("-----------------");
            writer.WriteLine();
            writer.WriteLine(ex.ToString());            
            writer.WriteLine("HelpLink: " + ex.HelpLink);       
            writer.Dispose();
        }

        public static void LogString(String str) 
        {
            string filePath = Path.Combine(Path.Combine(Common.AppPath, "Log"), "Log.log");
            FileInfo fileInfo = new FileInfo(filePath);
            if (!File.Exists(filePath) || fileInfo.Length > 1000000)
            {
                FileStream stream = File.Create(filePath);
                stream.Dispose();
            }

            StreamWriter writer = File.AppendText(filePath);
            writer.WriteLine();
            writer.WriteLine("-----------------");
            writer.WriteLine();
            writer.WriteLine(DateTime.Now.ToString());
            writer.WriteLine(str);            
            writer.Dispose();
        }
    }
}