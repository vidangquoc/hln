using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using HLN.Classes;
using System.Threading;
using System.Net.NetworkInformation;

namespace HLN.Forms
{
    public delegate void UCWordEditSavingCallBack();
    public delegate void UCWordEditClosingCallBack();
    public partial class UCWordEdit : UserControl
    {
        private delegate void GetSoundCallBack(bool hasFile);
        //private IrrKlang.ISoundEngine SoundEngine;
        //private IrrKlang.ISound CurrentPlayingSound;
        private int SoundEngine;
        private int CurrentPlayingSound;
        private int CurrentWordId = 0;
        private Word CurrentWord = null;
        private Thread GetSoundThread = null;
        UCWordEditSavingCallBack SavingCallback = null;
        UCWordEditClosingCallBack ClosingCallback = null;

        public UCWordEdit()
        {
            InitializeComponent();            
        }

        public void Initialize(int wordId = 0, UCWordEditSavingCallBack savingCallback = null, UCWordEditClosingCallBack closingCallback = null)
        {
            this.CurrentWordId = wordId;
            this.SavingCallback = savingCallback;
            this.ClosingCallback = closingCallback;
            //
            this.CurrentWord = new Word();
            if (this.CurrentWordId != 0)
            {
                this.CurrentWord = Word.Load(this.CurrentWordId);
            }
            //this.SoundEngine = new IrrKlang.ISoundEngine();
            //
            List<Category> categories = Common.DataConnector.GetCategoryList("").OrderBy(c => c.Name, new AlphanumComparator()).ToList<Category>();
            comboBoxCategory.DataSource = categories;
            comboBoxCategory.ValueMember = "Id";
            comboBoxCategory.DisplayMember = "Name";
            //set default category
            if (this.CurrentWordId == 0)
            {
                Category cat = new Category();
                cat = cat.Load(Common.configuration.SaveWordDefaultCategory);
                if (cat != null)//if category exists
                {
                    comboBoxCategory.SelectedValue = Common.configuration.SaveWordDefaultCategory;
                }
                else if (categories.Count() > 0)
                {
                    comboBoxCategory.SelectedIndex = 0;
                }
                //
                textEnglishWord.Focus();                
                labelSound1.Visible = false;
                labelSound2.Visible = false;
                buttonSound1.Visible = false;
                buttonSound2.Visible = false;
                buttonDeleteSound1.Visible = false;
                buttonDeleteSound2.Visible = false;
                buttonClose.Visible = false;                
                linkLabelGetSoundFile.Visible = false;
                buttonSave.Visible = false;
                linkLabelWebLink.Visible = false;
            }
            else 
            {                
                textEnglishWord.Text = CurrentWord.EnglishWord;
                comboBoxCategory.SelectedValue = this.CurrentWord.CategoryId;
                textEnglishMeaning.Text = CurrentWord.EnglishMeaning;
                textMotherLangMeaning.Text = CurrentWord.MotherLangMeaning;
                richTextExample.Text = CurrentWord.Example;                
                buttonAddCategory.Visible = false;                
                linkLabelGetSoundFile.Visible = false;
                buttonSave2.Visible = false;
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
                if (this.CurrentWord.Sound1 == "" && this.CurrentWord.Sound2 == "")
                {                    
                    linkLabelGetSoundFile.Visible = true;
                }
                if (this.CurrentWord.Link == "")
                {
                    linkLabelWebLink.Visible = false;
                }
            }
            labelCharCount.Text = "";  
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            this.SaveData();
        }

