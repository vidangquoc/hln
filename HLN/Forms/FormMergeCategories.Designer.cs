namespace HLN.Forms
{
    partial class FormMergeCategories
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
            this.buttonMerge = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.listBoxNotSelected = new System.Windows.Forms.ListBox();
            this.listBoxSelected = new System.Windows.Forms.ListBox();
            this.buttonToSelected = new System.Windows.Forms.Button();
            this.buttonToNotSelected = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // buttonMerge
            // 
            this.buttonMerge.Location = new System.Drawing.Point(155, 199);
            this.buttonMerge.Name = "buttonMerge";
            this.buttonMerge.Size = new System.Drawing.Size(75, 23);
            this.buttonMerge.TabIndex = 0;
            this.buttonMerge.Text = "Hợp nhất";
            this.buttonMerge.UseVisualStyleBackColor = true;
            this.buttonMerge.Click += new System.EventHandler(this.buttonMerge_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.Location = new System.Drawing.Point(264, 199);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(75, 23);
            this.buttonClose.TabIndex = 1;
            this.buttonClose.Text = "Đóng";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(133, 228);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(227, 23);
            this.progressBar.TabIndex = 2;
            this.progressBar.Visible = false;
            // 
            // listBoxNotSelected
            // 
            this.listBoxNotSelected.FormattingEnabled = true;
            this.listBoxNotSelected.Location = new System.Drawing.Point(12, 25);
            this.listBoxNotSelected.Name = "listBoxNotSelected";
            this.listBoxNotSelected.Size = new System.Drawing.Size(218, 160);
            this.listBoxNotSelected.TabIndex = 3;
            // 
            // listBoxSelected
            // 
            this.listBoxSelected.FormattingEnabled = true;
            this.listBoxSelected.Location = new System.Drawing.Point(264, 25);
            this.listBoxSelected.Name = "listBoxSelected";
            this.listBoxSelected.Size = new System.Drawing.Size(228, 160);
            this.listBoxSelected.TabIndex = 4;
            // 
            // buttonToSelected
            // 
            this.buttonToSelected.Location = new System.Drawing.Point(236, 75);
            this.buttonToSelected.Name = "buttonToSelected";
            this.buttonToSelected.Size = new System.Drawing.Size(22, 23);
            this.buttonToSelected.TabIndex = 5;
            this.buttonToSelected.Text = ">";
            this.buttonToSelected.UseVisualStyleBackColor = true;
            this.buttonToSelected.Click += new System.EventHandler(this.buttonToSelected_Click);
            // 
            // buttonToNotSelected
            // 
            this.buttonToNotSelected.Location = new System.Drawing.Point(236, 104);
            this.buttonToNotSelected.Name = "buttonToNotSelected";
            this.buttonToNotSelected.Size = new System.Drawing.Size(22, 23);
            this.buttonToNotSelected.TabIndex = 6;
            this.buttonToNotSelected.Text = "<";
            this.buttonToNotSelected.UseVisualStyleBackColor = true;
            this.buttonToNotSelected.Click += new System.EventHandler(this.buttonToNotSelected_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(261, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(200, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Các danh mục sẽ được hợp nhất :";
            // 
            // FormMergeCategories
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 261);
            this.ControlBox = false;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonToNotSelected);
            this.Controls.Add(this.buttonToSelected);
            this.Controls.Add(this.listBoxSelected);
            this.Controls.Add(this.listBoxNotSelected);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonMerge);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FormMergeCategories";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonMerge;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.ListBox listBoxNotSelected;
        private System.Windows.Forms.ListBox listBoxSelected;
        private System.Windows.Forms.Button buttonToSelected;
        private System.Windows.Forms.Button buttonToNotSelected;
        private System.Windows.Forms.Label label1;
    }
}