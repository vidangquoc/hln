using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HLN.Classes;

namespace HLN.Forms
{
    public partial class FormMini : Form
    {
        private Graphics graphics = null;        
        SolidBrush textBrush = null;
        private SolidBrush shadowBrush = null;

        public FormMini()
        {
            InitializeComponent();
            graphics = this.CreateGraphics(); 
            this.Width = 0;
            this.Height = 0;
        }

        public void ShowWord(string word)
        {
            Font font = this.Font;
            //calculate form size
            SizeF size = graphics.MeasureString(word, this.Font);
            if (size.Width > Screen.PrimaryScreen.Bounds.Width)
            {
                int fontSize = Convert.ToInt32(Screen.PrimaryScreen.Bounds.Width * font.Size / size.Width);
                font = Utils.ChangeFontSize(font, fontSize);
                size = graphics.MeasureString(word, font);
            }
            this.Width = Convert.ToInt32(size.Width);
            this.Height = Convert.ToInt32(size.Height) + 3;
            //clear graphic interface           
            graphics.Clear(Color.FromArgb(Common.configuration.WordPlayingBackColor));
            //draw string
            Utils.Draw3DText(graphics, shadowBrush, textBrush, font, word, 0, 0, Common.configuration.WordPlayingType, Common.configuration.WordPlayingEffect, Common.configuration.WordPlayingEffectColor, Common.configuration.WordPlayingBackColor);
        }

        public void SetConfiguration()
        {
            Color textColor = Color.FromArgb(Common.configuration.WordPlayingForeColor);
            this.shadowBrush = new SolidBrush(Color.FromArgb(Common.configuration.WordPlayingShadowColor));
            this.textBrush = new SolidBrush(textColor);            
            this.Font = Utils.ChangeFontSize(this.Font, Common.configuration.WordPlayingFontSize);
            this.BackColor = Color.FromArgb(Common.configuration.WordPlayingBackColor);
        }
    }
}
