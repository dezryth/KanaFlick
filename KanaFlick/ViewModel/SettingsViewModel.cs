using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KanaFlick.ViewModel
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        private const string NoKatakanaWordsKey = "NoKatakanaWords";

        public SettingsViewModel()
        {
            // Load the initial value from preferences
            NoKatakanaWords = Preferences.Get(NoKatakanaWordsKey, false);
        }

        private bool _noKatakanaWords;
        public bool NoKatakanaWords
        {
            get => _noKatakanaWords;
            set
            {
                if (_noKatakanaWords != value)
                {
                    _noKatakanaWords = value;
                    OnPropertyChanged(nameof(NoKatakanaWords));
                    // Save the value to preferences
                    Preferences.Set(NoKatakanaWordsKey, value);
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
