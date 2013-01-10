namespace HLN.Forms
{
    partial class FormContextMenu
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
            this.labelDelete = new System.Windows.Forms.Label();
            this.labelEdit = new System.Windows.Forms.Label();
            this.labelRead = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.SuspendLayout();
            // 
            // labelDelete
            // 
            this.labelDelete.AutoSize = true;
            this.labelDelete.ContextMenuStrip = this.contextMenuStrip1;
            this.labelDelete.Location = new System.Drawing.Point(13, 9);
            this.labelDelete.Name = "labelDelete";
            this.labelDelete.Size = new System.Drawing.Size(26, 13);
            this.labelDelete.TabIndex = 0;
            this.labelDelete.Text = "Xóa";
            // 
            // labelEdit
            // 
            this.labelEdit.AutoSize = true;
            this.labelEdit.Location = new System.Drawing.Point(13, 37);
            this.labelEdit.Name = "labelEdit";
            this.labelEdit.Size = new System.Drawing.Size(34, 13);
            this.labelEdit.TabIndex = 1;
            this.labelEdit.Text = "Chỉnh";
            // 
            // labelRead
            // 
            this.labelRead.AutoSize = true;
            this.labelRead.Location = new System.Drawing.Point(13, 64);
            this.labelRead.Name = "labelRead";
            this.labelRead.Size = new System.Drawing.Size(27, 13);
            this.labelRead.TabIndex = 2;
            this.labelRead.Text = "Đọc";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(153, 26);
            // 
            // FormContextMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(62, 93);
            this.Controls.Add(this.labelRead);
            this.Controls.Add(this.labelEdit);
            this.Controls.Add(this.labelDelete);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormContextMenu";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "FormContextMenu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelDelete;
        private System.Windows.Forms.Label labelEdit;
        private System.Windows.Forms.Label labelRead;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
    }
}