        private void SaveData()
        {
            if (!this.validateNewWord()) return;
            Regex reg = new Regex(@"\s+");
            if ( this.CurrentWordId != 0 )this.CurrentWord = Word.Load(this.CurrentWord.Id); // reload word to update changes made by search_sound_files thread
            string oldEnglishWord = this.CurrentWord.EnglishWord;
            this.CurrentWord.EnglishWord = reg.Replace(textEnglishWord.Text, " ").Trim();
            Category selectedCategory = (Category)comboBoxCategory.SelectedItem;
            this.CurrentWord.CategoryId = selectedCategory.Id;
            this.CurrentWord.EnglishMeaning = textEnglishMeaning.Text;
            this.CurrentWord.MotherLangMeaning = textMotherLangMeaning.Text;
            this.CurrentWord.Example = richTextExample.Text;
            if (this.CurrentWordId != 0 && this.CurrentWord.EnglishWord != oldEnglishWord)
            {
                this.CurrentWord.EraseSoundData();
            }
            this.CurrentWord.Save();           
            Common.NeedRecalculateWordCounts = true; // set flag for recalating word counts in category tab
            //Save current category if new word is being added
            if (this.CurrentWordId == 0 && Common.configuration.SaveWordDefaultCategory != this.CurrentWord.CategoryId)
            {
                Common.configuration.SaveWordDefaultCategory = this.CurrentWord.CategoryId;
                Common.configuration.Save();
            }
            //reset form
            this.ResetNewWordForm();
            if (this.SavingCallback != null) this.SavingCallback();
        }        

        private bool validateNewWord()
        {
            if (textEnglishWord.Text.Trim() == "")
            {
                textEnglishWord.Focus();
                MyMessageBox.Show("Hãy nhập từ.", buttonOK: true);
                return false;
            }

            if (textMotherLangMeaning.Text.Trim() == "")
            {
                textMotherLangMeaning.Focus();
                MyMessageBox.Show("Hãy nhập nghĩa của từ.", buttonOK: true);
                return false;
            }

            if ( richTextExample.Text.Trim() == "")
            {
                textMotherLangMeaning.Focus();
                MyMessageBox.Show("Hãy nhập ví dụ.", buttonOK: true);
                return false;
            }

            Category selectedCategory = (Category)comboBoxCategory.SelectedItem;
            if (comboBoxCategory.Items.Count == 0)
            {
                MyMessageBox.Show("Bạn chưa có danh mục. Hãy tạo danh mục trước khi thêm từ mới.", buttonOK: true);
                return false;
            }
            return true;
        }

        private void ResetNewWordForm()
        {
            this.CurrentWord = new Word();
            textEnglishWord.Text = "";
            textEnglishWord.Focus();
            textEnglishMeaning.Text = "";
            textMotherLangMeaning.Text = "";
            richTextExample.Text = "";           
            labelCharCount.Text = "";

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

        private void buttonAddCategory_Click(object sender, EventArgs e)
        {
            CategoryForm catForm = new CategoryForm(this.NewCategoryAdded);
            catForm.ShowDialog();
        }

        private void NewCategoryAdded()
        {
            //MyMessageBox.Show("Đã tạo danh mục", buttonOK: true);
            this.Initialize();
        }

        private void buttonSound1_Click(object sender, EventArgs e)
        {            
            /*string soundFilePath = Path.Combine(Common.LiveDataPath,this.CurrentWord.Sound1);
            if (CurrentPlayingSound != null) CurrentPlayingSound.Stop();           
            SoundEngine.RemoveAllSoundSources();
            CurrentPlayingSound = SoundEngine.Play2D(soundFilePath, false);*/
        }

        private void buttonDeleteSound1_Click(object sender, EventArgs e)
        {
            if (MyMessageBox.Show("Bạn muốn xoá phát âm?", buttonYes: true, buttonNO: true) == DialogResult.Yes)
            {
                string soundFilePath = Path.Combine(Common.LiveDataPath, this.CurrentWord.Sound1);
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
                    labelSound2.Visible = false;
                    buttonSound2.Visible = false;
                    buttonDeleteSound2.Visible = false;
                }
                else
                {
                    this.CurrentWord.GotWordSound = 0;
                    this.CurrentWord.Attempts = 0;                    
                    labelSound1.Visible = false;
                    buttonSound1.Visible = false;
                    buttonDeleteSound1.Visible = false;
                    linkLabelGetSoundFile.Visible = true;                    
                }
                this.CurrentWord.Save();
            }
        }

