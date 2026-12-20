using KanaFlick.Library.Classes;
using KanaFlick.Library.Interfaces;
using KanaFlick.Library.Services;
using Microsoft.Extensions.Logging;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace KanaFlick.ViewModel
{
    public class PracticeViewModel : INotifyPropertyChanged, IPracticeViewModel
    {
        private readonly IWordService _wordService;
        private readonly ICpmRecordService _cpmRecordService;
        private readonly ILogger<PracticeViewModel> _logger;

        private SessionManager _sessionManager;

        private readonly IDispatcher _dispatcher;
        private Stopwatch _stopwatch;
        private IDispatcherTimer _timer;
        private int _lastEncouragementSecond = -1;

        private const int rankedCharacterLimit = 60;
        private double cpm = 0;

        private int totalPracticeWordsCompleted = 0;
        private int totalRankedWordsCompleted = 0;
        private const string TotalPracticeWordsCompletedKey = "TotalPracticeWordsCompleted";               
        private const string TotalRankedWordsCompletedKey = "TotalRankedWordsCompleted";        
        
        public event PropertyChangedEventHandler PropertyChanged;

        // Event to request focusing the UserInput
        public event Action RequestFocus;
        public event Action HideActionButton;
        public event Action ExitSession;
        
        public bool Started => _sessionManager.IsStarted;
        public ICommand ActionCommand { get; }
        public ICommand QuitCommand { get; }

        public List<WordEntry> Words { get; private set; }

        public PracticeViewModel(IWordService wordService, ICpmRecordService cpmRecordService, IDispatcher dispatcher, ILogger<PracticeViewModel> logger)
        {
            _wordService = wordService;
            _cpmRecordService = cpmRecordService;
            _dispatcher = dispatcher;
            _logger = logger;
            _stopwatch = new Stopwatch();
            _timer = _dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(200);
            _timer.Tick += OnTimerTick;

            Words = new List<WordEntry>(_wordService.Words);
            Words.Shuffle();
            _sessionManager = new SessionManager(Words);

            ActionCommand = new Command(HandleAction);
            QuitCommand = new Command(HandleQuit);

            //Get values from preferences
            totalPracticeWordsCompleted = Preferences.Get(TotalPracticeWordsCompletedKey, 0);
            totalRankedWordsCompleted = Preferences.Get(TotalRankedWordsCompletedKey, 0);

            //Initialize Labels etc
            ActionButtonText = "Start";
            QuitButtonText = "Quit";
            ElapsedTime = "⏱️ 0:00";
            CPM = "0.00 CPM";
            ElapsedTimeLabelTextColor = Colors.Gray;
            //Initialize Buttons
            Microsoft.Maui.Controls.Application.Current.Resources.TryGetValue("PrimaryButtonStyle", out var PrimaryStyle);
            ActionButtonStyle = (Style)PrimaryStyle;
            ShowQuitButton = false;
        }

        private void HandleAction()
        {
            if (!_sessionManager.IsStarted) // Starting
            {
                if (_sessionManager.CurrentWord == null)
                {
                    ResultsText = "No words available for this mode. Adjust settings and try again.";
                    return;
                }

                _sessionManager.StartSession();
                QuitButtonText = "Quit";
                RaisePropertyChanged(nameof(Started));
                LoadNextWord();
                UserEntryIsEnabled = true;
                // Trigger the focus event
                RequestFocus?.Invoke();

                ResultsText = "The clock starts with your first character.";

                ActionButtonText = "Pause";
                ShowQuitButton = false;
                Microsoft.Maui.Controls.Application.Current.Resources.TryGetValue("PrimaryButtonStyle", out var primaryStyle);
                ActionButtonStyle = (Style)primaryStyle;

                _timer.Start();
                _logger.LogInformation("Session started. Mode: {Mode}", IsPracticeMode ? "Practice" : "Ranked");
            }
            else if (_sessionManager.IsPaused) // Unpausing
            {
                UserEntryIsEnabled = true;

                // Trigger the focus event
                RequestFocus?.Invoke();

                ResultsText = "Type to restart the clock.";

                ActionButtonText = "Pause";
                ShowQuitButton = false;
                Microsoft.Maui.Controls.Application.Current.Resources.TryGetValue("PrimaryButtonStyle", out var primaryStyle);
                ActionButtonStyle = (Style)primaryStyle;
                _sessionManager.ResumeSession();
                _timer.Start();
                _logger.LogInformation("Session resumed.");
            }
            else if (_sessionManager.IsStarted && !_sessionManager.IsPaused) // Pausing
            {
                Pause();
            }
        }

        private async void HandleQuit()
        {
            await EndSession();
        }

        public void Pause()
        {
            if (_sessionManager.IsStarted)
            {
                _sessionManager.PauseSession();
                _timer.Stop();
                ElapsedTimeLabelTextColor = Colors.Red;
                _stopwatch.Stop();
                StartedTyping = false;                           
                ShowQuitButton = true;
                UserEntryIsEnabled = false;

                ResultsText = "Session paused";

                ActionButtonText = "Resume";
                Microsoft.Maui.Controls.Application.Current.Resources.TryGetValue("SecondaryButtonStyle", out var SecondaryStyle);
                ActionButtonStyle = (Style)SecondaryStyle;
                _logger.LogInformation("Session paused at {Elapsed}.", _stopwatch.Elapsed);
            }
        }

        private async Task EndSession()
        {
            if (!_sessionManager.IsStarted)
            {
                ExitSession?.Invoke();
                return;
            }

            _stopwatch.Stop();
            _timer.Stop();
            cpm = CpmCalculator.Calculate(_sessionManager.TotalCharactersTyped, _stopwatch.Elapsed.TotalSeconds);
            StartedTyping = false;
            UserEntryIsEnabled = false;
            ShowQuitButton = true;
            ElapsedTimeLabelTextColor = Colors.Gray;
            _lastEncouragementSecond = -1;

            string pluralWords = _sessionManager.WordsCompleted != 1 ? "s" : "";
            string pluralMinutes = _stopwatch.Elapsed.Minutes != 1 ? "s" : "";
            string pluralSeconds = _stopwatch.Elapsed.Seconds != 1 ? "s" : "";
            string time = _stopwatch.Elapsed.Minutes > 0 ? $"{_stopwatch.Elapsed.Minutes} minute{pluralMinutes} {_stopwatch.Elapsed.Seconds} second{pluralSeconds}" : $"{_stopwatch.Elapsed.Seconds} second{pluralSeconds}";
            ResultsText = $"You completed {_sessionManager.WordsCompleted} word{pluralWords} with a speed of {cpm:F1} CPM in {time}!";

            if (_sessionManager.IsStarted)
            {
                if (!IsPracticeMode && _sessionManager.TotalCharacters >= rankedCharacterLimit)
                {
                    CurrentSpelling = " Finished! ";
                    string recordFeedbackText = await _cpmRecordService.StoreCpmRecordAsync(cpm);
                    if (!string.IsNullOrEmpty(recordFeedbackText))
                    {
                        ResultsText = recordFeedbackText + ResultsText;
                    }
                }
                else
                {
                    CurrentSpelling = "Practice Over";
                }
            }

            _sessionManager.EndSession();
            RaisePropertyChanged(nameof(Started));
            QuitButtonText = "Done";
            HideActionButton?.Invoke();
            _logger.LogInformation("Session ended. Mode: {Mode}, WordsCompleted: {WordsCompleted}, CPM: {CPM:F1}", IsPracticeMode ? "Practice" : "Ranked", _sessionManager.WordsCompleted, cpm);
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            if (StartedTyping == true)
            {
                ElapsedTime = $"Time  {(int)_stopwatch.Elapsed.TotalMinutes}:{_stopwatch.Elapsed.Seconds:00}";


                double elapsedSeconds = _stopwatch.Elapsed.TotalSeconds;
                cpm = CpmCalculator.Calculate(_sessionManager.TotalCharactersTyped, _stopwatch.Elapsed.TotalSeconds);
                CPM = $"{cpm:F1} CPM";
                RaisePropertyChanged(nameof(CPM));

                int elapsedWholeSeconds = (int)_stopwatch.Elapsed.TotalSeconds;
                if (elapsedWholeSeconds > 0 && elapsedWholeSeconds % 5 == 0 && elapsedWholeSeconds != _lastEncouragementSecond)
                {
                    ResultsText = Helper.EncourageUser(cpm);
                    _lastEncouragementSecond = elapsedWholeSeconds;
                    RaisePropertyChanged(nameof(ResultsText));
                }
            }
        }

        private async void LoadNextWord()
        {
            if (_sessionManager.CurrentWord == null)
            {
                await EndSession();
                return;
            }

            if (IsPracticeMode || _sessionManager.TotalCharacters < rankedCharacterLimit)
            {
                NextWord = _sessionManager.NextWord?.Spelling ?? string.Empty;
                var word = _sessionManager.CurrentWord;
                CurrentWord = word.Word;                
                CurrentSpelling = word.Spelling;
                Definition = word.Definition;
                IsKatakana = word.IsKatakana;
                CorrectCharacters = "";
            }
            else
            {
                await EndSession();
            }
        }

        public void SetPracticeMode(bool isPracticeMode)
        {
            _timer.Stop();
            _stopwatch.Reset();
            _lastEncouragementSecond = -1;

            IsPracticeMode = isPracticeMode;
            CurrentWord = "Ready?";
            CurrentSpelling = string.Empty;
            NextWord = string.Empty;
            Title = IsPracticeMode ? "Practice" : "Ranked";
            Definition = IsPracticeMode ? "Type the kana shown for each word. Pause whenever you like."
                : "Type 60 characters to earn a rank. Finish the last word to save your score.";
            ResultsText = "Switch to your Japanese keyboard before typing.";
            ElapsedTime = "Time  0:00";
            CPM = "0.0 CPM";
            cpm = 0;
            StartedTyping = false;
            QuitButtonText = "Back";
            ActionButtonText = "Start";
            ShowQuitButton = true;
            UserEntryIsEnabled = false;
            ElapsedTimeLabelTextColor = Colors.Gray;
            Microsoft.Maui.Controls.Application.Current.Resources.TryGetValue("PrimaryButtonStyle", out var primaryStyle);
            ActionButtonStyle = (Style)primaryStyle;

            Words = new List<WordEntry>(_wordService.Words);

            // Remove Katakana Words if it's practice mode and preference is set
            if (IsPracticeMode && Preferences.Get("NoKatakanaWords", false))
            {
                Words.RemoveAll(word => word.IsKatakana);
            }

            Words.Shuffle();
            _sessionManager = new SessionManager(Words, rankedCharacterLimit);

            if (_sessionManager.CurrentWord == null)
            {
                ResultsText = "No words match your current filters. Update Settings to continue.";
                UserEntryIsEnabled = false;
                _logger.LogWarning("No words available for mode {Mode} with current filters.", IsPracticeMode ? "Practice" : "Ranked");
            }
        }

        // Properties for binding
        private string _nextWord;
        public string NextWord
        {
            get => _nextWord;
            set
            {
                _nextWord = value;
                RaisePropertyChanged();
            }
        }

        private string _title;
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                RaisePropertyChanged();
            }
        }

        private string _currentWord;
        public string CurrentWord
        {
            get => _currentWord;
            set
            {
                _currentWord = value;
                RaisePropertyChanged();
            }
        }

        private string _currentSpelling;
        public string CurrentSpelling
        {
            get => _currentSpelling;
            set
            {
                _currentSpelling = value;
                RaisePropertyChanged();
            }
        }

        private bool _isKatakana;
        public bool IsKatakana
        {
            get => _sessionManager.CurrentWord?.IsKatakana ?? _isKatakana;
            set
            {
                _isKatakana = value;
                RaisePropertyChanged();
            }
        }

        private string _definition;
        public string Definition
        {
            get => _definition;
            set
            {
                _definition = value;
                RaisePropertyChanged();
            }
        }

        private string _resultsText = "Press Start to Begin!";
        public string ResultsText
        {
            get => _resultsText;
            set
            {
                _resultsText = value;
                RaisePropertyChanged();
            }
        }

        private string _elapsedTime;
        public string ElapsedTime
        {
            get => _elapsedTime;
            set
            {
                _elapsedTime = value;
                RaisePropertyChanged();
            }
        }

        private string _cpm;
        public string CPM
        {
            get => _cpm;
            set
            {
                _cpm = value;
                RaisePropertyChanged();
            }
        }

        private Color _elapsedTimeLabelTextColor;
        public Color ElapsedTimeLabelTextColor
        {
            get => _elapsedTimeLabelTextColor;
            set
            {
                _elapsedTimeLabelTextColor = value;
                RaisePropertyChanged();
            }
        }

        private bool _userEntryIsEnabled;
        public bool UserEntryIsEnabled
        {
            get => _userEntryIsEnabled;
            set
            {
                _userEntryIsEnabled = value;
                RaisePropertyChanged();
            }
        }

        private bool _showQuitButton;
        public bool ShowQuitButton
        {
            get => _showQuitButton;
            set
            {
                _showQuitButton = value;
                RaisePropertyChanged();
            }
        }

        private FormattedString _formattedText;
        public FormattedString FormattedText
        {
            get => _formattedText;
            set
            {
                _formattedText = value;
                RaisePropertyChanged();
            }
        }

        private string _actionButtonText;
        public string ActionButtonText
        {
            get => _actionButtonText;
            set
            {
                _actionButtonText = value;
                RaisePropertyChanged();
            }
        }

        private string _quitButtonText;
        public string QuitButtonText
        {
            get => _quitButtonText;
            set
            {
                _quitButtonText = value;
                RaisePropertyChanged();
            }
        }

        private Style _actionButtonStyle;
        public Style ActionButtonStyle
        {
            get => _actionButtonStyle;
            set
            {
                _actionButtonStyle = value;
                RaisePropertyChanged();
            }
        }


        private bool _isPracticeMode;
        public bool IsPracticeMode
        {
            get => _isPracticeMode;
            set
            {
                _isPracticeMode = value;
                RaisePropertyChanged();
            }
        }

        public int TotalPracticeWordsCompleted
        {
            get => totalPracticeWordsCompleted;
            set
            {
                if (totalPracticeWordsCompleted != value)
                {
                    totalPracticeWordsCompleted = value;
                    OnPropertyChanged(nameof(TotalPracticeWordsCompleted));

                    // Save the new value to Preferences
                    Preferences.Set(TotalPracticeWordsCompletedKey, totalPracticeWordsCompleted);
                }
            }
        }

        public int TotalRankedWordsCompleted
        {
            get => totalRankedWordsCompleted;
            set
            {
                if (totalRankedWordsCompleted != value)
                {
                    totalRankedWordsCompleted = value;
                    OnPropertyChanged(nameof(TotalRankedWordsCompleted));

                    // Save the new value to Preferences
                    Preferences.Set(TotalRankedWordsCompletedKey, totalRankedWordsCompleted);
                }
            }
        }        

        private string _correctCharacters;
        public string CorrectCharacters
        {
            get => _correctCharacters;
            set
            {
                _correctCharacters = value;
                OnCorrectCharactersChanged();
            }

        }

        private bool _startedTyping;
        public bool StartedTyping
        {
            get => _startedTyping;
            set
            {
                _startedTyping = value;
                RaisePropertyChanged();
                if (value)
                {
                    _stopwatch.Start();
                    ElapsedTimeLabelTextColor = Colors.Green;
                }
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void OnCorrectCharactersChanged()
        {
            // If session is not started or paused, just return
            if (!_sessionManager.IsStarted || _sessionManager.IsPaused)
            {
                return;
            }

            if (_sessionManager.CurrentWord == null || string.IsNullOrEmpty(CorrectCharacters))
            {
                return;
            }

            _sessionManager.RegisterTypedCharactersCount(CorrectCharacters.Length);
            if (CorrectCharacters.Length == _sessionManager.CurrentWord.Spelling.Length && _sessionManager.TryCompleteCurrentWord(CorrectCharacters))
            {
                TryPerformWordCompletionFeedback();

                // ... update stats, check for session end, etc.
                if (IsPracticeMode)
                {
                    TotalPracticeWordsCompleted++;
                }
                else
                {
                    TotalRankedWordsCompleted++;
                }

                LoadNextWord();                
            }
        }

        private void TryPerformWordCompletionFeedback()
        {
            try
            {
                HapticFeedback.Default.Perform(HapticFeedbackType.Click);
            }
            catch
            {
                // Ignore on platforms/devices where haptics are unavailable.
            }
        }

        private void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
