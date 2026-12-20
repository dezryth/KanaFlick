using KanaFlick.Library.Classes;
using KanaFlick.Library.Services;

namespace KanaFlick;

public partial class RanksPage : ContentPage
{
    public RanksPage(double? best)
    {
        InitializeComponent();
        Best.Text = best is double speed
            ? $"Your best: {RankGrade.ForSpeed(speed).Grade} at {speed:F1} CPM"
            : "Finish a ranked session to set your first personal best.";
        SpeedSlider.ValueChanged += (_, e) => ShowExample(e.NewValue);
        ShowExample(SpeedSlider.Value);
    }

    private void ShowExample(double value)
    {
        // Moving right cuts seconds off the slowest (200-second) example.
        var seconds = 200 - (int)Math.Round(value);
        var speed = CpmCalculator.Calculate(60, seconds);
        var rank = RankGrade.ForSpeed(speed);
        var next = RankGrade.All.LastOrDefault(r => r.MinimumCpm > speed);
        ExampleTime.Text = $"60 kana in {seconds} seconds";
        ExampleSpeed.Text = $"{speed:F1} CPM";
        ExampleGrade.Text = rank.Grade;
        ExampleHint.Text = next == null ? "S rank! You’ve reached the top." :
            $"Try {3600 / next.MinimumCpm} seconds or less for {next.Grade}.";
    }
}