        private void buttonSound2_Click(object sender, EventArgs e)
        {
            if (this.CurrentWord.Sound2 != "")
            {
                string soundFilePath = Path.Combine(Common.LiveDataPath, this.CurrentWord.Sound2);
                //if (CurrentPlayingSound != null) CurrentPlayingSound.Stop();
                //SoundEngine.RemoveAllSoundSources();
                //CurrentPlayingSound = SoundEngine.Play2D(soundFilePath, false);
            }
        }

        private void buttonDeleteSound2_Click(object sender, EventArgs e)
        {            
            if (MyMessageBox.Show("Bạn muốn xoá phát âm?", buttonYes: true, buttonNO: true) == DialogResult.Yes)
            {
                string soundFilePath = Path.Combine(Common.LiveDataPath, this.CurrentWord.Sound2);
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

        private void buttonClose_Click(object sender, EventArgs e)
        {
            if (this.ClosingCallback != null) this.ClosingCallback();
        }
        
        private void textEnglishWord_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.SaveData();
            }
        }

        private void comboBoxCategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.SaveData();
            }
        }

        private void textEnglishMeaning_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.SaveData();
            }
        }

        private void textMotherLangMeaning_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.SaveData();
            }
        }

        private void richTextExample_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.SaveData();
            }
        }        

        private void GetSoundFile()
        {
            bool hasFile = false;
            this.CurrentWord = Word.Load(this.CurrentWord.Id); // reload word to update changes made by search_sound_files thread
            if (this.CurrentWord.Sound1 == "" && this.CurrentWord.Sound2 == "") // if word doesn't have sound files
            {
                SoundProcessor processor = new SoundProcessor();
                hasFile = processor.GetSoundFiles(this.CurrentWord, true);  
            }
            else // if word already has sound files
            {
                hasFile = true;
            }

            GetSoundCallBack cb = new GetSoundCallBack(this.GetSoundFileResult);
            if (!this.IsDisposed) this.Invoke(cb, hasFile);
        }

        private void GetSoundFileResult(bool hasFile)
        {
            MyMessageBox.CloseMessageBox();            
            if (!hasFile)
            {                
                MyMessageBox.Show("Không tìm thấy phát âm", buttonOK: true, modal: false, owner: this.ParentForm);
            }
            else
            {                
                linkLabelGetSoundFile.Visible = false;
                bool sound1Exists = (this.CurrentWord.Sound1 != "");
                labelSound1.Visible = sound1Exists;
                buttonSound1.Visible = sound1Exists;
                buttonDeleteSound1.Visible = sound1Exists;
                bool sound2Exists = (this.CurrentWord.Sound2 != "");
                labelSound2.Visible = sound2Exists;
                buttonSound2.Visible = sound2Exists;
                buttonDeleteSound2.Visible = sound2Exists;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormSearchImage form = new FormSearchImage(this.CurrentWord.Id);
            form.ShowDialog();
        }        

        private void linkLabelWebLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string link = this.CurrentWord.Link;
            Regex reg = new Regex(@"^https?://");
            if (!reg.IsMatch(link))
            {                          
                link = Path.Combine(Common.LiveDataPath, this.CurrentWord.Link);               
            }
            System.Diagnostics.Process.Start(link);
        }       

        private void linkLabelSearchImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormSearchImage form = new FormSearchImage(this.CurrentWord.Id);
            form.ShowDialog();
        }

        private void linkLabelGetSoundFile_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (this.GetSoundThread != null) this.GetSoundThread.Abort();
            this.GetSoundThread = new Thread(GetSoundFile);
            this.GetSoundThread.Start();            
            int timer = Convert.ToInt32(Common.GetSoundTimeout / 1000);
            DialogResult result = MyMessageBox.Show("Đang tìm...", buttonCancel: true, modal: true, timer: timer);
            if (result == DialogResult.Cancel)
            {
                this.GetSoundThread.Abort();
            }
        }
    }
}
