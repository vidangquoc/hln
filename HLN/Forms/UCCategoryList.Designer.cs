namespace HLN.Forms
{
    partial class UCCategoryList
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
            this.components = new System.ComponentModel.Container();
            this.textBoxCategorySearch = new System.Windows.Forms.TextBox();
            this.buttonAddCategory = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.labelSum = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.labelNewWords = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.labelMemorizedWords = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.labelNeedReviewWords = new System.Windows.Forms.Label();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.Edit = new System.Windows.Forms.ToolStripMenuItem();
            this.Merge = new System.Windows.Forms.ToolStripMenuItem();
            this.Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.dataGridCategoryList = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridCategoryList)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxCategorySearch
            // 
            this.textBoxCategorySearch.Location = new System.Drawing.Point(29, 9);
            this.textBoxCategorySearch.Name = "textBoxCategorySearch";
            this.textBoxCategorySearch.Size = new System.Drawing.Size(133, 20);
            this.textBoxCategorySearch.TabIndex = 8;
            this.textBoxCategorySearch.TextChanged += new System.EventHandler(this.textBoxCategorySearch_TextChanged);
            // 
            // buttonAddCategory
            // 
            this.buttonAddCategory.Location = new System.Drawing.Point(588, 6);
            this.buttonAddCategory.Name = "buttonAddCategory";
            this.buttonAddCategory.Size = new System.Drawing.Size(102, 23);
            this.buttonAddCategory.TabIndex = 7;
            this.buttonAddCategory.Text = "Thêm danh mục";
            this.buttonAddCategory.UseVisualStyleBackColor = true;
            this.buttonAddCategory.Click += new System.EventHandler(this.buttonAddCategory_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(24, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Tìm";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 437);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Tổng :";
            // 
            // labelSum
            // 
            this.labelSum.AutoSize = true;
            this.labelSum.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSum.ForeColor = System.Drawing.Color.Tomato;
            this.labelSum.Location = new System.Drawing.Point(47, 435);
            this.labelSum.Name = "labelSum";
            this.labelSum.Size = new System.Drawing.Size(34, 15);
            this.labelSum.TabIndex = 11;
            this.labelSum.Text = "sum";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(148, 437);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 13);
            this.label3.TabIndex = 12;
            this.label3.Text = "Mới :";
            // 
            // labelNewWords
            // 
            this.labelNewWords.AutoSize = true;
            this.labelNewWords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNewWords.ForeColor = System.Drawing.Color.Tomato;
            this.labelNewWords.Location = new System.Drawing.Point(173, 435);
            this.labelNewWords.Name = "labelNewWords";
            this.labelNewWords.Size = new System.Drawing.Size(33, 15);
            this.labelNewWords.TabIndex = 13;
            this.labelNewWords.Text = "new";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(278, 437);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Đã học :";
            // 
            // labelMemorizedWords
            // 
            this.labelMemorizedWords.AutoSize = true;
            this.labelMemorizedWords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMemorizedWords.ForeColor = System.Drawing.Color.Tomato;
            this.labelMemorizedWords.Location = new System.Drawing.Point(330, 435);
            this.labelMemorizedWords.Name = "labelMemorizedWords";
            this.labelMemorizedWords.Size = new System.Drawing.Size(79, 15);
            this.labelMemorizedWords.TabIndex = 15;
            this.labelMemorizedWords.Text = "memorized";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(439, 437);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Phải ôn : ";
            // 
            // labelNeedReviewWords
            // 
            this.labelNeedReviewWords.AutoSize = true;
            this.labelNeedReviewWords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNeedReviewWords.ForeColor = System.Drawing.Color.Tomato;
            this.labelNeedReviewWords.Location = new System.Drawing.Point(481, 435);
            this.labelNeedReviewWords.Name = "labelNeedReviewWords";
            this.labelNeedReviewWords.Size = new System.Drawing.Size(100, 15);
            this.labelNeedReviewWords.TabIndex = 17;
            this.labelNeedReviewWords.Text = "review needed";
            // 
            // contextMenuStrip
            // 
            this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Edit,
            this.Merge,
            this.Delete});
            this.contextMenuStrip.Name = "contextMenuStrip";
            this.contextMenuStrip.ShowImageMargin = false;
            this.contextMenuStrip.Size = new System.Drawing.Size(105, 70);
            this.contextMenuStrip.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip_Opening);
            this.contextMenuStrip.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.contextMenuStrip_ItemClicked);
            // 
            // Edit
            // 
            this.Edit.Name = "Edit";
            this.Edit.Size = new System.Drawing.Size(127, 22);
            this.Edit.Text = "Chỉnh";
            // 
            // Merge
            // 
            this.Merge.Name = "Merge";
            this.Merge.Size = new System.Drawing.Size(127, 22);
            this.Merge.Text = "Hợp nhất";
            // 
            // Delete
            // 
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(127, 22);
            this.Delete.Text = "Xóa";
            // 
            // dataGridCategoryList
            // 
            this.dataGridCategoryList.AllowUserToAddRows = false;
            this.dataGridCategoryList.AllowUserToDeleteRows = false;
            this.dataGridCategoryList.AllowUserToResizeColumns = false;
            this.dataGridCategoryList.AllowUserToResizeRows = false;
            this.dataGridCategoryList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridCategoryList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridCategoryList.ContextMenuStrip = this.contextMenuStrip;
            this.dataGridCategoryList.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dataGridCategoryList.Location = new System.Drawing.Point(0, 35);
            this.dataGridCategoryList.MultiSelect = false;
            this.dataGridCategoryList.Name = "dataGridCategoryList";
            this.dataGridCategoryList.ReadOnly = true;
            this.dataGridCategoryList.RowHeadersVisible = false;
            this.dataGridCategoryList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGridCategoryList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridCategoryList.ShowCellToolTips = false;
            this.dataGridCategoryList.ShowEditingIcon = false;
            this.dataGridCategoryList.Size = new System.Drawing.Size(690, 397);
            this.dataGridCategoryList.TabIndex = 6;            
            this.dataGridCategoryList.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.hideToolTip);
            this.dataGridCategoryList.CellMouseMove += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridCategoryList_CellMouseMove);
            this.dataGridCategoryList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dataGridCategoryList_RowPostPaint);
            // 
            // UCCategoryList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.labelNeedReviewWords);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dataGridCategoryList);
            this.Controls.Add(this.labelMemorizedWords);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.labelNewWords);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.labelSum);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxCategorySearch);
            this.Controls.Add(this.buttonAddCategory);
            this.Name = "UCCategoryList";
            this.Size = new System.Drawing.Size(694, 470);
            this.contextMenuStrip.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridCategoryList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxCategorySearch;
        private System.Windows.Forms.Button buttonAddCategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelSum;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelNewWords;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label labelMemorizedWords;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labelNeedReviewWords;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem Edit;
        private System.Windows.Forms.ToolStripMenuItem Delete;
        private System.Windows.Forms.DataGridView dataGridCategoryList;
        private System.Windows.Forms.ToolStripMenuItem Merge;
    }
}
