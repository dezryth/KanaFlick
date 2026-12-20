using Android.Text;
using Android.Text.Style;
using Android.Widget;
using KanaFlick.Controls;
using KanaFlick.Library.Classes;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace KanaFlick;

public class CustomEntryHandler : EntryHandler
{
    private bool _updating;

    protected override void ConnectHandler(MauiAppCompatEditText view)
    {
        base.ConnectHandler(view);
        view.TextChanged += OnTextChanged;
        view.Background = null;
        view.InputType = InputTypes.ClassText | InputTypes.TextFlagNoSuggestions;
    }

    protected override void DisconnectHandler(MauiAppCompatEditText view)
    {
        view.TextChanged -= OnTextChanged;
        base.DisconnectHandler(view);
    }

    private void OnTextChanged(object sender, Android.Text.TextChangedEventArgs e)
    {
        if (_updating || VirtualView is not CustomEntry entry || !entry.IsEnabled ||
            string.IsNullOrEmpty(entry.CurrentSpelling)) return;

        _updating = true;
        try
        {
            var target = entry.CurrentSpelling;
            var display = entry.ProcessInput(e.Text.ToString(), out var pendingModifier);
            if (pendingModifier) return;

            int cursor = PlatformView.SelectionStart;
            using var text = new SpannableString(display);
            int index = 0;
            foreach (var span in TextColorHelper.GetFormattedString(display, target, Application.Current.RequestedTheme).Spans)
            {
                text.SetSpan(new ForegroundColorSpan(span.TextColor.ToPlatform()), index, index + span.Text.Length, SpanTypes.ExclusiveExclusive);
                index += span.Text.Length;
            }
            PlatformView.SetText(text, TextView.BufferType.Spannable);
            PlatformView.SetSelection(Math.Clamp(cursor, 0, display.Length));
        }
        finally { _updating = false; }
    }
}
