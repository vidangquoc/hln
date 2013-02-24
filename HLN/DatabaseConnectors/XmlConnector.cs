using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.IO;
using HLN.Classes;
using HLN.Interfaces;
using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;

namespace HLN.DatabaseConnectors
{    
    public class XmlConnector: DataConnector{

        public static XDocument WordDom = null;
        public static XDocument CategoryDom = null;
        public static XDocument ConfigurationDom = null;
        public static XDocument SystemConfigurationDom = null;
        public static string WordList = "words.xml";
        public static string WordListPath = "";
        public static string CategoryList = "categories.xml";
        public static string CategoryListPath = "";
        public static string ConfigurationFile = "configuration.xml";
        public static string ConfigurationFilePath = "";        
        public static bool WordListChanged = false;        
        private int TotalProcessedWords = 0;
        private int ProcessedWords = 0;
        public XmlConnector(){
            //load word data
            XmlConnector.WordListPath = Path.Combine(Common.LiveDataPath, XmlConnector.WordList);            
            if(!File.Exists(XmlConnector.WordListPath)){                
                string content = "<?xml version='1.0' encoding='utf-8' ?> <words></words>";
                File.WriteAllText(XmlConnector.WordListPath, content);
            }
            if (XmlConnector.WordDom == null)
            {
                XmlConnector.WordDom = XDocument.Load(XmlConnector.WordListPath);
            }
            //load category data
            XmlConnector.CategoryListPath = Path.Combine(Common.LiveDataPath, XmlConnector.CategoryList);
            if (!File.Exists(XmlConnector.CategoryListPath))
            {
                string content = "<?xml version='1.0' encoding='utf-8' ?> <categories></categories>";
                File.WriteAllText(XmlConnector.CategoryListPath, content);
            }
            if (XmlConnector.CategoryDom == null)
            {
                XmlConnector.CategoryDom = XDocument.Load(XmlConnector.CategoryListPath);
            }
            //load user configuration data
            XmlConnector.ConfigurationFilePath = Path.Combine(Common.LiveDataPath, XmlConnector.ConfigurationFile);
            if (!File.Exists(XmlConnector.ConfigurationFilePath))
            {
                string content = "<?xml version='1.0' encoding='utf-8' ?> <configuration></configuration>";
                File.WriteAllText(XmlConnector.ConfigurationFilePath, content);
            }
            if (XmlConnector.ConfigurationDom == null)
            {
                XmlConnector.ConfigurationDom = XDocument.Load(XmlConnector.ConfigurationFilePath);
            }            
        }
        //word
        public void SaveWord(Word word) 
        {
            this.SaveWordToDom(word, XmlConnector.WordDom);
            XmlConnector.WordListChanged = true;
        }        
        public Word LoadWord(int wordId) {
            IEnumerable<XElement> words = this.WordXElements();
            XElement wordElem = words.Where(w => XmlUtil.GetIntValue(w,"id") == wordId).ToArray().FirstOrDefault();
            if (wordElem != null)
            {
                return this.XlementToWord(wordElem);
            }
            return null;
        }
        public void DeleteWord(int wordId)
        {
            IEnumerable<XElement> words = this.WordXElements();
            XElement wordElem = words.Where(w => XmlUtil.GetIntValue(w, "id") == wordId).ToArray().First();
            if (wordElem != null)
            {
                Word word = this.XlementToWord(wordElem);
                wordElem.Remove();
                XmlConnector.WordListChanged = true;
                this.SaveWordData();
                // erase related media files
                this.DeleteMediaFile(word.Sound1);
                this.DeleteMediaFile(word.Sound2);
                this.DeleteMediaFile(word.Image);
            }            
        }

