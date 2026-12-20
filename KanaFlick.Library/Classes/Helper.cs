using System.Collections.ObjectModel;

namespace KanaFlick.Library.Classes
{
    public static class Helper
    {
        public static string EncourageUser(double cpm)
        {
            var grade = RankGrade.ForSpeed(cpm).Grade;

            string message;

            switch (grade)
            {
                case "F":
                    message = "Don't give up! Keep practicing and you'll improve!";
                    break;
                case "D":
                    message = "You're getting there! Keep working hard!";
                    break;
                case "D+":
                    message = "Nice effort! You're making progress!";
                    break;
                case "C":
                    message = "Good job! Keep pushing forward!\n(You can type faster than me!)";
                    break;
                case "C+":
                    message = "Great work! You're doing well!";
                    break;
                case "B":
                    message = "Excellent! Keep up the great work!";
                    break;
                case "B+":
                    message = "Fantastic! You're almost at the top!";
                    break;
                case "A":
                    message = "Amazing! You're doing incredibly well!";
                    break;
                case "A+":
                    message = "Outstanding! You're a star!\n...You are human, right? 😉";
                    break;
                case "S":
                    message = "S rank! Your fingers are flying.";
                    break;
                default:
                    message = "Keep practicing!";
                    break;
            }

            return message;
        }

        public static bool IsAsciiLetter(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') ||
           (c >= 'Ａ' && c <= 'Ｚ') || (c >= 'ａ' && c <= 'ｚ');
        }

        public static void HalfWords(ObservableCollection<WordEntry> words)
        {
            // Calculate the midpoint
            int midIndex = words.Count / 2;

            // Remove the first half elements from the original collection
            for (int i = 0; i < midIndex; i++)
            {
                words.RemoveAt(0);
            }
        }
    }
}
