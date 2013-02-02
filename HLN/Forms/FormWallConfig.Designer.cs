namespace HLN.Forms
{
    partial class FormWallConfig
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
                if (this.Graphics != null)  this.Graphics.Dispose();
                if (this.TextBrush != null)  this.TextBrush.Dispose();
                if (this.ShadowBrush != null)  this.ShadowBrush.Dispose();        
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panelShowWord = new System.Windows.Forms.Panel();
            this.buttonTextShadowColor = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.buttonForeColor = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxFontSize = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.radioButtonTextStyleFlat = new System.Windows.Forms.RadioButton();
            this.radioButtonTextStyleFloat = new System.Windows.Forms.RadioButton();
            this.comboBoxWordNum = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.buttonRestoreDefault = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.buttonSaveConfig = new System.Windows.Forms.Button();
            this.comboBoxPauseTime = new System.Windows.Forms.ComboBox();
            this.labelPauseTime = new System.Windows.Forms.Label();
            this.colorDialog = new System.Windows.Forms.ColorDialog();
            this.labelTimeUnit = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.checkBoxAutoRead = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.panelShowWord);
            this.groupBox1.Controls.Add(this.buttonTextShadowColor);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.buttonForeColor);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.comboBoxFontSize);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.radioButtonTextStyleFlat);
            this.groupBox1.Controls.Add(this.radioButtonTextStyleFloat);
            this.groupBox1.Location = new System.Drawing.Point(12, 49);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(613, 317);
            this.groupBox1.TabIndex = 40;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Cài đặt hiển thị từ";
            // 
            // panelShowWord
            // 
            this.panelShowWord.BackColor = System.Drawing.SystemColors.Desktop;
            this.panelShowWord.Location = new System.Drawing.Point(7, 182);
            this.panelShowWord.Name = "panelShowWord";
            this.panelShowWord.Size = new System.Drawing.Size(598, 127);
            this.panelShowWord.TabIndex = 20;
            // 
            // buttonTextShadowColor
            // 
            this.buttonTextShadowColor.Location = new System.Drawing.Point(93, 141);
            this.buttonTextShadowColor.Name = "buttonTextShadowColor";
            this.buttonTextShadowColor.Size = new System.Drawing.Size(50, 23);
            this.buttonTextShadowColor.TabIndex = 31;
            this.buttonTextShadowColor.Text = "Chọn";
            this.buttonTextShadowColor.UseVisualStyleBackColor = true;
            this.buttonTextShadowColor.Click += new System.EventHandler(this.buttonTextShadowColor_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Màu chữ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 146);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(76, 13);
            this.label8.TabIndex = 30;
            this.label8.Text = "Màu bóng chữ";
            // 
            // buttonForeColor
            // 
            this.buttonForeColor.Location = new System.Drawing.Point(93, 29);
            this.buttonForeColor.Name = "buttonForeColor";
            this.buttonForeColor.Size = new System.Drawing.Size(47, 23);
            this.buttonForeColor.TabIndex = 10;
            this.buttonForeColor.Text = "Chọn";
            this.buttonForeColor.UseVisualStyleBackColor = true;
            this.buttonForeColor.Click += new System.EventHandler(this.buttonForeColor_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Kích thước chữ";
            // 
            // comboBoxFontSize
            // 
            this.comboBoxFontSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFontSize.FormattingEnabled = true;
            this.comboBoxFontSize.Items.AddRange(new object[] {
            "8",
            "9",
            "10",
            "11",
            "12",
            "14",
            "16",
            "18",
            "20",
            "22",
            "24",
            "26",
            "28",
            "36",
            "48",
            "72"});
            this.comboBoxFontSize.Location = new System.Drawing.Point(93, 69);
            this.comboBoxFontSize.MaxDropDownItems = 24;
            this.comboBoxFontSize.Name = "comboBoxFontSize";
            this.comboBoxFontSize.Size = new System.Drawing.Size(48, 21);
            this.comboBoxFontSize.TabIndex = 7;
            this.comboBoxFontSize.SelectedIndexChanged += new System.EventHandler(this.comboBoxFontSize_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 107);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 13);
            this.label5.TabIndex = 23;
            this.label5.Text = "Kiểu chữ";
            // 
            // radioButtonTextStyleFlat
            // 
            this.radioButtonTextStyleFlat.AutoSize = true;
            this.radioButtonTextStyleFlat.Location = new System.Drawing.Point(140, 105);
            this.radioButtonTextStyleFlat.Name = "radioButtonTextStyleFlat";
            this.radioButtonTextStyleFlat.Size = new System.Drawing.Size(56, 17);
            this.radioButtonTextStyleFlat.TabIndex = 25;
            this.radioButtonTextStyleFlat.TabStop = true;
            this.radioButtonTextStyleFlat.Text = "Phẳng";
            this.radioButtonTextStyleFlat.UseVisualStyleBackColor = true;
            this.radioButtonTextStyleFlat.CheckedChanged += new System.EventHandler(this.radioButtonTextStyleFlat_CheckedChanged);
            // 
            // radioButtonTextStyleFloat
            // 
            this.radioButtonTextStyleFloat.AutoSize = true;
            this.radioButtonTextStyleFloat.Location = new System.Drawing.Point(93, 105);
            this.radioButtonTextStyleFloat.Name = "radioButtonTextStyleFloat";
            this.radioButtonTextStyleFloat.Size = new System.Drawing.Size(41, 17);
            this.radioButtonTextStyleFloat.TabIndex = 24;
            this.radioButtonTextStyleFloat.TabStop = true;
            this.radioButtonTextStyleFloat.Text = "Nổi";
            this.radioButtonTextStyleFloat.UseVisualStyleBackColor = true;
            this.radioButtonTextStyleFloat.CheckedChanged += new System.EventHandler(this.radioButtonTextStyleFloat_CheckedChanged);
            // 
            // comboBoxWordNum
            // 
            this.comboBoxWordNum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxWordNum.FormattingEnabled = true;
            this.comboBoxWordNum.Items.AddRange(new object[] {
            "5",
            "10",
            "20",
            "30",
            "40",
            "50",
            "60",
            "70",
            "80",
            "90",
            "100",
            "110",
            "120"});
            this.comboBoxWordNum.Location = new System.Drawing.Point(364, 6);
            this.comboBoxWordNum.MaxDropDownItems = 24;
            this.comboBoxWordNum.Name = "comboBoxWordNum";
            this.comboBoxWordNum.Size = new System.Drawing.Size(59, 21);
            this.comboBoxWordNum.TabIndex = 39;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(259, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 13);
            this.label3.TabIndex = 38;
            this.label3.Text = "Số từ hiển thị tối đa";
            // 
            // buttonRestoreDefault
            // 
            this.buttonRestoreDefault.Location = new System.Drawing.Point(512, 399);
            this.buttonRestoreDefault.Name = "buttonRestoreDefault";
            this.buttonRestoreDefault.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.buttonRestoreDefault.Size = new System.Drawing.Size(113, 23);
            this.buttonRestoreDefault.TabIndex = 37;
            this.buttonRestoreDefault.Text = "Khôi phục mặc định";
            this.buttonRestoreDefault.UseVisualStyleBackColor = true;
            this.buttonRestoreDefault.Click += new System.EventHandler(this.buttonRestoreDefault_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.Location = new System.Drawing.Point(309, 399);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(49, 23);
            this.buttonClose.TabIndex = 36;
            this.buttonClose.Text = "Đóng";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // buttonSaveConfig
            // 
            this.buttonSaveConfig.Location = new System.Drawing.Point(226, 399);
            this.buttonSaveConfig.Name = "buttonSaveConfig";
            this.buttonSaveConfig.Size = new System.Drawing.Size(43, 23);
            this.buttonSaveConfig.TabIndex = 35;
            this.buttonSaveConfig.Text = "Lưu";
            this.buttonSaveConfig.UseVisualStyleBackColor = true;
            this.buttonSaveConfig.Click += new System.EventHandler(this.buttonSaveConfig_Click);
            // 
            // comboBoxPauseTime
            // 
            this.comboBoxPauseTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPauseTime.FormattingEnabled = true;
            this.comboBoxPauseTime.Items.AddRange(new object[] {
            "0.0",
            "0.1",
            "0.2",
            "0.3",
            "0.4",
            "0.5",
            "0.6",
            "0.7",
            "0.8",
            "0.9",
            "1.0",
            "1.2",
            "1.4",
            "1.6",
            "1.8",
            "2.0",
            "2.5",
            "3.0",
            "4.0",
            "5.0"});
            this.comboBoxPauseTime.Location = new System.Drawing.Point(149, 6);
            this.comboBoxPauseTime.MaxDropDownItems = 24;
            this.comboBoxPauseTime.Name = "comboBoxPauseTime";
            this.comboBoxPauseTime.Size = new System.Drawing.Size(59, 21);
            this.comboBoxPauseTime.TabIndex = 34;
            // 
            // labelPauseTime
            // 
            this.labelPauseTime.AutoSize = true;
            this.labelPauseTime.Location = new System.Drawing.Point(9, 9);
            this.labelPauseTime.Name = "labelPauseTime";
            this.labelPauseTime.Size = new System.Drawing.Size(134, 13);
            this.labelPauseTime.TabIndex = 33;
            this.labelPauseTime.Text = "Thời gian dừng giữa các từ";
            // 
            // colorDialog
            // 
            this.colorDialog.AnyColor = true;
            this.colorDialog.FullOpen = true;
            // 
            // labelTimeUnit
            // 
            this.labelTimeUnit.AutoSize = true;
            this.labelTimeUnit.Location = new System.Drawing.Point(212, 9);
            this.labelTimeUnit.Name = "labelTimeUnit";
            this.labelTimeUnit.Size = new System.Drawing.Size(26, 13);
            this.labelTimeUnit.TabIndex = 41;
            this.labelTimeUnit.Text = "giây";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(446, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 13);
            this.label4.TabIndex = 42;
            this.label4.Text = "Tự động đọc phiên âm";
            // 
            // checkBoxAutoRead
            // 
            this.checkBoxAutoRead.AutoSize = true;
            this.checkBoxAutoRead.Location = new System.Drawing.Point(568, 9);
            this.checkBoxAutoRead.Name = "checkBoxAutoRead";
            this.checkBoxAutoRead.Size = new System.Drawing.Size(15, 14);
            this.checkBoxAutoRead.TabIndex = 43;
            this.checkBoxAutoRead.UseVisualStyleBackColor = true;
            // 
            // FormWallConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(635, 429);
            this.Controls.Add(this.checkBoxAutoRead);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.labelTimeUnit);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.comboBoxWordNum);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonRestoreDefault);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonSaveConfig);
            this.Controls.Add(this.comboBoxPauseTime);
            this.Controls.Add(this.labelPauseTime);
            this.Name = "FormWallConfig";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panelShowWord;
        private System.Windows.Forms.Button buttonTextShadowColor;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button buttonForeColor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBoxFontSize;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RadioButton radioButtonTextStyleFlat;
        private System.Windows.Forms.RadioButton radioButtonTextStyleFloat;
        private System.Windows.Forms.ComboBox comboBoxWordNum;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonRestoreDefault;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.Button buttonSaveConfig;
        private System.Windows.Forms.ComboBox comboBoxPauseTime;
        private System.Windows.Forms.Label labelPauseTime;
        private System.Windows.Forms.ColorDialog colorDialog;
        private System.Windows.Forms.Label labelTimeUnit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox checkBoxAutoRead;
    }
}