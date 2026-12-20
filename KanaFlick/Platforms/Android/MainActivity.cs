using Android.App;
using Android.Content.PM;
using Android.OS;
using KanaFlick.Constants;
using Plugin.MauiMtAdmob;

namespace KanaFlick;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        RequestedOrientation = ScreenOrientation.Portrait; // FORCE PORTRAIT MODE

        CrossMauiMTAdmob.Current.Init(this, MonetizationConstants.AndroidAdMobAppId);
        CrossMauiMTAdmob.Current.IsEnabled = true;
        CrossMauiMTAdmob.Current.SkipConsent = true;
        CrossMauiMTAdmob.Current.UserPersonalizedAds = true;
        CrossMauiMTAdmob.Current.InitialiseAndShowConsentForm();
    }

    protected override void OnResume()
    {
        base.OnResume();

        if (CrossMauiMTAdmob.Current.IsPluginInitialised)
        {
            CrossMauiMTAdmob.Current.OnResume();
        }
    }
}
