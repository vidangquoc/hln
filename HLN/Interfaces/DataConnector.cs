using System;
using System.Collections.Generic;
using HLN.Classes;

namespace HLN.Interfaces
{
    public delegate void ProcessUpdater(double percent);
    public interface DataConnector
    {
        // word methods
        void SaveWord(Word word);
        Word LoadWord(int wordId);
        void DeleteWord(int wordId);
        List<Word> NoSoundWordList(int maxAttempts = -1, int wordNum = -1);
        List<Word> GetWords(int categoryId = -1, string search = "", bool order = false, bool excludeWordsLearntInCurrentDay = false, int wordNum = -1);
        List<Word> GetWords(List<int> wordIds);
        List<Word> GetRandomWords(int wordNum = 100, bool excludeNewWords = true);
        void GetWordSoundBytes(Word word);
        void SaveWordData();
        // category methods
        void SaveCategory(Category category);
        Category LoadCategory(int categoryId);
        List<Category> GetCategoryList(string search = "");
        void SaveCategoryData();
        List<int> DeleteCategory(int categoryId, ProcessUpdater updater = null);
        void MergeCategories(int targetCategoryId, List<int> sourceCategoryIds, ProcessUpdater updater = null);
        bool IsCategoryExist(string categoryName);
        Dictionary<int, Category> CountWords();
        // configuration
        Configuration LoadConfiguration();
        void SaveConfiguration(Configuration config);
        // export/import data
        string ExportData(List<int> catIds, string toFolder, bool retainLearningData = true, ProcessUpdater updater = null);
        int ImportData(string fromFolder, ProcessUpdater updater = null);
    }
}
