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
    public delegate void FormMaxClosingCallBack();
    public delegate void FormMaxMouseDownCallBack();
    public delegate void FormMaxMouseUpCallBack();

    public partial class FormMax : Form
    {
        private Graphics graphics = null;
        private SolidBrush textBrush = null;
        private SolidBrush shadowBrush = null;
        private FormMaxClosingCallBack closingCallback = null;
        private FormMaxMouseDownCallBack mouseDownCallback = null;
        private FormMaxMouseUpCallBack mouseUpCallback = null;
        public FormMax()
        {
            InitializeComponent();            
        }

        public void ShowWord(string word)
        {            
            Font font = this.Font;
            //calculate form size
            SizeF size = graphics.MeasureString(word, font);    
            //clear graphic interface           
            graphics.Clear(Color.FromArgb(Common.configuration.WordPlayingBackColor));
            //draw string                        
            if (size.Width > this.Width)
            {
                int fontSize = Convert.ToInt32(this.Width * font.Size / size.Width);
                font = Utils.ChangeFontSize(font, fontSize);
                size = graphics.MeasureString(word, font); 
            }
            int x = Convert.ToInt32((this.Width - size.Width) / 2);
            int y = Convert.ToInt32((this.Height - size.Height) / 2);

            Utils.Draw3DText(graphics, shadowBrush, textBrush, font, word, x, y, Common.configuration.WordPlayingType, Common.configuration.WordPlayingEffect, Common.configuration.WordPlayingEffectColor, Common.configuration.WordPlayingBackColor);            
        }

        public void SetConfiguration()
        {
            Color textColor = Color.FromArgb(Common.configuration.WordPlayingForeColor);
            this.textBrush = new SolidBrush(textColor);
            this.shadowBrush = new SolidBrush(Color.FromArgb(Common.configuration.WordPlayingShadowColor));          
            this.Font = Utils.ChangeFontSize(this.Font, Common.configuration.WordPlayingFontSize);
            this.BackColor = Color.FromArgb(Common.configuration.WordPlayingBackColor);
            //
            this.Width = Screen.PrimaryScreen.Bounds.Width;
            this.Height = Screen.PrimaryScreen.Bounds.Height;
            graphics = this.CreateGraphics();
        }

        public void SetClosingCallback(FormMaxClosingCallBack callback)
        {
            this.closingCallback = callback;
        }

        public void SetMouseDownCallback(FormMaxMouseDownCallBack callback)
        {
            this.mouseDownCallback = callback;
        }

        public void SetMouseUpCallback(FormMaxMouseUpCallBack callback)
        {
            this.mouseUpCallback = callback;
        }

        private void FormMax_DoubleClick(object sender, EventArgs e)
        {
            this.Hide();
            if (this.closingCallback != null) this.closingCallback();
        }

        private void FormMax_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) 
            { 
                this.Hide();
                if (this.closingCallback != null) this.closingCallback();
            }            
        }

        private void FormMax_MouseDown(object sender, MouseEventArgs e)
        {            
            if (this.mouseDownCallback != null) this.mouseDownCallback();
        }

        private void FormMax_MouseUp(object sender, MouseEventArgs e)
        {
            if (this.mouseUpCallback != null) this.mouseUpCallback();
        }
    }
}
