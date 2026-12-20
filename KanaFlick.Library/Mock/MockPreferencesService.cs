using KanaFlick.Library.Interfaces;

namespace KanaFlick.Library.Mock
{
    public class MockPreferencesService : IPreferencesService
    {
        private readonly Dictionary<string, string> _preferences = new();

        public string Get(string key, string defaultValue) => _preferences.ContainsKey(key) ? _preferences[key] : defaultValue;

        public void Set(string key, string value) => _preferences[key] = value;
    }
}
