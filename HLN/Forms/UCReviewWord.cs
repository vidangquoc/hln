using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HLN.Classes;
using System.Threading;
using System.IO;
using System.Drawing.Imaging;

namespace HLN.Forms
{
    public partial class UCReviewWord : UserControl
    {
        
        delegate void DisplayWordCallBack(Word word);
        delegate void PlaySoundCallBack(byte[] soundBytes);
        private WordList ListOfWords = null;
        private Thread playWordThread = null;
        private Thread PlaySoundThread = null;
        private IrrKlang.ISoundEngine SoundEngine;
        private IrrKlang.ISound CurrentPlayingSound;
        private bool MouseOverWordList = false; // used to pause playing sound when mouse is over word list
        private bool StopPlayingSound = false; // used to pause playing sound when user click "Dừng" button
        private bool PausePlayingSound = false; // used to pause playing sound for other events
        public float CurrentSoundVolum = 1;
        private int CurrentCategoryId = -1;
        private int EditedWordRealIndex = 0;
        private bool PlaySecondSound = false;
        private bool IsMinimized = false;
        private bool IsMaximized = false;
        private bool SlideStarted = false;
        private FormMini MiniForm = new FormMini();
        private FormMax MaxForm = new FormMax();
        private Graphics graphics = null;
        private SolidBrush textBrush = null;
        private SolidBrush shadowBrush = null;
        private bool MenuStripOpened = false;
        private WordIndexTracker IndexTracker = null;
        private bool ExampleShown = false; // flag, specify whether Word Example is shown on screen
        private bool EnglishWordShown = false;// flag, specify whether EnglishWord is shown on screen
        private int CurrentReviewMode = ReviewMode.ViToEn;

        public UCReviewWord()
        {
            InitializeComponent();
        }        

        public void Initialize()
        {           
            SoundEngine = new IrrKlang.ISoundEngine();
            //trackBarVolume.Value = 100;
            this.SetConfiguration();
            ListOfWords = new WordList();
            this.DisplayListOfWords();
            this.MaxForm.SetMouseDownCallback(new FormMaxMouseDownCallBack(this.PauseSound));
            this.MaxForm.SetMouseUpCallback(new FormMaxMouseUpCallBack(this.RestorePlayingSound));
            this.ShowAd();
            this.LoadReviewModes();
        }

        private void LoadReviewModes() 
        {
            //Load Review Modes            
            foreach (ReviewMode mode in ReviewMode.modes())
            {
                comboBoxReviewMode.Items.Add(mode);
                if (mode.value == this.CurrentReviewMode)
                {
                    comboBoxReviewMode.SelectedItem = mode;
                }
            }
            comboBoxReviewMode.ValueMember = "value";
            comboBoxReviewMode.DisplayMember = "display";             
        }

        public void LoadCategories()
        {            
            comboBoxCategory.Items.Clear();
            Category cat = new Category();
            cat.Id = -1;
            cat.Name = "Tất cả";
            comboBoxCategory.Items.Add(cat);
            List<Category> categories = Common.DataConnector.GetCategoryList("").OrderBy(c => c.Name, new AlphanumComparator()).ToList<Category>();            
            foreach (Category category in categories)
            {
                comboBoxCategory.Items.Add(category);
            }
            comboBoxCategory.ValueMember = "Id";
            comboBoxCategory.DisplayMember = "Name";            
            // set default category            
            bool currentCatFound = false;
            foreach (object item in comboBoxCategory.Items)
            {
                Category categoryItem = (Category)item;
                if (categoryItem.Id == this.CurrentCategoryId)
                {
                    comboBoxCategory.SelectedItem = item;
                    currentCatFound = true;
                    break;
                }
            }
            if (!currentCatFound)
            {
                comboBoxCategory.SelectedIndex = 0;
            }
        }

        public void ParentFormClosing()
        {            
            if (this.playWordThread != null) this.playWordThread.Abort();
            if (this.PlaySoundThread != null) this.PlaySoundThread.Abort();
        }

        public void ParentFormMinimized()
        {
            if (!this.MouseOverWordList && !this.StopPlayingSound)
            {
                this.MiniForm.Show();
                this.MaxForm.Hide();    
                this.IsMinimized = true;
                this.IsMaximized = false;
            }           
        }

        public void ParentFormUnMinimized()
        {
            this.MiniForm.Hide();
            this.IsMinimized = false;
        }

        public void ExcludeDeletedWords()
        {            
            List<int> deletedWords = Common.GetDeletedWords();
            foreach (int deletedWordId in deletedWords)
            {
                foreach (DataGridViewRow row in dataGridWordList.Rows)
                {
                    DataGridViewCell cell = row.Cells["Id"];
                    int wordId = Convert.ToInt32(cell.Value);
                    if (wordId == deletedWordId)
                    {
                        this.HideWord(row.Index);         
                    }
                }
            }

        }

