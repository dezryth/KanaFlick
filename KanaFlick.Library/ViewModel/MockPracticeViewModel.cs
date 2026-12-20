using KanaFlick.Library.Classes;
using KanaFlick.Library.Interfaces;
using System.ComponentModel;
using System.Windows.Input;


namespace KanaFlick.Library.ViewModel
{
    public class MockPracticeViewModel : IPracticeViewModel
    {
        private IWordService wordService;
        private ICpmRecordService cpmRecordService;
        private IDispatcher dispatcher;

        public MockPracticeViewModel(IWordService wordService, ICpmRecordService cpmRecordService, IDispatcher dispatcher)
        {
            this.wordService = wordService;
            this.cpmRecordService = cpmRecordService;
            this.dispatcher = dispatcher;
        }

        public event Action HideActionButton;
        public event PropertyChangedEventHandler PropertyChanged;
        public event Action RequestFocus;
        public event Action ExitSession;

        public Style ActionButtonStyle { get; set; } = new Style(typeof(Button));
        public string ActionButtonText { get; set; } = "Mock Start";
        public ICommand ActionCommand { get; } = new Command(() => { });
        public string CPM { get; set; } = "Mock CPM";
        public string CurrentSpelling { get; set; } = "Mock Spelling";
        public string CurrentWord { get; set; } = "Mock Word";
        public string Definition { get; set; } = "Mock Definition";
        public string ElapsedTime { get; set; } = "Mock Time";
        public Color ElapsedTimeLabelTextColor { get; set; } = Colors.Black;
        public FormattedString FormattedText { get; set; } = new FormattedString();
        public bool IsPracticeMode { get; set; } = true;
        public string NextWord { get; set; } = "Mock Next Word";
        public string QuitButtonText { get; set; } = "Mock Quit";
        public ICommand QuitCommand { get; } = new Command(() => { });
        public string ResultsText { get; set; } = "Mock Results";
        public bool ShowQuitButton { get; set; } = false;
        public bool Started { get; } = false;
        public string Title { get; set; } = "Mock Title";
        public int TotalPracticeWordsCompleted { get; set; } = 0;
        public int TotalRankedWordsCompleted { get; set; } = 0;
        public bool UserEntryIsEnabled { get; set; } = false;
        public string CorrectCharacters { get; set; } = "";
        public List<WordEntry> Words { get; } = new List<WordEntry>();

        public void LoadMoreWords() { }
        public void Pause() { }
        public void SetPracticeMode(bool isPracticeMode) { }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}