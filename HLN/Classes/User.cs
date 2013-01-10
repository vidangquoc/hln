using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;
using System.Xml.Linq;

namespace HLN.Classes
{
    public class User
    {
        public static XDocument UserDom = null;        
        public static string UserList = "users.xml";
        public static string UserListPath = "";
        //
        public int Id { get; set; }
        public string UserName { get; set; }
        public string DataPath = "";

        public User() 
        {
            //load User data
            User.UserListPath = Path.Combine(Common.DataPath, User.UserList);
            if (!File.Exists(User.UserListPath))
            {
                string content = "<?xml version='1.0' encoding='utf-8' ?> <users></users>";
                File.WriteAllText(User.UserListPath, content);
            }
            if (User.UserDom == null)
            {
                User.UserDom = XDocument.Load(User.UserListPath);
            }
        }

        public void Save()
        {            
            if (this.Id == 0)
            {
                XElement userElem = new XElement("user",
                    new XElement("id", this.GetLastUserId() + 1),
                    new XElement("user_name", this.UserName),
                    new XElement("data_path", this.DataPath)
                );
                User.UserDom.Element("users").Add(userElem);
            }
            else
            {
                IEnumerable<XElement> users = (IEnumerable<XElement>)User.UserDom.Element("users").Elements("user");
                XElement userElem = users.Where(u => Convert.ToInt32(u.Element("id").Value) == this.Id).ToArray().First();
                if (userElem != null)
                {
                    XmlUtil.SetValue(userElem, "user_name", this.UserName);
                    XmlUtil.SetValue(userElem, "data_path", this.DataPath);
                }
            }
            User.UserDom.Save(User.UserListPath);

        }
        public bool Load(string userName)
        {
            IEnumerable<XElement> users = (IEnumerable<XElement>)User.UserDom.Element("users").Elements("user");
            XElement userElem = users.Where(u => XmlUtil.GetValue(u, "user_name") == userName).FirstOrDefault();
            if (userElem != null)
            {               
                this.Id = XmlUtil.GetIntValue(userElem, "id");
                this.UserName = XmlUtil.GetValue(userElem, "user_name");
                this.DataPath = XmlUtil.GetValue(userElem, "data_path");                
                return true;
            }
            return false;
        }
        public List<User> GetUsers()
        {
            List<User> userList = new List<User>();
            IEnumerable<XElement> users = User.UserDom.Element("users").Elements("user");
            foreach (XElement userElem in users)
            {
                User user = new User();
                user.Id = XmlUtil.GetIntValue(userElem, "id");
                user.UserName = XmlUtil.GetValue(userElem, "user_name");
                user.DataPath = XmlUtil.GetValue(userElem, "data_path");
                userList.Add(user);
            }
            return userList;
        }        
        private int GetLastUserId()
        {
            IEnumerable<XElement> users = User.UserDom.Element("users").Elements("user");
            if (users.FirstOrDefault() != null)
            {
                return User.UserDom.Element("users").Elements("user").Max(e => Convert.ToInt32(e.Element("id").Value));
            }
            else
            {
                return 0;
            }
        }
    }
}
