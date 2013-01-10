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
    public partial class FormChooseUser : Form
    {
        public static FormChooseUser ChooseUserForm;        
        static User ChosenUser = null;

        public FormChooseUser()
        {
            InitializeComponent();
            //
            this.LoadUserList();
        }

        public static User Show (bool modal = true)
        {
            if (ChooseUserForm != null)
            {
                ChooseUserForm.Close();
                ChooseUserForm.Dispose();
            }
            ChooseUserForm = new FormChooseUser();
            ChooseUserForm.ShowDialog();
            return ChosenUser;
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            User user = new User();
            List<User> users = user.GetUsers();
            if (users.Count() == 0)// if there is no user
            {
                MyMessageBox.Show("Chưa có người dùng nào được tạo. Hãy nhấp nút \"Tạo mới\" để tạo mới người dùng.", buttonOK: true);
                return;
            }
            else
            {
                User chosenUser = (User)comboBoxUser.SelectedItem;
                if (chosenUser.Id == -1)
                {
                    MyMessageBox.Show("Hãy chọn người dùng.", buttonOK: true);
                    return;
                }
            }
            ChosenUser = (User)comboBoxUser.SelectedItem;
            ChooseUserForm.Close();
        }

        private void buttonCreateUser_Click(object sender, EventArgs e)
        {
            FormCreateUserClosingCallBack callback = new FormCreateUserClosingCallBack(this.LoadUserList);
            FormCreateUser form = new FormCreateUser(callback);
            form.ShowDialog();
        }

        private void LoadUserList()
        {            
            comboBoxUser.Items.Clear();
            User user = new User();
            user.Id = -1;
            user.UserName = " -- Chọn -- ";
            comboBoxUser.Items.Add(user);
            //
            List<User> users = user.GetUsers();
            foreach (User item in users)
            {
                comboBoxUser.Items.Add(item);
            }
            comboBoxUser.ValueMember = "Id";
            comboBoxUser.DisplayMember = "UserName";
            comboBoxUser.SelectedIndex = 0;     
        }
    }
}