        private void buttonStart_Click(object sender, EventArgs e)
        {            
            bool load = true;
            if (this.ListOfWords.Words.Count != 0 && !this.AlreadyLearntConfirm())
            {
                load = false;
            }
            if (load)
            {
                //load word list
                ListOfWords = new WordList();
                Category selectedCategory = (Category)comboBoxCategory.SelectedItem;
                //Get list of words excluding words that have been learnt in current day                
                ListOfWords.GetWords(selectedCategory.Id, "", true, false, Common.configuration.WordPlayingMaxNumberOfWords);
                this.CurrentCategoryId = selectedCategory.Id;
                //Shuffle words
                ListOfWords.Shuffle();
                if (ListOfWords.Words.Count == 0)// if no words are found
                {
                    /*WordList wordList = new WordList();
                    //Get list of words including words that have been learnt in current day
                    wordList.GetWords(selectedCategory.Id, "", true, false, Common.configuration.WordPlayingMaxNumberOfWords);
                    if ( wordList.Words.Count > 0 )
                    {
                        string message = "Tất cả các từ ";
                        message += selectedCategory.Id == -1? "" : "trong danh mục '" + selectedCategory.Name + "' ";
                        message += "đã được học trong ngày hôm nay. Việc học lại chúng lúc này sẽ không đạt hiệu quả tối đa cho việc ghi nhớ. ";
                        message += " Bạn có muốn tiếp tục?";
                        if (MyMessageBox.Show(message, buttonYes: true, buttonNO: true) == DialogResult.Yes)
                        {
                            ListOfWords = wordList;
                        }                                                   
                    }
                    else 
                    {
                        MyMessageBox.Show("Không có từ nào được tìm thấy", buttonOK: true);
                    }*/
                    MyMessageBox.Show("Không có từ nào được tìm thấy.", buttonOK: true);
                }                
                this.DisplayListOfWords();                
                Instruction.IncreaseImplementTimes("review_start_review");
            }
        }

        private void DisplayListOfWords(bool drawCongrats = false, bool changeReviewMode = false)
        {
            this.SlideStarted = false;
            this.StopPlayingSound = true;
            this.buttonPlayPause.Text = "Đọc";            
            this.EnableReviewButtons();
            if (changeReviewMode) 
            {
                this.SlideStarted = true;
            }
            else
            {
                this.IndexTracker = new WordIndexTracker(this.ListOfWords);
            }
            this.DrawWord("");// clear word display
            //load sound date into memory
            this.ListOfWords.GetWordSoundBytes();
            //initialize word datagrid
            dataGridWordList.Columns.Clear();            
            dataGridWordList.AutoGenerateColumns = false;
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();            
            column.DataPropertyName = this.displayOfWordOnList();
            column.Name = "Content";
            dataGridWordList.Columns.Add(column);

            DataGridViewTextBoxColumn column2 = new DataGridViewTextBoxColumn();
            column2.Name = "Id";
            column2.DataPropertyName = "Id";
            column2.Visible = false;
            dataGridWordList.Columns.Add(column2);            
            dataGridWordList.DataSource = ListOfWords.Words;
            //
            if (ListOfWords.Words.Count == 0)
            {
                buttonAlreadyLearnt.Enabled = false;
                buttonPlayPause.Enabled = false;
                buttonSoundExport.Enabled = false;
                if (drawCongrats) this.DrawWord("you're a genius");
            }
            else
            {
                buttonAlreadyLearnt.Enabled = true;
                buttonPlayPause.Enabled = (CurrentReviewMode == ReviewMode.EnToVi);
                buttonSoundExport.Enabled = true;
                if (changeReviewMode)
                {
                    //display current word
                    Word word = ListOfWords.Words[this.IndexTracker.Current()];
                    this.DrawWord(this.displayOfWordOnScreen(word));
                }
                else 
                {
                    //Display first word
                    Word word = ListOfWords.Words[0];
                    this.DrawWord(this.displayOfWordOnScreen(word));
                }
                
            }       
            //play words
            if (playWordThread != null) playWordThread.Abort();
            playWordThread = new Thread(AutoSlide);
            playWordThread.Start();            
        }

        private void RedrawRowBackColor(List<int> ActiveWords)
        {
            for (int i = 0; i < dataGridWordList.Rows.Count; i++)
            {
                DataGridViewCell cell = dataGridWordList.Rows[i].Cells["Content"];
                if (ActiveWords.Contains(i))
                {
                    cell.Style.BackColor = Color.White;
                }
                else
                {
                    cell.Style.BackColor = Color.LightGray;
                }
            }            
        }

        private void AutoSlide()
        {            
            if (CurrentPlayingSound != null)
            {
                CurrentPlayingSound.Stop();
            }
            //play words in current word list
            while (true)
            {
                while (MouseOverWordList || StopPlayingSound || PausePlayingSound) //if playing sound is paused
                {
                    Thread.Sleep(10);
                }
                                
                int WordIndex = -1;
                if (!this.SlideStarted || this.PlaySecondSound)
                {
                    WordIndex = this.IndexTracker.Current();
                }
                else
                {
                    WordIndex = this.IndexTracker.Next();
                }
                Word word = this.ListOfWords.Words[WordIndex];

                DisplayWordCallBack cb = new DisplayWordCallBack(SlideDisplayWord);
                if(!this.IsDisposed) this.Invoke(cb, word);
                // repaint background color of rows
                this.RedrawRowBackColor(this.IndexTracker.GetNotMemoriedWords());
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

                if (!this.PlaySecondSound && word.Sound2 != "")// if current word has two sound files
                {
                    this.PlaySecondSound = true; //play second sound of the current word
                }
                else
                {
                    this.PlaySecondSound = false;//play first sound of the next word
                }
                Thread.Sleep(TimeSpan.FromSeconds(Common.configuration.WordPlayingPauseTime));
            }
        }        

