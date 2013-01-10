using System;
using System.Xml;
using System.Xml.Linq;
using HLN.Interfaces;
using HLN.DatabaseConnectors;
using System.IO;
using System.Collections.Generic;

namespace HLN.Classes
{
    public static class Common
    {        
        public static string DataPath = "";
        public static string LiveDataPath = "";
        public static string ServerDomain = "";
        public static bool IsDirectSound = false;
        public static bool NetworkAvailable = false;
        public static DataConnector DataConnector;
        public static MainForm theMainForm = null;
        public static Configuration configuration = null;
        public static SystemConfiguration SystemConfiguration = null;
        public static XDocument reviewRules = null;
        public static bool NeedRecalculateWordCounts = false;
        public static string AppPath = "";
        public static int GetSoundTimeout = 20000;//milisecond
        public static string Version = "1.0";
        public static User CurrentUser = null;//
        public static string UserDataPath = "";
        public static Instruction instruction = new Instruction();
        public static Dictionary<int, string> DeletedWords =  new Dictionary<int, string>();
        public static string SessionId = "";

        public static void RecordDeletedWord(int id, string source)
        {
            if (!Common.DeletedWords.ContainsKey(id))
            {
                Common.DeletedWords.Add(id, source);
            }
        }

        public static void RemoveDeletedWord(int wordId)
        {
            Common.DeletedWords.Remove(wordId);
        }

        public static List<int> GetDeletedWords(string excludeSource)
        {
            List<int> deletedWords = new List<int>();
            foreach (KeyValuePair<int, string> pair in Common.DeletedWords)
            {
                if (pair.Value != excludeSource)
                {
                    deletedWords.Add(pair.Key);
                }
            }
            return deletedWords;
        }       
    }    
}
