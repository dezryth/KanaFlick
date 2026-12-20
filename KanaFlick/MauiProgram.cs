using KanaFlick.Controls;
using KanaFlick.Library.Interfaces;
using KanaFlick.Services;
using KanaFlick.Services.KanaFlick.Services;
using KanaFlick.ViewModel;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;
using Plugin.MauiMtAdmob;

namespace KanaFlick;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiMTAdmob()
            .ConfigureMauiHandlers(handlers =>
            {
                handlers.AddHandler(typeof(CustomEntry), typeof(CustomEntryHandler));
            })
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

#if ANDROID
        builder.ConfigureLifecycleEvents(events =>
        {
            events.AddAndroid(android => android
                //.OnBackPressed(activity =>
                //{
                //    var currentPage = GetCurrentPage();
                //    if (currentPage is PracticePage practicePage)
                //    {
                //        practicePage.OnBackPressed();
                //    }
                //    return true;
                //})
                .OnPause(activity =>
                {
                    var currentPage = GetCurrentPage();
                    if (currentPage is PracticePage practicePage)
                    {
                        practicePage.OnPause();
                    }
                }));
        });
#elif IOS
        builder.ConfigureLifecycleEvents(events =>
        {
            events.AddiOS(ios => ios
                .SceneDidEnterBackground(scene =>
                {
                    var currentPage = GetCurrentPage();
                    if (currentPage is PracticePage practicePage)
                    {
                        practicePage.OnPause();
                    }
                }));
        });
#endif

        // Register services
        ConfigureServices(builder.Services);

        CrossMauiMTAdmob.Current.IsEnabled = true;
        CrossMauiMTAdmob.Current.SkipConsent = true;
        CrossMauiMTAdmob.Current.UserPersonalizedAds = true;

        return builder.Build();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        // Register your services here
        services.AddSingleton<Library.Interfaces.IFileSystem, FileSystemService>();
        services.AddSingleton<IWordService, WordService>();
        services.AddSingleton<ICpmRecordService, CpmRecordService>();
        services.AddSingleton<IPreferencesService, PreferencesService>();

        // Register your pages here
        services.AddSingleton<MainPage>();
        services.AddSingleton<SettingsPage>();
        services.AddTransient<PracticePage>();

        // Register your ViewModels here
        services.AddSingleton<SettingsViewModel>();
        services.AddTransient<PracticeViewModel>();
    }

    static Page GetCurrentPage()
    {
        var currentPage = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (currentPage is null)
        {
            return new ContentPage();
        }

        while (true)
        {
            if (currentPage is Shell shell)
            {
                currentPage = shell.CurrentPage;
            }
            else if (currentPage is NavigationPage navigationPage)
            {
                currentPage = navigationPage.CurrentPage;
            }
            else if (currentPage is TabbedPage tabbedPage)
            {
                currentPage = tabbedPage.CurrentPage;
            }
            else if (currentPage is FlyoutPage flyoutPage)
            {
                currentPage = flyoutPage.Detail;
            }
            else
            {
                break;
            }
        }
        return currentPage;
    }

    static bool LogEvent(string eventName, string type = null)
    {
        System.Diagnostics.Debug.WriteLine($"Lifecycle event: {eventName}{(type == null ? string.Empty : $" ({type})")}");
        return true;
    }
}
