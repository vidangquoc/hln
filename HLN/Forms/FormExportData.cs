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
using System.IO;
using System.Threading;

namespace HLN.Forms
{    
    public partial class FormExportData : Form
    {        
        public FormExportData()
        {
            InitializeComponent();
            this.Initialize();
        }

        private void Initialize()
        {
            this.Owner = Common.theMainForm;
            listBoxCategory.Items.Clear();
            Category cat = new Category();
            //cat.Id = -1;
            //cat.Name = "-- Chọn --";
            //listBoxCategory.Items.Add(cat);
            //
            List<Category> categories = Common.DataConnector.GetCategoryList("").OrderBy(c => c.Name, new AlphanumComparator()).ToList<Category>();
            foreach (Category category in categories)
            {
                listBoxCategory.Items.Add(category);
            }
            listBoxCategory.ValueMember = "Id";
            listBoxCategory.DisplayMember = "Name";            
        }

        private void buttonChooseFolder_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                textBoxFolder.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //validate
            if (!this.CheckValid()) return;
            //
            this.progressBar.Visible = true;
            this.progressBar.Value = 5;
            List<int> catIds = new List<int>(); 
            foreach (object item in listBoxCategory.SelectedItems)
            {
                Category cat = (Category)item;
                catIds.Add(cat.Id);
            }          
            ProcessUpdater updater = new ProcessUpdater(this.UpdateProgressBar);
            string exportToPath = Common.DataConnector.ExportData(catIds, textBoxFolder.Text, checkBoxRetainLearningData.Checked, updater);                       
            //zip data
            ZipFolder.zipFolder(exportToPath, true);
            this.progressBar.Value = 100;
            Thread.Sleep( TimeSpan.FromSeconds(1) );
            this.progressBar.Visible = false;
            //
            MyMessageBox.Show("Đã xuất dữ liệu vào thư mục " + textBoxFolder.Text, buttonOK: true);
        }        
        
        private void UpdateProgressBar(double percent)
        {
            int p = Convert.ToInt32(percent);
            p = p < 5 ? 5 : p;
            p = p > 95 ? 95 : p;
            this.progressBar.Value = p;
        }

        private bool CheckValid() 
        {
            if (this.listBoxCategory.SelectedItems.Count == 0)
            {
                MyMessageBox.Show("Hãy chọn danh mục.", buttonOK: true);
                return false;
            }
            if (this.textBoxFolder.Text == "") 
            {
                MyMessageBox.Show("Hãy chọn thư mục.", buttonOK: true);
                return false;
            }
            else if (!Directory.Exists(this.textBoxFolder.Text))
            {
                MyMessageBox.Show("Thư mục không tồn tại.", buttonOK: true);
                return false;
            }
            return true;
        }
    }
}
