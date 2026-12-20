using KanaFlick.Constants;
using KanaFlick.Library.Interfaces;
using Microsoft.Extensions.Logging;
using Plugin.MauiMtAdmob;
using Plugin.MauiMtAdmob.Extra;

namespace KanaFlick;

public partial class MainPage : ContentPage
{
    private readonly ICpmRecordService _records;
    private readonly IServiceProvider _services;
    private readonly ILogger<MainPage> _logger;
    private bool _navigating;

    public MainPage(ICpmRecordService records, IServiceProvider services, ILogger<MainPage> logger)
    {
        InitializeComponent();
        _records = records;
        _services = services;
        _logger = logger;
        CrossMauiMTAdmob.Current.OnMobileAdsInitialized += (_, _) => Dispatcher.Dispatch(LoadBanner);
    }

    private bool AdsRemoved => Preferences.Get(MonetizationConstants.RemoveAdsPreferenceKey, false);

    protected override void OnAppearing()
    {
        base.OnAppearing();
        BindableLayout.SetItemsSource(TopRecordsSection, _records.GetCpmRecords());
        MainBannerAd.IsVisible = !AdsRemoved;
        if (AdsRemoved) return;

        MainBannerAd.AdsId = DeviceInfo.Platform == DevicePlatform.iOS
            ? MonetizationConstants.IosBannerAdUnitId : MonetizationConstants.AndroidBannerAdUnitId;
        var ads = CrossMauiMTAdmob.Current;
        ads.BannerAdsId = MainBannerAd.AdsId;
        if (ads.IsPluginInitialised) LoadBanner();
        else ads.InitialiseAndShowConsentForm();
    }

    private void LoadBanner()
    {
        if (!AdsRemoved) MainBannerAd.LoadAd(CollapsibleBannerMode.None);
    }

    private void OnMainBannerAdsLoaded(object sender, EventArgs e) => MainBannerAd.IsVisible = !AdsRemoved;

    private void OnMainBannerAdsFailedToLoad(object sender, MTEventArgs e)
    {
        MainBannerAd.IsVisible = false;
        _logger.LogWarning("Banner failed to load: {Message}", e.ErrorMessage);
    }

    private async void OnPracticeClicked(object sender, EventArgs e) => await OpenSessionAsync(true);
    private async void OnRankedClicked(object sender, EventArgs e) => await OpenSessionAsync(false);

    private async Task OpenSessionAsync(bool practice)
    {
        if (_navigating) return;
        _navigating = true;
        try
        {
            if (Application.Current is App app) await app.WordsLoaded;
            var page = _services.GetRequiredService<PracticePage>();
            page.SetPracticeMode(practice);
            await Navigation.PushAsync(page);
        }
        finally { _navigating = false; }
    }

    private async void OnHelpClicked(object sender, EventArgs e)
    {
#if ANDROID
        const string instructions = "In Gboard, go to Languages → Add keyboard → Japanese. Choose 12 keys and tap Done.\n\nUnder Languages, tap Japanese and turn on Flick only. Use the globe key to switch languages.";
        if (!await DisplayAlertAsync("Japanese keyboard", instructions, "Keyboard settings", "Close")) return;
        var context = Android.App.Application.Context;
        bool TryOpen(Android.Content.Intent intent)
        {
            try
            {
                intent.AddFlags(Android.Content.ActivityFlags.NewTask);
                context.StartActivity(intent);
                return true;
            }
            catch (Exception ex) when (ex is Android.Content.ActivityNotFoundException or Java.Lang.SecurityException)
            {
                _logger.LogWarning(ex, "Keyboard settings unavailable");
                return false;
            }
        }
        // Ask the installed keyboard for its settings activity rather than hard-coding a class name.
        var manager = context.GetSystemService(Android.Content.Context.InputMethodService) as Android.Views.InputMethods.InputMethodManager;
        var gboard = manager?.EnabledInputMethodList?.FirstOrDefault(ime => ime.PackageName == "com.google.android.inputmethod.latin");
        if (!string.IsNullOrEmpty(gboard?.SettingsActivity) &&
            TryOpen(new Android.Content.Intent(Android.Content.Intent.ActionMain).SetClassName(gboard.PackageName, gboard.SettingsActivity))) return;
        if (!TryOpen(new Android.Content.Intent(Android.Provider.Settings.ActionInputMethodSettings)))
            await DisplayAlertAsync("Open Settings manually", "Go to System → Keyboard → On-screen keyboard.\n\n" + instructions, "OK");
#elif IOS
        if (await DisplayAlertAsync("Japanese keyboard", "From the main Settings screen, go to General → Keyboard → Keyboards → Add New Keyboard. Choose Japanese → Kana, then tap Done.\n\nTurn on Flick Only under General → Keyboard. Hold the globe key while typing to switch to Japanese.\n\nIf Settings opens on Kana Flick, go back to the main Settings screen first.", "Open Settings", "Close"))
            AppInfo.Current.ShowSettingsUI();
#endif
    }

    private async void OnRanksClicked(object sender, EventArgs e)
    {
        if (_navigating) return;
        _navigating = true;
        try { await Navigation.PushAsync(new RanksPage(_records.GetCpmRecords().Max(r => (double?)r.Cpm))); }
        finally { _navigating = false; }
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        if (_navigating) return;
        _navigating = true;
        try { await Navigation.PushAsync(_services.GetRequiredService<SettingsPage>()); }
        finally { _navigating = false; }
    }
}
