namespace KanaFlick.Services
{
    namespace KanaFlick.Services
    {
        public class FileSystemService : Library.Interfaces.IFileSystem
        {
            public async Task<Stream> OpenAppPackageFileAsync(string filename)
            {
                return await FileSystem.OpenAppPackageFileAsync(filename);
            }
        }
    }
}
