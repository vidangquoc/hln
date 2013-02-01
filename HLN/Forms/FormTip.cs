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
        delegate void DisplayWordCallBack(Word word);
        delegate void PlaySoundCallBack(byte[] soundBytes);
        private IrrKlang.ISoundEngine SoundEngine;
        private IrrKlang.ISound CurrentPlayingSound;
        private Graphics Graphics = null;
        private SolidBrush TextBrush = null;
        private SolidBrush ShadowBrush = null;
        private WordList ListOfWords = null;
        private int CurrentWordIndex = 0;
        private Thread PlaySoundThread = null;
        private Thread AutoSlideThread = null;
        private Thread SetTimeToDrawWordThread = null;
        private bool PauseSlide = false;
        private bool SlidePlaySecondSound = false;        
        private int WidthOfBorders = -1;// total width of borders
        private int HeightOfBorders = -1;// total heights of borders
        private int TitleHeight = -1;
        private bool MeaningShown = false; // flag specifying if word meaning is shown at least once
        private Rectangle DrawingArea;        
        private bool Initialized = false;
        
        public FormTip()
        {
            InitializeComponent();
            Initialize();
        }

        private void Initialize()
        {                    
            SoundEngine = new IrrKlang.ISoundEngine();
            this.LoadWords();
            this.SetInitialLocationAndSize();            
            this.BackColor = Color.Lime;
            this.TransparencyKey = Color.Lime;
            this.panelDisplayWord.BackColor = Color.Lime;
            HookManager.MouseMove += HookManager_MouseMove;
            HookManager.MouseClick += HookManager_MouseClick;
            this.ApplyConfiguration();            
            this.OrganizeComponents();
            this.Initialized = true;
        }

        private void LoadWords()
        {
            ListOfWords = new WordList();
            ListOfWords.GetRandomWords(Common.configuration.WallMaxNumberOfWords, false);
            ListOfWords.GetWordSoundBytes(); // load sound data
            this.CurrentWordIndex = 0;
        }

        public void ApplyConfiguration()
        {                        
            this.ShadowBrush = new SolidBrush(Color.FromArgb(Common.configuration.WallShadowColor));
            this.TextBrush = new SolidBrush(Color.FromArgb(Common.configuration.WallForeColor));
            this.panelDisplayWord.Font = Utils.ChangeFontSize(this.Font, Common.configuration.WallFontSize);
            this.Graphics = this.panelDisplayWord.CreateGraphics();            
        }

        private void OrganizeComponents()
        {

            int innerWidth = this.Width - this.WidthOfBorders;
            int innerHeight = this.Height - this.HeightOfBorders;
            if (this.FormBorderStyle == System.Windows.Forms.FormBorderStyle.None)
            {
                innerWidth = this.Width;
                innerHeight = this.Height;
            }
            this.panelDisplayWord.SetBounds(0, 0, innerWidth, innerHeight);
            this.panelControl.SetBounds((innerWidth - panelControl.Width) / 2, panelDisplayWord.Height - this.panelControl.Height, this.panelControl.Width, this.panelControl.Height);
            if (this.Graphics != null) this.Graphics.Dispose();
            this.Graphics = panelDisplayWord.CreateGraphics();
            if (ListOfWords.Words.Count > 0) this.DrawCurrentWord();
        }

        private void AutoSlide()
        {                        
            while (true)
            {
                while (PauseSlide) //if slide is paused
                {
                    Thread.Sleep(10);
                }

                if (!this.SlidePlaySecondSound)
                {                    
                    this.CurrentWordIndex++;
                }
                if (this.CurrentWordIndex >= this.WordCount())
                {
                    this.CurrentWordIndex = 0;
                }

                Word word = this.CurrentWord();
                DisplayWordCallBack cb = new DisplayWordCallBack(SlideDisplayWord);
                if (!this.IsDisposed) this.Invoke(cb, word);                                
                if (CurrentPlayingSound == null || word.ByteSound1.Count() == 0)
                {
                    Thread.Sleep(TimeSpan.FromSeconds(1));//if something wrong with playing previous sound file
                }
                else
                {
                    while (CurrentPlayingSound != null && !CurrentPlayingSound.Finished)
                    {
                        Thread.Sleep(10);//wait for current sound file to finish playing
                    }
                }

                if (!this.SlidePlaySecondSound && word.Sound2 != "")// if current word has two sound files
                {
                    this.SlidePlaySecondSound = true; //next loop -> play second sound of the current word
                }
                else
                {
                    this.SlidePlaySecondSound = false;//next loop -> play first sound of the next word                    
                }


                if (!this.SlidePlaySecondSound)
                {
                    Thread.Sleep(TimeSpan.FromSeconds(Common.configuration.WallPauseTime));                    
                }
                
            }
        }
        private void SetTimeToDrawWord(int milliseconds = 1000)
        {
            if (SetTimeToDrawWordThread != null) SetTimeToDrawWordThread.Abort();
            SetTimeToDrawWordThread = new Thread(SetTimeToDrawWordImplementer);
            SetTimeToDrawWordThread.Start(milliseconds);
        }
        private void SetTimeToDrawWordImplementer(object millisecond)
        {
            if (ListOfWords.Words.Count == 0) return;           
            Thread.Sleep(Convert.ToInt32(millisecond));            
            DisplayWordCallBack cb = new DisplayWordCallBack(DrawWord);
            if (!this.IsDisposed) this.Invoke(cb, this.CurrentWord());
            SetTimeToDrawWordThread.Abort();
        }

        private void SlideDisplayWord(Word word)
        {            
            this.DrawWord(word);
            this.SlidePlayWordSound(word);
            this.DisplayCurrentWordOrder();
        }

        private void SlidePlayWordSound(Word word)
        {
            if (word.Sound1 == "") // try to reload sound data first
            {
                word = word.Load(word.Id);
                word.GetWordSoundBytes();
            }
            //specify which sound file to play
            byte[] soundBytes = new byte[0];

            if (!this.SlidePlaySecondSound && word.ByteSound1.Length != 0)
            {
                soundBytes = word.ByteSound1;
            }
            else if (this.SlidePlaySecondSound && word.ByteSound2.Length != 0)
            {
                soundBytes = word.ByteSound2;
            }

            if (soundBytes.Length != 0)
            {
                SoundEngine.RemoveAllSoundSources();
                IrrKlang.ISoundSource source = SoundEngine.AddSoundSourceFromMemory(soundBytes, "source");
                CurrentPlayingSound = SoundEngine.Play2D("source");
                //if (CurrentPlayingSound != null) CurrentPlayingSound.Volume = CurrentSoundVolum;
            }
        }

        private void DrawWord(Word word)
        {
            this.DrawText(word.EnglishWord);
        }  

        private void DrawText(string word)
        {            
            Font font = this.panelDisplayWord.Font;
            //calculate form size
            SizeF drawingSize = this.Graphics.MeasureString(word, font);
            //clear graphic interface            
            this.Graphics.Clear(Color.Lime);            
            if (word != "")
            {
                //draw string                        
                if (drawingSize.Width > this.panelDisplayWord.Width)
                {
                    int fontSize = Convert.ToInt32(this.panelDisplayWord.Width * font.Size / drawingSize.Width);
                    font = Utils.ChangeFontSize(font, fontSize);
                    drawingSize = this.Graphics.MeasureString(word, font);
                }
                int x = Convert.ToInt32((this.panelDisplayWord.Width - drawingSize.Width) / 2);
                int y = Convert.ToInt32((this.panelDisplayWord.Height - drawingSize.Height) / 2);
                Utils.Draw3DText(this.Graphics, ShadowBrush, this.TextBrush, font, word, x, y, Common.configuration.WallDisplayType);
                //
                this.DrawingArea.X = this.Location.X + this.panelDisplayWord.Location.X + x;
                this.DrawingArea.Y = this.Location.Y + this.panelDisplayWord.Location.Y + y;
                this.DrawingArea.Width = Convert.ToInt32(drawingSize.Width);
                this.DrawingArea.Height = Convert.ToInt32(drawingSize.Height);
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
            //play sound1
            if (word.ByteSound1.Length != 0)
            {                
                this.PlaySound(word.ByteSound1);
            }
            //play sound2
            if (word.ByteSound2.Length != 0)
            {             
                this.PlaySound(word.ByteSound2);
            }
        }

        private void ManualPlayWordSound(object inWord)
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
                // wait for the first sound1 to finish
                while (CurrentPlayingSound != null && !this.CurrentPlayingSound.Finished)
                {
                    Thread.Sleep(10);
                }
                if (!this.IsDisposed) this.Invoke(cb, word.ByteSound2);
            }
        }

        private void PlaySound(byte[] soundBytes)
        {
            //CurrentPlayingSound.Stop();
            SoundEngine.RemoveAllSoundSources();
            IrrKlang.ISoundSource source = SoundEngine.AddSoundSourceFromMemory(soundBytes, "source");
            CurrentPlayingSound = SoundEngine.Play2D("source");            
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            if (ListOfWords.IsEmpty()) return;
            this.CurrentWordIndex++;
            if (this.CurrentWordIndex >= this.WordCount())
            {                
                this.CurrentWordIndex = 0;
            }
            this.DrawCurrentWord();            
            this.ThreadManualPlayWordSound(this.CurrentWord());            
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            if (ListOfWords.IsEmpty()) return;            
            this.CurrentWordIndex--;
            if (this.CurrentWordIndex < 0 )
            {
                this.CurrentWordIndex = this.WordCount() - 1;
            }
            this.DrawCurrentWord();            
            this.ThreadManualPlayWordSound(this.CurrentWord());            
        }

        private void ThreadManualPlayWordSound(Word word)
        {
            if (this.PlaySoundThread != null) this.PlaySoundThread.Abort();
            this.PlaySoundThread = new Thread(this.ManualPlayWordSound);
            this.PlaySoundThread.Start(word);
        }

        private void FormTip_Resize(object sender, EventArgs e)
        {
            this.Show();
            if (this.Initialized)
            {
                this.OrganizeComponents();                
            }            
        }

        private void FormTip_Load(object sender, EventArgs e)
        {            
            //play words
            if (ListOfWords.IsEmpty()) return;            
            if (AutoSlideThread != null) AutoSlideThread.Abort();
            AutoSlideThread = new Thread(AutoSlide);
            AutoSlideThread.Start();            
        }

        private void buttonRead_Click(object sender, EventArgs e)
        {
            if (ListOfWords.IsEmpty()) return;            
            this.ThreadManualPlayWordSound(this.CurrentWord());
        }

        private void buttonView_Click(object sender, EventArgs e)
        {
            if (ListOfWords.IsEmpty()) return;
            Point point = new Point();
            point.X = Cursor.Position.X - this.Left;
            point.Y = Cursor.Position.Y - this.Top - 30;            
            toolTip.Show(this.CurrentWord().MotherLangMeaning, this, point);
        }

        private void buttonView_MouseLeave(object sender, EventArgs e)
        {
            toolTip.Hide(this);
        }        

        private void SaveWallConfig()
        {
            Point desktopLocation = this.DesktopLocation;
            Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
            Common.configuration.WallPositionX = Convert.ToDouble(desktopLocation.X - workingArea.X) / workingArea.Width;
            Common.configuration.WallPositionY = Convert.ToDouble(desktopLocation.Y - workingArea.Y) / workingArea.Height;
            Common.configuration.WallWidth = Convert.ToDouble(this.Bounds.Width) / workingArea.Width;
            Common.configuration.WallHeight = Convert.ToDouble(this.Bounds.Height) / workingArea.Height;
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
            if (this.Initialized && this.FormBorderStyle == FormBorderStyle.SizableToolWindow)
            {                
                this.SaveWallConfig();
                this.SetTimeToDrawWord(200);// re-draw word so that the drawing area is updated                
            }
        }        

        private void SetInitialLocationAndSize()
        {            
            int nakedWidth = this.Width; // width of form withoud borders
            int nakedHeight = this.Height; // width of form withoud borders
            this.FormBorderStyle = FormBorderStyle.SizableToolWindow; // temporarily show borders
            this.WidthOfBorders = this.Width - nakedWidth;
            this.HeightOfBorders = this.Height - nakedHeight;
            Rectangle screenRectangle = RectangleToScreen(this.ClientRectangle);
            this.TitleHeight = screenRectangle.Top - this.Top;            
            //
            Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
            int workingAreaWidth = workingArea.Width;
            int workingAreaHeight = workingArea.Height;
            //
            int width = Convert.ToInt32(Common.configuration.WallWidth * workingAreaWidth);
            int height = Convert.ToInt32(Common.configuration.WallHeight * workingAreaHeight);
            width = width > workingAreaWidth ? workingAreaWidth : width; // if wall width exceeds width of working area
            height = height > workingAreaHeight ? workingAreaHeight : height; // if wall height exceeds height of working area
            //
            double percentPositionX = Common.configuration.WallPositionX; // in percentage of working area
            double percentPositionY = Common.configuration.WallPositionY; // in percentage of working area
            if (percentPositionX == -1000 && percentPositionY == -1000)// default values
            {
                percentPositionX = percentPositionY = 0.5;
            }
            int absPositionX = workingArea.X + Convert.ToInt32(percentPositionX * workingAreaWidth);
            int absPositionY = workingArea.Y + Convert.ToInt32(percentPositionY * workingAreaHeight);
            // if wall exceeds left/top margin of the working area
            absPositionX = absPositionX < workingArea.X ? workingArea.X : absPositionX;
            absPositionY = absPositionY < workingArea.Y ? workingArea.Y : absPositionY;            
            // if wall exceeds right/bottom margin of the working area            
            if (absPositionX + width > workingArea.X + workingArea.Width)
            {
                absPositionX = (workingArea.X + workingArea.Width) - width;
            }            
            if (absPositionY + height > workingArea.Y + workingArea.Height)
            {
                absPositionY = (workingArea.Y + workingArea.Height) - height;
            }
            //
            this.Width = width;
            this.Height = height;            
            this.FormBorderStyle = FormBorderStyle.None;//Hide borders
            // offset form title and borders so that displayed word remains at the same place
            absPositionY += this.TitleHeight;
            absPositionX += this.WidthOfBorders / 2;
            this.DesktopLocation = new Point(absPositionX, absPositionY);
        }                

        private void HookManager_MouseMove(object sender, MouseEventArgs e)
        {
            if (ListOfWords.IsEmpty() || this.IsDisposed) return;
            
            if (DrawingArea.Contains(Cursor.Position)) // if mouse is moving inside drawing area
            {                                
                this.PauseSlide = true;
                Point point = new Point();                
                point.X = DrawingArea.Location.X - this.Left;
                point.Y = DrawingArea.Location.Y - this.Top - labelWordMeaning.Height;
                labelWordMeaning.Location = point;                
                labelWordMeaning.Text = this.CurrentWord().MotherLangMeaning;                
                labelWordMeaning.Visible = true;
                if (!this.MeaningShown)
                {
                    this.MeaningShown = true;
                    this.SetTimeToDrawWord(200); // re-draw word                    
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

        private void HookManager_MouseClick(object sender, MouseEventArgs e)
        {
            if (ListOfWords.IsEmpty() || this.IsDisposed) return;

            if (DrawingArea.Contains(Cursor.Position)) // if mouse is clicked inside drawing area
            {                
                if (e.Button == MouseButtons.Left)
                {
                    if (this.FormBorderStyle == FormBorderStyle.None) // if form is not in editable state
                    {
                        this.Hide();// hide
                        this.PauseSlide = true;
                        this.FormBorderStyle = FormBorderStyle.SizableToolWindow;
                        this.panelControl.Visible = true;
                        this.Location = new Point(this.Location.X - this.WidthOfBorders / 2, this.Location.Y - this.TitleHeight); // move                       
                        this.Show(); // show ( hide -> move -> show -> keep the desktop clean )
                        this.DrawCurrentWord();
                    }                    
                }
                else if (e.Button == MouseButtons.Right)
                {                    
                    this.ThreadManualPlayWordSound(this.CurrentWord());
                }
            }            
        } 

        private void buttonAlreadyMemorized_Click(object sender, EventArgs e)
        {
            if (this.ListOfWords.IsEmpty()) return;            
            this.ListOfWords.UpdateLeartTime(); //update learnt times
            Common.NeedRecalculateWordCounts = true; // set flag for recalating word counts in category tab
            Common.DataConnector.SaveWordData();// save data to disk
            this.LoadWords(); // reload word list   
            this.DrawCurrentWord();            
        }

        private void DrawCurrentWord()
        {
            if ( this.ListOfWords.IsEmpty() ) return;
            this.DrawWord(this.CurrentWord());
            this.DisplayCurrentWordOrder();
        }

        private void DisplayCurrentWordOrder() 
        {            
            this.labelCurrentWordIndex.Text = (this.CurrentWordIndex + 1).ToString() + "/" + this.WordCount().ToString();
        }

        private Word CurrentWord() 
        {
            return this.ListOfWords.Words[this.CurrentWordIndex];
        }

        private int WordCount()
        {
            return this.ListOfWords.Count();
        }

        private void buttonConfig_Click(object sender, EventArgs e)
        {
            WallConfigurationChangeCallBack callback = new WallConfigurationChangeCallBack(this.ApplyConfiguration);
            callback += new WallConfigurationChangeCallBack(this.DrawCurrentWord);
            FormWallConfig configForm = new FormWallConfig(callback, this);
            configForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ListOfWords.IsEmpty()) return;
            if (this.FormBorderStyle == FormBorderStyle.SizableToolWindow)
            {
                this.Hide(); // hide
                this.PauseSlide = false;
                this.FormBorderStyle = FormBorderStyle.None;
                this.panelControl.Visible = false;
                this.labelWordMeaning.Visible = false;
                this.Location = new Point(this.Location.X + this.WidthOfBorders / 2, this.Location.Y + this.TitleHeight); // move
                this.Show();// show ( hide -> move -> show -> keep the desktop clean )                
                this.SetTimeToDrawWord(200);
            }
        }
    }
}
