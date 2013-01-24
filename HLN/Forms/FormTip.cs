using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HLN.Classes;
using System.Threading;
using Gma.UserActivityMonitor;

namespace HLN.Forms
{
    public partial class FormTip : Form
    {
        [System.Runtime.InteropServices.DllImport("Shell32.dll")]
        private static extern int SHChangeNotify(int eventId, int flags, IntPtr item1, IntPtr item2);
 
        delegate void DisplayWordCallBack(Word word);
        delegate void PlaySoundCallBack(byte[] soundBytes);
        private IrrKlang.ISoundEngine SoundEngine;
        private IrrKlang.ISound CurrentPlayingSound;
        private Graphics graphics = null;
        private SolidBrush textBrush = null;
        private SolidBrush shadowBrush = null;
        private WordList ListOfWords = null;
        private int CurrentWordIndex = 0;
        private Thread PlaySoundThread = null;
        private Thread PlayWordThread = null;
        private Thread SetTimeToDrawWordThread = null;
        private bool PauseSlide = false;

        private int InitWidth = 0;
        private int InitHeight = 0;
        private int widthOfBorders = -1;// total width of borders
        private int heightOfBorders = -1;// total heights of borders
        private bool meaningShown = false; // flag specifying if word meaning is shown at least once
        private Rectangle drawingRectangle = new Rectangle();

        private bool Initialized = false;
       
        public FormTip()
        {
            InitializeComponent();
            Initialize();
        }

        private void Initialize()
        {                    
            SoundEngine = new IrrKlang.ISoundEngine();            
            ListOfWords = new WordList();
            ListOfWords.GetRandomWords(2000, false);            
            this.ApplyConfiguration();
            this.InitWidth = this.Width;
            this.InitHeight = this.Height;            
            this.OrganizeComponents();
            this.BackColor = Color.Lime;
            this.TransparencyKey = Color.Lime;
            this.panelDisplayWord.BackColor = Color.Lime;            
            HookManager.MouseMove += HookManager_MouseMove;            
            this.Initialized = true;
        }

        public void ApplyConfiguration()
        {
            //position word wall            
            this.SetBounds(0, 0, Common.configuration.WallWidth, Common.configuration.WallHeight);
            this.DesktopLocation = new Point(Common.configuration.WallPositionX, Common.configuration.WallPositionY);            
            //Set configuration            
            Color textColor = Color.FromArgb(Common.configuration.WordPlayingForeColor);
            this.shadowBrush = new SolidBrush(Color.FromArgb(Common.configuration.WordPlayingShadowColor));
            this.textBrush = new SolidBrush(textColor);
            this.panelDisplayWord.Font = Utils.ChangeFontSize(this.Font, Common.configuration.WordPlayingFontSize);
            graphics = this.panelDisplayWord.CreateGraphics();            
        }

        private void AutoSlide()
        {
            if (this.CurrentWordIndex == 0) Thread.Sleep(100);
            //display words in current word list
            while (true)
            {
                while (PauseSlide) //if slide is paused
                {
                    Thread.Sleep(500);
                }                
                Word word = this.ListOfWords.Words[this.CurrentWordIndex];
                DisplayWordCallBack cb = new DisplayWordCallBack(DisplayWord);
                if (!this.IsDisposed) this.Invoke(cb, word);
                Thread.Sleep(TimeSpan.FromSeconds(5));
                this.CurrentWordIndex++;
                if (this.CurrentWordIndex >= this.ListOfWords.Words.Count)
                {
                    this.CurrentWordIndex = 0;
                }
            }
        }
        private void SetTimeToDrawWord(int milliseconds = 1000)
        {
            if (SetTimeToDrawWordThread != null) SetTimeToDrawWordThread.Abort();
            SetTimeToDrawWordThread = new Thread(SetTimeToDrawWordWorker);
            SetTimeToDrawWordThread.Start(milliseconds);
        }
        private void SetTimeToDrawWordWorker(object millisecond)
        {
            if (ListOfWords.Words.Count == 0) return;           
            Thread.Sleep(Convert.ToInt32(millisecond));
            Word word = this.ListOfWords.Words[this.CurrentWordIndex];
            DisplayWordCallBack cb = new DisplayWordCallBack(DisplayWord);
            if (!this.IsDisposed) this.Invoke(cb, word);
            SetTimeToDrawWordThread.Abort();           
        }        

