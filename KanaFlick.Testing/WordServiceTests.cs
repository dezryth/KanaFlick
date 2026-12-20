using KanaFlick.Library.Interfaces;
using KanaFlick.Library.Mock;
using Moq;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace KanaFlick.Testing
{
    public class WordServiceTests
    {
        private readonly Mock<IFileSystem> mockFileSystem;
        private readonly MockWordService wordService;

        public WordServiceTests()
        {
            mockFileSystem = new Mock<IFileSystem>();
            wordService = new MockWordService(mockFileSystem.Object);
        }

        [Fact]
        public async Task LoadAllWordsAsync_ShouldLoadWords()
        {
            // Arrange
            var json = "[{\"Word\":\"test\",\"Spelling\":\"てすと\",\"Definition\":\"test definition\"}]";
            var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));

            mockFileSystem.Setup(fs => fs.OpenAppPackageFileAsync(It.IsAny<string>()))
                          .ReturnsAsync(stream);

            // Act
            await wordService.LoadAllWordsAsync();

            // Assert
            Assert.Single(wordService.Words);
            Assert.Equal("test", wordService.Words[0].Word);
        }

        [Fact]
        public async Task LoadAllWordsAsync_ShouldHandleFileNotFound()
        {
            // Arrange
            mockFileSystem.Setup(fs => fs.OpenAppPackageFileAsync(It.IsAny<string>()))
                          .Throws<FileNotFoundException>();

            // Act
            await wordService.LoadAllWordsAsync();

            // Assert
            Assert.Empty(wordService.Words);
        }
    }
}