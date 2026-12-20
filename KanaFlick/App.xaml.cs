using KanaFlick.Library.Interfaces;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
namespace KanaFlick;

public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<App> _logger;

    public App(IServiceProvider serviceProvider, ILogger<App> logger)
    {
        InitializeComponent();
        _serviceProvider = serviceProvider;
        _logger = logger;

        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

        // Run the task to load words on startup
        WordsLoaded = LoadWordsOnStartup();
        //// Set the main page
        //MainPage = new NavigationPage(ServiceProvider.GetRequiredService<MainPage>());
    }

    internal Task WordsLoaded { get; }

    protected override Window CreateWindow(IActivationState activationState)
    {
        return new Window(new AppShell());
    }

    private async Task LoadWordsOnStartup()
    {
        try
        {
            var wordService = _serviceProvider.GetRequiredService<IWordService>();
            await wordService.LoadAllWordsAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error loading words: {ex.Message}");
            _logger.LogError(ex, "Error loading words on startup.");
        }
    }

    private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            _logger.LogCritical(ex, "Unhandled exception. IsTerminating: {IsTerminating}", e.IsTerminating);
            return;
        }

        _logger.LogCritical("Unhandled non-exception error. IsTerminating: {IsTerminating}", e.IsTerminating);
    }

    private void OnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
    {
        _logger.LogError(e.Exception, "Unobserved task exception.");
        e.SetObserved();
    }
}
