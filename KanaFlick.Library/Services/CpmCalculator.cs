namespace KanaFlick.Library.Services
{
    public static class CpmCalculator
    {
        public static double Calculate(int totalCharactersTyped, double elapsedSeconds)
        {
            return elapsedSeconds > 0 ? (totalCharactersTyped / elapsedSeconds) * 60 : 0;
        }
    }
}