using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using HLN.Classes;

namespace HLN.Forms
{
    public partial class UCSearchWord : UserControl
    {
        delegate void PlaySoundCallBack(byte[] soundBytes);
        private Thread PlaySoundThread = null;
        WordList CurrentSearchWordList = null;
        int CurrentWordIndex = 0;
        private IrrKlang.ISoundEngine SoundEngine;
        private IrrKlang.ISound CurrentPlayingSound;

        public UCSearchWord()
        {
            InitializeComponent();
        }

        public void Initialize()
        {
            SoundEngine = new IrrKlang.ISoundEngine();
            comboBoxSearchWordCategory.Items.Clear();
            Category cat = new Category();
            cat.Id = -1;
            cat.Name = "Tất cả";
            comboBoxSearchWordCategory.Items.Add(cat);
            //
            List<Category> categories = Common.DataConnector.GetCategoryList("").OrderBy(c => c.Name, new AlphanumComparator()).ToList<Category>();
            foreach (Category category in categories)
            {
                comboBoxSearchWordCategory.Items.Add(category);
            }
            comboBoxSearchWordCategory.ValueMember = "Id";
            comboBoxSearchWordCategory.DisplayMember = "Name";
            comboBoxSearchWordCategory.SelectedIndex = 0;           
        }

        private void buttonSearchWord_Click(object sender, EventArgs e)
        {
            this.DisplaySearchedWordList();
        }

        private void DisplaySearchedWordList()
        {
            //load word list           
            CurrentSearchWordList = new WordList();
            Category selectedCategory = (Category)comboBoxSearchWordCategory.SelectedItem;
            CurrentSearchWordList.GetWords(selectedCategory.Id, textBoxSearchWord.Text, false, false, 5000);
            //initialize word datagrid
            if (dataGridSearchWordList.ColumnCount == 0)
            {
                DataGridViewTextBoxColumn column2 = new DataGridViewTextBoxColumn();
                column2.Name = "Id";
                column2.DataPropertyName = "Id";
                column2.Visible = false;
                dataGridSearchWordList.Columns.Add(column2);

                dataGridSearchWordList.AutoGenerateColumns = false;
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.DataPropertyName = "EnglishWord";
                column.Name = "Word";
                dataGridSearchWordList.Columns.Add(column);

                DataGridViewTextBoxColumn column3 = new DataGridViewTextBoxColumn();
                column3.Name = "Meaning";
                column3.DataPropertyName = "MotherLangMeaning";
                dataGridSearchWordList.Columns.Add(column3);
            }
            dataGridSearchWordList.DataSource = CurrentSearchWordList.Words;
        }

        private void ReloadWord()
        {
            Word oldWord = this.CurrentSearchWordList.Words[CurrentWordIndex];
            this.CurrentSearchWordList.Words[CurrentWordIndex] = oldWord.Load(oldWord.Id);
            if (oldWord.EnglishWord != this.CurrentSearchWordList.Words[CurrentWordIndex].EnglishWord)
            {
                //update datagrid
                foreach (DataGridViewRow row in this.dataGridSearchWordList.Rows)
                {
                    int id = Convert.ToInt32(row.Cells["Id"].Value);
                    if (id == oldWord.Id)
                    {
                        DataGridViewCell cell = row.Cells["Word"];
                        cell.Value = this.CurrentSearchWordList.Words[CurrentWordIndex].EnglishWord;
                        DataGridViewCell cell2 = row.Cells["Meaning"];
                        cell2.Value = this.CurrentSearchWordList.Words[CurrentWordIndex].MotherLangMeaning;
                    }
                }
                //erase sound data
                this.CurrentSearchWordList.Words[CurrentWordIndex].EraseSoundData();
            }
            // reload sound data
            this.CurrentSearchWordList.Words[CurrentWordIndex].GetWordSoundBytes();
        }

        private void comboBoxSearchWordCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.DisplaySearchedWordList();
            textBoxSearchWord.Focus();
        }

        private void textBoxSearchWord_TextChanged(object sender, EventArgs e)
        {
            this.DisplaySearchedWordList();
        }        

        private void contextMenuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            DataGridViewCell cell = (DataGridViewCell)dataGridSearchWordList.SelectedRows[0].Cells["Id"];
            int wordId = Convert.ToInt32(cell.Value);
            Word word = new Word();
            word = word.Load(wordId);
            //
            if (e.ClickedItem.Name == "Delete")
            {                                
                word.Delete();
                //record deleted word
                Common.RecordDeletedWord(wordId, "search");
                //re-display list
                this.DisplaySearchedWordList();
            }
            else if( e.ClickedItem.Name == "Edit" )
            {
                this.OpenEditForm(wordId);
            }
            else if (e.ClickedItem.Name == "Read")
            {
                if (this.PlaySoundThread != null) this.PlaySoundThread.Abort();
                this.PlaySoundThread = new Thread(this.PlayWordSound);
                this.PlaySoundThread.Start(word);               
            } 
        }

        private void PlayWordSound(object inWord)
        {
            Word word = (Word)inWord;            
            word.GetWordSoundBytes();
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
            CurrentPlayingSound.Volume = 1;
        }

        private void OpenEditForm(int wordId)
        {
            FormWordEditClosingCallBack callback = new FormWordEditClosingCallBack(this.ReloadWord);
            FormWordEdit wordEditForm = new FormWordEdit(wordId, callback);
            wordEditForm.Show();
        }       

        private void dataGridSearchWordList_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            Instruction.ShowInstructions("search_list_item", toolTip, Common.theMainForm);
        }

        private void contextMenuStrip_Opening(object sender, CancelEventArgs e)
        {
            Instruction.IncreaseImplementTimes("search_list_item_right_click");
        }        
        private void hideTooltip(object sender, DataGridViewCellEventArgs e)
        {
            toolTip.Hide(Common.theMainForm);
        }
    }
}