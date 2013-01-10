namespace EWords
{
    partial class WordDetailsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelCategory2 = new System.Windows.Forms.Label();
            this.comboBoxCategory2 = new System.Windows.Forms.ComboBox();
            this.textNote = new System.Windows.Forms.RichTextBox();
            this.textExample = new System.Windows.Forms.TextBox();
            this.textMotherLangMeaning = new System.Windows.Forms.TextBox();
            this.textEnglishMeaning = new System.Windows.Forms.TextBox();
            this.textEnglishWord = new System.Windows.Forms.TextBox();
            this.labelExtraInfo = new System.Windows.Forms.Label();
            this.labelExample = new System.Windows.Forms.Label();
            this.buttonSave = new System.Windows.Forms.Button();
            this.labelMotherLangMeaning = new System.Windows.Forms.Label();
            this.labelEnglishMeaning = new System.Windows.Forms.Label();
            this.labelEnglishWord = new System.Windows.Forms.Label();
            this.buttonClose = new System.Windows.Forms.Button();
            this.labelSound1 = new System.Windows.Forms.Label();
            this.labelSound2 = new System.Windows.Forms.Label();
            this.buttonSound1 = new System.Windows.Forms.Button();
            this.buttonSound2 = new System.Windows.Forms.Button();
            this.buttonDeleteSound1 = new System.Windows.Forms.Button();
            this.buttonDeleteSound2 = new System.Windows.Forms.Button();
            this.labelCharCount = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelCategory2
            // 
            this.labelCategory2.AutoSize = true;
            this.labelCategory2.Location = new System.Drawing.Point(105, 54);
            this.labelCategory2.Name = "labelCategory2";
            this.labelCategory2.Size = new System.Drawing.Size(56, 13);
            this.labelCategory2.TabIndex = 27;
            this.labelCategory2.Text = "Danh mục";
            // 
            // comboBoxCategory2
            // 
            this.comboBoxCategory2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCategory2.FormattingEnabled = true;
            this.comboBoxCategory2.Location = new System.Drawing.Point(164, 50);
            this.comboBoxCategory2.MaxDropDownItems = 24;
            this.comboBoxCategory2.Name = "comboBoxCategory2";
            this.comboBoxCategory2.Size = new System.Drawing.Size(410, 21);
            this.comboBoxCategory2.TabIndex = 2;
            // 
            // textNote
            // 
            this.textNote.Location = new System.Drawing.Point(164, 193);
            this.textNote.Name = "textNote";
            this.textNote.Size = new System.Drawing.Size(410, 77);
            this.textNote.TabIndex = 6;
            this.textNote.Text = "";
            // 
            // textExample
            // 
            this.textExample.Location = new System.Drawing.Point(164, 155);
            this.textExample.Name = "textExample";
            this.textExample.Size = new System.Drawing.Size(410, 20);
            this.textExample.TabIndex = 5;
            // 
            // textMotherLangMeaning
            // 
            this.textMotherLangMeaning.Location = new System.Drawing.Point(164, 121);
            this.textMotherLangMeaning.Name = "textMotherLangMeaning";
            this.textMotherLangMeaning.Size = new System.Drawing.Size(410, 20);
            this.textMotherLangMeaning.TabIndex = 4;
            // 
            // textEnglishMeaning
            // 
            this.textEnglishMeaning.Location = new System.Drawing.Point(164, 88);
            this.textEnglishMeaning.Name = "textEnglishMeaning";
            this.textEnglishMeaning.Size = new System.Drawing.Size(410, 20);
            this.textEnglishMeaning.TabIndex = 3;
            // 
            // textEnglishWord
            // 
            this.textEnglishWord.Location = new System.Drawing.Point(164, 15);
            this.textEnglishWord.Name = "textEnglishWord";
            this.textEnglishWord.Size = new System.Drawing.Size(410, 20);
            this.textEnglishWord.TabIndex = 1;
            this.textEnglishWord.KeyUp += new System.Windows.Forms.KeyEventHandler(this.textEnglishWord_KeyUp);
            // 
            // labelExtraInfo
            // 
            this.labelExtraInfo.AutoSize = true;
            this.labelExtraInfo.Location = new System.Drawing.Point(112, 193);
            this.labelExtraInfo.Name = "labelExtraInfo";
            this.labelExtraInfo.Size = new System.Drawing.Size(44, 13);
            this.labelExtraInfo.TabIndex = 19;
            this.labelExtraInfo.Text = "Ghi chú";
            // 
            // labelExample
            // 
            this.labelExample.AutoSize = true;
            this.labelExample.Location = new System.Drawing.Point(128, 158);
            this.labelExample.Name = "labelExample";
            this.labelExample.Size = new System.Drawing.Size(33, 13);
            this.labelExample.TabIndex = 18;
            this.labelExample.Text = "Ví dụ";
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(231, 414);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(63, 23);
            this.buttonSave.TabIndex = 8;
            this.buttonSave.Text = "Lưu";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // labelMotherLangMeaning
            // 
            this.labelMotherLangMeaning.AutoSize = true;
            this.labelMotherLangMeaning.Location = new System.Drawing.Point(76, 124);
            this.labelMotherLangMeaning.Name = "labelMotherLangMeaning";
            this.labelMotherLangMeaning.Size = new System.Drawing.Size(85, 13);
            this.labelMotherLangMeaning.TabIndex = 16;
            this.labelMotherLangMeaning.Text = "Nghĩa tiếng Việt";
            // 
            // labelEnglishMeaning
            // 
            this.labelEnglishMeaning.AutoSize = true;
            this.labelEnglishMeaning.Location = new System.Drawing.Point(31, 91);
            this.labelEnglishMeaning.Name = "labelEnglishMeaning";
            this.labelEnglishMeaning.Size = new System.Drawing.Size(132, 13);
            this.labelEnglishMeaning.TabIndex = 15;
            this.labelEnglishMeaning.Text = "Giải nghĩa bằng tiếng Anh";
            // 
            // labelEnglishWord
            // 
            this.labelEnglishWord.AutoSize = true;
            this.labelEnglishWord.Location = new System.Drawing.Point(140, 18);
            this.labelEnglishWord.Name = "labelEnglishWord";
            this.labelEnglishWord.Size = new System.Drawing.Size(20, 13);
            this.labelEnglishWord.TabIndex = 14;
            this.labelEnglishWord.Text = "Từ";
            // 
            // buttonClose
            // 
            this.buttonClose.Location = new System.Drawing.Point(331, 414);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(58, 23);
            this.buttonClose.TabIndex = 9;
            this.buttonClose.Text = "Đóng";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // labelSound1
            // 
            this.labelSound1.AutoSize = true;
            this.labelSound1.Location = new System.Drawing.Point(98, 288);
            this.labelSound1.Name = "labelSound1";
            this.labelSound1.Size = new System.Drawing.Size(61, 13);
            this.labelSound1.TabIndex = 29;
            this.labelSound1.Text = "Âm thanh 1";
            // 
            // labelSound2
            // 
            this.labelSound2.AutoSize = true;
            this.labelSound2.Location = new System.Drawing.Point(96, 323);
            this.labelSound2.Name = "labelSound2";
            this.labelSound2.Size = new System.Drawing.Size(61, 13);
            this.labelSound2.TabIndex = 30;
            this.labelSound2.Text = "Âm thanh 2";
            // 
            // buttonSound1
            // 
            this.buttonSound1.Location = new System.Drawing.Point(164, 283);
            this.buttonSound1.Name = "buttonSound1";
            this.buttonSound1.Size = new System.Drawing.Size(43, 23);
            this.buttonSound1.TabIndex = 31;
            this.buttonSound1.Text = "Nghe";
            this.buttonSound1.UseVisualStyleBackColor = true;
            this.buttonSound1.Click += new System.EventHandler(this.buttonSound1_Click);
            // 
            // buttonSound2
            // 
            this.buttonSound2.Location = new System.Drawing.Point(164, 319);
            this.buttonSound2.Name = "buttonSound2";
            this.buttonSound2.Size = new System.Drawing.Size(42, 23);
            this.buttonSound2.TabIndex = 32;
            this.buttonSound2.Text = "Nghe";
            this.buttonSound2.UseVisualStyleBackColor = true;
            this.buttonSound2.Click += new System.EventHandler(this.buttonSound2_Click);
            // 
            // buttonDeleteSound1
            // 
            this.buttonDeleteSound1.Location = new System.Drawing.Point(213, 283);
            this.buttonDeleteSound1.Name = "buttonDeleteSound1";
            this.buttonDeleteSound1.Size = new System.Drawing.Size(35, 23);
            this.buttonDeleteSound1.TabIndex = 33;
            this.buttonDeleteSound1.Text = "Xoá";
            this.buttonDeleteSound1.UseVisualStyleBackColor = true;
            this.buttonDeleteSound1.Click += new System.EventHandler(this.buttonDeleteSound1_Click);
            // 
            // buttonDeleteSound2
            // 
            this.buttonDeleteSound2.Location = new System.Drawing.Point(213, 319);
            this.buttonDeleteSound2.Name = "buttonDeleteSound2";
            this.buttonDeleteSound2.Size = new System.Drawing.Size(34, 23);
            this.buttonDeleteSound2.TabIndex = 34;
            this.buttonDeleteSound2.Text = "Xóa";
            this.buttonDeleteSound2.UseVisualStyleBackColor = true;
            this.buttonDeleteSound2.Click += new System.EventHandler(this.buttonDeleteSound2_Click);
            // 
            // labelCharCount
            // 
            this.labelCharCount.AutoSize = true;
            this.labelCharCount.ForeColor = System.Drawing.Color.Red;
            this.labelCharCount.Location = new System.Drawing.Point(578, 18);
            this.labelCharCount.Name = "labelCharCount";
            this.labelCharCount.Size = new System.Drawing.Size(25, 13);
            this.labelCharCount.TabIndex = 35;
            this.labelCharCount.Text = "100";
            // 
            // WordDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(693, 449);
            this.Controls.Add(this.labelCharCount);
            this.Controls.Add(this.buttonDeleteSound2);
            this.Controls.Add(this.buttonDeleteSound1);
            this.Controls.Add(this.buttonSound2);
            this.Controls.Add(this.buttonSound1);
            this.Controls.Add(this.labelSound2);
            this.Controls.Add(this.labelSound1);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.labelCategory2);
            this.Controls.Add(this.comboBoxCategory2);
            this.Controls.Add(this.textNote);
            this.Controls.Add(this.textExample);
            this.Controls.Add(this.textMotherLangMeaning);
            this.Controls.Add(this.textEnglishMeaning);
            this.Controls.Add(this.textEnglishWord);
            this.Controls.Add(this.labelExtraInfo);
            this.Controls.Add(this.labelExample);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.labelMotherLangMeaning);
            this.Controls.Add(this.labelEnglishMeaning);
            this.Controls.Add(this.labelEnglishWord);
            this.Name = "WordDetailsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WordDetails";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.WordDetailsForm_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCategory2;
        private System.Windows.Forms.ComboBox comboBoxCategory2;
        private System.Windows.Forms.RichTextBox textNote;
        private System.Windows.Forms.TextBox textExample;
        private System.Windows.Forms.TextBox textMotherLangMeaning;
        private System.Windows.Forms.TextBox textEnglishMeaning;
        private System.Windows.Forms.TextBox textEnglishWord;
        private System.Windows.Forms.Label labelExtraInfo;
        private System.Windows.Forms.Label labelExample;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Label labelMotherLangMeaning;
        private System.Windows.Forms.Label labelEnglishMeaning;
        private System.Windows.Forms.Label labelEnglishWord;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.Label labelSound1;
        private System.Windows.Forms.Label labelSound2;
        private System.Windows.Forms.Button buttonSound1;
        private System.Windows.Forms.Button buttonSound2;
        private System.Windows.Forms.Button buttonDeleteSound1;
        private System.Windows.Forms.Button buttonDeleteSound2;
        private System.Windows.Forms.Label labelCharCount;
    }
}