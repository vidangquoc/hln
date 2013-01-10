using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;
using HLN.Classes;

namespace HLN.Forms
{
    public partial class FormLogin : Form
    {

        public static FormLogin LoginForm;
        static User LoginUser = null;
        
        public FormLogin()
        {
            InitializeComponent();
            this.Initialize();
        }

        private void Initialize()
        {
            User user = new User();
            List<User> users = user.GetUsers();
            if (users.Count == 0)
            {
                checkBoxWorkOffline.Enabled = false;
            }
        }

        public static new User Show()
        {
            

            /// for faster development
            User user = new User();
            user.Load("vidaica");
            return user;

            
            if (LoginForm != null)
            {
                LoginForm.Close();
                LoginForm.Dispose();
            }
            LoginForm = new FormLogin();
            LoginForm.ShowDialog();
            return LoginUser;
            
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            if (!this.ValidateData()) return;
            if (!checkBoxWorkOffline.Checked)
            {
                buttonLogin.Enabled = false;
                string parameters = "UserName=" + textBoxUserName.Text.Trim();
                parameters += "&Password=" + textBoxPassword.Text;
                string url = "http://" + Common.ServerDomain + "/windowclient/login?" + parameters;
                List<byte> cmdBytes = Utils.GetUrlContent(url, new UTF8Encoding());
                if (cmdBytes.Count == 0) 
                {
                    buttonLogin.Enabled = true;
                    MyMessageBox.Show("Đăng nhập thất bại!", buttonOK: true);
                    return; 
                }
                string cmdStr = UTF8Encoding.UTF8.GetString(cmdBytes.ToArray());
                JavaScriptSerializer serilizer = new JavaScriptSerializer();
                IDictionary<string, string> response = serilizer.Deserialize<IDictionary<string, string>>(cmdStr);
                string result = response["result"];
                if (result == "ok")
                {
                    Common.SessionId = response["session_id"];
                    User user = new User();
                    if (!user.Load(textBoxUserName.Text.Trim()))
                    {
                        //Create a new user
                        Regex reg = new Regex(@"[^a-zA-Z0-9_]");
                        user.UserName = textBoxUserName.Text.Trim();
                        user.DataPath = reg.Replace(user.UserName, "_").ToLower();
                        user.Save();
                    }
                    LoginUser = user;
                    this.Close();
                }
                else
                {
                    buttonLogin.Enabled = true;
                    MyMessageBox.Show(response["message"], buttonOK: true);
                }
            }
            else
            {
                User user = new User();
                if (user.Load(textBoxUserName.Text.Trim()))
                {
                    LoginUser = user;
                    this.Close();
                }
                else
                {
                    checkBoxWorkOffline.Checked = false;
                    string message = "Chỉ những tài khoản đã đăng nhập ít nhất một lần mới có thể làm việc ở chế độ offline";
                    MyMessageBox.Show(message, buttonOK: true);
                }
            }
        }

        private bool ValidateData()
        {

            if (textBoxUserName.Text.Trim() == "")
            {                
                MyMessageBox.Show("Hãy nhập tên đăng nhập.", buttonOK: true);
                return false;
            }

            if (!checkBoxWorkOffline.Checked)
            {
                if (textBoxPassword.Text.Trim() == "")
                {
                    MyMessageBox.Show("Hãy nhập mật khẩu.", buttonOK: true);
                    return false;
                }
            }            

            return true;
        }

        private void linkLabelRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("http://" + Common.ServerDomain + "/register");
        }

        private void textBoxUserName_KeyUp(object sender, KeyEventArgs e)
        {
            User user = new User();
            if( user.Load(textBoxUserName.Text.Trim()) )
            {
                checkBoxWorkOffline.Enabled = true;
            }
            else
            {
                checkBoxWorkOffline.Checked = false;
                checkBoxWorkOffline.Enabled = false;
            }
        }
    }
}
