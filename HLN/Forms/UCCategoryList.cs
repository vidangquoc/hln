using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HLN.Classes;
using System.IO;
using System.Reflection;
using System.Resources;

namespace HLN.Forms
{
    public partial class UCCategoryList : UserControl
    {
        private Dictionary<int, Category> WordCounts = null;
        public List<Category> Categories = new List<Category>();

        public UCCategoryList()
        {
            InitializeComponent();
        }

        public void Initialize()
        {
            this.DisplayCategoryList();
        }

        private void buttonAddCategory_Click(object sender, EventArgs e)
        {
            CategorySaveCallBack callback = new CategorySaveCallBack(this.DisplayCategoryList);
            CategoryForm categoryForm = new CategoryForm(callback);           
            categoryForm.ShowDialog();
        }

        private void textBoxCategorySearch_TextChanged(object sender, EventArgs e)
        {
            DisplayCategoryList();
        }        

        private void dataGridCategoryList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {

            DataGridViewCell idCell = dataGridCategoryList.Rows[e.RowIndex].Cells["columnId"];
            int catId = Convert.ToInt32(idCell.Value);
            Category cat = null;
            if (WordCounts.ContainsKey(catId))
            {
                cat = WordCounts[catId];
            }
            else
            {
                cat = new Category();
                cat = cat.Load(catId);
            }
            //
            int cellCount = dataGridCategoryList.Rows[e.RowIndex].Cells.Count;
            DataGridViewCell paintedCell = dataGridCategoryList.Rows[e.RowIndex].Cells[cellCount - 1];
            if (cat.TotalWords != 0)
            {
                int needReviewPercent = Convert.ToInt32(cat.NeedReviewedWords * 100 / cat.TotalWords);
                paintedCell.Style.ForeColor = Color.White;
                if (needReviewPercent >= 50)
                {
                    paintedCell.Style.BackColor = Color.Red;                    
                }
                else if (needReviewPercent >= 30)
                {
                    paintedCell.Style.BackColor = Color.Pink;                    
                }
                else if (needReviewPercent >= 15)
                {
                    paintedCell.Style.BackColor = Color.LightPink;                    
                }
                else
                {
                    paintedCell.Style.BackColor = Color.Green;
                }
            }
        }

