namespace KanaFlick.Library.Classes
{
    public static class TextColorHelper
    {
        public static FormattedString GetFormattedString(string userInput, string correctSpelling, AppTheme theme)
        {
            var dark = theme == AppTheme.Dark;
            var correct = Color.FromArgb(dark ? "#65E6AC" : "#007047");
            var incorrect = Color.FromArgb(dark ? "#FF938E" : "#C12735");
            var formattedString = new FormattedString();
            for (int i = 0; i < userInput.Length; i++)
            {
                var typedCharacter = userInput[i];

                var mistypedCharacter = i >= correctSpelling.Length || typedCharacter != correctSpelling[i];
                var span = new Span
                {
                    Text = typedCharacter.ToString(),
                    TextColor = mistypedCharacter ? incorrect : correct,
                    BackgroundColor = Colors.Transparent
                };

                formattedString.Spans.Add(span);
            }

            return formattedString;
        }
    }
}
