using System.Drawing;
using System.Windows.Forms;

namespace HLN.Forms
{
    partial class FormTip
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
                if (this.PlaySoundThread != null) this.PlaySoundThread.Abort();
                if (this.AutoSlideThread != null) this.AutoSlideThread.Abort();
                if (this.SetTimeToDrawWordThread != null) this.SetTimeToDrawWordThread.Abort();
                if( this.Graphics != null ) this.Graphics.Dispose();
                if( this.TextBrush != null ) this.TextBrush.Dispose();
                if( this.ShadowBrush != null ) this.ShadowBrush.Dispose();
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
            this.components = new System.ComponentModel.Container();
            this.panelDisplayWord = new System.Windows.Forms.Panel();
            this.panelControl = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.buttonConfig = new System.Windows.Forms.Button();
            this.labelCurrentWordIndex = new System.Windows.Forms.Label();
            this.buttonAlreadyMemorized = new System.Windows.Forms.Button();
            this.buttonPrevious = new System.Windows.Forms.Button();
            this.buttonView = new System.Windows.Forms.Button();
            this.buttonRead = new System.Windows.Forms.Button();
            this.buttonNext = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.labelWordMeaning = new System.Windows.Forms.Label();
            this.panelControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelDisplayWord
            // 
            this.panelDisplayWord.Location = new System.Drawing.Point(4, 2);
            this.panelDisplayWord.Name = "panelDisplayWord";
            this.panelDisplayWord.Size = new System.Drawing.Size(509, 153);
            this.panelDisplayWord.TabIndex = 0;
            // 
            // panelControl
            // 
            this.panelControl.BackColor = System.Drawing.Color.Transparent;
            this.panelControl.Controls.Add(this.button1);
            this.panelControl.Controls.Add(this.buttonConfig);
            this.panelControl.Controls.Add(this.labelCurrentWordIndex);
            this.panelControl.Controls.Add(this.buttonAlreadyMemorized);
            this.panelControl.Controls.Add(this.buttonPrevious);
            this.panelControl.Controls.Add(this.buttonView);
            this.panelControl.Controls.Add(this.buttonRead);
            this.panelControl.Controls.Add(this.buttonNext);
            this.panelControl.Location = new System.Drawing.Point(4, 157);
            this.panelControl.Margin = new System.Windows.Forms.Padding(0);
            this.panelControl.Name = "panelControl";
            this.panelControl.Size = new System.Drawing.Size(337, 25);
            this.panelControl.TabIndex = 1;
            this.panelControl.Visible = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Control;
            this.button1.Location = new System.Drawing.Point(240, 1);
            this.button1.Margin = new System.Windows.Forms.Padding(0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(36, 23);
            this.button1.TabIndex = 18;
            this.button1.Text = "><";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonConfig
            // 
            this.buttonConfig.BackColor = System.Drawing.SystemColors.Control;
            this.buttonConfig.Location = new System.Drawing.Point(279, 1);
            this.buttonConfig.Name = "buttonConfig";
            this.buttonConfig.Size = new System.Drawing.Size(56, 23);
            this.buttonConfig.TabIndex = 17;
            this.buttonConfig.Text = "Thiết lập";
            this.buttonConfig.UseVisualStyleBackColor = false;
            this.buttonConfig.Click += new System.EventHandler(this.buttonConfig_Click);
            // 
            // labelCurrentWordIndex
            // 
            this.labelCurrentWordIndex.AutoSize = true;
            this.labelCurrentWordIndex.BackColor = System.Drawing.SystemColors.Control;
            this.labelCurrentWordIndex.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCurrentWordIndex.ForeColor = System.Drawing.Color.Tomato;
            this.labelCurrentWordIndex.Location = new System.Drawing.Point(188, 5);
            this.labelCurrentWordIndex.Margin = new System.Windows.Forms.Padding(0);
            this.labelCurrentWordIndex.Name = "labelCurrentWordIndex";
            this.labelCurrentWordIndex.Size = new System.Drawing.Size(49, 17);
            this.labelCurrentWordIndex.TabIndex = 3;
            this.labelCurrentWordIndex.Text = "00/00";
            // 
            // buttonAlreadyMemorized
            // 
            this.buttonAlreadyMemorized.BackColor = System.Drawing.SystemColors.Control;
            this.buttonAlreadyMemorized.Location = new System.Drawing.Point(2, 1);
            this.buttonAlreadyMemorized.Name = "buttonAlreadyMemorized";
            this.buttonAlreadyMemorized.Size = new System.Drawing.Size(64, 23);
            this.buttonAlreadyMemorized.TabIndex = 16;
            this.buttonAlreadyMemorized.Text = "Đã Thuộc";
            this.buttonAlreadyMemorized.UseVisualStyleBackColor = false;
            this.buttonAlreadyMemorized.Click += new System.EventHandler(this.buttonAlreadyMemorized_Click);
            // 
            // buttonPrevious
            // 
            this.buttonPrevious.BackColor = System.Drawing.SystemColors.Control;
            this.buttonPrevious.Location = new System.Drawing.Point(69, 1);
            this.buttonPrevious.Name = "buttonPrevious";
            this.buttonPrevious.Size = new System.Drawing.Size(24, 23);
            this.buttonPrevious.TabIndex = 6;
            this.buttonPrevious.Text = "<";
            this.buttonPrevious.UseVisualStyleBackColor = false;
            this.buttonPrevious.Click += new System.EventHandler(this.buttonPrevious_Click);
            // 
            // buttonView
            // 
            this.buttonView.BackColor = System.Drawing.SystemColors.Control;
            this.buttonView.Location = new System.Drawing.Point(161, 1);
            this.buttonView.Name = "buttonView";
            this.buttonView.Size = new System.Drawing.Size(24, 23);
            this.buttonView.TabIndex = 5;
            this.buttonView.Text = "?";
            this.buttonView.UseVisualStyleBackColor = false;
            this.buttonView.Click += new System.EventHandler(this.buttonView_Click);
            this.buttonView.MouseLeave += new System.EventHandler(this.buttonView_MouseLeave);
            // 
            // buttonRead
            // 
            this.buttonRead.BackColor = System.Drawing.SystemColors.Control;
            this.buttonRead.Location = new System.Drawing.Point(123, 1);
            this.buttonRead.Margin = new System.Windows.Forms.Padding(0);
            this.buttonRead.Name = "buttonRead";
            this.buttonRead.Size = new System.Drawing.Size(35, 23);
            this.buttonRead.TabIndex = 4;
            this.buttonRead.Text = "Đọc";
            this.buttonRead.UseVisualStyleBackColor = false;
            this.buttonRead.Click += new System.EventHandler(this.buttonRead_Click);
            // 
            // buttonNext
            // 
            this.buttonNext.BackColor = System.Drawing.SystemColors.Control;
            this.buttonNext.Location = new System.Drawing.Point(96, 1);
            this.buttonNext.Name = "buttonNext";
            this.buttonNext.Size = new System.Drawing.Size(24, 23);
            this.buttonNext.TabIndex = 2;
            this.buttonNext.Text = ">";
            this.buttonNext.UseVisualStyleBackColor = false;
            this.buttonNext.Click += new System.EventHandler(this.buttonNext_Click);
            // 
            // labelWordMeaning
            // 
            this.labelWordMeaning.AutoSize = true;
            this.labelWordMeaning.BackColor = System.Drawing.SystemColors.Info;
            this.labelWordMeaning.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelWordMeaning.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWordMeaning.ForeColor = System.Drawing.Color.Black;
            this.labelWordMeaning.Location = new System.Drawing.Point(413, 158);
            this.labelWordMeaning.Name = "labelWordMeaning";
            this.labelWordMeaning.Padding = new System.Windows.Forms.Padding(3);
            this.labelWordMeaning.Size = new System.Drawing.Size(100, 25);
            this.labelWordMeaning.TabIndex = 2;
            this.labelWordMeaning.Text = "wordMeaning";
            this.labelWordMeaning.Visible = false;
            // 
            // FormTip
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(519, 187);
            this.Controls.Add(this.labelWordMeaning);
            this.Controls.Add(this.panelControl);
            this.Controls.Add(this.panelDisplayWord);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimizeBox = false;
            this.Name = "FormTip";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Load += new System.EventHandler(this.FormTip_Load);
            this.ResizeEnd += new System.EventHandler(this.FormTip_ResizeEnd);
            this.Move += new System.EventHandler(this.FormTip_Move);
            this.Resize += new System.EventHandler(this.FormTip_Resize);
            this.panelControl.ResumeLayout(false);
            this.panelControl.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelDisplayWord;
        private System.Windows.Forms.Panel panelControl;
        private System.Windows.Forms.Button buttonView;
        private System.Windows.Forms.Button buttonRead;
        private System.Windows.Forms.Button buttonNext;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Label labelWordMeaning;
        private System.Windows.Forms.Button buttonPrevious;
        private Button buttonAlreadyMemorized;
        private Label labelCurrentWordIndex;
        private Button buttonConfig;
        private Button button1;
    }
}