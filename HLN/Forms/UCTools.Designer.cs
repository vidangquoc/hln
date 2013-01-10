namespace HLN.Forms
{
    partial class UCTools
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonExportData = new System.Windows.Forms.Button();
            this.buttonImportData = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonExportData
            // 
            this.buttonExportData.Location = new System.Drawing.Point(18, 19);
            this.buttonExportData.Name = "buttonExportData";
            this.buttonExportData.Size = new System.Drawing.Size(75, 23);
            this.buttonExportData.TabIndex = 0;
            this.buttonExportData.Text = "Xuất dữ liệu";
            this.buttonExportData.UseVisualStyleBackColor = true;
            this.buttonExportData.Click += new System.EventHandler(this.buttonExportData_Click);
            // 
            // buttonImportData
            // 
            this.buttonImportData.Location = new System.Drawing.Point(113, 19);
            this.buttonImportData.Name = "buttonImportData";
            this.buttonImportData.Size = new System.Drawing.Size(75, 23);
            this.buttonImportData.TabIndex = 1;
            this.buttonImportData.Text = "Nhập dữ liệu";
            this.buttonImportData.UseVisualStyleBackColor = true;
            this.buttonImportData.Click += new System.EventHandler(this.buttonImportData_Click);
            // 
            // UCTools
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.buttonImportData);
            this.Controls.Add(this.buttonExportData);
            this.Name = "UCTools";
            this.Size = new System.Drawing.Size(730, 509);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonExportData;
        private System.Windows.Forms.Button buttonImportData;
    }
}
