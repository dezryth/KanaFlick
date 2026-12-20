using KanaFlick.Library.Classes;
using System.ComponentModel;
using System.Windows.Input;

namespace KanaFlick.Library.Interfaces
{
    public interface IPracticeViewModel
    {
        Style ActionButtonStyle { get; set; }
        string ActionButtonText { get; set; }
        ICommand ActionCommand { get; }
        string CPM { get; set; }
        string CurrentSpelling { get; set; }
        string CurrentWord { get; set; }
        string Definition { get; set; }
        string ElapsedTime { get; set; }
        Color ElapsedTimeLabelTextColor { get; set; }
        FormattedString FormattedText { get; set; }
        bool IsPracticeMode { get; set; }
        string NextWord { get; set; }
        string QuitButtonText { get; set; }
        ICommand QuitCommand { get; }
        string ResultsText { get; set; }
        bool ShowQuitButton { get; set; }
        bool Started { get; }
        string Title { get; set; }
        int TotalPracticeWordsCompleted { get; set; }
        int TotalRankedWordsCompleted { get; set; }
        bool UserEntryIsEnabled { get; set; }
        string CorrectCharacters { get; set; }
        List<WordEntry> Words { get; }

        event Action HideActionButton;
        event PropertyChangedEventHandler PropertyChanged;
        event Action RequestFocus;
        event Action ExitSession;

        void Pause();
        void SetPracticeMode(bool isPracticeMode);
    }
}