using KanaFlick.Library.Classes;
using Xunit;

namespace KanaFlick.Testing;

public class RankGradeTests
{
    [Theory]
    [InlineData(20, "F", "D")]
    [InlineData(40, "D", "D+")]
    [InlineData(60, "D+", "C")]
    [InlineData(80, "C", "C+")]
    [InlineData(95, "C+", "B")]
    [InlineData(100, "B", "B+")]
    [InlineData(110, "B+", "A")]
    [InlineData(120, "A", "A+")]
    [InlineData(130, "A+", "S")]
    public void RanksChangeAtExactThresholds(int minimum, string below, string grade)
    {
        Assert.Equal(below, new CpmRecord { Cpm = minimum - 0.001 }.Rank);
        Assert.Equal(grade, new CpmRecord { Cpm = minimum }.Rank);
        Assert.Equal(minimum, RankGrade.ForSpeed(minimum).MinimumCpm);
    }
}