        private void SlideDisplayWord(Word word)
        {
            this.SlideStarted = true;            
            for (int i = 0; i < dataGridWordList.Rows.Count; i++)
            {
                DataGridViewCell IdCell = (DataGridViewCell)dataGridWordList.Rows[i].Cells["Id"];
                if (Convert.ToInt32(IdCell.Value) == word.Id)
                {
                    DataGridViewCell ContentCell = (DataGridViewCell)dataGridWordList.Rows[i].Cells["Content"];
                    ContentCell.Selected = true;
                }
            }                                       
            if( this.IsMinimized )
            {                                
                this.MiniForm.ShowWord(this.displayOfWordOnScreen(word));                
            }
            else if (this.IsMaximized)
            {
                this.MaxForm.ShowWord(this.displayOfWordOnScreen(word));
            }
            else 
            {
                this.DrawWord(this.displayOfWordOnScreen(word));
            }
            this.PlayWordSound(word);            
        }               

        private void PlayWordSound(Word word)
        {
            if (word.Sound1 == "") // try to reload sound data first
            {
                word = word.Load(word.Id);
                word.GetWordSoundBytes();
            }
            //specify which sound file to play
            byte[] soundBytes = new byte[0];

            if (!this.PlaySecondSound && word.ByteSound1.Length != 0)
            {                
                soundBytes = word.ByteSound1;
            }
            else if (this.PlaySecondSound && word.ByteSound2.Length != 0)
            {                
                soundBytes = word.ByteSound2;
            }

            if (soundBytes.Length != 0)
            {
                SoundEngine.RemoveAllSoundSources();
                IrrKlang.ISoundSource source = SoundEngine.AddSoundSourceFromMemory(soundBytes, "source");
                CurrentPlayingSound = SoundEngine.Play2D("source");
                if (CurrentPlayingSound != null) CurrentPlayingSound.Volume = CurrentSoundVolum;
            }
        }

        private void DisplayWord2(Word word)
        {
            this.SlideStarted = true;
            this.EnglishWordShown = false;
            this.ExampleShown = false;
            for (int i = 0; i < dataGridWordList.Rows.Count; i++)
            {
                DataGridViewCell IdCell = (DataGridViewCell)dataGridWordList.Rows[i].Cells["Id"];
                if (Convert.ToInt32(IdCell.Value) == word.Id)
                {
                    DataGridViewCell ContentCell = (DataGridViewCell)dataGridWordList.Rows[i].Cells["Content"];
                    ContentCell.Selected = true;
                }
            }
            
            this.DrawWord(this.displayOfWordOnScreen(word));
            if (CurrentReviewMode == ReviewMode.EnToVi)// read out word if review mode is English to Vietnamease
            {
                if (this.PlaySoundThread != null) this.PlaySoundThread.Abort();
                this.PlaySoundThread = new Thread(this.PlayWordSound2);
                this.PlaySoundThread.Start(word);
            }
        }

        private void SetSelectedRow(int index)
        {
            DataGridViewCell ContentCell = (DataGridViewCell)dataGridWordList.Rows[index].Cells["Content"];
            ContentCell.Selected = true;
        }

        private void PlayWordSound2(object inWord)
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
            SoundEngine.RemoveAllSoundSources();
            IrrKlang.ISoundSource source = SoundEngine.AddSoundSourceFromMemory(soundBytes, "source");
            CurrentPlayingSound = SoundEngine.Play2D("source");
            if (CurrentPlayingSound != null) CurrentPlayingSound.Volume = CurrentSoundVolum;
        }

