using KanaFlick.ViewModel;

namespace KanaFlick;

public partial class PracticePage : ContentPage
{
    private readonly PracticeViewModel _viewModel;

    public PracticePage(PracticeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.RequestFocus += () => Dispatcher.Dispatch(() =>
        {
            if (_viewModel.UserEntryIsEnabled) UserInput.Focus();
        });
        _viewModel.HideActionButton += () => WordPrompt.IsVisible = StartButton.IsVisible = false;
        _viewModel.ExitSession += async () => await Navigation.PopAsync();
    }

    public void SetPracticeMode(bool practice) => _viewModel.SetPracticeMode(practice);
    public void OnPause() => _viewModel.Pause();

    protected override void OnDisappearing()
    {
        OnPause();
        base.OnDisappearing();
    }
}
