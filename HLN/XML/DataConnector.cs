using System;
using System.Collections.Generic;
using EWords.Classes;

namespace EWords.Interfaces
{
    public interface DataConnector
    {
        bool SaveWord(Word word);
        Word LoadWord(int wordId);
        List<Word> NoSoundWordList(int maxAttempts = -1);
        void SaveWordData();
    }
}
