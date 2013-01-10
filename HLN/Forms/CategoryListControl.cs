using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EWords.Classes;

namespace EWords.Forms
{
    public partial class CategoryListControl : UserControl
    {
        private Dictionary<int, Category> WordCounts = null;

        public CategoryListControl()
        {
            InitializeComponent();
        }

        private void buttonAddCategory_Click(object sender, EventArgs e)
        {
            CategoryForm categoryForm = new CategoryForm(Common.theMainForm);
            //categoryForm = true;
            categoryForm.ShowDialog();
        }

        private void textBoxCategorySearch_TextChanged(object sender, EventArgs e)
        {
            DisplayCategoryList();
        }

        private void dataGridCategoryList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewCell cell = dataGridCategoryList.Rows[e.RowIndex].Cells[e.ColumnIndex];
            if (e.ColumnIndex == dataGridCategoryList.ColumnCount - 1) //if edit column is clicked        
            {
                int categoryId = Convert.ToInt32(dataGridCategoryList.Rows[e.RowIndex].Cells["IdColumn"].Value);
                CategoryForm categoryForm = new CategoryForm(Common.theMainForm, categoryId);
                categoryForm.Show();
            }
        }

        private void dataGridCategoryList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {

            DataGridViewCell idCell = dataGridCategoryList.Rows[e.RowIndex].Cells["IdColumn"];
            int catId = Convert.ToInt32(idCell.Value);
            Category cat = null;
            if (WordCounts.ContainsKey(catId))
            {
                cat = WordCounts[catId];
            }
            else
            {
                cat = new Category();
                cat = cat.LoadCategory(catId);
            }
            //
            int cellCount = dataGridCategoryList.Rows[e.RowIndex].Cells.Count;
            DataGridViewCell paintedCell = dataGridCategoryList.Rows[e.RowIndex].Cells[cellCount - 2];
            if (cat.TotalWords != 0)
            {
                int needReviewPercent = Convert.ToInt32(cat.NeedLearntWords * 100 / cat.TotalWords);
                if (needReviewPercent >= 70)
                {
                    paintedCell.Style.BackColor = Color.Red;
                    paintedCell.Style.ForeColor = Color.White;
                }
                else if (needReviewPercent >= 40)
                {
                    paintedCell.Style.BackColor = Color.Pink;
                    paintedCell.Style.ForeColor = Color.White;
                }
                else if (needReviewPercent >= 20)
                {
                    paintedCell.Style.BackColor = Color.LightPink;
                    paintedCell.Style.ForeColor = Color.Red;
                }
            }
        }

        public void DisplayCategoryList()
        {
            if (this.WordCounts == null)
            {
                this.WordCounts = CategoryList.CountWords();
            }
            CategoryList categoryList = new CategoryList();
            categoryList.GetCategoryList(textBoxCategorySearch.Text);
            foreach (Category cat in categoryList.Categories)
            {
                if (this.WordCounts.ContainsKey(cat.Id))
                {
                    cat.TotalWords = this.WordCounts[cat.Id].TotalWords;
                    cat.NeedLearntWords = this.WordCounts[cat.Id].NeedLearntWords;
                    cat.NeedLearntPercent = Convert.ToInt32(cat.NeedLearntWords * 100 / (cat.TotalWords != 0 ? cat.TotalWords : 1));
                    cat.NeedLearntText = cat.NeedLearntWords + " (" + cat.NeedLearntPercent + " %)";
                }
                else
                {
                    cat.NeedLearntText = "0 (0 %)";
                }
            }
            categoryList.Categories =
                categoryList.Categories
                .OrderByDescending(c => c.NeedLearntPercent)
                .ThenBy(c => c.Name, new AlphanumComparator()).ToList<Category>();

            if (dataGridCategoryList.ColumnCount == 0)
            {
                dataGridCategoryList.AutoGenerateColumns = false;
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.Visible = false;
                column.Name = "IdColumn";
                column.DataPropertyName = "Id";
                dataGridCategoryList.Columns.Add(column);

                DataGridViewTextBoxColumn column2 = new DataGridViewTextBoxColumn();
                column2.HeaderText = "Danh mục";
                column2.DataPropertyName = "Name";
                dataGridCategoryList.Columns.Add(column2);

                DataGridViewTextBoxColumn column3 = new DataGridViewTextBoxColumn();
                column3.HeaderText = "Tổng số từ";
                column3.DataPropertyName = "TotalWords";
                column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                dataGridCategoryList.Columns.Add(column3);

                DataGridViewTextBoxColumn column4 = new DataGridViewTextBoxColumn();
                column4.HeaderText = "Số từ cần học";
                column4.DataPropertyName = "NeedLearntText";
                column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                dataGridCategoryList.Columns.Add(column4);

                DataGridViewImageColumn column5 = new DataGridViewImageColumn();
                string imagePath = Path.Combine("Images", "edit.jpg");
                Image image = Image.FromFile(imagePath);
                column5.Image = image;
                column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                dataGridCategoryList.Columns.Add(column5);

            }
            dataGridCategoryList.DataSource = categoryList.Categories;
        }   
    }    
}
