using KanaFlick.Library.Classes;
using KanaFlick.Library.Interfaces;
using Newtonsoft.Json;
using System.Diagnostics;

namespace KanaFlick.Library.Mock
{
    public class MockWordService : IWordService
    {
        private int currentIndex;
        private readonly string fileName;
        private readonly KanaFlick.Library.Interfaces.IFileSystem fileSystem;

        public List<WordEntry> Words { get; set; }

        public MockWordService(KanaFlick.Library.Interfaces.IFileSystem fileSystem)
        {
            this.fileSystem = fileSystem;
            fileName = "words.json";
            currentIndex = 0;
            Words = new List<WordEntry>();
        }

        public async Task LoadAllWordsAsync()
        {
            try
            {
                // Load all words only once
                using (var stream = await fileSystem.OpenAppPackageFileAsync(fileName).ConfigureAwait(false))
                {
                    // Use a StreamReader for asynchronous reading
                    using (var streamReader = new StreamReader(stream))
                    {
                        using (var jsonReader = new JsonTextReader(streamReader))
                        {
                            var serializer = new JsonSerializer();
                            Words = serializer.Deserialize<List<WordEntry>>(jsonReader);
                        }
                    }
                }

                // Shuffle words
                Words.Shuffle();
            }
            catch (Exception ex)
            {
                // Handle any exceptions
                Debug.WriteLine($"Error loading words: {ex}");
            }
        }
    }
}