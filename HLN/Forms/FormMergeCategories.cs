using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HLN.Classes;

namespace HLN.Forms
{
    public partial class FormMergeCategories : Form
    {
        private static FormMergeCategories TheForm;        
        private static int CategoryId = 0;        
        private List<Category> NotSelectedCategories = new List<Category>();
        private List<Category> SelectedCategories = new List<Category>();

        public FormMergeCategories()
        {
            InitializeComponent();
            this.Initialize();
        }

        public static void Show(int categoryId)
        {
            if (TheForm != null)
            {
                TheForm.Close();
                TheForm.Dispose();
            }
            CategoryId = categoryId;
            Category category = new Category();
            category.Load(CategoryId);            
            TheForm = new FormMergeCategories();            
            TheForm.ShowDialog();           
        }

        private void Initialize()
        {            
            this.NotSelectedCategories = Common.DataConnector.GetCategoryList("").OrderBy(c => c.Name, new AlphanumComparator()).ToList<Category>();
            Category firstSelectedCategory = null;
            foreach (Category category in this.NotSelectedCategories)
            {
                if (category.Id == CategoryId)
                {
                    firstSelectedCategory = category;
                    break;
                }
            }
            if (firstSelectedCategory != null)
            {
                this.NotSelectedCategories.Remove(firstSelectedCategory);
                this.SelectedCategories.Add(firstSelectedCategory);
            }
            this.DisplayListBoxes();
        }

        private void DisplayListBoxes()
        {
            this.listBoxNotSelected.Items.Clear();
            this.listBoxSelected.Items.Clear();            
            foreach ( Category category in this.NotSelectedCategories)
            {
                this.listBoxNotSelected.Items.Add(category);
            }
            this.listBoxNotSelected.ValueMember = "Id";
            this.listBoxNotSelected.DisplayMember = "Name";           
            foreach (Category category in this.SelectedCategories)
            {
                this.listBoxSelected.Items.Add(category);
            }
            this.listBoxSelected.ValueMember = "Id";
            this.listBoxSelected.DisplayMember = "Name";
        }

        private void UpdateProgressBar(double percent)
        {
            int p = Convert.ToInt32(percent);
            p = p < 5 ? 5 : p;
            p = p > 100 ? 100 : p;
            this.progressBar.Value = p;
        }

        private void buttonToSelected_Click(object sender, EventArgs e)
        {
            foreach (object item in listBoxNotSelected.SelectedItems)
            {
                Category category = (Category)item;
                this.NotSelectedCategories.Remove(category);
                this.SelectedCategories.Add(category);
            }
            this.DisplayListBoxes();
        }

        private void buttonToNotSelected_Click(object sender, EventArgs e)
        {
            foreach (object item in listBoxSelected.SelectedItems)
            {
                Category category = (Category)item;
                this.SelectedCategories.Remove(category);
                this.NotSelectedCategories.Add(category);                
            }
            this.DisplayListBoxes();
        }

        private void buttonMerge_Click(object sender, EventArgs e)
        {
            List<int> SelectedCategoryIds = new List<int>();
            foreach(object item in this.listBoxSelected.Items)
            {
                Category category = (Category)item;
                SelectedCategoryIds.Add(category.Id);
            }
            if (SelectedCategoryIds.Count < 2)
            {
                MyMessageBox.Show("Bạn phải chọn ít nhất 2 danh mục để hợp nhất.", buttonOK: true);
                return;
            }
            this.buttonMerge.Enabled = false;
            this.buttonClose.Enabled = false;
            this.progressBar.Show();
            //
            Category targetCategory = new Category();            
            targetCategory = targetCategory.Load(SelectedCategoryIds.First());
            List<int> SourceCategoryIds = SelectedCategoryIds.GetRange(1, SelectedCategoryIds.Count - 1);
            targetCategory.Merge(SourceCategoryIds, this.UpdateProgressBar);
            this.Close();
            this.Dispose();
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }        
    }
}
