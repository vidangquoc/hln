namespace HLN.Forms
{
    partial class UCWordEdit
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelCategory2 = new System.Windows.Forms.Label();
            this.comboBoxCategory2 = new System.Windows.Forms.ComboBox();
            this.textMotherLangMeaning = new System.Windows.Forms.TextBox();
            this.textEnglishMeaning = new System.Windows.Forms.TextBox();
            this.textEnglishWord = new System.Windows.Forms.TextBox();
            this.labelExample = new System.Windows.Forms.Label();
            this.buttonSave = new System.Windows.Forms.Button();
            this.labelMotherLangMeaning = new System.Windows.Forms.Label();
            this.labelEnglishMeaning = new System.Windows.Forms.Label();
            this.labelEnglishWord = new System.Windows.Forms.Label();
            this.labelCharCount = new System.Windows.Forms.Label();
            this.buttonAddCategory = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonDeleteSound1 = new System.Windows.Forms.Button();
            this.buttonSound1 = new System.Windows.Forms.Button();
            this.labelSound1 = new System.Windows.Forms.Label();
            this.buttonDeleteSound2 = new System.Windows.Forms.Button();
            this.buttonSound2 = new System.Windows.Forms.Button();
            this.labelSound2 = new System.Windows.Forms.Label();
            this.buttonClose = new System.Windows.Forms.Button();
            this.richTextExample = new System.Windows.Forms.RichTextBox();
            this.buttonSave2 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.linkLabelWebLink = new System.Windows.Forms.LinkLabel();
            this.linkLabelSearchImage = new System.Windows.Forms.LinkLabel();
            this.linkLabelGetSoundFile = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // labelCategory2
            // 
            this.labelCategory2.AutoSize = true;
            this.labelCategory2.Location = new System.Drawing.Point(91, 74);
            this.labelCategory2.Name = "labelCategory2";
            this.labelCategory2.Size = new System.Drawing.Size(56, 13);
            this.labelCategory2.TabIndex = 25;
            this.labelCategory2.Text = "Danh mục";
            // 
            // comboBoxCategory2
            // 
            this.comboBoxCategory2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCategory2.FormattingEnabled = true;
            this.comboBoxCategory2.Location = new System.Drawing.Point(148, 71);
            this.comboBoxCategory2.MaxDropDownItems = 24;
            this.comboBoxCategory2.Name = "comboBoxCategory2";
            this.comboBoxCategory2.Size = new System.Drawing.Size(410, 21);
            this.comboBoxCategory2.TabIndex = 2;
            this.comboBoxCategory2.SelectedIndexChanged += new System.EventHandler(this.comboBoxCategory2_SelectedIndexChanged);
            this.comboBoxCategory2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.comboBoxCategory2_KeyDown);
            // 
            // textMotherLangMeaning
            // 
            this.textMotherLangMeaning.Location = new System.Drawing.Point(148, 154);
            this.textMotherLangMeaning.Name = "textMotherLangMeaning";
            this.textMotherLangMeaning.Size = new System.Drawing.Size(410, 20);
            this.textMotherLangMeaning.TabIndex = 4;
            this.textMotherLangMeaning.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textMotherLangMeaning_KeyDown);
            // 
            // textEnglishMeaning
            // 
            this.textEnglishMeaning.Location = new System.Drawing.Point(148, 113);
            this.textEnglishMeaning.Name = "textEnglishMeaning";
            this.textEnglishMeaning.Size = new System.Drawing.Size(410, 20);
            this.textEnglishMeaning.TabIndex = 3;
            this.textEnglishMeaning.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textEnglishMeaning_KeyDown);
            // 
            // textEnglishWord
            // 
            this.textEnglishWord.Location = new System.Drawing.Point(148, 30);
            this.textEnglishWord.Name = "textEnglishWord";
            this.textEnglishWord.Size = new System.Drawing.Size(410, 20);
            this.textEnglishWord.TabIndex = 1;
            this.textEnglishWord.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textEnglishWord_KeyDown);
            this.textEnglishWord.KeyUp += new System.Windows.Forms.KeyEventHandler(this.textEnglishWord_KeyUp);
            // 
            // labelExample
            // 
            this.labelExample.AutoSize = true;
            this.labelExample.Location = new System.Drawing.Point(113, 255);
            this.labelExample.Name = "labelExample";
            this.labelExample.Size = new System.Drawing.Size(33, 13);
            this.labelExample.TabIndex = 17;
            this.labelExample.Text = "Ví dụ";
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(265, 421);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(75, 23);
            this.buttonSave.TabIndex = 7;
            this.buttonSave.Text = "Lưu";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // labelMotherLangMeaning
            // 
            this.labelMotherLangMeaning.AutoSize = true;
            this.labelMotherLangMeaning.Location = new System.Drawing.Point(55, 157);
            this.labelMotherLangMeaning.Name = "labelMotherLangMeaning";
            this.labelMotherLangMeaning.Size = new System.Drawing.Size(85, 13);
            this.labelMotherLangMeaning.TabIndex = 15;
            this.labelMotherLangMeaning.Text = "Nghĩa tiếng Việt";
            // 
            // labelEnglishMeaning
            // 
            this.labelEnglishMeaning.AutoSize = true;
            this.labelEnglishMeaning.Location = new System.Drawing.Point(61, 116);
            this.labelEnglishMeaning.Name = "labelEnglishMeaning";
            this.labelEnglishMeaning.Size = new System.Drawing.Size(86, 13);
            this.labelEnglishMeaning.TabIndex = 14;
            this.labelEnglishMeaning.Text = "Nghĩa tiếng Anh";
            // 
            // labelEnglishWord
            // 
            this.labelEnglishWord.AutoSize = true;
            this.labelEnglishWord.Location = new System.Drawing.Point(118, 33);
            this.labelEnglishWord.Name = "labelEnglishWord";
            this.labelEnglishWord.Size = new System.Drawing.Size(20, 13);
            this.labelEnglishWord.TabIndex = 26;
            this.labelEnglishWord.Text = "Từ";
            // 
            // labelCharCount
            // 
            this.labelCharCount.AutoSize = true;
            this.labelCharCount.ForeColor = System.Drawing.Color.Red;
            this.labelCharCount.Location = new System.Drawing.Point(559, 34);
            this.labelCharCount.Name = "labelCharCount";
            this.labelCharCount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.labelCharCount.Size = new System.Drawing.Size(25, 13);
            this.labelCharCount.TabIndex = 27;
            this.labelCharCount.Text = "100";
            // 
            // buttonAddCategory
            // 
            this.buttonAddCategory.Location = new System.Drawing.Point(561, 70);
            this.buttonAddCategory.Margin = new System.Windows.Forms.Padding(0);
            this.buttonAddCategory.Name = "buttonAddCategory";
            this.buttonAddCategory.Size = new System.Drawing.Size(87, 23);
            this.buttonAddCategory.TabIndex = 28;
            this.buttonAddCategory.Text = "Tạo danh mục";
            this.buttonAddCategory.UseCompatibleTextRendering = true;
            this.buttonAddCategory.UseVisualStyleBackColor = true;
            this.buttonAddCategory.Click += new System.EventHandler(this.buttonAddCategory_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(135, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(11, 13);
            this.label1.TabIndex = 29;
            this.label1.Text = "*";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(136, 155);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(11, 13);
            this.label2.TabIndex = 30;
            this.label2.Text = "*";
            // 
            // buttonDeleteSound1
            // 
            this.buttonDeleteSound1.Location = new System.Drawing.Point(197, 354);
            this.buttonDeleteSound1.Name = "buttonDeleteSound1";
            this.buttonDeleteSound1.Size = new System.Drawing.Size(35, 23);
            this.buttonDeleteSound1.TabIndex = 36;
            this.buttonDeleteSound1.Text = "Xoá";
            this.buttonDeleteSound1.UseVisualStyleBackColor = true;
            this.buttonDeleteSound1.Click += new System.EventHandler(this.buttonDeleteSound1_Click);
            // 
            // buttonSound1
            // 
            this.buttonSound1.Location = new System.Drawing.Point(148, 354);
            this.buttonSound1.Name = "buttonSound1";
            this.buttonSound1.Size = new System.Drawing.Size(43, 23);
            this.buttonSound1.TabIndex = 35;
            this.buttonSound1.Text = "Đọc";
            this.buttonSound1.UseVisualStyleBackColor = true;
            this.buttonSound1.Click += new System.EventHandler(this.buttonSound1_Click);
            // 
            // labelSound1
            // 
            this.labelSound1.AutoSize = true;
            this.labelSound1.Location = new System.Drawing.Point(91, 359);
            this.labelSound1.Name = "labelSound1";
            this.labelSound1.Size = new System.Drawing.Size(55, 13);
            this.labelSound1.TabIndex = 34;
            this.labelSound1.Text = "Phát âm 1";
            // 
            // buttonDeleteSound2
            // 
            this.buttonDeleteSound2.Location = new System.Drawing.Point(198, 397);
            this.buttonDeleteSound2.Name = "buttonDeleteSound2";
            this.buttonDeleteSound2.Size = new System.Drawing.Size(34, 23);
            this.buttonDeleteSound2.TabIndex = 39;
            this.buttonDeleteSound2.Text = "Xóa";
            this.buttonDeleteSound2.UseVisualStyleBackColor = true;
            this.buttonDeleteSound2.Click += new System.EventHandler(this.buttonDeleteSound2_Click);
            // 
            // buttonSound2
            // 
            this.buttonSound2.Location = new System.Drawing.Point(149, 397);
            this.buttonSound2.Name = "buttonSound2";
            this.buttonSound2.Size = new System.Drawing.Size(42, 23);
            this.buttonSound2.TabIndex = 38;
            this.buttonSound2.Text = "Đọc";
            this.buttonSound2.UseVisualStyleBackColor = true;
            this.buttonSound2.Click += new System.EventHandler(this.buttonSound2_Click);
            // 
            // labelSound2
            // 
            this.labelSound2.AutoSize = true;
            this.labelSound2.Location = new System.Drawing.Point(91, 402);
            this.labelSound2.Name = "labelSound2";
            this.labelSound2.Size = new System.Drawing.Size(55, 13);
            this.labelSound2.TabIndex = 37;
            this.labelSound2.Text = "Phát âm 2";
            // 
            // buttonClose
            // 
            this.buttonClose.Location = new System.Drawing.Point(346, 421);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(58, 23);
            this.buttonClose.TabIndex = 40;
            this.buttonClose.Text = "Đóng";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // richTextExample
            // 
            this.richTextExample.Location = new System.Drawing.Point(148, 196);
            this.richTextExample.Name = "richTextExample";
            this.richTextExample.Size = new System.Drawing.Size(410, 137);
            this.richTextExample.TabIndex = 5;
            this.richTextExample.Text = "";
            // 
            // buttonSave2
            // 
            this.buttonSave2.Location = new System.Drawing.Point(302, 354);
            this.buttonSave2.Name = "buttonSave2";
            this.buttonSave2.Size = new System.Drawing.Size(75, 23);
            this.buttonSave2.TabIndex = 43;
            this.buttonSave2.Text = "Lưu";
            this.buttonSave2.UseVisualStyleBackColor = true;
            this.buttonSave2.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(559, 433);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(98, 23);
            this.button2.TabIndex = 44;
            this.button2.Text = "Test Word Wall";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Visible = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // linkLabelWebLink
            // 
            this.linkLabelWebLink.AutoSize = true;
            this.linkLabelWebLink.Location = new System.Drawing.Point(558, 255);
            this.linkLabelWebLink.Name = "linkLabelWebLink";
            this.linkLabelWebLink.Size = new System.Drawing.Size(71, 13);
            this.linkLabelWebLink.TabIndex = 45;
            this.linkLabelWebLink.TabStop = true;
            this.linkLabelWebLink.Text = "Liên kết Web";
            this.linkLabelWebLink.VisitedLinkColor = System.Drawing.Color.Blue;
            this.linkLabelWebLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelWebLink_LinkClicked);
            // 
            // linkLabelSearchImage
            // 
            this.linkLabelSearchImage.AutoSize = true;
            this.linkLabelSearchImage.Location = new System.Drawing.Point(558, 288);
            this.linkLabelSearchImage.Name = "linkLabelSearchImage";
            this.linkLabelSearchImage.Size = new System.Drawing.Size(68, 13);
            this.linkLabelSearchImage.TabIndex = 46;
            this.linkLabelSearchImage.TabStop = true;
            this.linkLabelSearchImage.Text = "Tìm hình ảnh";
            this.linkLabelSearchImage.Visible = false;
            this.linkLabelSearchImage.VisitedLinkColor = System.Drawing.Color.Blue;
            this.linkLabelSearchImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelSearchImage_LinkClicked);
            // 
            // linkLabelGetSoundFile
            // 
            this.linkLabelGetSoundFile.AutoSize = true;
            this.linkLabelGetSoundFile.Location = new System.Drawing.Point(559, 320);
            this.linkLabelGetSoundFile.Name = "linkLabelGetSoundFile";
            this.linkLabelGetSoundFile.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.linkLabelGetSoundFile.Size = new System.Drawing.Size(65, 13);
            this.linkLabelGetSoundFile.TabIndex = 47;
            this.linkLabelGetSoundFile.TabStop = true;
            this.linkLabelGetSoundFile.Text = "Tìm phát âm";
            this.linkLabelGetSoundFile.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelGetSoundFile_LinkClicked);
            // 
            // UCWordEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.linkLabelGetSoundFile);
            this.Controls.Add(this.linkLabelSearchImage);
            this.Controls.Add(this.linkLabelWebLink);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.richTextExample);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonDeleteSound2);
            this.Controls.Add(this.buttonSound2);
            this.Controls.Add(this.labelSound2);
            this.Controls.Add(this.buttonDeleteSound1);
            this.Controls.Add(this.buttonSound1);
            this.Controls.Add(this.labelSound1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonAddCategory);
            this.Controls.Add(this.labelCharCount);
            this.Controls.Add(this.labelEnglishWord);
            this.Controls.Add(this.labelCategory2);
            this.Controls.Add(this.comboBoxCategory2);
            this.Controls.Add(this.textMotherLangMeaning);
            this.Controls.Add(this.textEnglishMeaning);
            this.Controls.Add(this.textEnglishWord);
            this.Controls.Add(this.labelExample);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonSave2);
            this.Controls.Add(this.labelMotherLangMeaning);
            this.Controls.Add(this.labelEnglishMeaning);
            this.Name = "UCWordEdit";
            this.Size = new System.Drawing.Size(693, 480);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCategory2;
        private System.Windows.Forms.ComboBox comboBoxCategory2;
        private System.Windows.Forms.TextBox textMotherLangMeaning;
        private System.Windows.Forms.TextBox textEnglishMeaning;
        private System.Windows.Forms.TextBox textEnglishWord;
        private System.Windows.Forms.Label labelExample;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Label labelMotherLangMeaning;
        private System.Windows.Forms.Label labelEnglishMeaning;
        private System.Windows.Forms.Label labelEnglishWord;
        private System.Windows.Forms.Label labelCharCount;
        private System.Windows.Forms.Button buttonAddCategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonDeleteSound1;
        private System.Windows.Forms.Button buttonSound1;
        private System.Windows.Forms.Label labelSound1;
        private System.Windows.Forms.Button buttonDeleteSound2;
        private System.Windows.Forms.Button buttonSound2;
        private System.Windows.Forms.Label labelSound2;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.RichTextBox richTextExample;
        private System.Windows.Forms.Button buttonSave2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.LinkLabel linkLabelWebLink;
        private System.Windows.Forms.LinkLabel linkLabelSearchImage;
        private System.Windows.Forms.LinkLabel linkLabelGetSoundFile;
    }
}
