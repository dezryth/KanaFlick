namespace KanaFlick;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(PracticePage), typeof(PracticePage));
#if ANDROID
        Loaded += (_, _) =>
        {
            Application.Current.RequestedThemeChanged += OnThemeChanged;
            UpdateStatusBar();
        };
        Unloaded += (_, _) => Application.Current.RequestedThemeChanged -= OnThemeChanged;
        Navigated += (_, _) => UpdateStatusBar();
#endif
    }

#if ANDROID
    private void OnThemeChanged(object sender, AppThemeChangedEventArgs args) => UpdateStatusBar();

    private void UpdateStatusBar()
    {
        // Android 15+ draws the page behind the status bar when the navy toolbar is hidden.
        if (!OperatingSystem.IsAndroidVersionAtLeast(35) || CurrentPage is not { } page ||
            Platform.CurrentActivity?.Window is not { } window) return;

        var controller = AndroidX.Core.View.WindowCompat.GetInsetsController(window, window.DecorView);
        controller.AppearanceLightStatusBars = !GetNavBarIsVisible(page) && Application.Current.RequestedTheme == AppTheme.Light;
    }
#endif
}