        private void DisplayWord(Word word)
        {                        
            this.DrawWord(word.EnglishWord);            
        }      
        private void OrganizeComponents()
        {           

            int innerWidth = this.Width - this.widthOfBorders;
            int innerHeight = this.Height - this.heightOfBorders;
            if (this.FormBorderStyle == System.Windows.Forms.FormBorderStyle.None)
            {
                innerWidth = this.Width;
                innerHeight = this.Height;
            }
            this.panelDisplayWord.SetBounds(0, 0, innerWidth, innerHeight);
            this.panelControl.SetBounds((innerWidth - panelControl.Width) / 2, panelDisplayWord.Height - this.panelControl.Height, this.panelControl.Width, this.panelControl.Height);
            if (this.graphics != null) this.graphics.Dispose();
            this.graphics = panelDisplayWord.CreateGraphics();
            if ( ListOfWords.Words.Count > 0 )  this.DisplayWord(this.ListOfWords.Words[CurrentWordIndex]);            
        }

        private void DrawWord(string word)
        {
            Font font = this.panelDisplayWord.Font;
            //calculate form size
            SizeF size = graphics.MeasureString(word, font);
            //clear graphic interface            
            graphics.Clear(Color.Lime);
            if (word != "")
            {
                //draw string                        
                if (size.Width > this.panelDisplayWord.Width)
                {
                    int fontSize = Convert.ToInt32(this.panelDisplayWord.Width * font.Size / size.Width);
                    font = Utils.ChangeFontSize(font, fontSize);
                    size = graphics.MeasureString(word, font);
                }
                int x = Convert.ToInt32((this.panelDisplayWord.Width - size.Width) / 2);
                int y = Convert.ToInt32((this.panelDisplayWord.Height - size.Height) / 2);
                Utils.Draw3DText(graphics, shadowBrush, textBrush, font, word, x, y, Common.configuration.WordPlayingType, Common.configuration.WordPlayingEffect, Common.configuration.WordPlayingEffectColor, Common.configuration.WordPlayingBackColor);
                //
                this.drawingRectangle.X = this.Location.X + this.panelDisplayWord.Location.X + x;
                this.drawingRectangle.Y = this.Location.Y + this.panelDisplayWord.Location.Y + y;                
                this.drawingRectangle.Width = Convert.ToInt32(size.Width);
                this.drawingRectangle.Height = Convert.ToInt32(size.Height);
            }
        }       

        private void PlayWordSound(object inWord)
        {
            Word word = (Word)inWord;
            if (word.Sound1 == "") // try to reload sound data first
            {
                word = word.Load(word.Id);
                word.GetWordSoundBytes();
            }
            PlaySoundCallBack cb = new PlaySoundCallBack(PlaySound);
            //play sound1
            if (word.ByteSound1.Length != 0)
            {
                if (!this.IsDisposed) this.Invoke(cb, word.ByteSound1);
            }
            //play sound2
            if (word.ByteSound2.Length != 0)
            {
                if (!this.IsDisposed) this.Invoke(cb, word.ByteSound2);
            }
        }

        private void PlaySound(byte[] soundBytes)
        {
            SoundEngine.RemoveAllSoundSources();
            IrrKlang.ISoundSource source = SoundEngine.AddSoundSourceFromMemory(soundBytes, "source");
            CurrentPlayingSound = SoundEngine.Play2D("source");            
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            if (ListOfWords.Words.Count == 0) return;
            this.CurrentWordIndex++;
            if (this.CurrentWordIndex >= this.ListOfWords.Words.Count)
            {                
                this.CurrentWordIndex = 0;
            }
            this.DisplayWord(this.ListOfWords.Words[this.CurrentWordIndex]);
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            if (ListOfWords.Words.Count == 0) return;            
            this.CurrentWordIndex--;
            if (this.CurrentWordIndex < 0 )
            {
                this.CurrentWordIndex = this.ListOfWords.Words.Count - 1;
            }
            this.DisplayWord(this.ListOfWords.Words[this.CurrentWordIndex]);
        }

        private void FormTip_Resize(object sender, EventArgs e)
        {
            if (this.Initialized)
            {
                this.OrganizeComponents();                
            }            
        }

