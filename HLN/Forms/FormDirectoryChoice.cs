using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HLN.Forms
{
    public partial class FormDirectoryChoice : Form
    {
        public static FormDirectoryChoice NewBox;
        public static string ChosenPath;
        static DialogResult Result = DialogResult.None;

        public FormDirectoryChoice()
        {
            InitializeComponent();            
        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {                                
                textBoxPath.Text = folderBrowserDialog.SelectedPath;                
            }
        }

        public static DialogResult Show(string message, string txtTitle = "", bool modal = true, bool buttonOK = false, bool buttonCancel = false)
        {
            if (NewBox != null)
            {
                NewBox.Close();
                NewBox.Dispose();
            }
            NewBox = new FormDirectoryChoice();            
            NewBox.labelMessage.Text = message;
            if (buttonCancel) NewBox.buttonCancel.Visible = true;
            if (buttonOK) NewBox.buttonOK.Visible = true;                       
            if (modal) NewBox.ShowDialog(); else NewBox.Show();
            return Result;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (NewBox.textBoxPath.Text != "")
            {
                ChosenPath = NewBox.textBoxPath.Text;
                Result = DialogResult.OK;
                NewBox.Close();
            }
            else 
            {
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    textBoxPath.Text = folderBrowserDialog.SelectedPath;
                }
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Result = DialogResult.Cancel;
            NewBox.Close();
        }
    }
}
