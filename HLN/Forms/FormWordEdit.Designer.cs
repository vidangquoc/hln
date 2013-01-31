namespace HLN.Forms
{
    partial class FormWordEdit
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
            this.ucWordEdit = new HLN.Forms.UCWordEdit();
            this.SuspendLayout();
            // 
            // ucWordEdit
            // 
            this.ucWordEdit.Location = new System.Drawing.Point(-3, 1);
            this.ucWordEdit.Name = "ucWordEdit";
            this.ucWordEdit.Size = new System.Drawing.Size(702, 489);
            this.ucWordEdit.TabIndex = 0;
            // 
            // FormWordEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(702, 493);
            this.Controls.Add(this.ucWordEdit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormWordEdit";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;            
            this.ResumeLayout(false);

        }

        #endregion

        private UCWordEdit ucWordEdit;
    }
}