        private void FormTip_Load(object sender, EventArgs e)
        {            
            //play words
            if (ListOfWords.Words.Count == 0) return;            
            if (PlayWordThread != null) PlayWordThread.Abort();
            PlayWordThread = new Thread(AutoSlide);
            PlayWordThread.Start();            
        }

        private void buttonRead_Click(object sender, EventArgs e)
        {
            if (ListOfWords.Words.Count == 0) return;
            Word word = this.ListOfWords.Words[this.CurrentWordIndex];
            word.GetWordSoundBytes();
            this.PlayWordSound(word);            
        }

        private void buttonView_Click(object sender, EventArgs e)
        {          
            if (ListOfWords.Words.Count == 0) return;
            Point point = new Point();
            point.X = Cursor.Position.X - this.Left;
            point.Y = Cursor.Position.Y - this.Top - 30;
            Word word = this.ListOfWords.Words[this.CurrentWordIndex];
            toolTip.Show(word.MotherLangMeaning, this, point);
        }

        private void buttonView_MouseLeave(object sender, EventArgs e)
        {
            toolTip.Hide(this);
        }

        private void SaveWallConfig()
        {
            Point desktopLocation = this.DesktopLocation;
            Common.configuration.WallPositionX = desktopLocation.X;
            Common.configuration.WallPositionY = desktopLocation.Y;
            Common.configuration.WallWidth = this.Bounds.Width;
            Common.configuration.WallHeight = this.Bounds.Height;
            Common.configuration.Save();
        }

        private void FormTip_ResizeEnd(object sender, EventArgs e)
        {
            if (this.Initialized)
            {                
                this.SaveWallConfig();
            }
        }

        private void FormTip_Move(object sender, EventArgs e)
        {            
            if (this.Initialized)
            {
                this.SaveWallConfig();
                this.SetTimeToDrawWord(100);// re-draw word so that the drawing area is updated
            }
        }

        private void FormTip_Activated(object sender, EventArgs e)
        {            
            if (this.widthOfBorders == -1) // when form is initialized
            {
                this.FormBorderStyle = FormBorderStyle.SizableToolWindow;
                this.widthOfBorders = this.Width - this.InitWidth;
                this.heightOfBorders = this.Height - this.InitHeight;
                this.OrganizeComponents();
                this.SetTimeToDrawWord(100);
                this.FormBorderStyle = FormBorderStyle.None;
            }
        }

        private void FormTip_Deactivate(object sender, EventArgs e)
        {
            if (ListOfWords.Words.Count == 0) return;
            this.PauseSlide = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.panelControl.Visible = false;
            this.labelWordMeaning.Visible = false;
            //refresh desktop
            SHChangeNotify(0x8000000, 0x1000, IntPtr.Zero, IntPtr.Zero);
            this.SetTimeToDrawWord(100);// re-draw word
        }

        private void panelDisplayWord_Click(object sender, EventArgs e)
        {
            if (this.FormBorderStyle == FormBorderStyle.None) // if form is not active
            {
                this.PauseSlide = true;
                this.FormBorderStyle = FormBorderStyle.SizableToolWindow;
                this.panelControl.Visible = true;
                //refresh desktop
                SHChangeNotify(0x8000000, 0x1000, IntPtr.Zero, IntPtr.Zero);
                this.SetTimeToDrawWord(100);// re-draw word
            }
        }        

        private void HookManager_MouseMove(object sender, MouseEventArgs e)
        {            
            if (ListOfWords.Words.Count == 0 || this.IsDisposed) return;
            
            if (drawingRectangle.Contains(Cursor.Position)) // if mouse is moving inside drawing area
            {                                
                this.PauseSlide = true;
                Point point = new Point();
                point.X = drawingRectangle.Location.X - this.Left + 18;
                point.Y = drawingRectangle.Location.Y - this.Top - 5;
                labelWordMeaning.Location = point;
                Word word = this.ListOfWords.Words[this.CurrentWordIndex];
                labelWordMeaning.Text = word.MotherLangMeaning;                
                labelWordMeaning.Visible = true;
                if (!this.meaningShown)
                {
                    this.meaningShown = true;
                    this.SetTimeToDrawWord(100); // re-draw word
                }
            }
            else // if mouse is moving ouside drawing area
            {
                labelWordMeaning.Visible = false;
                if (this.FormBorderStyle == FormBorderStyle.None) // if form is not active
                {
                    this.PauseSlide = false;
                }
            }
        }

            
    }
}
