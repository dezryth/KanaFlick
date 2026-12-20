namespace KanaFlick.Controls
{
    public class CustomEntry : Entry
    {
        public static readonly BindableProperty CurrentSpellingProperty =
            BindableProperty.Create(nameof(CurrentSpelling), typeof(string), typeof(CustomEntry), default(string));

        public static readonly BindableProperty CorrectCharactersProperty =
            BindableProperty.Create(nameof(CorrectCharacters), typeof(string), typeof(CustomEntry), default(string));

        internal string ProcessInput(string input, out bool pendingModifier)
        {
            var target = CurrentSpelling;
            var converted = KanaFlick.Library.Classes.KanaHelper.MatchScript(input, target);
            pendingModifier = input.Length > 0 && input.Length <= target.Length &&
                KanaFlick.Library.Classes.KanaHelper.CharacterRequiresRendaku(input[^1], target[input.Length - 1]);

            if (input.Length > 0) StartedTyping = true;
            var prefix = KanaFlick.Library.Classes.KanaHelper.CorrectPrefix(converted, target);
            // Publishing the full spelling advances the session synchronously.
            CorrectCharacters = prefix;
            if (prefix == target)
            {
                CorrectCharacters = string.Empty;
                return string.Empty;
            }
            return converted;
        }

        public static readonly BindableProperty StartedTypingProperty =
            BindableProperty.Create(nameof(StartedTyping), typeof(bool), typeof(CustomEntry), default(bool));



        public string CurrentSpelling
        {
            get => (string)GetValue(CurrentSpellingProperty);
            set => SetValue(CurrentSpellingProperty, value);
        }

        public string CorrectCharacters
        {
            get => (string)GetValue(CorrectCharactersProperty);
            set => SetValue(CorrectCharactersProperty, value);
        }


        public bool StartedTyping
        {
            get => (bool)GetValue(StartedTypingProperty);
            set => SetValue(StartedTypingProperty, value);
        }

    }
}