        public void DisplayCategoryList()
        {
            if ( this.WordCounts == null || Common.NeedRecalculateWordCounts )
            {
                this.WordCounts = CategoryList.CountWords();
                Common.NeedRecalculateWordCounts = false;
            }
            CategoryList categoryList = new CategoryList();
            categoryList.GetCategoryList(textBoxCategorySearch.Text);
            
            int sum = 0;
            int newWords = 0;
            int memorizedWords = 0;
            int needReviewWords = 0;
            foreach (Category cat in categoryList.Categories)
            {
                if (this.WordCounts.ContainsKey(cat.Id))
                {                    
                    // sum of words that need to be reviewed
                    cat.TotalWords = this.WordCounts[cat.Id].TotalWords;
                    cat.NeedReviewedWords = this.WordCounts[cat.Id].NeedReviewedWords;
                    cat.NeedReviewedPercent = Convert.ToInt32(cat.NeedReviewedWords * 100 / (cat.TotalWords != 0 ? cat.TotalWords : 1));                    
                    // sum of new words                    
                    cat.NewWords = this.WordCounts[cat.Id].NewWords;
                    cat.NewWordPercent = Convert.ToInt32(cat.NewWords * 100 / (cat.TotalWords != 0 ? cat.TotalWords : 1));                    
                    // sum of memorized words
                    cat.MemorizedWords = this.WordCounts[cat.Id].MemorizedWords;
                    cat.MemorizedPercent = cat.TotalWords != 0 ? 100 - cat.NewWordPercent : 0;
                    if (cat.MemorizedPercent == 100 && cat.NewWords != 0 && cat.TotalWords != 0)
                    {
                        cat.NewWordPercent = 1;
                        cat.MemorizedPercent = 99;
                    }
                    cat.NeedReviewedText = cat.NeedReviewedWords.ToString() +" (" + cat.NeedReviewedPercent + " %)";
                    cat.NewWordText = cat.NewWords.ToString() + " (" + cat.NewWordPercent + " %)";
                    cat.MemorizedText = cat.MemorizedWords.ToString() + " (" + cat.MemorizedPercent + " %)";
                    // some for all categories
                    sum += cat.TotalWords;
                    newWords += cat.NewWords;
                    memorizedWords += cat.MemorizedWords;
                    needReviewWords += cat.NeedReviewedWords;
                }
                else
                {
                    cat.NeedReviewedText = "0 (0 %)";
                    cat.NewWordText = "0 (0 %)";
                    cat.MemorizedText = "0 (0 %)";
                }
            }
            // display sum for all categories            
            labelSum.Text = sum.ToString();
            double newWordsPercent = Convert.ToInt32(newWords * 100 / (sum != 0 ? sum : 1));            
            double needReviewWordsPercent = Convert.ToInt32(needReviewWords * 100 / (sum != 0 ? sum : 1));            
            double memorizedWordsPercent = sum != 0 ? 100 - newWordsPercent : 0;
            if (memorizedWordsPercent == 100 && newWords != 0 && sum != 0)
            {
                newWordsPercent = 1;
                memorizedWordsPercent = 99;
            }
            labelNewWords.Text = newWords.ToString() + " (" + newWordsPercent.ToString() + " %)";
            labelMemorizedWords.Text = memorizedWords.ToString() + " (" + memorizedWordsPercent.ToString() + " %)";
            labelNeedReviewWords.Text = needReviewWords.ToString() + " (" + needReviewWordsPercent.ToString() + " %)";
            // load category list
            categoryList.Categories =
                categoryList.Categories
                .OrderByDescending(c => c.NeedReviewedPercent)
                .ThenBy(c => c.Name, new AlphanumComparator()).ToList<Category>();

            if (dataGridCategoryList.ColumnCount == 0)
            {
                dataGridCategoryList.AutoGenerateColumns = false;
                DataGridViewTextBoxColumn columnId = new DataGridViewTextBoxColumn();
                columnId.Visible = false;
                columnId.Name = "columnId";
                columnId.DataPropertyName = "Id";
                dataGridCategoryList.Columns.Add(columnId);

                DataGridViewTextBoxColumn columnName = new DataGridViewTextBoxColumn();
                columnName.HeaderText = "Danh mục";
                columnName.DataPropertyName = "Name";
                dataGridCategoryList.Columns.Add(columnName);

                DataGridViewTextBoxColumn columnTotal = new DataGridViewTextBoxColumn();
                columnTotal.HeaderText = "Tổng";
                columnTotal.DataPropertyName = "TotalWords";
                columnTotal.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                dataGridCategoryList.Columns.Add(columnTotal);

                DataGridViewTextBoxColumn columnNewWord = new DataGridViewTextBoxColumn();
                columnNewWord.HeaderText = "Mới";
                columnNewWord.DataPropertyName = "NewWordText";
                columnNewWord.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                dataGridCategoryList.Columns.Add(columnNewWord);

                DataGridViewTextBoxColumn columnMemorizedWord = new DataGridViewTextBoxColumn();
                columnMemorizedWord.HeaderText = "Đã học";
                columnMemorizedWord.DataPropertyName = "MemorizedText";
                columnMemorizedWord.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                dataGridCategoryList.Columns.Add(columnMemorizedWord);

                DataGridViewTextBoxColumn columnReviewedWord = new DataGridViewTextBoxColumn();
                columnReviewedWord.HeaderText = "Phải ôn";
                columnReviewedWord.DataPropertyName = "NeedReviewedText";
                columnReviewedWord.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                dataGridCategoryList.Columns.Add(columnReviewedWord);

                /*
                ResourceManager resman = new System.Resources.ResourceManager( "HLN.Properties.Resources",
                                                     Assembly.GetExecutingAssembly()
                                                  );            
                DataGridViewImageColumn columnEdit = new DataGridViewImageColumn();                 
                Image image = (Image)resman.GetObject("EditIcon");
                columnEdit.Image = image;
                columnEdit.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                dataGridCategoryList.Columns.Add(columnEdit);
                 */
            }
            dataGridCategoryList.DataSource = categoryList.Categories;
        }        
        
        private void dataGridCategoryList_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                Instruction.ShowInstructions("category_item_right_click", toolTip, Common.theMainForm);
            }
        }

        private void hideToolTip(object sender, DataGridViewCellEventArgs e)
        {
            toolTip.Hide(Common.theMainForm);
        }

        private void contextMenuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            DataGridViewCell selectedCell = (DataGridViewCell)this.dataGridCategoryList.SelectedCells[0];            
            int categoryId = Convert.ToInt32(dataGridCategoryList.Rows[selectedCell.RowIndex].Cells["columnId"].Value);
            Category category = new Category();
            category = category.Load(categoryId);
            //
            if (e.ClickedItem.Name == "Edit")
            {
                CategorySaveCallBack callback = new CategorySaveCallBack(this.DisplayCategoryList);
                CategoryForm categoryForm = new CategoryForm(callback, categoryId);
                categoryForm.Show();
            }
            else if (e.ClickedItem.Name == "Delete")
            {
                string message = "Xóa danh mục ' " + category.Name + " ' ?";
                List<int> deletedWordIds = FormDeleteCategory.Show(categoryId, message);
                foreach (int wordId in deletedWordIds)
                {
                    Common.RecordDeletedWord(wordId, "search");
                }
                //re-display list
                this.DisplayCategoryList();
            }
            else if (e.ClickedItem.Name == "Merge")
            {
                FormMergeCategories.Show(categoryId);
                //re-display list
                Common.NeedRecalculateWordCounts = true;
                this.DisplayCategoryList();
            }           
        }

        private void contextMenuStrip_Opening(object sender, CancelEventArgs e)
        {            
            Instruction.IncreaseImplementTimes("category_item_right_click");         
        }     
    }
}
