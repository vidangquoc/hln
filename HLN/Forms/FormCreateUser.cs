using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using HLN.Classes;

namespace HLN.Forms
{
    public delegate void FormCreateUserClosingCallBack();
    public partial class FormCreateUser : Form
    {
        FormCreateUserClosingCallBack ClosingCallBack = null;
        public FormCreateUser(FormCreateUserClosingCallBack closingCallBack = null)
        {
            this.ClosingCallBack = closingCallBack;
            InitializeComponent();
        }

        private void buttonCreateUser_Click(object sender, EventArgs e)
        {
            if (this.ValidateUser())
            {
                Regex reg = new Regex(@"[^a-zA-Z0-9_]");
                User user = new User();
                user.UserName = textBoxUserName.Text.Trim();
                user.DataPath = reg.Replace(user.UserName, "_").ToLower();
                user.Save();
                this.CloseForm();
            }            
        }

        private bool ValidateUser()
        {
            string userName = textBoxUserName.Text.Trim();
            Regex reg = new Regex(@"[^a-zA-Z0-9_]");
            if (userName == "")
            {
                MyMessageBox.Show("Hãy nhập tên người dùng.", buttonOK: true);
                return false;
            }
            else if (reg.IsMatch(userName))
            {
                MyMessageBox.Show("Tên người dùng chỉ có thể chứa các kí tự A-Z, a-z, 0-9 và _", buttonOK: true);
                return false;
            }            
            else if( userName.Length > 100 )
            {
                MyMessageBox.Show("Tên người dùng không được dài hơn 100 kí tự.", buttonOK: true);
                return false;
            }
            else
            {
                User user = new User();                
                if (user.Load(textBoxUserName.Text))
                {
                    MyMessageBox.Show("Người dùng này đã tồn tại. Hãy chọn tên khác.", buttonOK: true);
                    return false;
                }
            }
            return true;
        }

        private void CloseForm()
        {
            this.Close();
            if (this.ClosingCallBack != null)
            {
                this.ClosingCallBack();
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
