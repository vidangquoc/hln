namespace HLN.Forms
{
    partial class UCReviewWord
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
            if (disposing)
            {
                if (components != null) components.Dispose();
                if (this.graphics != null) this.graphics.Dispose();
                if (this.textBrush != null) this.textBrush.Dispose();
                if (this.shadowBrush != null) this.shadowBrush.Dispose();
                if (this.playWordThread != null) this.playWordThread.Abort();
                if (this.PlaySoundThread != null) this.PlaySoundThread.Abort();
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
            this.components = new System.ComponentModel.Container();
            this.dataGridWordList = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.Edit = new System.Windows.Forms.ToolStripMenuItem();
            this.Read = new System.Windows.Forms.ToolStripMenuItem();
            this.Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.panelControl = new System.Windows.Forms.Panel();
            this.buttonView = new System.Windows.Forms.Button();
            this.buttonRead = new System.Windows.Forms.Button();
            this.buttonNext = new System.Windows.Forms.Button();
            this.buttonPrevious = new System.Windows.Forms.Button();
            this.panelDisplayWord = new System.Windows.Forms.Panel();
            this.buttonSoundExport = new System.Windows.Forms.Button();
            this.buttonConfig = new System.Windows.Forms.Button();
            this.buttonPlayPause = new System.Windows.Forms.Button();
            this.comboBoxCategory = new System.Windows.Forms.ComboBox();
            this.labelCategory = new System.Windows.Forms.Label();
            this.buttonStart = new System.Windows.Forms.Button();
            this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.buttonAlreadyLearnt = new System.Windows.Forms.Button();
            this.pictureBoxShowAdd = new System.Windows.Forms.PictureBox();
            this.richTextBoxWordExampleFull = new System.Windows.Forms.RichTextBox();
            this.panelWordExample = new System.Windows.Forms.Panel();
            this.pictureBoxWordImage = new System.Windows.Forms.PictureBox();
            this.richTextBoxWordExamplePartial = new System.Windows.Forms.RichTextBox();
            this.toolTipRevealWord = new System.Windows.Forms.ToolTip(this.components);
            this.comboBoxReviewMode = new System.Windows.Forms.ComboBox();
            this.toolTipInstruction = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridWordList)).BeginInit();
            this.contextMenuStrip.SuspendLayout();
            this.panelControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxShowAdd)).BeginInit();
            this.panelWordExample.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxWordImage)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridWordList
            // 
            this.dataGridWordList.AllowUserToAddRows = false;
            this.dataGridWordList.AllowUserToDeleteRows = false;
            this.dataGridWordList.AllowUserToResizeColumns = false;
            this.dataGridWordList.AllowUserToResizeRows = false;
            this.dataGridWordList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridWordList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridWordList.ColumnHeadersVisible = false;
            this.dataGridWordList.ContextMenuStrip = this.contextMenuStrip;
            this.dataGridWordList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dataGridWordList.Location = new System.Drawing.Point(5, 7);
            this.dataGridWordList.MultiSelect = false;
            this.dataGridWordList.Name = "dataGridWordList";
            this.dataGridWordList.ReadOnly = true;
            this.dataGridWordList.RowHeadersVisible = false;
            this.dataGridWordList.Size = new System.Drawing.Size(193, 420);
            this.dataGridWordList.TabIndex = 3;
            this.dataGridWordList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridWordList_CellClick);
            this.dataGridWordList.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridWordList_CellMouseEnter);
            this.dataGridWordList.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridWordList_CellMouseLeave);            
            this.dataGridWordList.MouseEnter += new System.EventHandler(this.dataGridWordList_MouseEnter);
            this.dataGridWordList.MouseLeave += new System.EventHandler(this.dataGridWordList_MouseLeave);
            // 
            // contextMenuStrip
            // 
            this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Edit,
            this.Read,
            this.Delete});
            this.contextMenuStrip.Name = "contextMenuStrip";
            this.contextMenuStrip.ShowImageMargin = false;
            this.contextMenuStrip.Size = new System.Drawing.Size(128, 92);
            this.contextMenuStrip.Closing += new System.Windows.Forms.ToolStripDropDownClosingEventHandler(this.contextMenuStrip_Closing);
            this.contextMenuStrip.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip_Opening);
            this.contextMenuStrip.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.contextMenuStrip_ItemClicked);
            // 
            // Edit
            // 
            this.Edit.Name = "Edit";
            this.Edit.Size = new System.Drawing.Size(127, 22);
            this.Edit.Text = "Chỉnh";
            // 
            // Read
            // 
            this.Read.Name = "Read";
            this.Read.Size = new System.Drawing.Size(127, 22);
            this.Read.Text = "Đọc";
            // 
            // Delete
            // 
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(127, 22);
            this.Delete.Text = "Xóa";
            // 
            // panelControl
            // 
            this.panelControl.Controls.Add(this.buttonView);
            this.panelControl.Controls.Add(this.buttonRead);
            this.panelControl.Controls.Add(this.buttonNext);
            this.panelControl.Controls.Add(this.buttonPrevious);
            this.panelControl.Location = new System.Drawing.Point(392, 262);
            this.panelControl.Name = "panelControl";
            this.panelControl.Size = new System.Drawing.Size(123, 38);
            this.panelControl.TabIndex = 0;
            // 
            // buttonView
            // 
            this.buttonView.Location = new System.Drawing.Point(94, 8);
            this.buttonView.Name = "buttonView";
            this.buttonView.Size = new System.Drawing.Size(24, 23);
            this.buttonView.TabIndex = 5;
            this.buttonView.Text = "?";
            this.buttonView.UseVisualStyleBackColor = true;
            this.buttonView.Click += new System.EventHandler(this.buttonView_Click);
            this.buttonView.MouseLeave += new System.EventHandler(this.buttonView_MouseLeave);
            this.buttonView.MouseEnter += new System.EventHandler(this.buttonView_MouseEnter);
            // 
            // buttonRead
            // 
            this.buttonRead.Location = new System.Drawing.Point(58, 8);
            this.buttonRead.Margin = new System.Windows.Forms.Padding(0);
            this.buttonRead.Name = "buttonRead";
            this.buttonRead.Size = new System.Drawing.Size(35, 23);
            this.buttonRead.TabIndex = 4;
            this.buttonRead.Text = "Đọc";
            this.buttonRead.UseVisualStyleBackColor = true;
            this.buttonRead.Click += new System.EventHandler(this.buttonRead_Click);
            this.buttonRead.MouseLeave += new System.EventHandler(this.HideInstruction);
            this.buttonRead.MouseEnter += new System.EventHandler(this.buttonRead_MouseEnter);
            // 
            // buttonNext
            // 
            this.buttonNext.Location = new System.Drawing.Point(33, 8);
            this.buttonNext.Name = "buttonNext";
            this.buttonNext.Size = new System.Drawing.Size(24, 23);
            this.buttonNext.TabIndex = 2;
            this.buttonNext.Text = ">";
            this.buttonNext.UseVisualStyleBackColor = true;
            this.buttonNext.Click += new System.EventHandler(this.buttonNext_Click);
            this.buttonNext.MouseLeave += new System.EventHandler(this.HideInstruction);
            this.buttonNext.MouseEnter += new System.EventHandler(this.buttonNext_MouseEnter);
            // 
            // buttonPrevious
            // 
            this.buttonPrevious.Location = new System.Drawing.Point(6, 8);
            this.buttonPrevious.Name = "buttonPrevious";
            this.buttonPrevious.Size = new System.Drawing.Size(26, 23);
            this.buttonPrevious.TabIndex = 0;
            this.buttonPrevious.Text = "<";
            this.buttonPrevious.UseVisualStyleBackColor = true;
            this.buttonPrevious.Click += new System.EventHandler(this.buttonPrevious_Click);
            this.buttonPrevious.MouseLeave += new System.EventHandler(this.HideInstruction);
            this.buttonPrevious.MouseEnter += new System.EventHandler(this.buttonPrevious_MouseEnter);
            // 
            // panelDisplayWord
            // 
            this.panelDisplayWord.Location = new System.Drawing.Point(204, 54);
            this.panelDisplayWord.Name = "panelDisplayWord";
            this.panelDisplayWord.Size = new System.Drawing.Size(512, 202);
            this.panelDisplayWord.TabIndex = 21;
            this.panelDisplayWord.DoubleClick += new System.EventHandler(this.panelDisplayWord_DoubleClick);
            this.panelDisplayWord.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelDisplayWord_MouseDown);
            this.panelDisplayWord.MouseLeave += new System.EventHandler(this.HideInstruction);
            this.panelDisplayWord.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panelDisplayWord_MouseUp);
            // 
            // buttonSoundExport
            // 
            this.buttonSoundExport.Location = new System.Drawing.Point(514, 430);
            this.buttonSoundExport.Name = "buttonSoundExport";
            this.buttonSoundExport.Size = new System.Drawing.Size(109, 23);
            this.buttonSoundExport.TabIndex = 20;
            this.buttonSoundExport.Text = "Xuất file phát âm";
            this.buttonSoundExport.UseVisualStyleBackColor = true;
            this.buttonSoundExport.Click += new System.EventHandler(this.buttonSoundExport_Click);
            // 
            // buttonConfig
            // 
            this.buttonConfig.Location = new System.Drawing.Point(634, 430);
            this.buttonConfig.Name = "buttonConfig";
            this.buttonConfig.Size = new System.Drawing.Size(63, 23);
            this.buttonConfig.TabIndex = 19;
            this.buttonConfig.Text = "Thiết lập";
            this.buttonConfig.UseVisualStyleBackColor = true;
            this.buttonConfig.Click += new System.EventHandler(this.buttonConfig_Click);
            // 
            // buttonPlayPause
            // 
            this.buttonPlayPause.Location = new System.Drawing.Point(119, 435);
            this.buttonPlayPause.Name = "buttonPlayPause";
            this.buttonPlayPause.Size = new System.Drawing.Size(48, 23);
            this.buttonPlayPause.TabIndex = 14;
            this.buttonPlayPause.Text = "Đọc";
            this.buttonPlayPause.UseVisualStyleBackColor = true;
            this.buttonPlayPause.Click += new System.EventHandler(this.buttonPlayPause_Click);
            this.buttonPlayPause.MouseLeave += new System.EventHandler(this.HideInstruction);
            this.buttonPlayPause.MouseEnter += new System.EventHandler(this.buttonPlayPause_MouseEnter);
            // 
            // comboBoxCategory
            // 
            this.comboBoxCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCategory.FormattingEnabled = true;
            this.comboBoxCategory.Location = new System.Drawing.Point(276, 19);
            this.comboBoxCategory.MaxDropDownItems = 24;
            this.comboBoxCategory.Name = "comboBoxCategory";
            this.comboBoxCategory.Size = new System.Drawing.Size(254, 21);
            this.comboBoxCategory.TabIndex = 0;
            // 
            // labelCategory
            // 
            this.labelCategory.AutoSize = true;
            this.labelCategory.Location = new System.Drawing.Point(214, 22);
            this.labelCategory.Name = "labelCategory";
            this.labelCategory.Size = new System.Drawing.Size(56, 13);
            this.labelCategory.TabIndex = 1;
            this.labelCategory.Text = "Danh mục";
            // 
            // buttonStart
            // 
            this.buttonStart.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonStart.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.buttonStart.Location = new System.Drawing.Point(634, 12);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(46, 31);
            this.buttonStart.TabIndex = 2;
            this.buttonStart.Text = "GO";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            this.buttonStart.MouseLeave += new System.EventHandler(this.HideInstruction);
            this.buttonStart.MouseEnter += new System.EventHandler(this.buttonStart_MouseEnter);
            // 
            // buttonAlreadyLearnt
            // 
            this.buttonAlreadyLearnt.Location = new System.Drawing.Point(32, 435);
            this.buttonAlreadyLearnt.Name = "buttonAlreadyLearnt";
            this.buttonAlreadyLearnt.Size = new System.Drawing.Size(64, 23);
            this.buttonAlreadyLearnt.TabIndex = 15;
            this.buttonAlreadyLearnt.Text = "Đã Thuộc";
            this.buttonAlreadyLearnt.UseVisualStyleBackColor = true;
            this.buttonAlreadyLearnt.Click += new System.EventHandler(this.buttonAlreadyLearnt_Click);
            this.buttonAlreadyLearnt.MouseLeave += new System.EventHandler(this.HideInstruction);
            this.buttonAlreadyLearnt.MouseEnter += new System.EventHandler(this.buttonAlreadyLearnt_MouseEnter);
            // 
            // pictureBoxShowAdd
            // 
            this.pictureBoxShowAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBoxShowAdd.ErrorImage = null;
            this.pictureBoxShowAdd.InitialImage = null;
            this.pictureBoxShowAdd.Location = new System.Drawing.Point(204, 306);
            this.pictureBoxShowAdd.Name = "pictureBoxShowAdd";
            this.pictureBoxShowAdd.Size = new System.Drawing.Size(512, 118);
            this.pictureBoxShowAdd.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBoxShowAdd.TabIndex = 22;
            this.pictureBoxShowAdd.TabStop = false;
            this.pictureBoxShowAdd.Click += new System.EventHandler(this.pictureBoxShowAdd_Click);
            // 
            // richTextBoxWordExampleFull
            // 
            this.richTextBoxWordExampleFull.BackColor = System.Drawing.SystemColors.Control;
            this.richTextBoxWordExampleFull.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBoxWordExampleFull.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBoxWordExampleFull.Location = new System.Drawing.Point(0, 0);
            this.richTextBoxWordExampleFull.Name = "richTextBoxWordExampleFull";
            this.richTextBoxWordExampleFull.ReadOnly = true;
            this.richTextBoxWordExampleFull.Size = new System.Drawing.Size(512, 202);
            this.richTextBoxWordExampleFull.TabIndex = 1;
            this.richTextBoxWordExampleFull.Text = "";
            this.richTextBoxWordExampleFull.Visible = false;
            // 
            // panelWordExample
            // 
            this.panelWordExample.Controls.Add(this.pictureBoxWordImage);
            this.panelWordExample.Controls.Add(this.richTextBoxWordExamplePartial);
            this.panelWordExample.Controls.Add(this.richTextBoxWordExampleFull);
            this.panelWordExample.Location = new System.Drawing.Point(204, 54);
            this.panelWordExample.Name = "panelWordExample";
            this.panelWordExample.Size = new System.Drawing.Size(512, 202);
            this.panelWordExample.TabIndex = 0;
            this.panelWordExample.Visible = false;
            // 
            // pictureBoxWordImage
            // 
            this.pictureBoxWordImage.Location = new System.Drawing.Point(310, 0);
            this.pictureBoxWordImage.Name = "pictureBoxWordImage";
            this.pictureBoxWordImage.Size = new System.Drawing.Size(202, 201);
            this.pictureBoxWordImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBoxWordImage.TabIndex = 3;
            this.pictureBoxWordImage.TabStop = false;
            // 
            // richTextBoxWordExamplePartial
            // 
            this.richTextBoxWordExamplePartial.BackColor = System.Drawing.SystemColors.Control;
            this.richTextBoxWordExamplePartial.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBoxWordExamplePartial.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBoxWordExamplePartial.Location = new System.Drawing.Point(0, 0);
            this.richTextBoxWordExamplePartial.Name = "richTextBoxWordExamplePartial";
            this.richTextBoxWordExamplePartial.ReadOnly = true;
            this.richTextBoxWordExamplePartial.Size = new System.Drawing.Size(306, 201);
            this.richTextBoxWordExamplePartial.TabIndex = 2;
            this.richTextBoxWordExamplePartial.Text = "";
            this.richTextBoxWordExamplePartial.Visible = false;
            // 
            // comboBoxReviewMode
            // 
            this.comboBoxReviewMode.FormattingEnabled = true;
            this.comboBoxReviewMode.Location = new System.Drawing.Point(537, 18);
            this.comboBoxReviewMode.Name = "comboBoxReviewMode";
            this.comboBoxReviewMode.Size = new System.Drawing.Size(86, 21);
            this.comboBoxReviewMode.TabIndex = 23;
            this.comboBoxReviewMode.SelectedIndexChanged += new System.EventHandler(this.comboBoxReviewMode_SelectedIndexChanged);
            // 
            // UCReviewWord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.comboBoxReviewMode);
            this.Controls.Add(this.panelWordExample);
            this.Controls.Add(this.pictureBoxShowAdd);
            this.Controls.Add(this.labelCategory);
            this.Controls.Add(this.comboBoxCategory);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.buttonConfig);
            this.Controls.Add(this.buttonSoundExport);
            this.Controls.Add(this.panelDisplayWord);
            this.Controls.Add(this.panelControl);
            this.Controls.Add(this.buttonAlreadyLearnt);
            this.Controls.Add(this.buttonPlayPause);
            this.Controls.Add(this.dataGridWordList);
            this.Name = "UCReviewWord";
            this.Size = new System.Drawing.Size(719, 471);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridWordList)).EndInit();
            this.contextMenuStrip.ResumeLayout(false);
            this.panelControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxShowAdd)).EndInit();
            this.panelWordExample.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxWordImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridWordList;
        private System.Windows.Forms.Button buttonSoundExport;
        private System.Windows.Forms.Button buttonConfig;
        private System.Windows.Forms.Button buttonPlayPause;
        private System.Windows.Forms.ComboBox comboBoxCategory;
        public System.Windows.Forms.Label labelCategory;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.Panel panelDisplayWord;
        private System.Windows.Forms.Panel panelControl;
        private System.Windows.Forms.Button buttonPrevious;
        private System.Windows.Forms.Button buttonNext;
        private System.Windows.Forms.Button buttonView;
        private System.Windows.Forms.Button buttonRead;
        private System.Windows.Forms.Button buttonAlreadyLearnt;
        private System.Windows.Forms.PictureBox pictureBoxShowAdd;
        private System.Windows.Forms.RichTextBox richTextBoxWordExampleFull;
        private System.Windows.Forms.Panel panelWordExample;
        private System.Windows.Forms.RichTextBox richTextBoxWordExamplePartial;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem Edit;
        private System.Windows.Forms.ToolStripMenuItem Delete;
        private System.Windows.Forms.ToolStripMenuItem Read;
        private System.Windows.Forms.ToolTip toolTipRevealWord;
        private System.Windows.Forms.PictureBox pictureBoxWordImage;
        private System.Windows.Forms.ComboBox comboBoxReviewMode;
        private System.Windows.Forms.ToolTip toolTipInstruction;
    }
}
