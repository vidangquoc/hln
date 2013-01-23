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
            this.buttonView = new System.Windows.Forms.Button();
            this.buttonRead = new System.Windows.Forms.Button();
            this.buttonNext = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.panelControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelDisplayWord
            // 
            this.panelDisplayWord.Location = new System.Drawing.Point(4, 2);
            this.panelDisplayWord.Name = "panelDisplayWord";
            this.panelDisplayWord.Size = new System.Drawing.Size(426, 153);
            this.panelDisplayWord.TabIndex = 0;
            this.panelDisplayWord.Click += new System.EventHandler(this.panelDisplayWord_Click);
            // 
            // panelControl
            // 
            this.panelControl.BackColor = System.Drawing.Color.Transparent;
            this.panelControl.Controls.Add(this.buttonView);
            this.panelControl.Controls.Add(this.buttonRead);
            this.panelControl.Controls.Add(this.buttonNext);
            this.panelControl.Location = new System.Drawing.Point(157, 157);
            this.panelControl.Name = "panelControl";
            this.panelControl.Size = new System.Drawing.Size(91, 25);
            this.panelControl.TabIndex = 1;
            this.panelControl.Visible = false;
            // 
            // buttonView
            // 
            this.buttonView.BackColor = System.Drawing.SystemColors.Control;
            this.buttonView.Location = new System.Drawing.Point(66, 1);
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
            this.buttonRead.Location = new System.Drawing.Point(28, 1);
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
            this.buttonNext.Location = new System.Drawing.Point(1, 1);
            this.buttonNext.Name = "buttonNext";
            this.buttonNext.Size = new System.Drawing.Size(24, 23);
            this.buttonNext.TabIndex = 2;
            this.buttonNext.Text = ">";
            this.buttonNext.UseVisualStyleBackColor = false;
            this.buttonNext.Click += new System.EventHandler(this.buttonNext_Click);
            // 
            // FormTip
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(435, 187);
            this.Controls.Add(this.panelControl);
            this.Controls.Add(this.panelDisplayWord);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimizeBox = false;
            this.Name = "FormTip";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Activated += new System.EventHandler(this.FormTip_Activated);
            this.Deactivate += new System.EventHandler(this.FormTip_Deactivate);
            this.Load += new System.EventHandler(this.FormTip_Load);
            this.ResizeEnd += new System.EventHandler(this.FormTip_ResizeEnd);
            this.Move += new System.EventHandler(this.FormTip_Move);
            this.Resize += new System.EventHandler(this.FormTip_Resize);
            this.panelControl.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelDisplayWord;
        private System.Windows.Forms.Panel panelControl;
        private System.Windows.Forms.Button buttonView;
        private System.Windows.Forms.Button buttonRead;
        private System.Windows.Forms.Button buttonNext;
        private System.Windows.Forms.ToolTip toolTip;
    }
}