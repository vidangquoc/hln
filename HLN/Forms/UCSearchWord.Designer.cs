namespace HLN.Forms
{
    partial class UCSearchWord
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
            this.comboBoxSearchWordCategory = new System.Windows.Forms.ComboBox();
            this.buttonSearchWord = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxSearchWord = new System.Windows.Forms.TextBox();
            this.dataGridSearchWordList = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.Edit = new System.Windows.Forms.ToolStripMenuItem();
            this.Read = new System.Windows.Forms.ToolStripMenuItem();
            this.Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridSearchWordList)).BeginInit();
            this.contextMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBoxSearchWordCategory
            // 
            this.comboBoxSearchWordCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSearchWordCategory.FormattingEnabled = true;
            this.comboBoxSearchWordCategory.Location = new System.Drawing.Point(70, 14);
            this.comboBoxSearchWordCategory.MaxDropDownItems = 24;
            this.comboBoxSearchWordCategory.Name = "comboBoxSearchWordCategory";
            this.comboBoxSearchWordCategory.Size = new System.Drawing.Size(262, 21);
            this.comboBoxSearchWordCategory.TabIndex = 16;
            this.comboBoxSearchWordCategory.SelectedIndexChanged += new System.EventHandler(this.comboBoxSearchWordCategory_SelectedIndexChanged);
            // 
            // buttonSearchWord
            // 
            this.buttonSearchWord.Location = new System.Drawing.Point(540, 14);
            this.buttonSearchWord.Name = "buttonSearchWord";
            this.buttonSearchWord.Size = new System.Drawing.Size(51, 23);
            this.buttonSearchWord.TabIndex = 15;
            this.buttonSearchWord.Text = "Tìm";
            this.buttonSearchWord.UseVisualStyleBackColor = true;
            this.buttonSearchWord.Click += new System.EventHandler(this.buttonSearchWord_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Danh mục";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(339, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Từ khóa";
            // 
            // textBoxSearchWord
            // 
            this.textBoxSearchWord.Location = new System.Drawing.Point(392, 16);
            this.textBoxSearchWord.Name = "textBoxSearchWord";
            this.textBoxSearchWord.Size = new System.Drawing.Size(133, 20);
            this.textBoxSearchWord.TabIndex = 12;
            this.textBoxSearchWord.TextChanged += new System.EventHandler(this.textBoxSearchWord_TextChanged);
            // 
            // dataGridSearchWordList
            // 
            this.dataGridSearchWordList.AllowUserToAddRows = false;
            this.dataGridSearchWordList.AllowUserToDeleteRows = false;
            this.dataGridSearchWordList.AllowUserToResizeColumns = false;
            this.dataGridSearchWordList.AllowUserToResizeRows = false;
            this.dataGridSearchWordList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridSearchWordList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridSearchWordList.ColumnHeadersVisible = false;
            this.dataGridSearchWordList.ContextMenuStrip = this.contextMenuStrip;
            this.dataGridSearchWordList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dataGridSearchWordList.Location = new System.Drawing.Point(9, 47);
            this.dataGridSearchWordList.MultiSelect = false;
            this.dataGridSearchWordList.Name = "dataGridSearchWordList";
            this.dataGridSearchWordList.ReadOnly = true;
            this.dataGridSearchWordList.RowHeadersVisible = false;
            this.dataGridSearchWordList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridSearchWordList.Size = new System.Drawing.Size(689, 400);
            this.dataGridSearchWordList.TabIndex = 11;            
            this.dataGridSearchWordList.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.hideTooltip);
            this.dataGridSearchWordList.CellMouseMove += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridSearchWordList_CellMouseMove);
            // 
            // contextMenuStrip
            // 
            this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Edit,
            this.Read,
            this.Delete});
            this.contextMenuStrip.Name = "contextMenuStrip";
            this.contextMenuStrip.ShowImageMargin = false;
            this.contextMenuStrip.Size = new System.Drawing.Size(88, 70);
            this.contextMenuStrip.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip_Opening);
            this.contextMenuStrip.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.contextMenuStrip_ItemClicked);
            // 
            // Edit
            // 
            this.Edit.Name = "Edit";
            this.Edit.Size = new System.Drawing.Size(127, 22);
            this.Edit.Text = "Chỉnh";
            // 
            // Read
            // 
            this.Read.Name = "Read";
            this.Read.Size = new System.Drawing.Size(127, 22);
            this.Read.Text = "Đọc";
            // 
            // Delete
            // 
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(127, 22);
            this.Delete.Text = "Xóa";
            // 
            // UCSearchWord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.comboBoxSearchWordCategory);
            this.Controls.Add(this.buttonSearchWord);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxSearchWord);
            this.Controls.Add(this.dataGridSearchWordList);
            this.Name = "UCSearchWord";
            this.Size = new System.Drawing.Size(707, 459);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridSearchWordList)).EndInit();
            this.contextMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxSearchWordCategory;
        private System.Windows.Forms.Button buttonSearchWord;
        public System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxSearchWord;
        private System.Windows.Forms.DataGridView dataGridSearchWordList;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem Delete;
        private System.Windows.Forms.ToolStripMenuItem Edit;
        private System.Windows.Forms.ToolStripMenuItem Read;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
