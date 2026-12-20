namespace KanaFlick.Library.Classes;

public static class KanaHelper
{
    // The two syllabaries have parallel Unicode blocks, including small and voiced kana.
    public static char ConvertHiraganaToKatakana(char c) =>
        c is >= 'ぁ' and <= 'ゖ' ? (char)(c + ('ァ' - 'ぁ')) : c;

    public static string MatchScript(string input, string target)
    {
        var chars = input.ToCharArray();
        for (int i = 0; i < Math.Min(chars.Length, target.Length); i++)
        {
            // Mixed spellings such as コピーする keep their hiragana endings.
            if (target[i] is >= 'ァ' and <= 'ヺ' or 'ー')
                chars[i] = ConvertHiraganaToKatakana(chars[i]);
        }
        return new string(chars);
    }

    public static string CorrectPrefix(string input, string target)
    {
        int i = 0;
        while (i < input.Length && i < target.Length && input[i] == target[i]) i++;
        return input[..i];
    }

    // Keep the keyboard's last character editable while it awaits a modifier key.
    public static bool CharacterRequiresRendaku(char typed, char expected)
    {
        const string bases = "カキクケコサシスセソタチツテトハヒフヘホハヒフヘホバビブベボアイウエオヤユヨツウ";
        const string modified = "ガギグゲゴザジズゼゾダヂヅデドバビブベボパピプペポパピプペポァィゥェォャュョッヴ";
        typed = ConvertHiraganaToKatakana(typed);
        expected = ConvertHiraganaToKatakana(expected);
        for (int i = 0; i < bases.Length; i++)
            if (typed == bases[i] && expected == modified[i]) return true;
        return typed == 'ッ' && expected == 'ヅ';
    }
}
