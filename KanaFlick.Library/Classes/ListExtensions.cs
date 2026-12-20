namespace KanaFlick.Library.Classes
{
    public static class ListExtensions
    {
        private static ThreadLocal<Random> rng = new ThreadLocal<Random>(() => new Random());

        public static void Shuffle<T>(this IList<T> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Value!.Next(n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }
    }
}