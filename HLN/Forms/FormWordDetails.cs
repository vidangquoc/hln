using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using EWords.Classes;

namespace EWords
{
    public delegate void WordDetailsFormClosingCallBack();

    public partial class WordDetailsForm : Form
    {

        private IrrKlang.ISoundEngine SoundEngine;
        private IrrKlang.ISound CurrentPlayingSound;
        private Word CurrentWord = null;
        private MainForm MainForm = null;
        private WordDetailsFormClosingCallBack ClosingCallBack = null;

        public WordDetailsForm(MainForm mainForm, Word word, WordDetailsFormClosingCallBack closingCallBack = null)
        {
            this.CurrentWord = word;
            this.MainForm = mainForm;
            this.ClosingCallBack = closingCallBack;
            InitializeComponent();
            this.Initialize();
        }

        private void Initialize() 
        {
            this.SoundEngine = new IrrKlang.ISoundEngine();
            //
            textEnglishWord.Text = CurrentWord.EnglishWord;
            textEnglishMeaning.Text = CurrentWord.EnglishMeaning;
            textMotherLangMeaning.Text = CurrentWord.MotherLangMeaning;
            textExample.Text = CurrentWord.Example;
            textNote.Text = CurrentWord.Note;
            //
            List<Category> categories = Common.DataConnector.GetCategoryList("").OrderBy(c => c.Name, new AlphanumComparator()).ToList<Category>(); 
            Category selectedCategory = null;
            foreach (Category category in categories)
            {
                comboBoxCategory2.Items.Add(category);
                if (category.Id == CurrentWord.CategoryId) 
                {
                    selectedCategory = category;
                }
            }            
            comboBoxCategory2.ValueMember = "Id";
            comboBoxCategory2.DisplayMember = "Name";
            comboBoxCategory2.SelectedItem = selectedCategory;
            //
            if (this.CurrentWord.Sound1 == "") 
            {
                labelSound1.Visible = false;
                buttonSound1.Visible = false;
                buttonDeleteSound1.Visible = false;
            }
            if (this.CurrentWord.Sound2 == "") 
            {
                labelSound2.Visible = false;
                buttonSound2.Visible = false;
                buttonDeleteSound2.Visible = false;
            }
            //
            labelCharCount.Text = "";
        }
        
        private void WordDetailsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.ClosingCallBack != null) this.ClosingCallBack();            
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!this.validateWord()) return;
            Regex reg = new Regex(@"\s+");
            CurrentWord.EnglishWord = reg.Replace(textEnglishWord.Text," ").Trim();    
            Category selectedCategory = (Category)comboBoxCategory2.SelectedItem;
            CurrentWord.CategoryId = selectedCategory.Id;
            CurrentWord.EnglishMeaning = textEnglishMeaning.Text;
            CurrentWord.MotherLangMeaning = textMotherLangMeaning.Text;
            CurrentWord.Example = textExample.Text;
            CurrentWord.Note = textNote.Text;
            CurrentWord.Save();
            Common.NeedRecalculateWordCounts = true; // set flag for recalating word counts in category tab
            this.Close();
        }

        private bool validateWord()
        {            
            if (textEnglishWord.Text.Trim() == "")
            {
                textEnglishWord.Focus();
                MyMessageBox.Show("Hãy nhập từ", buttonOK: true);
                return false;
            }

            if (textMotherLangMeaning.Text.Trim() == "")
            {
                textMotherLangMeaning.Focus();
                MyMessageBox.Show("Hãy nhập nghĩa của từ", buttonOK: true);
                return false;
            }           
            return true;
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSound1_Click(object sender, EventArgs e)
        {
            string soundFilePath = Path.Combine(Common.dataPath,this.CurrentWord.Sound1);
            if (CurrentPlayingSound != null) CurrentPlayingSound.Stop();           
            SoundEngine.RemoveAllSoundSources();
            CurrentPlayingSound = SoundEngine.Play2D(soundFilePath, false);
        }

        private void buttonSound2_Click(object sender, EventArgs e)
        {
            if (this.CurrentWord.Sound2 != "")
            {
                string soundFilePath = Path.Combine(Common.dataPath, this.CurrentWord.Sound2);
                if (CurrentPlayingSound != null) CurrentPlayingSound.Stop();               
                SoundEngine.RemoveAllSoundSources();
                CurrentPlayingSound = SoundEngine.Play2D(soundFilePath, false);
            }
        }

        private void buttonDeleteSound1_Click(object sender, EventArgs e)
        {
            if (MyMessageBox.Show("Bạn muốn xoá file âm thanh?", buttonYes:true, buttonNO: true) == DialogResult.Yes)
            {
                string soundFilePath = Path.Combine(Common.dataPath, this.CurrentWord.Sound1);
                if (File.Exists(soundFilePath))
                {
                    File.Delete(soundFilePath);                    
                }
                this.CurrentWord.Sound1 = "";
                //
                if (this.CurrentWord.Sound2 != "")
                {
                    // Move sound2 to sound1
                    this.CurrentWord.Sound1 = this.CurrentWord.Sound2;
                    this.CurrentWord.Sound2 = "";
                    //
                    labelSound2.Visible = false;
                    buttonSound2.Visible = false;
                    buttonDeleteSound2.Visible = false;
                }
                else
                {
                    this.CurrentWord.GotWordSound = 0;
                    this.CurrentWord.Attempts = 0;
                    //
                    labelSound1.Visible = false;
                    buttonSound1.Visible = false;
                    buttonDeleteSound1.Visible = false;
                }
                this.CurrentWord.Save();
            }
        }

        private void buttonDeleteSound2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn muốn xoá file âm thanh?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {                
                string soundFilePath = Path.Combine(Common.dataPath, this.CurrentWord.Sound2);
                if (File.Exists(soundFilePath))
                {
                    File.Delete(soundFilePath);                    
                }
                this.CurrentWord.Sound2 = "";
                this.CurrentWord.Save();
                //
                labelSound2.Visible = false;
                buttonSound2.Visible = false;
                buttonDeleteSound2.Visible = false;
            }
        }

        private void textEnglishWord_KeyUp(object sender, KeyEventArgs e)
        {
            if (textEnglishWord.Text.Length > Common.configuration.WordMaxLength)
            {
                e.Handled = true;
                textEnglishWord.Text = textEnglishWord.Text.Substring(0, Common.configuration.WordMaxLength);
                textEnglishWord.SelectionStart = textEnglishWord.Text.Length;
            }
            labelCharCount.Text = (Common.configuration.WordMaxLength - textEnglishWord.Text.Length).ToString();
        }
    }
}
