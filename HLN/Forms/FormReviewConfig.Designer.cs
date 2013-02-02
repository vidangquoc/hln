namespace HLN
{
    partial class FormReviewConfig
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
                if (this.graphics != null) this.graphics.Dispose();
                if (this.textBrush != null) this.textBrush.Dispose();
                if (this.shadowBrush != null) this.shadowBrush.Dispose();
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
            this.labelPauseTime = new System.Windows.Forms.Label();
            this.comboBoxPauseTime = new System.Windows.Forms.ComboBox();
            this.labelTimeUnit = new System.Windows.Forms.Label();
            this.buttonSaveConfig = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxFontSize = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.colorDialog = new System.Windows.Forms.ColorDialog();
            this.buttonForeColor = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonBackColor = new System.Windows.Forms.Button();
            this.buttonRestoreDefault = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBoxWordNum = new System.Windows.Forms.ComboBox();
            this.panelShowWord = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.radioButtonTextStyleFloat = new System.Windows.Forms.RadioButton();
            this.radioButtonTextStyleFlat = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.checkBoxEffect = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.buttonEffectCenterColor = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.buttonTextShadowColor = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelPauseTime
            // 
            this.labelPauseTime.AutoSize = true;
            this.labelPauseTime.Location = new System.Drawing.Point(9, 6);
            this.labelPauseTime.Name = "labelPauseTime";
            this.labelPauseTime.Size = new System.Drawing.Size(134, 13);
            this.labelPauseTime.TabIndex = 0;
            this.labelPauseTime.Text = "Thời gian dừng giữa các từ";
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
            this.comboBoxPauseTime.Location = new System.Drawing.Point(149, 3);
            this.comboBoxPauseTime.MaxDropDownItems = 24;
            this.comboBoxPauseTime.Name = "comboBoxPauseTime";
            this.comboBoxPauseTime.Size = new System.Drawing.Size(59, 21);
            this.comboBoxPauseTime.TabIndex = 1;
            // 
            // labelTimeUnit
            // 
            this.labelTimeUnit.AutoSize = true;
            this.labelTimeUnit.Location = new System.Drawing.Point(214, 6);
            this.labelTimeUnit.Name = "labelTimeUnit";
            this.labelTimeUnit.Size = new System.Drawing.Size(26, 13);
            this.labelTimeUnit.TabIndex = 2;
            this.labelTimeUnit.Text = "giây";
            // 
            // buttonSaveConfig
            // 
            this.buttonSaveConfig.Location = new System.Drawing.Point(226, 396);
            this.buttonSaveConfig.Name = "buttonSaveConfig";
            this.buttonSaveConfig.Size = new System.Drawing.Size(43, 23);
            this.buttonSaveConfig.TabIndex = 3;
            this.buttonSaveConfig.Text = "Lưu";
            this.buttonSaveConfig.UseVisualStyleBackColor = true;
            this.buttonSaveConfig.Click += new System.EventHandler(this.buttonSaveConfig_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.Location = new System.Drawing.Point(309, 396);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(49, 23);
            this.buttonClose.TabIndex = 4;
            this.buttonClose.Text = "Đóng";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(319, 34);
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
            this.comboBoxFontSize.Location = new System.Drawing.Point(406, 31);
            this.comboBoxFontSize.MaxDropDownItems = 24;
            this.comboBoxFontSize.Name = "comboBoxFontSize";
            this.comboBoxFontSize.Size = new System.Drawing.Size(48, 21);
            this.comboBoxFontSize.TabIndex = 7;
            this.comboBoxFontSize.SelectedIndexChanged += new System.EventHandler(this.comboBoxFontSize_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(165, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Màu chữ";
            // 
            // colorDialog
            // 
            this.colorDialog.AnyColor = true;
            this.colorDialog.FullOpen = true;
            // 
            // buttonForeColor
            // 
            this.buttonForeColor.Location = new System.Drawing.Point(220, 29);
            this.buttonForeColor.Name = "buttonForeColor";
            this.buttonForeColor.Size = new System.Drawing.Size(47, 23);
            this.buttonForeColor.TabIndex = 10;
            this.buttonForeColor.Text = "Chọn";
            this.buttonForeColor.UseVisualStyleBackColor = true;
            this.buttonForeColor.Click += new System.EventHandler(this.buttonForeColor_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 34);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 13);
            this.label4.TabIndex = 15;
            this.label4.Text = "Màu nền";
            // 
            // buttonBackColor
            // 
            this.buttonBackColor.Location = new System.Drawing.Point(61, 29);
            this.buttonBackColor.Name = "buttonBackColor";
            this.buttonBackColor.Size = new System.Drawing.Size(46, 23);
            this.buttonBackColor.TabIndex = 16;
            this.buttonBackColor.Text = "Chọn";
            this.buttonBackColor.UseVisualStyleBackColor = true;
            this.buttonBackColor.Click += new System.EventHandler(this.buttonBackColor_Click);
            // 
            // buttonRestoreDefault
            // 
            this.buttonRestoreDefault.Location = new System.Drawing.Point(512, 396);
            this.buttonRestoreDefault.Name = "buttonRestoreDefault";
            this.buttonRestoreDefault.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.buttonRestoreDefault.Size = new System.Drawing.Size(113, 23);
            this.buttonRestoreDefault.TabIndex = 17;
            this.buttonRestoreDefault.Text = "Khôi phục mặc định";
            this.buttonRestoreDefault.UseVisualStyleBackColor = true;
            this.buttonRestoreDefault.Click += new System.EventHandler(this.buttonRestoreDefault_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 13);
            this.label3.TabIndex = 18;
            this.label3.Text = "Số từ hiển thị tối đa";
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
            this.comboBoxWordNum.Location = new System.Drawing.Point(149, 39);
            this.comboBoxWordNum.MaxDropDownItems = 24;
            this.comboBoxWordNum.Name = "comboBoxWordNum";
            this.comboBoxWordNum.Size = new System.Drawing.Size(59, 21);
            this.comboBoxWordNum.TabIndex = 19;
            // 
            // panelShowWord
            // 
            this.panelShowWord.BackColor = System.Drawing.SystemColors.Desktop;
            this.panelShowWord.Location = new System.Drawing.Point(7, 151);
            this.panelShowWord.Name = "panelShowWord";
            this.panelShowWord.Size = new System.Drawing.Size(598, 127);
            this.panelShowWord.TabIndex = 20;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 13);
            this.label5.TabIndex = 23;
            this.label5.Text = "Kiểu chữ";
            // 
            // radioButtonTextStyleFloat
            // 
            this.radioButtonTextStyleFloat.AutoSize = true;
            this.radioButtonTextStyleFloat.Location = new System.Drawing.Point(61, 74);
            this.radioButtonTextStyleFloat.Name = "radioButtonTextStyleFloat";
            this.radioButtonTextStyleFloat.Size = new System.Drawing.Size(41, 17);
            this.radioButtonTextStyleFloat.TabIndex = 24;
            this.radioButtonTextStyleFloat.TabStop = true;
            this.radioButtonTextStyleFloat.Text = "Nổi";
            this.radioButtonTextStyleFloat.UseVisualStyleBackColor = true;
            this.radioButtonTextStyleFloat.CheckedChanged += new System.EventHandler(this.radioButtonTextStyleFloat_CheckedChanged);
            // 
            // radioButtonTextStyleFlat
            // 
            this.radioButtonTextStyleFlat.AutoSize = true;
            this.radioButtonTextStyleFlat.Location = new System.Drawing.Point(108, 74);
            this.radioButtonTextStyleFlat.Name = "radioButtonTextStyleFlat";
            this.radioButtonTextStyleFlat.Size = new System.Drawing.Size(56, 17);
            this.radioButtonTextStyleFlat.TabIndex = 25;
            this.radioButtonTextStyleFlat.TabStop = true;
            this.radioButtonTextStyleFlat.Text = "Phẳng";
            this.radioButtonTextStyleFlat.UseVisualStyleBackColor = true;
            this.radioButtonTextStyleFlat.CheckedChanged += new System.EventHandler(this.radioButtonTextStyleFlat_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(176, 115);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 13);
            this.label6.TabIndex = 26;
            this.label6.Text = "Hiệu ứng nền";
            // 
            // checkBoxEffect
            // 
            this.checkBoxEffect.AutoSize = true;
            this.checkBoxEffect.Location = new System.Drawing.Point(253, 115);
            this.checkBoxEffect.Name = "checkBoxEffect";
            this.checkBoxEffect.Size = new System.Drawing.Size(15, 14);
            this.checkBoxEffect.TabIndex = 27;
            this.checkBoxEffect.UseVisualStyleBackColor = true;
            this.checkBoxEffect.CheckedChanged += new System.EventHandler(this.checkBoxEffect_CheckedChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(319, 115);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(93, 13);
            this.label7.TabIndex = 28;
            this.label7.Text = "Màu hiệu ứng nền";
            // 
            // buttonEffectCenterColor
            // 
            this.buttonEffectCenterColor.Location = new System.Drawing.Point(418, 110);
            this.buttonEffectCenterColor.Name = "buttonEffectCenterColor";
            this.buttonEffectCenterColor.Size = new System.Drawing.Size(47, 23);
            this.buttonEffectCenterColor.TabIndex = 29;
            this.buttonEffectCenterColor.Text = "Chọn";
            this.buttonEffectCenterColor.UseVisualStyleBackColor = true;
            this.buttonEffectCenterColor.Click += new System.EventHandler(this.buttonEffectCenterColor_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 115);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(76, 13);
            this.label8.TabIndex = 30;
            this.label8.Text = "Màu bóng chữ";
            // 
            // buttonTextShadowColor
            // 
            this.buttonTextShadowColor.Location = new System.Drawing.Point(88, 110);
            this.buttonTextShadowColor.Name = "buttonTextShadowColor";
            this.buttonTextShadowColor.Size = new System.Drawing.Size(50, 23);
            this.buttonTextShadowColor.TabIndex = 31;
            this.buttonTextShadowColor.Text = "Chọn";
            this.buttonTextShadowColor.UseVisualStyleBackColor = true;
            this.buttonTextShadowColor.Click += new System.EventHandler(this.buttonTextShadowColor_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.buttonBackColor);
            this.groupBox1.Controls.Add(this.panelShowWord);
            this.groupBox1.Controls.Add(this.checkBoxEffect);
            this.groupBox1.Controls.Add(this.buttonTextShadowColor);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.buttonForeColor);
            this.groupBox1.Controls.Add(this.buttonEffectCenterColor);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.comboBoxFontSize);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.radioButtonTextStyleFlat);
            this.groupBox1.Controls.Add(this.radioButtonTextStyleFloat);
            this.groupBox1.Location = new System.Drawing.Point(12, 77);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(613, 286);
            this.groupBox1.TabIndex = 32;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Cài đặt hiển thị từ";
            // 
            // ConfigForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(637, 431);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.comboBoxWordNum);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonRestoreDefault);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonSaveConfig);
            this.Controls.Add(this.labelTimeUnit);
            this.Controls.Add(this.comboBoxPauseTime);
            this.Controls.Add(this.labelPauseTime);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ConfigForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelPauseTime;
        private System.Windows.Forms.ComboBox comboBoxPauseTime;
        private System.Windows.Forms.Label labelTimeUnit;
        private System.Windows.Forms.Button buttonSaveConfig;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBoxFontSize;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ColorDialog colorDialog;
        private System.Windows.Forms.Button buttonForeColor;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonBackColor;
        private System.Windows.Forms.Button buttonRestoreDefault;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBoxWordNum;
        private System.Windows.Forms.Panel panelShowWord;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RadioButton radioButtonTextStyleFloat;
        private System.Windows.Forms.RadioButton radioButtonTextStyleFlat;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox checkBoxEffect;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button buttonEffectCenterColor;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button buttonTextShadowColor;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}