using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HLN.Classes;

namespace HLN
{
    public delegate void CategorySaveCallBack();
    public partial class CategoryForm : Form
    {
        CategorySaveCallBack SaveCallBack = null;
        Category CurrentCategory = null;
        public CategoryForm(CategorySaveCallBack saveCallBack = null, int categoryId = 0)
        {            
            InitializeComponent();
            this.Owner = Common.theMainForm;
            SaveCallBack = saveCallBack;
            CurrentCategory = new Category();
            CurrentCategory = CurrentCategory.Load(categoryId);
            if (CurrentCategory != null)
            {
                textBoxCategoryName.Text = CurrentCategory.Name;
            }
            textBoxCategoryName.Focus();            
        }
       

        private bool ValidateCategory() 
        {
            string categoryName = textBoxCategoryName.Text.Trim();
            if (categoryName == "")
            {
                MyMessageBox.Show("Hãy nhập tên danh mục", buttonOK: true);
                return false;
            }
            else if (CurrentCategory != null && categoryName == CurrentCategory.Name) 
            {
                return true;
            }
            else if (Common.DataConnector.IsCategoryExist(categoryName))
            {
                MyMessageBox.Show("Danh mục này đã tồn tại, hãy chọn tên khác", buttonOK:true);
                return false;
            }
            return true;
        }

        private void buttonAddCategory_Click(object sender, EventArgs e)
        {
            if (!this.ValidateCategory()) return;
            if (CurrentCategory == null)
            {
                CurrentCategory = new Category();
            }
            CurrentCategory.Name = textBoxCategoryName.Text.Trim() ;
            CurrentCategory.Save();
            Common.DataConnector.SaveCategoryData();
            textBoxCategoryName.Text = "";
            this.Close();
            if (SaveCallBack != null) SaveCallBack();            
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }              
    }
}
