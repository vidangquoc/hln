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
    public partial class FormImportData : Form
    {
        public FormImportData()
        {
            InitializeComponent();
            this.Owner = Common.theMainForm;
        }

        private void buttonChooseFolder_Click(object sender, EventArgs e)
        {
            if (this.openFileDialog.ShowDialog() == DialogResult.OK)
            {
                textBoxFile.Text = openFileDialog.FileName;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //validate
            if (!this.CheckValid()) return;
            //
            this.progressBar.Visible = true;
            this.progressBar.Value = 5;
            // extract zip file to temporary directory
            string tempDirectory = Path.Combine(Common.LiveDataPath, "temporary");
            if (!Directory.Exists(tempDirectory))
            {
                Directory.CreateDirectory(tempDirectory);
            }
            ZipFolder.expandFolder(textBoxFile.Text, tempDirectory);
            this.progressBar.Value = 10;
            // import data
            ProcessUpdater updater = new ProcessUpdater(this.UpdateProgressBar);            
            int result = Common.DataConnector.ImportData(tempDirectory, updater);
            // erase temporary directory
            Directory.Delete(tempDirectory, true);
            // reset progress bar
            this.progressBar.Value = 100;
            Thread.Sleep(TimeSpan.FromSeconds(0.5));
            this.progressBar.Visible = false;
            //
            if (result == 0)
            {
                MyMessageBox.Show("Đã nhập dữ liệu.", buttonOK: true);
            }
            else if (result == 1)
            {
                MyMessageBox.Show("Không thể nhập dữ liệu, hãy kiểm tra lại file dữ liệu.", buttonOK: true);
            }
        }

        private void UpdateProgressBar(double percent)
        {
            int p = Convert.ToInt32(percent);
            p = p < 10 ? 10 : p;
            p = p > 95 ? 95 : p;
            this.progressBar.Value = p;
        }

        private bool CheckValid()
        {
            if (this.textBoxFile.Text == "")
            {
                MyMessageBox.Show("Hãy chọn file để nhập dữ liệu.", buttonOK: true);
                return false;
            }
            else if (!File.Exists(this.textBoxFile.Text))
            {
                MyMessageBox.Show("File dữ liệu không tồn tại.", buttonOK: true);
                return false;
            }
            else
            {
                FileInfo fileInfo = new FileInfo(this.textBoxFile.Text);
                string extension = fileInfo.Extension;
                if (extension != ".zip")
                {
                    MyMessageBox.Show("File dữ liệu không đúng.", buttonOK: true);
                    return false;
                }
            }
            return true;
        }
    }
}