        public List<Word> NoSoundWordList(int maxAttemps = -1, int wordNum = -1)
        {
            List<Word> wordList = new List<Word>();
            IEnumerable<XElement> words = this.WordXElements();
            words = words.Where(
                w => XmlUtil.GetIntValue(w,"gws") == 0 &&
                (maxAttemps == -1 ? true : (XmlUtil.GetIntValue(w,"at") <= maxAttemps))
            ).OrderBy(w => XmlUtil.GetIntValue(w, "at"));
            //
            if (wordNum != -1) 
            {
                words = words.Take(wordNum);
            }
            return this.XListToWordList(words);
        }
        public List<Word> GetWords(int categoryId = -1 , string search = "", bool order = false, bool excludeWordsLearntInCurrentDay = false, int wordNum = -1 )
        {
            IEnumerable<XElement> words = this.WordXElements();
            if (categoryId != -1)
            {
                words = words.Where(
                    w => XmlUtil.GetIntValue(w,"cid") == categoryId
                );
            }
            if (search != "") 
            {                
                words = words.Where(                   
                    w => ( XmlUtil.GetValue(w,"ew").ToLower().IndexOf(search.ToLower()) != -1 ||
                    Utils.RemoveDiacritics( XmlUtil.GetValue(w,"mlm") ).ToLower().IndexOf(search.ToLower()) != -1 )
               );
            }
            if (excludeWordsLearntInCurrentDay) 
            {
                DateTime toDay = DateTime.Now.Date;
                words = words.Where(
                    w => XmlUtil.GetDateValue(w, "ll").CompareTo(toDay) < 0 ||
                    XmlUtil.GetIntValue(w, "elt") == 0 // new words are not excluded
                );
            }
            if (order) 
            {                
                words = words.OrderBy(w => this.CalculatePriority(w));
            }
            if (wordNum != -1)
            {
                words = words.Take(wordNum);
            }
            return this.XListToWordList(words);
        }
        public List<Word> GetWords(List<int> wordIds)
        {
            List<Word> wordList = new List<Word>();
            IEnumerable<XElement> words = this.WordXElements();
            words = words.Where(w => wordIds.Contains(XmlUtil.GetIntValue(w,"id")) );
            return this.XListToWordList(words);
        }        
        public List<Word> GetRandomWords(int wordNum = 100)
        {
            List<Word> words = this.TakeRandomWords(this.NeedReviewedWords(), wordNum);
            if (words.Count < wordNum)
            {
                words.AddRange(this.TakeRandomWords(this.NewWords(), wordNum - words.Count));
            }
            if (words.Count < wordNum)
            {
                words.AddRange(this.TakeRandomWords(this.NotNeedReviewedWords(), wordNum - words.Count));
            }
            if (words.Count < wordNum)
            {
                words.AddRange(this.TakeRandomWords(this.LearntTodayWords(), wordNum - words.Count));
            }            
            return words;
        }

        public void SaveWordData() {

            if (XmlConnector.WordListChanged == true)
            {
                XmlConnector.WordDom.Save(XmlConnector.WordListPath);
                XmlConnector.WordListChanged = false;
            }
        }
        public void GetWordSoundBytes(Word word) 
        {
            word.ByteSound1 = new byte[0];
            word.ByteSound2 = new byte[0];
            if (word.Sound1 != "") 
            {
                string filePath = Path.Combine(Common.LiveDataPath, word.Sound1);
                word.ByteSound1 = Utils.GetBytesFromFile(filePath);
            }
            if (word.Sound2 != "")
            {
                string filePath = Path.Combine(Common.LiveDataPath, word.Sound2);
                word.ByteSound2 = Utils.GetBytesFromFile(filePath);
            }
        }

        private List<Word> TakeRandomWords(List<Word> words, int num)
        {
            Utils.Shuffle(words);            
            return words.Take(num).ToList();
        }

        private List<Word> NeedReviewedWords()
        {            
            return this.XListToWordList(this.WordXElements().Where(w => this.NeedReviewed(w)));
        }

        private List<Word> NewWords()
        {            
            return this.XListToWordList(this.WordXElements().Where(w => this.New(w)));
        }

        private List<Word> LearntTodayWords()
        {                        
            return this.XListToWordList(this.WordXElements().Where(w => this.LearntToday(w)));
        }

        private List<Word> NotNeedReviewedWords()
        {                                    
            return this.XListToWordList(this.WordXElements().Where(w => this.NotNeedReviewed(w)));
        }

        private IEnumerable<XElement> WordXElements()
        {
            return XmlConnector.WordDom.Element("words").Elements("word");
        }

