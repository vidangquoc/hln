using System.Drawing;
using System.Windows.Forms;

namespace HLN.Forms
{
    partial class FormWall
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
            this.buttonEdit = new System.Windows.Forms.Button();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.buttonShrink = new System.Windows.Forms.Button();
            this.buttonConfig = new System.Windows.Forms.Button();
            this.labelCurrentWordIndex = new System.Windows.Forms.Label();
            this.buttonAlreadyMemorized = new System.Windows.Forms.Button();
            this.buttonPrevious = new System.Windows.Forms.Button();
            this.buttonNext = new System.Windows.Forms.Button();
            this.toolTipWordMeaning = new System.Windows.Forms.ToolTip(this.components);
            this.labelWordMeaning = new System.Windows.Forms.Label();
            this.toolTipInstruction = new System.Windows.Forms.ToolTip(this.components);
            this.panelControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelDisplayWord
            // 
            this.panelDisplayWord.Location = new System.Drawing.Point(4, 2);
            this.panelDisplayWord.Name = "panelDisplayWord";
            this.panelDisplayWord.Size = new System.Drawing.Size(432, 153);
            this.panelDisplayWord.TabIndex = 0;
            this.panelDisplayWord.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelDisplayWord_MouseClick);
            this.panelDisplayWord.MouseEnter += new System.EventHandler(this.panelDisplayWord_MouseEnter);
            this.panelDisplayWord.MouseLeave += new System.EventHandler(this.HideInstruction);
            // 
            // panelControl
            // 
            this.panelControl.BackColor = System.Drawing.Color.Transparent;
            this.panelControl.Controls.Add(this.buttonEdit);
            this.panelControl.Controls.Add(this.buttonRefresh);
            this.panelControl.Controls.Add(this.buttonShrink);
            this.panelControl.Controls.Add(this.buttonConfig);
            this.panelControl.Controls.Add(this.labelCurrentWordIndex);
            this.panelControl.Controls.Add(this.buttonAlreadyMemorized);
            this.panelControl.Controls.Add(this.buttonPrevious);
            this.panelControl.Controls.Add(this.buttonNext);
            this.panelControl.Location = new System.Drawing.Point(4, 160);
            this.panelControl.Margin = new System.Windows.Forms.Padding(0);
            this.panelControl.Name = "panelControl";
            this.panelControl.Size = new System.Drawing.Size(374, 25);
            this.panelControl.TabIndex = 1;
            this.panelControl.Visible = false;
            // 
            // buttonEdit
            // 
            this.buttonEdit.BackColor = System.Drawing.SystemColors.Control;
            this.buttonEdit.Location = new System.Drawing.Point(130, 1);
            this.buttonEdit.Name = "buttonEdit";
            this.buttonEdit.Size = new System.Drawing.Size(20, 23);
            this.buttonEdit.TabIndex = 20;
            this.buttonEdit.Text = "^";
            this.buttonEdit.UseVisualStyleBackColor = false;
            this.buttonEdit.Click += new System.EventHandler(this.buttonEdit_Click);
            this.buttonEdit.MouseEnter += new System.EventHandler(this.buttonEdit_MouseEnter);
            this.buttonEdit.MouseLeave += new System.EventHandler(this.HideInstruction);
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.BackColor = System.Drawing.SystemColors.Control;
            this.buttonRefresh.Location = new System.Drawing.Point(2, 1);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(59, 23);
            this.buttonRefresh.TabIndex = 19;
            this.buttonRefresh.Text = "Refresh";
            this.buttonRefresh.UseVisualStyleBackColor = false;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            this.buttonRefresh.MouseEnter += new System.EventHandler(this.buttonRefresh_MouseEnter);
            // 
            // buttonShrink
            // 
            this.buttonShrink.BackColor = System.Drawing.SystemColors.Control;
            this.buttonShrink.Location = new System.Drawing.Point(207, 1);
            this.buttonShrink.Margin = new System.Windows.Forms.Padding(0);
            this.buttonShrink.Name = "buttonShrink";
            this.buttonShrink.Size = new System.Drawing.Size(36, 23);
            this.buttonShrink.TabIndex = 18;
            this.buttonShrink.Text = "><";
            this.buttonShrink.UseVisualStyleBackColor = false;
            this.buttonShrink.Click += new System.EventHandler(this.buttonShrink_Click);
            this.buttonShrink.MouseEnter += new System.EventHandler(this.buttonShrink_MouseEnter);
            this.buttonShrink.MouseLeave += new System.EventHandler(this.HideInstruction);
            // 
            // buttonConfig
            // 
            this.buttonConfig.BackColor = System.Drawing.SystemColors.Control;
            this.buttonConfig.Location = new System.Drawing.Point(246, 1);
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
            this.labelCurrentWordIndex.Location = new System.Drawing.Point(307, 4);
            this.labelCurrentWordIndex.Margin = new System.Windows.Forms.Padding(0);
            this.labelCurrentWordIndex.Name = "labelCurrentWordIndex";
            this.labelCurrentWordIndex.Size = new System.Drawing.Size(67, 17);
            this.labelCurrentWordIndex.TabIndex = 3;
            this.labelCurrentWordIndex.Text = "100/100";
            // 
            // buttonAlreadyMemorized
            // 
            this.buttonAlreadyMemorized.BackColor = System.Drawing.SystemColors.Control;
            this.buttonAlreadyMemorized.Location = new System.Drawing.Point(63, 1);
            this.buttonAlreadyMemorized.Name = "buttonAlreadyMemorized";
            this.buttonAlreadyMemorized.Size = new System.Drawing.Size(64, 23);
            this.buttonAlreadyMemorized.TabIndex = 16;
            this.buttonAlreadyMemorized.Text = "Đã Thuộc";
            this.buttonAlreadyMemorized.UseVisualStyleBackColor = false;
            this.buttonAlreadyMemorized.Click += new System.EventHandler(this.buttonAlreadyMemorized_Click);
            this.buttonAlreadyMemorized.MouseEnter += new System.EventHandler(this.buttonAlreadyMemorized_MouseEnter);
            this.buttonAlreadyMemorized.MouseLeave += new System.EventHandler(this.HideInstruction);
            // 
            // buttonPrevious
            // 
            this.buttonPrevious.BackColor = System.Drawing.SystemColors.Control;
            this.buttonPrevious.Location = new System.Drawing.Point(153, 1);
            this.buttonPrevious.Name = "buttonPrevious";
            this.buttonPrevious.Size = new System.Drawing.Size(24, 23);
            this.buttonPrevious.TabIndex = 6;
            this.buttonPrevious.Text = "<";
            this.buttonPrevious.UseVisualStyleBackColor = false;
            this.buttonPrevious.Click += new System.EventHandler(this.buttonPrevious_Click);
            this.buttonPrevious.MouseEnter += new System.EventHandler(this.buttonPrevious_MouseEnter);
            this.buttonPrevious.MouseLeave += new System.EventHandler(this.HideInstruction);
            // 
            // buttonNext
            // 
            this.buttonNext.BackColor = System.Drawing.SystemColors.Control;
            this.buttonNext.Location = new System.Drawing.Point(180, 1);
            this.buttonNext.Name = "buttonNext";
            this.buttonNext.Size = new System.Drawing.Size(24, 23);
            this.buttonNext.TabIndex = 2;
            this.buttonNext.Text = ">";
            this.buttonNext.UseVisualStyleBackColor = false;
            this.buttonNext.Click += new System.EventHandler(this.buttonNext_Click);
            this.buttonNext.MouseEnter += new System.EventHandler(this.buttonNext_MouseEnter);
            this.buttonNext.MouseLeave += new System.EventHandler(this.HideInstruction);
            // 
            // labelWordMeaning
            // 
            this.labelWordMeaning.AutoSize = true;
            this.labelWordMeaning.BackColor = System.Drawing.SystemColors.Info;
            this.labelWordMeaning.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelWordMeaning.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWordMeaning.ForeColor = System.Drawing.Color.Black;
            this.labelWordMeaning.Location = new System.Drawing.Point(396, 158);
            this.labelWordMeaning.Name = "labelWordMeaning";
            this.labelWordMeaning.Padding = new System.Windows.Forms.Padding(3);
            this.labelWordMeaning.Size = new System.Drawing.Size(70, 25);
            this.labelWordMeaning.TabIndex = 2;
            this.labelWordMeaning.Text = "meaning";
            this.labelWordMeaning.Visible = false;
            // 
            // FormWall
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(478, 187);
            this.Controls.Add(this.labelWordMeaning);
            this.Controls.Add(this.panelControl);
            this.Controls.Add(this.panelDisplayWord);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormWall";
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
        private System.Windows.Forms.Button buttonNext;
        private System.Windows.Forms.ToolTip toolTipWordMeaning;
        private System.Windows.Forms.Label labelWordMeaning;
        private System.Windows.Forms.Button buttonPrevious;
        private Button buttonAlreadyMemorized;
        private Label labelCurrentWordIndex;
        private Button buttonConfig;
        private Button buttonShrink;
        private Button buttonRefresh;
        private Button buttonEdit;
        private ToolTip toolTipInstruction;
    }
}