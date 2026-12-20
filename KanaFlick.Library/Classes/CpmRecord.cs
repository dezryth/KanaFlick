namespace KanaFlick.Library.Classes
{
    public class CpmRecord
    {
        public double Cpm { get; set; }
        public DateTime Date { get; set; }

        public string Rank => RankGrade.ForSpeed(Cpm).Grade;
    }

    public sealed record RankGrade(string Grade, int MinimumCpm)
    {
        public static IReadOnlyList<RankGrade> All { get; } = Array.AsReadOnly<RankGrade>([
            new("S", 130), new("A+", 120), new("A", 110), new("B+", 100), new("B", 95),
            new("C+", 80), new("C", 60), new("D+", 40), new("D", 20), new("F", 0)
        ]);

        public double Fraction => (double)MinimumCpm / All[0].MinimumCpm;
        public static RankGrade ForSpeed(double cpm) => All.First(r => cpm >= r.MinimumCpm || r.MinimumCpm == 0);
    }
}