        private int GetLastWordId(){
            IEnumerable<XElement> words = XmlConnector.WordDom.Element("words").Elements("word");
            if (words.FirstOrDefault() != null)
            {
                return XmlConnector.WordDom.Element("words").Elements("word").Max(e => Convert.ToInt32(e.Element("id").Value));
            }
            else 
            {
                return 0;
            }
        }
        private void SaveWordToDom(Word word, XDocument dom, bool forceInsert = false)
        {
            if (forceInsert || word.Id == 0)
            {
                XElement wordElem = new XElement("word",
                    new XElement("id", forceInsert ? word.Id : this.GetLastWordId() + 1),
                    new XElement("cid", word.CategoryId),
                    new XElement("ew", word.EnglishWord),
                    new XElement("em", word.EnglishMeaning),
                    new XElement("mlm", word.MotherLangMeaning),
                    new XElement("ex", word.Example),
                    new XElement("lk", word.Link),
                    new XElement("lt", word.LearntTimes),
                    new XElement("elt", word.EffectiveLearntTimes),
                    new XElement("nr", word.NextReview.ToString("dd/MM/yyyy")),
                    new XElement("ll", word.LastLearnt.ToString("dd/MM/yyyy")),
                    new XElement("sn1", word.Sound1),
                    new XElement("sn2", word.Sound2),
                    new XElement("im", word.Image),
                    new XElement("exs", word.ExampleSound),
                    new XElement("mls", word.MotherLangSound),
                    new XElement("gws", word.GotWordSound),
                    new XElement("ges", word.GotExampleSound),
                    new XElement("at", word.Attempts),
                    new XElement("eat", word.ExampleAttempts)
                );
                dom.Element("words").Add(wordElem);                
            }
            else
            {
                IEnumerable<XElement> words = (IEnumerable<XElement>)dom.Element("words").Elements("word");
                XElement wordElem = words.Where(w => Convert.ToInt32(w.Element("id").Value) == word.Id).ToArray().FirstOrDefault();                
                if (wordElem != null)
                {
                    word.Sound1 = this.MoveMediaFile(word.Sound1, Path.Combine("sounds",word.CategoryId.ToString()));
                    word.Sound2 = this.MoveMediaFile(word.Sound2, Path.Combine("sounds",word.CategoryId.ToString()));
                    word.Image = this.MoveMediaFile(word.Image, Path.Combine("sounds",word.CategoryId.ToString()));
                    XmlUtil.SetValue(wordElem, "cid", word.CategoryId);
                    XmlUtil.SetValue(wordElem, "ew", word.EnglishWord);
                    XmlUtil.SetValue(wordElem, "em", word.EnglishMeaning);
                    XmlUtil.SetValue(wordElem, "mlm", word.MotherLangMeaning);
                    XmlUtil.SetValue(wordElem, "ex", word.Example);
                    XmlUtil.SetValue(wordElem, "lk", word.Link);
                    XmlUtil.SetValue(wordElem, "lt", word.LearntTimes);
                    XmlUtil.SetValue(wordElem, "elt", word.EffectiveLearntTimes);
                    XmlUtil.SetValue(wordElem, "nr", word.NextReview.ToString("dd/MM/yyyy"));
                    XmlUtil.SetValue(wordElem, "ll", word.LastLearnt.ToString("dd/MM/yyyy"));
                    XmlUtil.SetValue(wordElem, "sn1", word.Sound1);
                    XmlUtil.SetValue(wordElem, "sn2", word.Sound2);
                    XmlUtil.SetValue(wordElem, "im", word.Image);
                    XmlUtil.SetValue(wordElem, "exs", word.ExampleSound);
                    XmlUtil.SetValue(wordElem, "mls", word.MotherLangSound);
                    XmlUtil.SetValue(wordElem, "gws", word.GotWordSound);
                    XmlUtil.SetValue(wordElem, "ges", word.GotExampleSound);
                    XmlUtil.SetValue(wordElem, "at", word.Attempts);
                    XmlUtil.SetValue(wordElem, "eat", word.ExampleAttempts);
                }
            }          
        }        
        private Word XlementToWord(XElement wordElem) 
        {
            Word word = new Word();            
            word.Id = XmlUtil.GetIntValue(wordElem,"id");            
            word.CategoryId = XmlUtil.GetIntValue(wordElem,"cid");            
            word.EnglishWord = XmlUtil.GetValue(wordElem, "ew");            
            word.EnglishMeaning = XmlUtil.GetValue(wordElem, "em");            
            word.MotherLangMeaning = XmlUtil.GetValue(wordElem, "mlm");            
            word.Example = XmlUtil.GetValue(wordElem, "ex");           
            word.Link = XmlUtil.GetValue(wordElem, "lk");            
            word.LearntTimes = XmlUtil.GetIntValue(wordElem, "lt");            
            word.EffectiveLearntTimes = XmlUtil.GetIntValue(wordElem, "elt");            
            word.NextReview = XmlUtil.GetDateValue(wordElem, "nr");            
            word.LastLearnt = XmlUtil.GetDateValue(wordElem, "ll");            
            word.Sound1 = XmlUtil.GetValue(wordElem, "sn1");            
            word.Sound2 = XmlUtil.GetValue(wordElem, "sn2");
            word.Image = XmlUtil.GetValue(wordElem, "im");
            word.ExampleSound = XmlUtil.GetValue(wordElem, "exs");
            word.MotherLangSound = XmlUtil.GetValue(wordElem, "mls");
            word.GotWordSound = XmlUtil.GetIntValue(wordElem, "gws");
            word.GotExampleSound = XmlUtil.GetIntValue(wordElem, "ges");
            word.Attempts = XmlUtil.GetIntValue(wordElem, "at");
            word.ExampleAttempts = XmlUtil.GetIntValue(wordElem, "eat");
            return word;
        }
        private List<Word> XListToWordList(IEnumerable<XElement> XList) {
            List<Word> wordList = new List<Word>();
            foreach (XElement wordElem in XList)
            {
                wordList.Add(this.XlementToWord(wordElem));

            }
            return wordList;
        }
        private double CalculatePriority(XElement wordElem)
        {            
            int effectiveLearntTimes = Convert.ToInt32(wordElem.Element("elt").Value);
            int learntTimes = Convert.ToInt32(wordElem.Element("lt").Value);
                                    
            if (this.NeedReviewed(wordElem)) // words that need to be reviewed
            {
                return 10000 + effectiveLearntTimes - learntTimes / 10000; // priority: 1
            }
            if (this.New(wordElem))// words that haven't been learnt anytime
            {
                return 20000; // priority: 2
            }            
            if(this.NotNeedReviewed(wordElem))// words that need not to be reviewed
            {
                return 30000 + effectiveLearntTimes - learntTimes / 10000; // priority: 3
            }
            if (this.LearntToday(wordElem)) // words that have been learnt on current day
            {
                return 40000 + effectiveLearntTimes - learntTimes / 10000;// priority: 4
            }

            return 0; // should not nerver reach here
        }

