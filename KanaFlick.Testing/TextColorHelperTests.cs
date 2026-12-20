using KanaFlick.Library.Classes;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Graphics;
using Xunit;

namespace KanaFlick.Testing;

public class TextColorHelperTests
{
    [Theory]
    [InlineData(AppTheme.Light, "#007047", "#C12735")]
    [InlineData(AppTheme.Dark, "#65E6AC", "#FF938E")]
    public void ColorsEachPositionIndependently(AppTheme theme, string green, string red)
    {
        var spans = TextColorHelper.GetFormattedString("たかしあ", "たのし", theme).Spans;
        Assert.Equal(Color.FromArgb(green), spans[0].TextColor);
        Assert.Equal(Color.FromArgb(red), spans[1].TextColor);
        Assert.Equal(Color.FromArgb(green), spans[2].TextColor);
        Assert.Equal(Color.FromArgb(red), spans[3].TextColor);
    }

    [Fact]
    public void ConvertedKatakanaUsesTheSameFeedback()
    {
        var display = KanaHelper.MatchScript("かま", "カメラ");
        var spans = TextColorHelper.GetFormattedString(display, "カメラ", AppTheme.Light).Spans;
        Assert.Equal(Color.FromArgb("#007047"), spans[0].TextColor);
        Assert.Equal(Color.FromArgb("#C12735"), spans[1].TextColor);
    }
}
