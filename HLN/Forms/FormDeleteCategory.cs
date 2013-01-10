using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HLN.Classes;
using HLN.Interfaces;

namespace HLN.Forms
{    
    public partial class FormDeleteCategory : Form
    {
        private static FormDeleteCategory TheForm;
        private static List<int> DeletedIds = new List<int>();
        private static int CategoryId = 0;

        public FormDeleteCategory()
        {
            InitializeComponent();
            this.buttonNo.Focus();
        }

        public static List<int> Show(int categoryId, string message = "")
        {
            if (TheForm != null)
            {
                TheForm.Close();
                TheForm.Dispose();
            }
            CategoryId = categoryId;
            TheForm = new FormDeleteCategory();
            //TheForm.labelMessage.Text = message;
            TheForm.richTextBoxMessage.Text = message;            
            TheForm.ShowDialog();
            return DeletedIds;
        }        

        private void UpdateProgressBar(double percent)
        {            
            int p = Convert.ToInt32(percent);            
            p = p < 5 ? 5 : p;
            p = p > 100 ? 100 : p;
            this.progressBar.Value = p;
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            buttonDelete.Enabled = false;
            buttonNo.Enabled = false;
            Category category = new Category();
            category = category.Load(CategoryId);
            this.progressBar.Show();
            DeletedIds = category.Delete(this.UpdateProgressBar);
            this.Close();
            this.Dispose();
        }

        private void richTextBoxMessage_MouseEnter(object sender, EventArgs e)
        {
            this.buttonNo.Focus();
        }

        private void richTextBoxMessage_MouseUp(object sender, MouseEventArgs e)
        {
            this.buttonNo.Focus();
        }

        private void buttonNo_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }
        
    }
}