        private bool New(XElement wordElem)
        {
            int effectiveLearntTimes = Convert.ToInt32(wordElem.Element("elt").Value);
            return (effectiveLearntTimes == 0);
        }

        private bool LearntToday(XElement wordElem)
        {
            int effectiveLearntTimes = Convert.ToInt32(wordElem.Element("elt").Value);
            DateTime lastLearnt = Utils.StringToDateTime(wordElem.Element("ll").Value);            
            return (effectiveLearntTimes > 0 && lastLearnt.CompareTo(this.Today()) == 0);
        }        

        private bool NeedReviewed(XElement wordElem)
        {
            int effectiveLearntTimes = Convert.ToInt32(wordElem.Element("elt").Value);
            DateTime lastLearnt = Utils.StringToDateTime(wordElem.Element("ll").Value);
            DateTime nextReview = Utils.StringToDateTime(wordElem.Element("nr").Value);
            return (effectiveLearntTimes > 0 && nextReview.CompareTo(this.Today()) <= 0);
        }

        private bool NotNeedReviewed(XElement wordElem)
        {
            int effectiveLearntTimes = Convert.ToInt32(wordElem.Element("elt").Value);
            DateTime lastLearnt = Utils.StringToDateTime(wordElem.Element("ll").Value);
            DateTime nextReview = Utils.StringToDateTime(wordElem.Element("nr").Value);            
            return (effectiveLearntTimes > 0 && lastLearnt.CompareTo(this.Today()) != 0 && nextReview.CompareTo(this.Today()) > 0);
        }

        private DateTime Today()
        {
            return System.DateTime.Now.Date;
        }
        
