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
    public partial class FormWall : Form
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
        private int EditedWordIndex = 0;
        
        public FormWall()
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
            HookManager.MouseWheel += HookManager_MouseWheel;
            this.ApplyConfiguration();            
            this.OrganizeComponents();
            this.Initialized = true;
        }

        private void LoadWords()
        {
            ListOfWords = new WordList();
            ListOfWords.GetRandomWords(Common.configuration.WallMaxNumberOfWords);
            ListOfWords.GetWordSoundBytes(); // load sound data
            this.CurrentWordIndex = 0;
        }

        private void ApplyConfiguration()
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
        private void SetTimeToDrawWord(int milliseconds = 100)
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
            this.DisplayCurrentWordOrder();
            if (Common.configuration.WallAutoRead)
            {
                this.SlidePlayWordSound(word);
            }
        }

        private void SlidePlayWordSound(Word word)
        {
            if (word.Sound1 == "") // try to reload sound data first
            {
                word = Word.Load(word.Id);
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

        private void DrawText(string text)
        {            
            Font font = this.panelDisplayWord.Font;
            //calculate form size
            SizeF drawingSize = this.Graphics.MeasureString(text, font);
            //clear graphic interface            
            this.Graphics.Clear(Color.Lime);
            if (text != "")
            {
                //draw string                        
                if (drawingSize.Width > this.panelDisplayWord.Width)
                {
                    int fontSize = Convert.ToInt32(this.panelDisplayWord.Width * font.Size / drawingSize.Width);
                    font = Utils.ChangeFontSize(font, fontSize);
                    drawingSize = this.Graphics.MeasureString(text, font);
                }
                int x = Convert.ToInt32((this.panelDisplayWord.Width - drawingSize.Width) / 2);
                int y = Convert.ToInt32((this.panelDisplayWord.Height - drawingSize.Height) / 2);
                Utils.Draw3DText(this.Graphics, ShadowBrush, this.TextBrush, font, text, x, y, Common.configuration.WallDisplayType, transparentBackground: true);                
                //
                Point panelLocationToScreen = this.panelDisplayWord.PointToScreen(Point.Empty);
                this.DrawingArea.X = panelLocationToScreen.X + x;
                this.DrawingArea.Y = panelLocationToScreen.Y + y;
                this.DrawingArea.Width = Convert.ToInt32(drawingSize.Width);
                this.DrawingArea.Height = Convert.ToInt32(drawingSize.Height);
                // draw drawing area
                //this.DrawDrawingArea();
            }            
        }

        private void DrawDrawingArea()
        {
            Pen pen = new Pen(Color.Red, 1);
            Rectangle area = new Rectangle();
            area.X = this.DrawingArea.X - this.panelDisplayWord.PointToScreen(Point.Empty).X;
            area.Y = this.DrawingArea.Y - this.panelDisplayWord.PointToScreen(Point.Empty).Y;
            area.Width = this.DrawingArea.Width;
            area.Height = this.DrawingArea.Height;
            this.Graphics.DrawRectangle(pen, area);
        }

        private void PlayWordSound(object inWord)
        {
            Word word = (Word)inWord;
            if (word.Sound1 == "") // try to reload sound data first
            {
                word = Word.Load(word.Id);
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
                word = Word.Load(word.Id);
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
            this.MoveForward();            
            this.IncreaseInstructionImplementTimes("wall_next_word");
        }

        private void MoveForward(bool showMeaning = false)
        {
            if (ListOfWords.IsEmpty()) return;
            this.CurrentWordIndex++;
            if (this.CurrentWordIndex >= this.WordCount())
            {
                this.CurrentWordIndex = 0;
            }
            this.DrawCurrentWord();
            if (showMeaning) this.ShowCurrentWordMeaning();
            this.ThreadManualPlayWordSound(this.CurrentWord());            
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            this.MoveBackward();            
            this.IncreaseInstructionImplementTimes("wall_previous_word");
        }

        private void MoveBackward(bool showMeaning = false) 
        {
            if (ListOfWords.IsEmpty()) return;
            this.CurrentWordIndex--;
            if (this.CurrentWordIndex < 0)
            {
                this.CurrentWordIndex = this.WordCount() - 1;
            }
            this.DrawCurrentWord();
            if (showMeaning) this.ShowCurrentWordMeaning();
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
            toolTipWordMeaning.Show(this.CurrentWord().MotherLangMeaning, this, point);
        }

        private void buttonView_MouseLeave(object sender, EventArgs e)
        {
            toolTipWordMeaning.Hide(this);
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
            if (DrawingArea.Contains( Cursor.Position )) // if mouse is moving inside drawing area
            {                                
                this.PauseSlide = true;
                this.ShowCurrentWordMeaning();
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

        private void ShowCurrentWordMeaning()
        {
            Point panelLocationToScreen = this.panelDisplayWord.PointToScreen(Point.Empty);
            labelWordMeaning.Location = new Point(DrawingArea.Location.X - panelLocationToScreen.X, DrawingArea.Location.Y - panelLocationToScreen.Y - labelWordMeaning.Height);
            labelWordMeaning.Text = this.CurrentWord().MotherLangMeaning;
            labelWordMeaning.Visible = true;
        }

        private void HookManager_MouseWheel(object sender, MouseEventArgs e)
        {
            if (DrawingArea.Contains(Cursor.Position)) // if mouse is moving inside drawing area
            {
                if (e.Delta < 0)
                {
                    this.MoveBackward(true);
                }
                else if (e.Delta > 0)
                {
                    this.MoveForward(true);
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
            this.IncreaseInstructionImplementTimes("wall_memorized_confirm");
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
            WallConfigurationChangeCallBack callback = null;
            callback += new WallConfigurationChangeCallBack( this.ApplyConfiguration );
            callback += new WallConfigurationChangeCallBack( () => this.SetTimeToDrawWord(10) );
            FormWallConfig configForm = new FormWallConfig(callback, this);
            configForm.Show();
        }
        
        private void panelDisplayWord_MouseClick(object sender, MouseEventArgs e)
        {
            if (ListOfWords.IsEmpty() || this.IsDisposed) return;
            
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
                    this.IncreaseInstructionImplementTimes("wall_show_command_menu");
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                this.ThreadManualPlayWordSound(this.CurrentWord());                
                this.IncreaseInstructionImplementTimes("wall_read_sound");
            }            
        }

        private void buttonShrink_Click(object sender, EventArgs e)
        {
            if (ListOfWords.IsEmpty()) return;
            
            this.Hide(); // hide
            this.PauseSlide = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.panelControl.Visible = false;
            this.labelWordMeaning.Visible = false;
            this.Location = new Point(this.Location.X + this.WidthOfBorders / 2, this.Location.Y + this.TitleHeight); // move
            this.Show();// show ( hide -> move -> show -> keep the desktop clean )                
            this.SetTimeToDrawWord(200);            
            this.IncreaseInstructionImplementTimes("wall_hide_command_menu");
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            if (this.ListOfWords.IsEmpty()) return;            
            this.LoadWords(); // reload word list   
            this.DrawCurrentWord();            
            this.IncreaseInstructionImplementTimes("wall_refresh");
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            FormWordEditClosingCallBack callback = new FormWordEditClosingCallBack(this.ReloadEditedWord);
            callback += new FormWordEditClosingCallBack(this.DrawCurrentWord);
            this.EditedWordIndex = this.CurrentWordIndex;
            FormWordEdit wordEditForm = new FormWordEdit(this.CurrentWord().Id, callback);
            wordEditForm.Show();            
            this.IncreaseInstructionImplementTimes("wall_edit_word");
        }

        private void ReloadEditedWord()
        {
            Word oldWord = this.ListOfWords.Words[this.EditedWordIndex];
            this.ListOfWords.Words[this.EditedWordIndex] = Word.Load(oldWord.Id);
            //reload sound data
            this.ListOfWords.Words[this.EditedWordIndex].GetWordSoundBytes();
        }        

        private void HideInstruction()
        {
            toolTipInstruction.Hide(this);            
        }

        private void HideInstruction(object sender, EventArgs e)
        {
            toolTipInstruction.Hide(this);
        }

        private void ShowInstruction(string instruction) 
        {
            Instruction.ShowInstruction(instruction, toolTipInstruction, this);            
        }

        private void ShowInstructions(string[] instructions)
        {
            Instruction.ShowInstructions(instructions, toolTipInstruction, this);            
        }

        private void IncreaseInstructionImplementTimes(string instruction)
        {
            Instruction.IncreaseImplementTimes(instruction);
            this.HideInstruction();
        }

        private void buttonRefresh_MouseEnter(object sender, EventArgs e)
        {            
            this.ShowInstruction("wall_refresh");             
        }

        private void buttonAlreadyMemorized_MouseEnter(object sender, EventArgs e)
        {
            this.ShowInstruction("wall_memorized_confirm");
        }        

        private void buttonEdit_MouseEnter(object sender, EventArgs e)
        {
            this.ShowInstruction("wall_edit_word");
        }        

        private void buttonPrevious_MouseEnter(object sender, EventArgs e)
        {
            this.ShowInstruction("wall_previous_word");
        }
        
        private void buttonNext_MouseEnter(object sender, EventArgs e)
        {
            this.ShowInstruction("wall_next_word");
        }
        
        private void buttonShrink_MouseEnter(object sender, EventArgs e)
        {
            this.ShowInstruction("wall_hide_command_menu");
        }        

        private void panelDisplayWord_MouseEnter(object sender, EventArgs e)
        {
            if (this.FormBorderStyle == FormBorderStyle.None)
            {                
                this.ShowInstructions(new string[2] { "wall_read_sound", "wall_show_command_menu" });
            }
            else 
            {
                this.ShowInstruction("wall_read_sound");
            }
            this.DrawCurrentWord();            
        }        
    }
}