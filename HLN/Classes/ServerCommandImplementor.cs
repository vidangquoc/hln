using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows;
using System.Web.Script.Serialization;

using System.IO;

namespace HLN.Classes
{
    public class ServerCommand
    {
        public string Type = "";
        public string Name = "";
        public int ChangeNumber = 0;

        public virtual void FromDictionary(IDictionary<string,object> dic)
        {
        }

        public virtual void Execute( SystemConfiguration sysConfig )
        {
        }
    }

    public class ChangeSoundSource : ServerCommand
    {        
        public string WordSoundUrl = "";
        public string WordSoundUrl1 = "";
        public string WordSoundUrl2 = "";
        public string ExpressionSoundUrl = "";

        public ChangeSoundSource() 
        {
            this.Type = "ChangeSoundSource";
            this.Name = "change_sound_source";
        }

        public override void FromDictionary(IDictionary<string, object> dic)
        {            
            this.WordSoundUrl = (string)dic["WordSoundUrl"].ToString();
            this.WordSoundUrl1 = (string)dic["WordSoundUrl1"].ToString();
            this.WordSoundUrl2 = (string)dic["WordSoundUrl2"].ToString();
            this.ExpressionSoundUrl = (string)dic["ExpressionSoundUrl"].ToString();
            this.ChangeNumber = (int)dic["ChangeNumber"];
        }

        public override void Execute(SystemConfiguration sysConfig)
        {            
            sysConfig.WordSoundUrl = this.WordSoundUrl;
            sysConfig.WordSoundUrl1 = this.WordSoundUrl1;
            sysConfig.WordSoundUrl2 = this.WordSoundUrl2;
            sysConfig.ExpressionSoundUrl = this.ExpressionSoundUrl;
            sysConfig.SoundSourceChangeNumber = this.ChangeNumber;
            sysConfig.Save();
        }
    }

    public class ChangeAdd : ServerCommand
    {
        public bool AdShown = false;
        public string AdImageSrc = "";
        public string AdLink = "";
        public ChangeAdd()
        {
            this.Type = "ChangeAdd";
            this.Name = "change_add";
        }

        public override void FromDictionary(IDictionary<string, object> dic)
        {
            this.AdShown = (bool)dic["AdShown"];
            this.AdImageSrc = (string)dic["AdImageSrc"];
            this.AdLink = (string)dic["AdLink"];
            this.ChangeNumber = (int)dic["ChangeNumber"];
        }

        public override void Execute(SystemConfiguration sysConfig)
        {                        
            // down load image
            List<byte> imageBytes = Utils.GetUrlContent(this.AdImageSrc, new ASCIIEncoding());
            Uri uri = new Uri(this.AdImageSrc);
            string filename = Path.GetFileName(uri.LocalPath);
            string imagePath = Path.Combine(Path.Combine(Common.AppPath, "Images"), filename);
            // Delete old image
            string oldImage = Path.Combine(Common.AppPath, sysConfig.AdImageSrc);
            if (File.Exists(oldImage))
            {              
                File.Delete(oldImage);
            }
            // Write new image data
            File.WriteAllBytes(imagePath, imageBytes.ToArray());
            // update configuration setting
            sysConfig.AdShown = this.AdShown;
            sysConfig.AdImageSrc = Path.Combine("Images", filename);
            sysConfig.AdLink = this.AdLink;
            sysConfig.AdChangeNumber = this.ChangeNumber;
            sysConfig.Save();
        }
    }

    public class ServerCommandImplementor
    {
        public ServerCommandImplementor()
        {            
        }

        public void GetCommands(SystemConfiguration sysConfig)
        {
            
            List<ServerCommand> commands = new List<ServerCommand>();
            string parameters = "change_sound_source=" + sysConfig.SoundSourceChangeNumber;
            parameters += "&change_add=" + sysConfig.AdChangeNumber;
            string url = "http://" + Common.ServerDomain + "/windowclient/commands?" + parameters;
            List<byte> cmdBytes = Utils.GetUrlContent(url, new UTF8Encoding());
            if (cmdBytes.Count == 0) return ;
            string cmdStr = UTF8Encoding.UTF8.GetString(cmdBytes.ToArray());
            JavaScriptSerializer serilizer = new JavaScriptSerializer();
            object[] commandObjs = serilizer.Deserialize<object[]>(cmdStr);
            foreach (IDictionary<string, object> dic in commandObjs)
            {
                ServerCommand command = null;
                if (dic["Type"].ToString() == "ChangeSoundSource")
                {
                    command = new ChangeSoundSource();
                }
                else if (dic["Type"].ToString() == "ChangeAdd")
                {
                    command = new ChangeAdd();
                }
                // note c is a dictionary
                command.FromDictionary(dic);
                commands.Add(command);
            }
            //execute commands
            foreach (ServerCommand command in commands)
            {
                command.Execute(sysConfig);                
            }            
        }
    }
}
