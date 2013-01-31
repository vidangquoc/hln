using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace HLN.Classes
{
    
    public class WordList
    {
        public List<Word> Words = new List<Word>();

        public WordList() 
        {
 
        }

        public void NoWordSoundList(int maxAttempts = -1)
        {
            this.Words = Common.DataConnector.NoSoundWordList(maxAttempts);
        }

        public void GetWords(int categoryId = -1, string key = "", bool order = false, bool excludeWordsLearntInCurrentDay = false, int wordNum = -1)
        {
            this.Words = Common.DataConnector.GetWords(categoryId, key, order, excludeWordsLearntInCurrentDay, wordNum);
        }

        public void GetWords(List<int> wordIds)
        {
            this.Words = Common.DataConnector.GetWords(wordIds);
        }

        public void GetRandomWords(int wordNum = 100, bool excludeNewWords = true)
        {
            this.Words = Common.DataConnector.GetRandomWords(wordNum, excludeNewWords);
        }

        public void UpdateLeartTime(Dictionary<int, int> NotRecalledTimes = null ) 
        {
            if (NotRecalledTimes == null) NotRecalledTimes = new Dictionary<int, int>();
            foreach (Word word in this.Words) 
            {
                Word freshWord = word.Load(word.Id);
                if (freshWord != null)
                {
                    int NotRecallTimes = NotRecalledTimes.ContainsKey(freshWord.Id) ? NotRecalledTimes[freshWord.Id] : 0;
                    freshWord.UpdateLearntTimes(NotRecallTimes);
                    freshWord.Save();
                }
            }
            Common.DataConnector.SaveWordData();
        }

        public void GetWordSoundBytes()
        {
            foreach (Word word in this.Words) 
            {
                word.GetWordSoundBytes();
            }
        }

        public void CopySoundFiles(string toFolder)
        {
            
            foreach (Word word in this.Words)
            {
                if (word.Sound1 != "")
                {
                    string source = Path.Combine(Common.LiveDataPath, word.Sound1);
                    string dest = Path.Combine(toFolder, Path.GetFileName(word.Sound1));
                    File.Copy(source, dest, true);  
                    if (word.Sound2 != "")
                    {
                        string source2 = Path.Combine(Common.LiveDataPath, word.Sound2);
                        string dest2 = Path.Combine(toFolder,Path.GetFileName(word.Sound2));
                        File.Copy(source2, dest2, true);                        
                    }
                }
            }
        }

        public void Delete(Word word)
        {
            foreach (Word item in this.Words) {
                if (item.Id == word.Id)
                {
                    this.Words.Remove(item);
                    break;
                }
            }             
            word.Delete();
        }

        /*public void ReloadWord(int wordId) 
        {
            Word word = null;
            foreach( Word item in this.Words )
            {
                if (item.Id == wordId) word = item;
            }
            if (word != null) word = word.Load(wordId);
        }*/

        public void Shuffle()
        {            
            Utils.Shuffle(this.Words);
        }

        public int Count()
        {
            return this.Words.Count();
        }

        public bool IsEmpty()
        {
            return (this.Words.Count == 0);
        }
    }
}