        private void DeleteMediaFile(string relativeFilePath)
        {
            if (relativeFilePath != "")
            {
                string filePath = Path.Combine(Common.LiveDataPath, relativeFilePath);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
        }

        private string MoveMediaFile(string fromRelativeFilePath, string toRelativeDirectory)
        {
            if (fromRelativeFilePath != "")
            {                
                string fromRelativeDirectory = Path.GetDirectoryName(fromRelativeFilePath);
                if (fromRelativeDirectory != toRelativeDirectory)
                {
                    string toAbsDirectory = Path.Combine(Common.LiveDataPath, toRelativeDirectory);
                    // create target directory if it's not exist
                    if (!Directory.Exists(toAbsDirectory))
                    {
                        Directory.CreateDirectory(toAbsDirectory);
                    }
                    //                  
                    string baseFileName = Path.GetFileNameWithoutExtension(fromRelativeFilePath);
                    string extention = Path.GetExtension(fromRelativeFilePath);
                    string toFileName = Utils.CreateMediaFileName(toAbsDirectory, baseFileName, extention);
                    string toAbsFilePath = Path.Combine(toAbsDirectory, toFileName);
                    string fromAbsFilePath = Path.Combine(Common.LiveDataPath, fromRelativeFilePath);
                    if (File.Exists(fromAbsFilePath))
                    {
                        File.Move(fromAbsFilePath, toAbsFilePath);
                    }
                    return Path.Combine(toRelativeDirectory, toFileName);
                }
            }
            return fromRelativeFilePath;
        }       

        //category
        public void SaveCategory(Category category)
        {
            this.SaveCategoryToDom(category, XmlConnector.CategoryDom);            
        }
        public List<int> DeleteCategory(int categoryId, ProcessUpdater updater = null)
        {            
            List<int> wordIds = new List<int>();
            //delete words in the category
            List<Word> words = this.GetWords(categoryId);
            //
            this.ProcessedWords = 0;
            this.TotalProcessedWords = words.Count;
            //
            foreach (Word word in words)
            {
                wordIds.Add(word.Id);
                this.DeleteWord(word.Id);
                if (updater != null)
                {
                    this.ProcessedWords += 1;
                    double percent = (Convert.ToDouble(this.ProcessedWords) / this.TotalProcessedWords) * 100;
                    updater(percent);                    
                }
            }
            //delete category
            IEnumerable<XElement> categories = (IEnumerable<XElement>)XmlConnector.CategoryDom.Element("categories").Elements("category");
            XElement categoryElem = categories.Where(w => XmlUtil.GetIntValue(w, "id") == categoryId).ToArray().First();
            if (categoryElem != null)
            {                
                categoryElem.Remove();
                this.SaveWordData();
                this.SaveCategoryData();
            }
            return wordIds;
        }

        public void MergeCategories(int targetCategoryId, List<int> sourceCategoryIds,  ProcessUpdater updater = null)
        {
            this.ProcessedWords = 0;
            this.TotalProcessedWords = 0;
            List<List<Word>> bigWordList = new List<List<Word>>();
            foreach (int categoryId in sourceCategoryIds)
            {
                List<Word> words = this.GetWords(categoryId);
                this.TotalProcessedWords += words.Count;
                bigWordList.Add(words);
            }

            foreach (List<Word> words in bigWordList)
            {
                foreach (Word word in words)
                {
                    word.CategoryId = targetCategoryId;
                    word.Save();
                    if (updater != null)
                    {
                        this.ProcessedWords += 1;
                        double percent = (Convert.ToDouble(this.ProcessedWords) / this.TotalProcessedWords) * 100;
                        updater(percent);
                    }
                }
            }
            // delete categories
            foreach (int categoryId in sourceCategoryIds)
            {
                this.DeleteCategory(categoryId);
            }
        }

        public Category LoadCategory(int categoryId)
        {
            IEnumerable<XElement> categories = (IEnumerable<XElement>)XmlConnector.CategoryDom.Element("categories").Elements("category");
            XElement categoryElem = categories.Where(c => XmlUtil.GetIntValue(c,"id") == categoryId).FirstOrDefault();
            if (categoryElem != null)
            {
                return this.XlementToCategory(categoryElem);
            }
            return null;            
        }
        public bool IsCategoryExist(string categoryName) 
        {
            List<Category> categoryList = new List<Category>();
            IEnumerable<XElement> categories = XmlConnector.CategoryDom.Element("categories").Elements("category");            
            return categories.Count(c =>  XmlUtil.GetValue(c,"name") == categoryName) > 0;        
        }
        public List<Category> GetCategoryList(string search)
        {
            List<Category> categoryList = new List<Category>();
            IEnumerable<XElement> categories = XmlConnector.CategoryDom.Element("categories").Elements("category");
            if (search != "")
            {
                search = Utils.RemoveDiacritics(search);
                categories = categories.Where(
                    c => Utils.RemoveDiacritics(XmlUtil.GetValue(c, "name")).ToLower().IndexOf(search.ToLower()) != -1
                );
            }
            return this.XListToCategoryList(categories);   
        }
        public void SaveCategoryData()
        {                       
            XmlConnector.CategoryDom.Save(XmlConnector.CategoryListPath);            
        }
        private int GetLastCategoryId() 
        {
            IEnumerable<XElement> categories = XmlConnector.CategoryDom.Element("categories").Elements("category");
            if (categories.FirstOrDefault() != null)
            {
                return categories.Max(e => XmlUtil.GetIntValue(e,"id"));
            }
            else
            {
                return 0;
            }
        }
        private Category XlementToCategory(XElement categoryElem)
        {
            Category category = new Category();
            category.Id = XmlUtil.GetIntValue(categoryElem, "id");
            category.Name = XmlUtil.GetValue(categoryElem, "name");           
            return category;
        }
        private List<Category> XListToCategoryList(IEnumerable<XElement> XList)
        {
            List<Category> categoryList = new List<Category>();
            foreach (XElement categoryElem in XList)
            {
                categoryList.Add(this.XlementToCategory(categoryElem));

            }
            return categoryList;
        }
        private void SaveCategoryToDom(Category category, XDocument dom, bool forceInsert = false)
        {
            if (forceInsert || category.Id == 0)
            {
                category.Id = forceInsert ? category.Id : this.GetLastCategoryId() + 1;
                XElement categoryElem = new XElement("category",
                    new XElement("id", category.Id),
                    new XElement("name", category.Name)
                );
                dom.Element("categories").Add(categoryElem);
            }
            else
            {
                IEnumerable<XElement> categories = (IEnumerable<XElement>)dom.Element("categories").Elements("category");
                XElement categoryElem = categories.Where(c => Convert.ToInt32(c.Element("id").Value) == category.Id).FirstOrDefault();
                if (categoryElem != null)
                {
                    XmlUtil.SetValue(categoryElem, "id", category.Id);
                    XmlUtil.SetValue(categoryElem, "name", category.Name);
                }
            }            
        }
        public Dictionary<int, Category> CountWords()
        {
            Dictionary<int, Category> dic = new Dictionary<int, Category>();
            IEnumerable<XElement> words = (IEnumerable<XElement>)XmlConnector.WordDom.Element("words").Elements("word");
            DateTime today = DateTime.Now.Date;
            foreach (XElement wordElem in words) 
            {
                int catId = XmlUtil.GetIntValue(wordElem, "cid");
                DateTime nextReview = XmlUtil.GetDateValue(wordElem, "nr");
                int effectiveLearntTimes = XmlUtil.GetIntValue(wordElem,"elt");                
                if (!dic.ContainsKey(catId)) 
                {                    
                    Category cat = this.LoadCategory(catId);
                    if( cat != null ) dic.Add(catId, cat);
                }
                if (dic.ContainsKey(catId))
                {
                    dic[catId].TotalWords++; // update total word counts                
                    //if (effectiveLearntTimes > 0 && nextReview.CompareTo(today) <= 0)
                    if( this.NeedReviewed(wordElem) )
                    {
                        dic[catId].NeedReviewedWords++; // update number of words that need to be reviewed
                    }

                    if ( this.New(wordElem) )
                    {
                        dic[catId].NewWords++; // update number of words that hasn't been learnt any time
                    }

                    if ( this.NotNeedReviewed(wordElem))
                    {
                        dic[catId].MemorizedWords++; // update number of words that have been learnt but not needed to be reviewed
                    }
                }
            }
            return dic;
        }
        //configuration        
        public Configuration LoadConfiguration() 
        {            
            XElement configElem = XmlConnector.ConfigurationDom.Element("configuration");
            return this.XlementToConfiguration(configElem);           
        }
        public void SaveConfiguration(Configuration config) 
        {
            XElement configElem = XmlConnector.ConfigurationDom.Element("configuration");
            // review configuration
            XmlUtil.SetValue(configElem, "review_pause_time", config.ReviewPauseTime);            
            XmlUtil.SetValue(configElem, "review_font_size", config.ReviewFontSize);            
            XmlUtil.SetValue(configElem, "review_back_color", config.ReviewBackColor);
            XmlUtil.SetValue(configElem, "review_background_effect", config.ReviewBackgroundEffect);
            XmlUtil.SetValue(configElem, "review_fore_color", config.ReviewForeColor);
            XmlUtil.SetValue(configElem, "review_shadow_color", config.ReviewShadowColor);
            XmlUtil.SetValue(configElem, "review_background_effect_color", config.ReviewBackgroundEffectColor); 
            XmlUtil.SetValue(configElem, "review_max_number_of_words", config.ReviewMaxNumberOfWords);                       
            XmlUtil.SetValue(configElem, "review_display_type", config.ReviewDisplayType);
            //wall configuration
            XmlUtil.SetValue(configElem, "wall_position_x", config.WallPositionX);
            XmlUtil.SetValue(configElem, "wall_position_y", config.WallPositionY);            
            XmlUtil.SetValue(configElem, "wall_width", config.WallWidth);
            XmlUtil.SetValue(configElem, "wall_height", config.WallHeight);
            XmlUtil.SetValue(configElem, "wall_pause_time", config.WallPauseTime);
            XmlUtil.SetValue(configElem, "wall_font_size", config.WallFontSize);
            XmlUtil.SetValue(configElem, "wall_fore_color", config.WallForeColor);            
            XmlUtil.SetValue(configElem, "wall_display_type", config.WallDisplayType);
            XmlUtil.SetValue(configElem, "wall_shadow_color", config.WallShadowColor);            
            XmlUtil.SetValue(configElem, "wall_max_number_of_words", config.WallMaxNumberOfWords);
            XmlUtil.SetValue(configElem, "wall_auto_read", config.WallAutoRead);
            //other configuration
            XmlUtil.SetValue(configElem, "save_word_default_category", config.SaveWordDefaultCategory);
            XmlUtil.SetValue(configElem, "word_max_length", config.WordMaxLength);

            XmlConnector.ConfigurationDom.Save(XmlConnector.ConfigurationFilePath);      
        }
        //export data
        public string ExportData(List<int> catIds, string toDirectory, bool retainLearningData = true, ProcessUpdater updater = null)
        {
            this.TotalProcessedWords = 0;
            this.ProcessedWords = 0;
            string subDirectory = "data";
            Category cat = new Category();
            for (int i = 0; i < catIds.Count && i < 3; i ++ )
            {
                int catId = catIds[i];
                cat = cat.Load(catId);
                Regex reg = new Regex(@"[^a-zA-Z0-9]");
                subDirectory += "__" + reg.Replace(Utils.RemoveDiacritics(cat.Name), "_");                
            }
            // count total words
            if (updater != null)
            {
                foreach (int catId in catIds)
                {
                    List<Word> words = this.GetWords(catId);
                    this.TotalProcessedWords += words.Count;
                }
            }
            //
            string subDirectoryPath = Path.Combine(toDirectory, subDirectory);
            int j = 1;
            while (Directory.Exists(subDirectoryPath))
            {
                subDirectoryPath = Path.Combine(toDirectory, subDirectory + "_" + j.ToString());
                j++;
            }
            Directory.CreateDirectory(subDirectoryPath);
            //
            string categoryListPath = Path.Combine(subDirectoryPath, "categories.xml");
            File.WriteAllText(categoryListPath, "<?xml version='1.0' encoding='utf-8' ?> <categories></categories>");
            XDocument auxiliaryCategoryDom = XDocument.Load(categoryListPath);
            //
            string wordListPath = Path.Combine(subDirectoryPath, "words.xml");                    
            File.WriteAllText(wordListPath, "<?xml version='1.0' encoding='utf-8' ?> <words></words>");
            XDocument auxiliaryWordDom = XDocument.Load(wordListPath);            
            //
            foreach (int catId in catIds)
            {
                cat = cat.Load(catId);                
                this.SaveCategoryToDom(cat, auxiliaryCategoryDom, true);
                this.ExportCategoryData(auxiliaryWordDom, catId, subDirectoryPath, retainLearningData, updater);
            }
            auxiliaryCategoryDom.Save(categoryListPath);
            auxiliaryWordDom.Save(wordListPath);

            return subDirectoryPath;
        }
        public int ImportData(string fromDirectory, ProcessUpdater updater = null)
        {
            //
            string categoryListPath = Path.Combine(fromDirectory, "categories.xml");
            if (!File.Exists(categoryListPath)) return 1;
            XDocument auxiliaryCategoryDom = XDocument.Load(categoryListPath);
            //
            string wordListPath = Path.Combine(fromDirectory, "words.xml");
            if (!File.Exists(wordListPath)) return 1;
            XDocument auxiliaryWordDom = XDocument.Load(wordListPath);
            //
            IEnumerable<XElement> words = (IEnumerable<XElement>)auxiliaryWordDom.Element("words").Elements("word");
            this.TotalProcessedWords = words.Count();
            this.ProcessedWords = 0;
            //
            IEnumerable<XElement> categories = auxiliaryCategoryDom.Element("categories").Elements("category");
            List<Category> categoryList = this.XListToCategoryList(categories);
            foreach (Category cat in categoryList)
            {
                int importedCatId = cat.Id;
                cat.Id = 0;
                this.SaveCategoryToDom(cat, XmlConnector.CategoryDom);
                this.ImportCategoryData(auxiliaryWordDom, importedCatId, cat.Id, fromDirectory, updater);
            }            
            XmlConnector.WordListChanged = true;
            this.SaveCategoryData();
            this.SaveWordData();
            Common.NeedRecalculateWordCounts = true;
            return 0;
        }
        private void ExportCategoryData(XDocument auxiliaryWordDom, int catId, string toDirectory, bool retainLearningData = true, ProcessUpdater updater = null) 
        {
            string soundPath = Path.Combine(Path.Combine(toDirectory, "sounds"), catId.ToString());            
            Directory.CreateDirectory(soundPath);
            List<Word> words = this.GetWords(catId);
            foreach (Word word in words)
            {
                word.Id = 0;
                if (!retainLearningData)
                {
                    word.LearntTimes = 0;
                    word.EffectiveLearntTimes = 0;
                    word.LastLearnt = DateTime.Now.Date;
                    word.NextReview = DateTime.Now.Date;
                }
                this.SaveWordToDom(word, auxiliaryWordDom);
                if (word.Sound1 != "")
                {
                    if (File.Exists(Path.Combine(Common.LiveDataPath, word.Sound1)))
                    {
                        FileInfo fileInfo = new FileInfo(word.Sound1);
                        File.Copy(Path.Combine(Common.LiveDataPath, word.Sound1), Path.Combine(soundPath, fileInfo.Name), true);
                    }
                }
                if (word.Sound2 != "")
                {
                    if (File.Exists(Path.Combine(Common.LiveDataPath, word.Sound2)))
                    {
                        FileInfo fileInfo = new FileInfo(word.Sound2);
                        File.Copy(Path.Combine(Common.LiveDataPath, word.Sound2), Path.Combine(soundPath, fileInfo.Name), true);
                    }
                }
                if (updater != null)
                {
                    this.ProcessedWords += 1;                                     
                    double percent = (Convert.ToDouble(this.ProcessedWords) / this.TotalProcessedWords) * 100;
                    updater(percent);                    
                }                
            }            
        }
        private void ImportCategoryData(XDocument auxiliaryWordDom, int importedCatId, int catId, string fromDirectory, ProcessUpdater updater = null)
        {            
            IEnumerable<XElement> words = auxiliaryWordDom.Element("words").Elements("word");
            words = words.Where(w => XmlUtil.GetIntValue(w,"cid") == importedCatId ) ;
            List<Word> wordList = this.XListToWordList(words);
            //            
            string toSoundPath = Path.Combine(Path.Combine(Common.LiveDataPath, "sounds"), catId.ToString());
            Directory.CreateDirectory(toSoundPath);

            foreach (Word word in wordList)
            {
                word.Id = 0;
                word.CategoryId = catId;           
                if (word.Sound1 != "")
                {
                    if (File.Exists(Path.Combine(fromDirectory, word.Sound1)))
                    {
                        FileInfo fileInfo = new FileInfo(word.Sound1);
                        File.Copy(Path.Combine(fromDirectory, word.Sound1), Path.Combine(toSoundPath, fileInfo.Name), true);
                        word.Sound1 = Path.Combine(Path.Combine("sounds", catId.ToString()), fileInfo.Name);
                    }
                }
                if (word.Sound2 != "")
                {
                    if (File.Exists(Path.Combine(fromDirectory, word.Sound2)))
                    {
                        FileInfo fileInfo = new FileInfo(word.Sound2);
                        File.Copy(Path.Combine(fromDirectory, word.Sound2), Path.Combine(toSoundPath, fileInfo.Name), true);
                        word.Sound2 = Path.Combine(Path.Combine("sounds", catId.ToString()), fileInfo.Name);
                    }
                }
                this.SaveWordToDom(word, XmlConnector.WordDom);
                if (updater != null)
                {
                    this.ProcessedWords += 1;
                    double percent = (Convert.ToDouble(this.ProcessedWords) / this.TotalProcessedWords) * 100;
                    updater(percent);
                }
            }  
        }
        //        
        private Configuration XlementToConfiguration(XElement configElem)
        {
            Configuration config = new Configuration();
            // review configuration
            config.ReviewPauseTime = XmlUtil.GetDoubleValue(configElem, "review_pause_time", config.ReviewPauseTime);
            config.ReviewFontSize = XmlUtil.GetIntValue(configElem, "review_font_size", config.ReviewFontSize);
            config.ReviewBackColor = XmlUtil.GetIntValue(configElem, "review_back_color", config.ReviewBackColor);
            config.ReviewForeColor = XmlUtil.GetIntValue(configElem, "review_fore_color", config.ReviewForeColor);
            config.ReviewBackgroundEffect = XmlUtil.GetBoolValue(configElem, "review_background_effect", config.ReviewBackgroundEffect);
            config.ReviewShadowColor = XmlUtil.GetIntValue(configElem, "review_shadow_color", config.ReviewShadowColor);
            config.ReviewBackgroundEffectColor = XmlUtil.GetIntValue(configElem, "review_background_effect_color", config.ReviewBackgroundEffectColor);
            config.ReviewMaxNumberOfWords = XmlUtil.GetIntValue(configElem, "review_max_number_of_words", config.ReviewMaxNumberOfWords);
            config.ReviewDisplayType = XmlUtil.GetIntValue(configElem, "review_display_type", config.ReviewDisplayType);
            // wall configuration
            config.WallPositionX = XmlUtil.GetDoubleValue(configElem, "wall_position_x", config.WallPositionX);
            config.WallPositionY = XmlUtil.GetDoubleValue(configElem, "wall_position_y", config.WallPositionY);
            config.WallWidth = XmlUtil.GetDoubleValue(configElem, "wall_width", config.WallWidth);
            config.WallHeight = XmlUtil.GetDoubleValue(configElem, "wall_height", config.WallHeight);
            config.WallPauseTime = XmlUtil.GetDoubleValue(configElem, "wall_pause_time", config.WallPauseTime);
            config.WallFontSize = XmlUtil.GetIntValue(configElem, "wall_font_size", config.WallFontSize);
            config.WallForeColor = XmlUtil.GetIntValue(configElem, "wall_fore_color", config.WallForeColor);            
            config.WallDisplayType = XmlUtil.GetIntValue(configElem, "wall_display_type", config.WallDisplayType);
            config.WallShadowColor = XmlUtil.GetIntValue(configElem, "wall_shadow_color", config.WallShadowColor);            
            config.WallMaxNumberOfWords = XmlUtil.GetIntValue(configElem, "wall_max_number_of_words", config.WallMaxNumberOfWords);
            config.WallAutoRead = XmlUtil.GetBoolValue(configElem, "wall_auto_read", config.WallAutoRead);
            // other configuration
            config.SaveWordDefaultCategory = XmlUtil.GetIntValue(configElem, "save_word_default_category", config.SaveWordDefaultCategory);
            config.WordMaxLength = XmlUtil.GetIntValue(configElem, "word_max_length", config.WordMaxLength);
            
            return config;
        }                
    }
}
