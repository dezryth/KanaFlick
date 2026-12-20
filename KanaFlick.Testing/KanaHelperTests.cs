using KanaFlick.Library.Classes;
using Xunit;

namespace KanaFlick.Testing;

public class KanaHelperTests
{
    [Theory]
    [InlineData("えね", "エネルギー", "エネ", "エネ")]
    [InlineData("エネるぎー", "エネルギー", "エネルギー", "エネルギー")]
    [InlineData("こぴーする", "コピーする", "コピーする", "コピーする")]
    [InlineData("じぇっとき", "ジェットき", "ジェットき", "ジェットき")]
    [InlineData("ゔぁいおりん", "ヴァイオリン", "ヴァイオリン", "ヴァイオリン")]
    [InlineData("おばあ", "おばあさん", "おばあ", "おばあ")]
    [InlineData("たこ", "タクシー", "タコ", "タ")]
    [InlineData("", "タクシー", "", "")]
    public void DisplayAndScoringFollowTarget(string typed, string target, string display, string prefix)
    {
        var converted = KanaHelper.MatchScript(typed, target);
        Assert.Equal(display, converted);
        Assert.Equal(prefix, KanaHelper.CorrectPrefix(converted, target));
    }

    [Theory]
    [InlineData('き', 'ギ')]
    [InlineData('ひ', 'ピ')]
    [InlineData('つ', 'ッ')]
    [InlineData('よ', 'ョ')]
    [InlineData('う', 'ヴ')]
    public void LeavesBaseKanaEditable(char typed, char expected) =>
        Assert.True(KanaHelper.CharacterRequiresRendaku(typed, expected));
}
