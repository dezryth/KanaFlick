namespace KanaFlick.Library.Interfaces
{
    public interface IFileSystem
    {
        Task<Stream> OpenAppPackageFileAsync(string filename);
    }
}
