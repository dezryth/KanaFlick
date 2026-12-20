using KanaFlick.Library.Classes;

namespace KanaFlick.Library.Interfaces
{
    public interface ICpmRecordService
    {
        Task<string> StoreCpmRecordAsync(double cpm);
        List<CpmRecord> GetCpmRecords();
    }
}