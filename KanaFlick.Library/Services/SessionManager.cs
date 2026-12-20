using KanaFlick.Library.Classes;
using System;
using System.Collections.Generic;

namespace KanaFlick.Library.Services
{
    public class SessionManager
    {
        private readonly List<WordEntry> _words;
        private int _currentIndex;
        private int _wordsCompleted;
        private int _totalCharacters;
        private int _totalCharactersTyped;
        private readonly int _rankedCharacterLimit;
        private bool _started;
        private bool _paused;

        public SessionManager(List<WordEntry> words, int rankedCharacterLimit = 60)
        {
            _words = words ?? throw new ArgumentNullException(nameof(words));
            _currentIndex = 0;
            _wordsCompleted = 0;
            _totalCharacters = 0;
            _totalCharactersTyped = 0;
            _rankedCharacterLimit = rankedCharacterLimit;
        }

        public WordEntry CurrentWord => _currentIndex < _words.Count ? _words[_currentIndex] : null;
        public WordEntry NextWord => (_currentIndex + 1 < _words.Count) ? _words[_currentIndex + 1] : null;
        public int WordsCompleted => _wordsCompleted;
        public int TotalCharacters => _totalCharacters;
        public int TotalCharactersTyped => _totalCharactersTyped;
        public int CurrentIndex => _currentIndex;
        public bool IsSessionComplete => _currentIndex >= _words.Count || _totalCharacters >= _rankedCharacterLimit;
        public bool IsStarted => _started;
        public bool IsPaused => _paused;

        public void RegisterTypedCharactersCount(int typedCount)
        {
            _totalCharactersTyped = _totalCharacters + typedCount;
        }

        public bool TryCompleteCurrentWord(string userInput)
        {
            if (CurrentWord == null) return false;
            if (userInput == CurrentWord.Spelling)
            {
                _wordsCompleted++;
                _totalCharacters += CurrentWord.Spelling?.Length ?? 0;
                _currentIndex++;
                return true;
            }
            return false;
        }

        public void StartSession()
        {
            if (_started) return;
            _started = true;
            _paused = false;
            _currentIndex = 0;
            _wordsCompleted = 0;
            _totalCharacters = 0;
            _totalCharactersTyped = 0;
        }

        public void PauseSession()
        {
            _paused = true;
        }

        public void ResumeSession()
        {
            if (!_started) return;
            _paused = false;
        }

        public void EndSession()
        {
            _started = false;
        }

        public void Reset()
        {
            _currentIndex = 0;
            _wordsCompleted = 0;
            _totalCharacters = 0;
            _totalCharactersTyped = 0;
        }
    }
}