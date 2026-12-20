using KanaFlick.Library.Classes;
using KanaFlick.Library.Interfaces;
using Newtonsoft.Json;

namespace KanaFlick.Library.Mock
{
    public class MockCpmRecordService : ICpmRecordService
    {
        private const string CpmRecordsKey = "CpmRecords";
        private readonly IPreferencesService _preferencesService;

        public MockCpmRecordService(IPreferencesService preferencesService)
        {
            _preferencesService = preferencesService;
        }
        public async Task<string> StoreCpmRecordAsync(double cpm)
        {
            string newRecordText = "Keep Trying!\n";

            // Retrieve existing records asynchronously
            var json = await Task.Run(() => _preferencesService.Get(CpmRecordsKey, string.Empty));
            List<CpmRecord>? currentRecords = string.IsNullOrEmpty(json) ? new List<CpmRecord>() : JsonConvert.DeserializeObject<List<CpmRecord>>(json);

            // Determine the highest record
            if (currentRecords != null)
            {
                CpmRecord? highestRecord = currentRecords.OrderByDescending(r => r.Cpm).FirstOrDefault();

                // Check if the new cpm is higher than the highest cpm
                if (highestRecord == null || highestRecord.Cpm < cpm)
                {
                    newRecordText = "New Top Record!!!\n";
                }
                else if (currentRecords.Count < 3 || currentRecords.Any(r => r.Cpm < cpm))
                {
                    newRecordText = "You made the board!\n";
                }

                // Add new record
                currentRecords.Add(new CpmRecord { Cpm = cpm, Date = DateTime.Now });

                // Keep only top 3 records
                var topRecords = currentRecords.OrderByDescending(r => r.Cpm).Take(3).ToList();

                // Store updated records asynchronously
                var updatedJson = JsonConvert.SerializeObject(topRecords);
                await Task.Run(() => _preferencesService.Set(CpmRecordsKey, updatedJson));
            }

            return newRecordText;
        }

        public List<CpmRecord> GetCpmRecords()
        {
            var json = _preferencesService.Get(CpmRecordsKey, string.Empty);
            return string.IsNullOrEmpty(json) ? new List<CpmRecord>() : JsonConvert.DeserializeObject<List<CpmRecord>>(json);
        }
    }
}
