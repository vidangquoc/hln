namespace HLN.Forms
{
    partial class FormExportData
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.checkBoxRetainLearningData = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.buttonChooseFolder = new System.Windows.Forms.Button();
            this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.listBoxCategory = new System.Windows.Forms.ListBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.textBoxFolder = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(74, 155);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Xuất vào thư mục";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(109, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Danh mục";
            // 
            // checkBoxRetainLearningData
            // 
            this.checkBoxRetainLearningData.AutoSize = true;
            this.checkBoxRetainLearningData.Checked = true;
            this.checkBoxRetainLearningData.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxRetainLearningData.Location = new System.Drawing.Point(171, 184);
            this.checkBoxRetainLearningData.Name = "checkBoxRetainLearningData";
            this.checkBoxRetainLearningData.Size = new System.Drawing.Size(166, 17);
            this.checkBoxRetainLearningData.TabIndex = 2;
            this.checkBoxRetainLearningData.Text = "giữ nguyên dữ liệu học của từ";
            this.checkBoxRetainLearningData.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(171, 222);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(46, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "Xuất";
            this.button1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonChooseFolder
            // 
            this.buttonChooseFolder.Location = new System.Drawing.Point(446, 150);
            this.buttonChooseFolder.Name = "buttonChooseFolder";
            this.buttonChooseFolder.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.buttonChooseFolder.Size = new System.Drawing.Size(48, 23);
            this.buttonChooseFolder.TabIndex = 6;
            this.buttonChooseFolder.Text = "Chọn";
            this.buttonChooseFolder.UseVisualStyleBackColor = true;
            this.buttonChooseFolder.Click += new System.EventHandler(this.buttonChooseFolder_Click);
            // 
            // listBoxCategory
            // 
            this.listBoxCategory.FormattingEnabled = true;
            this.listBoxCategory.Location = new System.Drawing.Point(171, 12);
            this.listBoxCategory.Name = "listBoxCategory";
            this.listBoxCategory.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.listBoxCategory.Size = new System.Drawing.Size(269, 121);
            this.listBoxCategory.TabIndex = 7;
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(171, 260);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(269, 21);
            this.progressBar.TabIndex = 8;
            this.progressBar.UseWaitCursor = true;
            this.progressBar.Visible = false;
            // 
            // textBoxFolder
            // 
            this.textBoxFolder.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.textBoxFolder.Location = new System.Drawing.Point(171, 151);
            this.textBoxFolder.Name = "textBoxFolder";
            this.textBoxFolder.ReadOnly = true;
            this.textBoxFolder.Size = new System.Drawing.Size(269, 20);
            this.textBoxFolder.TabIndex = 4;
            // 
            // FormExportData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(637, 317);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.listBoxCategory);
            this.Controls.Add(this.buttonChooseFolder);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBoxFolder);
            this.Controls.Add(this.checkBoxRetainLearningData);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormExportData";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox checkBoxRetainLearningData;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button buttonChooseFolder;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.ListBox listBoxCategory;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.TextBox textBoxFolder;
    }
}