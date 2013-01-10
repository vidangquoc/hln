using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Web;

namespace HLN.Classes
{
       
    public class SoundProcessor
    {
        Dictionary<int, GetSoundFailure> GetSoundFailures = new Dictionary<int, GetSoundFailure>();

        public SoundProcessor() {
            
        }

        public void AutoGetSoundFiles(){
            List<Word> words = Common.DataConnector.NoSoundWordList();
            foreach (Word word in words)
            {
                this.GetSoundFiles(word);
            }
        }

        public bool GetSoundFiles(Word word, bool egnoreChecking = false){

            bool hasFile = false;
            string soundPath = Path.Combine(Path.Combine(Common.LiveDataPath, "sounds"), word.CategoryId.ToString());                
            if (!Directory.Exists(soundPath))
            {
                Directory.CreateDirectory(soundPath);
            }

            if (!egnoreChecking && this.StopGetSound(word)) //if getting sound should be stopped
            {
                return false;
            }
            //get word sound file
            byte[][] bytes = null;
            bytes = this.GetSoundData(word.EnglishWord);            
            if (bytes.Length == 0)
            {
                if ( !this.GetSoundFailures.ContainsKey(word.Id) )
                {
                    this.GetSoundFailures.Add(word.Id, new GetSoundFailure());
                    word.Attempts++;
                }
                else 
                {
                    GetSoundFailure failure = this.GetSoundFailures[word.Id];
                    failure.Times++;
                    failure.LastTime = DateTime.Now;
                }
            }

            Regex reg = new Regex(@"[^a-zA-Z0-9]");
            string fileName = reg.Replace(Utils.RemoveDiacritics(word.EnglishWord), "_");
            if (bytes.Length == 1) 
            {                
                //erase old file
                this.DeleteSoundFile(word.Sound1);
                string file = Utils.CreateMediaFileName(soundPath, fileName, ".mp3", 0);
                string filePath = Path.Combine(soundPath, file);                                
                Utils.WriteBytesToFile(bytes[0], filePath);
                word.Sound1 = Path.Combine(Path.Combine("sounds", word.CategoryId.ToString()), file);
                word.GotWordSound = 1;
                word.Attempts++;                
                hasFile = true;
            }
            else if (bytes.Length == 2) 
            {
                //erase old file
                this.DeleteSoundFile(word.Sound1);
                this.DeleteSoundFile(word.Sound2);
                string file1 = Utils.CreateMediaFileName(soundPath, fileName, ".mp3", 1);
                string filePath = Path.Combine(soundPath, file1);
                Utils.WriteBytesToFile(bytes[0], filePath);
                word.Sound1 = Path.Combine(Path.Combine("sounds", word.CategoryId.ToString()), file1);
                //                
                string file2 = Utils.CreateMediaFileName(soundPath, fileName, ".mp3", 2);
                filePath = Path.Combine(soundPath, file2);  
                Utils.WriteBytesToFile(bytes[1], filePath);
                word.Sound2 = Path.Combine(Path.Combine("sounds", word.CategoryId.ToString()), file2);
                word.GotWordSound = 1;
                word.Attempts++;                
                hasFile = true;
            }                 
            word.Save();
            return hasFile;
        }        

        private void DeleteSoundFile(string fileName) 
        {
            if (fileName != "")
            {
                string filePath = Path.Combine(Common.LiveDataPath, fileName);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
        }        

        private byte[][] GetSoundData(string word)
        {
            bool isExpression = Utils.IsExpression(word);
            if (isExpression)
            {
                return SoundSource.GetExpression(word);
            }
            else 
            {
                byte[][] bytes = SoundSource.GetWord(word);
                if (bytes.Length != 0)
                {
                    return bytes;
                }
                else
                {
                    return SoundSource.GetExpression(word);
                }
            }
        }

        private bool StopGetSound(Word word) 
        {
            bool stop = false;
            if (this.GetSoundFailures.ContainsKey(word.Id)) 
            {
                GetSoundFailure failure = this.GetSoundFailures[word.Id];
                DateTime lastTime = failure.LastTime;
                if (word.Attempts > 1 || lastTime.AddSeconds(60).CompareTo(DateTime.Now) < 0) 
                {
                    stop = true;
                }
            }
            return stop;
        }

        private class GetSoundFailure
        {
            public int Times = 0;
            public DateTime LastTime = DateTime.Now;
        }
    }
}
