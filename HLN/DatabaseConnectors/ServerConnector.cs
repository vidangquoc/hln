using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EWords.Interfaces;
using EWords.Classes;

namespace EWords.DatabaseConnectors
{
    public class ServerConnector : DataConnector
    {
        // word methods
        public bool SaveWord(Word word)
        {
            return true;
        }
        Word LoadWord(int wordId);
        List<Word> NoSoundWordList(int maxAttempts = -1);
        List<Word> GetWords(int categoryId = -1, string search = "", bool order = false, int wordNum = -1);
        List<Word> GetWords(List<int> wordIds);
        void GetWordSoundBytes(Word word);
        void SaveWordData();
        // category methods
        bool SaveCategory(Category category);
        Category LoadCategory(int categoryId);
        List<Category> GetCategoryList(string search = "");
        void SaveCategoryData();
        bool IsCategoryExist(string categoryName);
        Dictionary<int, Category> CountWords();
        // configuration
        Configuration LoadConfiguration();
        void SaveConfiguration(Configuration config);
    }
}
