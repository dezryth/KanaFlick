using KanaFlick.Library.Classes;
using KanaFlick.Library.Services;
using System.Collections.Generic;
using Xunit;

public class PracticeViewModelTests
{
    [Fact]
    public void LoadNextWord_WhenWordsExhausted_ShouldEndSession()
    {
        // Arrange: a session with a single word
        var words = new List<WordEntry>
        {
            new WordEntry { Word = "test", Spelling = "てすと", Definition = "test definition" }
        };
        var session = new SessionManager(words);

        // Act: start the session and complete the only word
        session.StartSession();
        var completed = session.TryCompleteCurrentWord("てすと");

        // Assert: no words remain and the session is complete
        Assert.True(completed);
        Assert.Null(session.CurrentWord);
        Assert.True(session.IsSessionComplete);
        Assert.Equal(1, session.WordsCompleted);
    }
}