        private void DrawWord(string word) 
        {
            panelWordExample.Visible = false;
            Font font = this.panelDisplayWord.Font;
            //calculate form size
            SizeF size = graphics.MeasureString(word, font);
            //clear graphic interface           
            graphics.Clear(Color.FromArgb(Common.configuration.WordPlayingBackColor));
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
            }
        }

        private bool AlreadyLearntConfirm()
        {                       
            this.PausePlayingSound = true; // stop playing sound
            DialogResult result = MyMessageBox.Show("Bạn đã thuộc danh sách từ hiện tại?", buttonYes: true, buttonNO: true);
            bool confirmed = false;
            if (result == DialogResult.Yes || result == DialogResult.No)
            {
                confirmed = true;
                if (this.playWordThread != null) this.playWordThread.Abort();
                if (result == DialogResult.Yes)
                {
                    this.ListOfWords.UpdateLeartTime(this.IndexTracker.GetNotRecalledTimes()); //update learnt times
                    Common.NeedRecalculateWordCounts = true; // set flag for recalating word counts in category tab
                }
                this.ListOfWords = new WordList();
                dataGridWordList.DataSource = this.ListOfWords;                       
                buttonAlreadyLearnt.Enabled = false;
                this.DisplayListOfWords();
            }
            this.PausePlayingSound = false;// restore playing sound
            return confirmed;
        }

        private void SetConfiguration()
        {
            //Set configuration           
            this.panelDisplayWord.BackColor = Color.FromArgb(Common.configuration.WordPlayingBackColor);
            Color textColor = Color.FromArgb(Common.configuration.WordPlayingForeColor);
            this.shadowBrush = new SolidBrush(Color.FromArgb(Common.configuration.WordPlayingShadowColor));
            this.textBrush = new SolidBrush(textColor);            
            this.panelDisplayWord.Font = Utils.ChangeFontSize(this.Font, Common.configuration.WordPlayingFontSize);
            graphics = this.panelDisplayWord.CreateGraphics();
            //
            this.MiniForm.SetConfiguration();
            this.MaxForm.SetConfiguration();
        }

        private void RestorePlayingSound()
        {
            this.PausePlayingSound = false;
        }

        private void PauseSound()
        {
            this.PausePlayingSound = true;
        }

        private void ReloadWord() 
        {
            Word oldWord = this.ListOfWords.Words[this.EditedWordRealIndex];
            //Word newWord = oldWord.Load(oldWord.Id);
            this.ListOfWords.Words[this.EditedWordRealIndex] = oldWord.Load(oldWord.Id);
            //this.ListOfWords.Words[this.EditedWordRealIndex] = newWord;
            if (oldWord.EnglishWord != this.ListOfWords.Words[this.EditedWordRealIndex].EnglishWord)
            {
                //update datagrid
                foreach (DataGridViewRow row in this.dataGridWordList.Rows)
                {
                    int id = Convert.ToInt32(row.Cells["Id"].Value);
                    if (id == oldWord.Id)
                    {
                        DataGridViewCell cell = row.Cells["Content"];
                        cell.Value = this.ListOfWords.Words[this.EditedWordRealIndex].EnglishWord;
                    }
                }
                //erase sound data
                this.ListOfWords.Words[this.EditedWordRealIndex].EraseSoundData();
            }
            //update example
            if (this.ExampleShown)
            {
                this.ShowWordExample(this.ListOfWords.Words[this.EditedWordRealIndex]);
            }
            else
            {
                this.DrawWord(this.displayOfWordOnScreen(this.ListOfWords.Words[this.EditedWordRealIndex]));
            }
            // reload sound data
            this.ListOfWords.Words[this.EditedWordRealIndex].GetWordSoundBytes();            
        }

        private void buttonPlayPause_Click(object sender, EventArgs e)
        {
            if (this.ListOfWords == null) return;
            if (StopPlayingSound == true)
            {
                StopPlayingSound = false;
                buttonPlayPause.Text = "Dừng";
                this.DisableReviewButtons();
                Instruction.IncreaseImplementTimes("review_read_list");
            }
            else
            {
                StopPlayingSound = true;
                buttonPlayPause.Text = "Đọc";
                this.EnableReviewButtons();
            }
        }

        private void DisableReviewButtons()
        {            
            buttonPrevious.Enabled = false;
            buttonNext.Enabled = false;
            buttonRead.Enabled = false;
            buttonView.Enabled = false;
        }

        private void EnableReviewButtons()
        {
            buttonPrevious.Enabled = true;
            buttonNext.Enabled = true;
            buttonRead.Enabled = true;
            buttonView.Enabled = true;
        }

        private void buttonSoundExport_Click(object sender, EventArgs e)
        {
            if (FormDirectoryChoice.Show("Xuất file vào thư mục:") == DialogResult.OK)
            {
                MyMessageBox.Show("Đang xử lý", modal: false);
                DateTime now = DateTime.Now;
                string subFolderBase = "sounds_" + now.Day.ToString() + "_" + now.Month.ToString() + "_" + now.Year.ToString();
                string subFolder = subFolderBase;
                string subFolderPath = "";
                int i = 1;
                while (true) // check existance of subfolder
                {
                    subFolderPath = Path.Combine(FormDirectoryChoice.ChosenPath, subFolder);
                    if ( !Directory.Exists(subFolderPath) )
                    {
                        try
                        {
                            Directory.CreateDirectory(subFolderPath);
                        }
                        catch (UnauthorizedAccessException)
                        {
                            string message = "Bạn không có quyền ghi vào thư mục " + FormDirectoryChoice.ChosenPath;
                            message += ". Hãy chọn thư mục khác.";
                            MyMessageBox.Show(message, buttonOK: true);
                            return;
                        }                        
                        break;
                    }
                    subFolder = subFolderBase + "_" + i.ToString();
                    i++;
                }
                this.ListOfWords.CopySoundFiles(subFolderPath);
                MyMessageBox.Show("Các file âm thanh đã được xuất vào thư mục " + subFolderPath, modal: true, buttonOK: true);
            }
        }

        private void buttonConfig_Click(object sender, EventArgs e)
        {
            ConfigurationChangeCallBack callback = new ConfigurationChangeCallBack(this.SetConfiguration);
            ConfigForm configForm = new ConfigForm(callback);
            configForm.Show();
        }

        /*private void trackBarVolume_Scroll(object sender, EventArgs e)
        {
            if (this.CurrentPlayingSound != null)
            {                
                this.CurrentSoundVolum = trackBarVolume.Value / 100.0f;
            }
        }*/

        private void dataGridWordList_CellClick(object sender, DataGridViewCellEventArgs e)
        {            
            DataGridViewCell cell = (DataGridViewCell)dataGridWordList.Rows[e.RowIndex].Cells["Id"];        
            //
            Point point = new Point();
            point.X = Cursor.Position.X - Common.theMainForm.Left + 15;
            point.Y = Cursor.Position.Y - Common.theMainForm.Top;
            int id = Convert.ToInt32(cell.Value);
            Word word = new Word();
            word = word.Load(id);            
            toolTip.Show(this.revealWord(word), Common.theMainForm, point);            
            this.DrawWord(this.displayOfWordOnScreen(word));
            this.IndexTracker.RecordNotMemorizedWord(e.RowIndex);
            Instruction.IncreaseImplementTimes("review_list_item_click");
        }               

        private void OpenEditForm(int wordId)
        {
            FormWordEditClosingCallBack callback = new FormWordEditClosingCallBack(this.RestorePlayingSound);
            callback += new FormWordEditClosingCallBack(this.ReloadWord);
            FormWordEdit wordEditForm = new FormWordEdit(wordId, callback);
            this.PausePlayingSound = true; // pause playing sound
            wordEditForm.Show();
        }        

        private void dataGridWordList_MouseEnter(object sender, EventArgs e)
        {
            MouseOverWordList = true;
        }

        private void dataGridWordList_MouseLeave(object sender, EventArgs e)
        {            
            if( !this.MenuStripOpened ) MouseOverWordList = false;
        }

        private void dataGridWordList_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {            
            toolTip.Hide(Common.theMainForm);
        }
       
        private void MaxFormClosing()
        {
            this.IsMaximized = false;
        }       

        private void panelDisplayWord_DoubleClick(object sender, EventArgs e)
        {           
            if (this.IsListPresent())
            {
                this.MaxForm.Show();
                this.IsMaximized = true;
                FormMaxClosingCallBack callback = new FormMaxClosingCallBack(this.MaxFormClosing);
                this.MaxForm.SetClosingCallback(callback);
                //
                this.MiniForm.Hide();
                this.IsMinimized = false;
                //
                this.StopPlayingSound = false;
                this.buttonPlayPause.Text = "Dừng";
                this.DisableReviewButtons();
                //
                Instruction.IncreaseImplementTimes("review_open_large_screen");
            }
        }

        private void panelDisplayWord_MouseDown(object sender, MouseEventArgs e)
        {
            this.PausePlayingSound = true;
        }

        private void panelDisplayWord_MouseUp(object sender, MouseEventArgs e)
        {
            this.PausePlayingSound = false;
        }        

        private void buttonNext_Click(object sender, EventArgs e)
        {            
            if (ListOfWords.Words.Count == 0) return;
            int WordIndex = this.IndexTracker.Current();
            if (this.SlideStarted)
            {
                WordIndex = this.IndexTracker.Next();
            }
            this.RedrawRowBackColor(this.IndexTracker.GetNotMemoriedWords());
            this.DisplayWord2(this.ListOfWords.Words[WordIndex]);
            Instruction.IncreaseImplementTimes("review_next_word");
        }
                
        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            if (ListOfWords.Words.Count == 0) return;            
            int WordIndex = this.IndexTracker.Previous();
            this.DisplayWord2(this.ListOfWords.Words[WordIndex]);
            Instruction.IncreaseImplementTimes("review_previous_word");
        }        

        private void buttonRead_Click(object sender, EventArgs e)
        {
            if (ListOfWords.Words.Count == 0) return;
            DataGridViewCell cell = dataGridWordList.Rows[dataGridWordList.SelectedCells[0].RowIndex].Cells["Id"];
            int wordId = Convert.ToInt32(cell.Value);
            Word word = new Word();
            word = word.Load(wordId);
            word.GetWordSoundBytes();
            if (this.ExampleShown) // if example is being shown, hide it and display word
            {
                this.DisplayWord2(word);
                this.ExampleShown = false;
            }
            else
            {                
                if (this.PlaySoundThread != null) this.PlaySoundThread.Abort();
                this.PlaySoundThread = new Thread(this.PlayWordSound2);
                this.PlaySoundThread.Start(word);
            }
            if (this.CurrentReviewMode == ReviewMode.ViToEn)
            {
                this.IndexTracker.RecordNotMemorizedWord(dataGridWordList.SelectedCells[0].RowIndex);
                if (!this.EnglishWordShown)
                {
                    this.DrawWord(word.EnglishWord);
                    this.EnglishWordShown = true;
                }
            }
            Instruction.IncreaseImplementTimes("review_read_word");
        }

        private void buttonView_Click(object sender, EventArgs e)
        {
            if (ListOfWords.Words.Count == 0) return;
            Point point = new Point();
            point.X = Cursor.Position.X - Common.theMainForm.Left + 15;
            point.Y = Cursor.Position.Y - Common.theMainForm.Top;            
            Word word = this.GetSelectedWord();            
            toolTip.Show( this.revealWord(word), Common.theMainForm, point);
            //show example/image
            /*if ( (word.Example != "" && word.Image != "") || word.Image != "")
            {
                panelWordExample.Visible = true;
                richTextBoxWordExamplePartial.Visible = true;
                pictureBoxWordImage.Visible = true;
                richTextBoxWordExampleFull.Visible = false;
                this.ExampleShown = true;
                //
                richTextBoxWordExamplePartial.Text = word.Example;
                richTextBoxWordExamplePartial.BackColor = Color.FromArgb(Common.configuration.WordPlayingBackColor);
                richTextBoxWordExamplePartial.ForeColor = Color.FromArgb(Common.configuration.WordPlayingForeColor);
                pictureBoxWordImage.Image = Image.FromFile(Path.Combine(Common.LiveDataPath, word.Image));
            }
            else if (word.Example != "")
            {
                panelWordExample.Visible = true;
                richTextBoxWordExamplePartial.Visible = false;
                pictureBoxWordImage.Visible = false;
                richTextBoxWordExampleFull.Visible = true;
                this.ExampleShown = true;
                //                                
                richTextBoxWordExampleFull.Text = word.Example;
                richTextBoxWordExampleFull.BackColor = Color.FromArgb(Common.configuration.WordPlayingBackColor);
                richTextBoxWordExampleFull.ForeColor = Color.FromArgb(Common.configuration.WordPlayingForeColor);
            }
            else
            {
                panelWordExample.Visible = false;
                if (this.CurrentReviewMode == ReviewMode.ViToEn && !this.EnglishWordShown) 
                {
                    this.DrawWord(word.EnglishWord);
                    this.EnglishWordShown = true;
                }
            }*/
            this.ShowWordExample(word);
            //update no memorized word
            this.IndexTracker.RecordNotMemorizedWord(dataGridWordList.SelectedCells[0].RowIndex);
            string instruction = this.CurrentReviewMode == ReviewMode.EnToVi ? "review_view_meaning" : "review_view_word";
            Instruction.IncreaseImplementTimes(instruction);
        }

        private void ShowWordExample(Word word) 
        {
            if ((word.Example != "" && word.Image != "") || word.Image != "")
            {
                panelWordExample.Visible = true;
                richTextBoxWordExamplePartial.Visible = true;
                pictureBoxWordImage.Visible = true;
                richTextBoxWordExampleFull.Visible = false;
                this.ExampleShown = true;
                //
                richTextBoxWordExamplePartial.Text = word.Example;
                richTextBoxWordExamplePartial.BackColor = Color.FromArgb(Common.configuration.WordPlayingBackColor);
                richTextBoxWordExamplePartial.ForeColor = Color.FromArgb(Common.configuration.WordPlayingForeColor);
                pictureBoxWordImage.Image = Image.FromFile(Path.Combine(Common.LiveDataPath, word.Image));
            }
            else if (word.Example != "")
            {
                panelWordExample.Visible = true;
                richTextBoxWordExamplePartial.Visible = false;
                pictureBoxWordImage.Visible = false;
                richTextBoxWordExampleFull.Visible = true;
                this.ExampleShown = true;
                //                                
                richTextBoxWordExampleFull.Text = word.Example;
                richTextBoxWordExampleFull.BackColor = Color.FromArgb(Common.configuration.WordPlayingBackColor);
                richTextBoxWordExampleFull.ForeColor = Color.FromArgb(Common.configuration.WordPlayingForeColor);
            }
            else
            {
                panelWordExample.Visible = false;
                if (this.CurrentReviewMode == ReviewMode.ViToEn && !this.EnglishWordShown)
                {
                    this.DrawWord(word.EnglishWord);
                    this.EnglishWordShown = true;
                }
            }
        }

        private Word GetSelectedWord()
        {
            DataGridViewCell cell = dataGridWordList.Rows[dataGridWordList.SelectedCells[0].RowIndex].Cells["Id"];
            int wordId = Convert.ToInt32(cell.Value);
            Word word = new Word();
            word = word.Load(wordId);
            return word;
        }
        private void buttonView_MouseLeave(object sender, EventArgs e)
        {
            if (ListOfWords.Words.Count == 0) return;
            toolTip.Hide(Common.theMainForm);
            /*panelWordExample.Visible = false;
            Word word = this.GetSelectedWord();
            this.DrawWord(word.EnglishWord);
            toolTip.Hide(Common.theMainForm);*/
        }
        private void buttonAlreadyLearnt_Click(object sender, EventArgs e)
        {
            //if(this.ListOfWords.Words.Count != 0) this.AlreadyLearntConfirm();
            if (this.ListOfWords.Words.Count != 0)
            {                
                this.ListOfWords.UpdateLeartTime(this.IndexTracker.GetNotRecalledTimes()); //update learnt times
                Common.NeedRecalculateWordCounts = true; // set flag for recalating word counts in category tab
                this.ListOfWords = new WordList();
                dataGridWordList.DataSource = this.ListOfWords;
                buttonAlreadyLearnt.Enabled = false;
                this.DisplayListOfWords(true);
                Instruction.IncreaseImplementTimes("review_memorized_confirm");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(Common.SystemConfiguration.AdLink);
        }

        private void ShowAd()
        {
            if (Common.SystemConfiguration.AdShown == false)
            {
                pictureBoxShowAdd.Visible = false;
            }
            else
            {
                try
                {
                    string imagePath = Path.Combine(Common.AppPath, Common.SystemConfiguration.AdImageSrc);
                    if (File.Exists(imagePath))
                    {
                        FileInfo fileInfo = new FileInfo(imagePath);
                        if (fileInfo.Length > 0)
                        {
                            Image image = Image.FromFile(Common.SystemConfiguration.AdImageSrc);
                            byte[] imageBytes = this.ConvertImageToByteArray(image, image.RawFormat);
                            pictureBoxShowAdd.Image = Utils.ImageFromBytes(imageBytes);
                            image.Dispose();
                        }
                    }
                }
                catch (Exception) { }
            }
        }

        private byte[] ConvertImageToByteArray(Image imageToConvert,ImageFormat formatOfImage)
        {
            byte[] Ret;           
            using (MemoryStream ms = new MemoryStream())
            {
                imageToConvert.Save(ms, imageToConvert.RawFormat);
                Ret = ms.ToArray();
            }      
            return Ret;
        }        

        private void contextMenuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            DataGridViewCell selectedCell = (DataGridViewCell)dataGridWordList.SelectedCells[0];            
            Word word = this.GetSelectedWord();
            //
            if (e.ClickedItem.Name == "Delete")
            {                
                word.Delete();
                // remove word from current list
                this.HideWord(selectedCell.RowIndex);                
                Common.RecordDeletedWord(word.Id, "review");
            }
            else if (e.ClickedItem.Name == "Edit")
            {
                this.EditedWordRealIndex = selectedCell.RowIndex;
                this.OpenEditForm(word.Id);
            }
            else if (e.ClickedItem.Name == "Read")
            {                
                word.GetWordSoundBytes();
                if (this.PlaySoundThread != null) this.PlaySoundThread.Abort();
                this.PlaySoundThread = new Thread(this.PlayWordSound2);
                this.PlaySoundThread.Start(word);
                this.IndexTracker.RecordNotMemorizedWord(selectedCell.RowIndex);
            }
        }

        private void HideWord(int RowIndex)
        {
            int NextSelectedIndex = this.IndexTracker.Exclude(RowIndex);
            if (this.IndexTracker.IsAllIndexesExcluded())
            {
                this.ListOfWords = new WordList();
                this.DisplayListOfWords();
            }
            else
            {
                if (NextSelectedIndex != -1)
                {
                    DataGridViewCell nextSelectedCell = dataGridWordList.Rows[NextSelectedIndex].Cells["Content"];
                    nextSelectedCell.Selected = true;
                    dataGridWordList.Rows[RowIndex].Visible = false;
                    Word nextSelectedWord = this.ListOfWords.Words[nextSelectedCell.RowIndex];                    
                    this.DrawWord(this.displayOfWordOnScreen(nextSelectedWord));
                }
            }
            // redraw background color of rows
            this.RedrawRowBackColor(this.IndexTracker.GetNotMemoriedWords());
        }

        private void hideTooltip(object sender, EventArgs e)
        {
            toolTip.Hide(Common.theMainForm);
        }        

        private void dataGridWordList_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {            
            Instruction.ShowInstructions("review_list_item", toolTip, Common.theMainForm);
        }

        private void contextMenuStrip_Opening(object sender, CancelEventArgs e)
        {
            this.MenuStripOpened = true;
            Instruction.IncreaseImplementTimes("review_list_item_right_click");
        }

        private void buttonAlreadyLearnt_MouseEnter(object sender, EventArgs e)
        {
            Instruction.ShowInstructions("review_memorized_confirm", toolTip, Common.theMainForm);
        }
        
        private void buttonPlayPause_MouseEnter(object sender, EventArgs e)
        {
            Instruction.ShowInstructions("review_read_list", toolTip, Common.theMainForm);
        }

        private void buttonStart_MouseEnter(object sender, EventArgs e)
        {
            Instruction.ShowInstructions("review_start_review", toolTip, Common.theMainForm);
        }

        private void buttonPrevious_MouseEnter(object sender, EventArgs e)
        {
            if (this.IsListPresent())
            {
                Instruction.ShowInstructions("review_previous_word", toolTip, Common.theMainForm);
            }
        }

        private void buttonNext_MouseEnter(object sender, EventArgs e)
        {
            if (this.IsListPresent())
            {
                Instruction.ShowInstructions("review_next_word", toolTip, Common.theMainForm);
            }
        }

        private void buttonRead_MouseEnter(object sender, EventArgs e)
        {
            if (this.IsListPresent())
            {
                Instruction.ShowInstructions("review_read_word", toolTip, Common.theMainForm);
            }
        }

        private void buttonView_MouseEnter(object sender, EventArgs e)
        {            
            if (this.IsListPresent())
            {
                string instruction = CurrentReviewMode == ReviewMode.EnToVi ? "review_view_meaning" : "review_view_word";
                Instruction.ShowInstructions(instruction, toolTip, Common.theMainForm);
            }
        }        
        
        private void panelDisplayWord_MouseEnter(object sender, EventArgs e)
        {
            if (this.IsListPresent())
            {
                Instruction.ShowInstructions("review_open_large_screen", toolTip, Common.theMainForm);
            }
        }        

        private void contextMenuStrip_Closing(object sender, ToolStripDropDownClosingEventArgs e)
        {
            this.MenuStripOpened = false;
            //this.MouseOverWordList = false;
        }

        private void contextMenuStripSelectReviewMode_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            /*if (e.ClickedItem.Name == "WordSound")
            {
                this.ReviewMode = ReviewModes.WordSound;                
                //this.contextMenuStripSelectReviewMode.Items["WordSound"].Select = true;
                
            }
            else if (e.ClickedItem.Name == "WordOnly")
            {
                this.ReviewMode = ReviewModes.WordOnly;
            }
            else if (e.ClickedItem.Name == "MeaningOnly")
            {
                this.ReviewMode = ReviewModes.MeaningOnly;
            }
            else if (e.ClickedItem.Name == "SoundOnly")
            {
                this.ReviewMode = ReviewModes.SounOnly;
            }*/

        }

        private void comboBoxReviewMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.CurrentReviewMode = ((ReviewMode)comboBoxReviewMode.SelectedItem).value;
            this.DisplayListOfWords(false,true);
            this.ExcludeDeletedWords();
        }           
        
        private string displayOfWordOnList(){
            if (this.CurrentReviewMode == ReviewMode.EnToVi)
            {
                return "EnglishWord";
            }
            else
            {
                return "MotherLangMeaning";
            }
        }

        private string displayOfWordOnScreen(Word word)
        {
            if (this.CurrentReviewMode == ReviewMode.EnToVi)
            {
                return word.EnglishWord;
            }
            else
            {
                return word.MotherLangMeaning;
            }
        }

        private string revealWord(Word word)
        {
            if (this.CurrentReviewMode == ReviewMode.EnToVi)
            {
                return word.MotherLangMeaning;
            }
            else
            {
                return word.EnglishWord;
            }
        }

        private bool IsListPresent()
        {
            return this.ListOfWords.Words.Count > 0;
        }
        
    }

    public class ReviewMode
    {
        //public static int WordSound = 1;
        //public static int WordOnly = 2;
        //public static int MeaningOnly = 3;
        //
        public int value { get; set; }
        public string display { get; set; }
        //
        public static int EnToVi = 1;
        public static int ViToEn = 2;

        public ReviewMode(int value, string display){
            this.value = value;
            this.display = display;
        }

        public static List<ReviewMode> modes()
        {
            List<ReviewMode> list = new List<ReviewMode>();
            list.Add(new ReviewMode(EnToVi, "en -> vi"));
            list.Add(new ReviewMode(ViToEn, "vi -> en"));            
            return list;
        }        

    }


    class WordIndexTracker
    {
        private int Turn = 1;
        private int SubIndex = 0;        
        private Dictionary<int, List<int>> NotMemorizedWords = new Dictionary<int, List<int>>();
        private Dictionary<int, int> NotRecalledTimes = new Dictionary<int, int>();
        private Dictionary<int, bool> NotRecalledTrack = new Dictionary<int, bool>();
        private Dictionary<int, bool> ExcludedIndexes = new Dictionary<int, bool>();        
        private WordList ListOfWords = null;

        public WordIndexTracker(WordList listOfWord)
        {
            this.ListOfWords = listOfWord;
        }

        public int Next()
        {            
            this.SubIndex++;
            if (this.Turn == 1)
            {
                if (this.SubIndex == ListOfWords.Words.Count)
                {
                    if (this.NotMemorizedWords.ContainsKey(this.Turn))
                    {
                        this.Turn++;
                    }
                    this.SubIndex = 0;
                    this.NotRecalledTrack.Clear();
                }
            }
            else
            {
                if (this.SubIndex == this.NotMemorizedWords[this.Turn - 1].Count())
                {
                    if (this.NotMemorizedWords.ContainsKey(this.Turn))
                    {
                        this.Turn++;
                    }
                    else
                    {
                        this.Turn = 1;
                        this.NotMemorizedWords.Clear();
                    }
                    this.SubIndex = 0;
                    this.NotRecalledTrack.Clear();
                }
            }
            if (!this.IsAllIndexesExcluded())
            {
                while ( this.IsIndexExcluded(this.Current()) )
                {
                    this.Next();
                }
            }
            return this.Current();
        }

        public int Previous()
        {
            int CurrentSubIndex = this.SubIndex;
            bool found = false;            
            while (this.SubIndex > 0)            
            {
                this.SubIndex--;
                if (!this.IsIndexExcluded(this.Current()))
                {
                    found = true;
                    break;
                }
            }            
            if (!found) this.SubIndex = CurrentSubIndex;
            return this.Current();
        }

        public int Current()
        {
            int WordIndex = 0;
            if (this.Turn == 1)
            {
                WordIndex = SubIndex;
            }
            else
            {
                if (this.NotMemorizedWords.ContainsKey(this.Turn - 1))
                {
                    WordIndex = this.NotMemorizedWords[this.Turn - 1][SubIndex];
                }
            }
            return WordIndex;
        }

        public int Exclude(int WordIndex)
        {
            int NextSelectedIndex = -1;
            if (WordIndex == this.Current()) // if the removed index is the current index
            {
                this.Next(); //move current index forward
                NextSelectedIndex = this.Current();
            }
            else // if the removed index is not the current index
            {                                
                for (int i = WordIndex + 1; i < this.ListOfWords.Words.Count; i++)
                {
                    if (!this.IsIndexExcluded(i))
                    {
                        NextSelectedIndex = i;
                        break;
                    }
                }
                if (NextSelectedIndex == -1)
                {
                    for (int i = WordIndex - 1; i >= 0; i--)
                    {
                        if (!this.IsIndexExcluded(i))
                        {
                            NextSelectedIndex = i;
                            break;
                        }
                    }
                }                
            }
            if (!this.IsIndexExcluded(WordIndex))
            {
                this.ExcludedIndexes.Add(WordIndex, true);
            }
            return NextSelectedIndex;
        }

        public void RecordNotMemorizedWord(int WordIndex)
        {
            if (!this.NotMemorizedWords.ContainsKey(this.Turn))
            {
                this.NotMemorizedWords[this.Turn] = new List<int>();
            }
            if (!this.NotMemorizedWords[this.Turn].Contains(WordIndex))
            {
                this.NotMemorizedWords[this.Turn].Add(WordIndex);
                this.NotMemorizedWords[this.Turn] = this.NotMemorizedWords[this.Turn].OrderBy(wordIndex => wordIndex).ToList();
            }
            // collect not-memorized times
            Word word = this.ListOfWords.Words[WordIndex];
            if (!this.NotRecalledTrack.ContainsKey(word.Id))
            {
                if (!this.NotRecalledTimes.ContainsKey(word.Id))
                {
                    this.NotRecalledTimes[word.Id] = 1;
                }
                else
                {
                    this.NotRecalledTimes[word.Id] += 1;
                }
                this.NotRecalledTrack[word.Id] = true;
            }
        }

        public Dictionary<int, int> GetNotRecalledTimes()
        {
            return this.NotRecalledTimes;
        }

        public bool IsIndexExcluded(int index)
        {
            return this.ExcludedIndexes.ContainsKey(index);
        }

        public bool IsAllIndexesExcluded()
        {
            return this.ListOfWords.Words.Count == this.ExcludedIndexes.Count;
        }

        public List<int> GetNotMemoriedWords()
        {
            if (this.Turn > 1)
            {
                return this.NotMemorizedWords[this.Turn - 1];
            }
            else
            {
                List<int> list = new List<int>();
                for (int i = 0; i < this.ListOfWords.Words.Count; i++)
                {
                    list.Add(i);
                }
                return list;
            }
        }

        public void ResetTurn()
        {
            this.SubIndex = 0;
            this.Turn = 1;
            this.NotMemorizedWords.Clear();
        }
    }
}