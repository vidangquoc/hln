using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;
using System.Xml.Linq;

namespace HLN.Classes
{
    public class SystemConfiguration
    {
        
        public string DataPath = "";
        public string ServerDomain = "";
        //sound properties        
        public string WordSoundUrl = "";
        public string WordSoundUrl1 = "";
        public string WordSoundUrl2 = "";
        public string ExpressionSoundUrl = "";
        public int SoundSourceChangeNumber = 0;
        //advertisement
        public bool AdShown = true;
        public string AdImageSrc = "";
        public string AdLink = "";
        public int AdChangeNumber = 0;
        
        private string filePath = "";
        private XDocument dom = null;

        public SystemConfiguration() 
        {
            this.filePath = Path.Combine(Path.Combine(Common.AppPath, "XML"), "system_configuration.xml");
            if (!File.Exists(filePath))
            {
                string defaultFilePath = Path.Combine(Path.Combine(Common.AppPath, "XML"), "default_system_configuration.xml");
                if( File.Exists(defaultFilePath ) )
                {
                    File.Copy(defaultFilePath,filePath);
                }
                else
                {
                    string content = "<?xml version='1.0' encoding='utf-8' ?> <configuration></configuration>";
                    File.WriteAllText(filePath, content);
                }
            }
            this.dom = XDocument.Load(this.filePath);      
        }

        public void Save()
        {
            XElement configElem = this.dom.Element("configuration");
            XmlUtil.SetValue(configElem, "data_path", this.DataPath);
            XmlUtil.SetValue(configElem, "server_domain", this.ServerDomain);
            
            XmlUtil.SetValue(configElem, "word_sound_url", this.WordSoundUrl);
            XmlUtil.SetValue(configElem, "word_sound_url1", this.WordSoundUrl1);
            XmlUtil.SetValue(configElem, "word_sound_url2", this.WordSoundUrl2);
            XmlUtil.SetValue(configElem, "expression_sound_url", this.ExpressionSoundUrl);
            XmlUtil.SetValue(configElem, "sound_source_change_number", this.SoundSourceChangeNumber);

            XmlUtil.SetValue(configElem, "ad_shown", this.AdShown);
            XmlUtil.SetValue(configElem, "ad_image_src", this.AdImageSrc);
            XmlUtil.SetValue(configElem, "ad_link", this.AdLink);
            XmlUtil.SetValue(configElem, "ad_change_number", this.AdChangeNumber);
            
            this.dom.Save(this.filePath);
        }
        public void Load()
        {
            XElement configElem = this.dom.Element("configuration");               
            this.DataPath = XmlUtil.GetValue(configElem, "data_path", this.DataPath);
            this.ServerDomain = XmlUtil.GetValue(configElem, "server_domain", this.ServerDomain);

            this.WordSoundUrl = XmlUtil.GetValue(configElem, "word_sound_url", this.WordSoundUrl);
            this.WordSoundUrl1 = XmlUtil.GetValue(configElem, "word_sound_url1", this.WordSoundUrl1);
            this.WordSoundUrl2 = XmlUtil.GetValue(configElem, "word_sound_url2", this.WordSoundUrl2);
            this.ExpressionSoundUrl = XmlUtil.GetValue(configElem, "expression_sound_url", this.ExpressionSoundUrl);
            this.SoundSourceChangeNumber = XmlUtil.GetIntValue(configElem, "sound_source_change_number", this.SoundSourceChangeNumber);

            this.AdShown = XmlUtil.GetBoolValue(configElem, "ad_shown", this.AdShown);
            this.AdImageSrc = XmlUtil.GetValue(configElem, "ad_image_src", this.AdImageSrc);
            this.AdLink = XmlUtil.GetValue(configElem, "ad_link", this.AdLink);
            this.AdChangeNumber = XmlUtil.GetIntValue(configElem, "ad_change_number", this.AdChangeNumber);            
        }      
    }
}
