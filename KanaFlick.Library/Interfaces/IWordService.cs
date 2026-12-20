using KanaFlick.Library.Classes;

namespace KanaFlick.Library.Interfaces
{
    public interface IWordService
    {
        List<WordEntry> Words { get; }
        Task LoadAllWordsAsync();
    }
}