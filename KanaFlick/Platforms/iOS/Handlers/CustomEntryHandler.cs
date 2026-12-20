using Foundation;
using KanaFlick.Controls;
using KanaFlick.Library.Classes;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using UIKit;

namespace KanaFlick;

public class CustomEntryHandler : EntryHandler
{
    private bool _updating;

    protected override void ConnectHandler(MauiTextField view)
    {
        base.ConnectHandler(view);
        view.EditingChanged += OnTextChanged;
        view.BorderStyle = UITextBorderStyle.None;
    }

    protected override void DisconnectHandler(MauiTextField view)
    {
        view.EditingChanged -= OnTextChanged;
        base.DisconnectHandler(view);
    }

    private void OnTextChanged(object sender, EventArgs e)
    {
        if (_updating || VirtualView is not CustomEntry entry || !entry.IsEnabled ||
            string.IsNullOrEmpty(entry.CurrentSpelling)) return;

        _updating = true;
        try
        {
            var field = PlatformView;
            var target = entry.CurrentSpelling;
            var input = field.Text ?? string.Empty;
            var display = entry.ProcessInput(input, out var pendingModifier);
            // The kana keyboard marks ordinary hiragana too. Only defer formatting
            // while the last kana still needs a voicing or small-kana modifier.
            if (pendingModifier) return;
            var selection = field.SelectedTextRange;
            int cursor = selection == null ? display.Length : Math.Clamp(
                (int)field.GetOffsetFromPosition(field.BeginningOfDocument, selection.Start), 0, display.Length);
            using var text = new NSMutableAttributedString(display, font: field.Font);
            int index = 0;
            foreach (var span in TextColorHelper.GetFormattedString(display, target, Application.Current.RequestedTheme).Spans)
            {
                text.AddAttribute(UIStringAttributeKey.ForegroundColor, span.TextColor.ToPlatform(), new NSRange(index, span.Text.Length));
                index += span.Text.Length;
            }
            field.AttributedText = text;
            var position = field.GetPosition(field.BeginningOfDocument, cursor);
            if (position != null) field.SelectedTextRange = field.GetTextRange(position, position);
        }
        finally { _updating = false; }
    }
}
