using System;
using System.Windows.Forms;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Xml.Linq;
using System.IO;
using System.Collections.Generic;

/// <summary>
/// Summary description for Class1
/// </summary>

namespace HLN.Classes
{    
    public class Word
    {
        public int _Id = 0;
        public int CategoryId = 0;
        private String _EnglishWord = "";
        public String EnglishMeaning = "";
        private String _MotherLangMeaning = "";
        public String Example = "";
        public String Link = "";
        public int LearntTimes = 0;
        public int EffectiveLearntTimes = 0;
        public DateTime LastLearnt = DateTime.Now;
        public DateTime NextReview = DateTime.Now;
        public byte[] ByteSound1 = new byte[0];
        public byte[] ByteSound2 = new byte[0];
        //public byte[] ExampleSound = new byte[0];
        //public byte[] MotherLangSound = new byte[0];
        public string Sound1 = "";
        public string Sound2 = "";
        public string Image = "";
        public string ExampleSound = "";
        public string MotherLangSound = "";
        public int GotWordSound = 0;
        public int GotExampleSound = 0;
        public int Attempts = 0;
        public int ExampleAttempts = 0;

        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }

        public String EnglishWord
        {
            get { return _EnglishWord; }
            set { _EnglishWord = value; }
        }

        public String MotherLangMeaning
        {
            get { return _MotherLangMeaning; }
            set { _MotherLangMeaning = value; }
        }
        
        public Word()
        {            
            //
            // TODO: Add constructor logic here
            //
        }
        public void Save()
        {
            Common.DataConnector.SaveWord(this);
        }
        public static Word Load(int Id)
        {
            return Common.DataConnector.LoadWord(Id);
        }        
        public void Delete()
        {
            Common.DataConnector.DeleteWord(this.Id);
        }
        public void GetWordSoundBytes() 
        {
            Common.DataConnector.GetWordSoundBytes(this);
        }

        public void UpdateLearntTimes(int NotRecallTimes = 0)
        {
            if (this.LastLearnt.Date < System.DateTime.Now.Date || this.EffectiveLearntTimes == 0)
            {
                if (NotRecallTimes < 2)
                {
                    this.EffectiveLearntTimes += 1;
                }
                else if (NotRecallTimes == 2)
                {
                    this.EffectiveLearntTimes = this.EffectiveLearntTimes >= 2 ? 2 : 1;
                }
                else if (NotRecallTimes > 2)
                {
                    this.EffectiveLearntTimes = 1; // if word is not recalled more than 2 times
                }
                //this.EffectiveLearntTimes += 1;                
                this.LastLearnt = System.DateTime.Now;
                this.UpdateNextReviewDate();
            }
            this.LearntTimes += 1;
        }
        public void UpdateNextReviewDate()
        {            
            int nextReviewDays = Convert.ToInt32(Math.Pow(2, this.EffectiveLearntTimes + 1));
            this.NextReview = System.DateTime.Now.AddDays(nextReviewDays);
        }
        public void EraseSoundData() 
        {
            if (this.Sound1 != "")
            {
                string filePath = Path.Combine(Common.LiveDataPath, this.Sound1);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                this.Sound1 = "";
            }
            if (this.Sound2 != "")
            {
                string filePath = Path.Combine(Common.LiveDataPath, this.Sound2);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                this.Sound2 = "";
            }
            //
            this.Attempts = 0;
            this.GotWordSound = 0;
            this.Save();
        }
    }
}