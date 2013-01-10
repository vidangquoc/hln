namespace EWords.Forms
{
    partial class CategoryListControl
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.textBoxCategorySearch = new System.Windows.Forms.TextBox();
            this.buttonAddCategory = new System.Windows.Forms.Button();
            this.dataGridCategoryList = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridCategoryList)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxCategorySearch
            // 
            this.textBoxCategorySearch.Location = new System.Drawing.Point(68, 21);
            this.textBoxCategorySearch.Name = "textBoxCategorySearch";
            this.textBoxCategorySearch.Size = new System.Drawing.Size(133, 20);
            this.textBoxCategorySearch.TabIndex = 5;
            // 
            // buttonAddCategory
            // 
            this.buttonAddCategory.Location = new System.Drawing.Point(530, 18);
            this.buttonAddCategory.Name = "buttonAddCategory";
            this.buttonAddCategory.Size = new System.Drawing.Size(102, 23);
            this.buttonAddCategory.TabIndex = 4;
            this.buttonAddCategory.Text = "Thêm danh mục";
            this.buttonAddCategory.UseVisualStyleBackColor = true;
            this.buttonAddCategory.Click += new System.EventHandler(this.buttonAddCategory_Click);
            // 
            // dataGridCategoryList
            // 
            this.dataGridCategoryList.AllowUserToAddRows = false;
            this.dataGridCategoryList.AllowUserToResizeColumns = false;
            this.dataGridCategoryList.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            this.dataGridCategoryList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridCategoryList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridCategoryList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridCategoryList.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dataGridCategoryList.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.dataGridCategoryList.Location = new System.Drawing.Point(38, 47);
            this.dataGridCategoryList.Margin = new System.Windows.Forms.Padding(0);
            this.dataGridCategoryList.MultiSelect = false;
            this.dataGridCategoryList.Name = "dataGridCategoryList";
            this.dataGridCategoryList.ReadOnly = true;
            this.dataGridCategoryList.RowHeadersVisible = false;
            this.dataGridCategoryList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridCategoryList.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridCategoryList.Size = new System.Drawing.Size(594, 405);
            this.dataGridCategoryList.TabIndex = 3;
            // 
            // CategoryListControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.textBoxCategorySearch);
            this.Controls.Add(this.buttonAddCategory);
            this.Controls.Add(this.dataGridCategoryList);
            this.Name = "CategoryListControl";
            this.Size = new System.Drawing.Size(674, 480);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridCategoryList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxCategorySearch;
        private System.Windows.Forms.Button buttonAddCategory;
        private System.Windows.Forms.DataGridView dataGridCategoryList;
    }
}
