using KanaFlick.Library.Classes;
using KanaFlick.Library.Interfaces;
using Newtonsoft.Json;
using System.Diagnostics;

namespace KanaFlick.Services
{
    public class WordService : IWordService
    {
        private readonly string fileName;
        private readonly Library.Interfaces.IFileSystem fileSystem;

        public List<WordEntry> Words { get; set; }

        public WordService(Library.Interfaces.IFileSystem fileSystem)
        {
            this.fileSystem = fileSystem;
            fileName = "words.json";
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
            }
            catch (Exception ex)
            {
                // Handle any exceptions
                Debug.WriteLine($"Error loading words: {ex}");
            }
        }
    }
}