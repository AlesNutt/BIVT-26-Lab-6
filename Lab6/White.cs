using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class White
    {
        #region  place for your methods (2+)

        private const string WordPattern = @"\b\p{L}+(?:[-'`’]\p{L}+)*\b";
        private const string VowelLetters = "аеёиоуыэюяaeiouy";

        public string[] GetWords(string text)
        {
            return Regex.Matches(text, WordPattern)
                .Select(match => match.Value)
                .ToArray();
        }

        public int ConvertCharToInt(char digit)
        {
            if (digit < '0' || digit > '9')
                return 0;

            return digit - '0';
        }

        private static string NormalizeDecimals(string text)
        {
            // В исходном тексте разделитель дробной части зависит от языка системы.
            return Regex.Replace(text, @"(?<![\w.])(\d+)\.(\d+)(?!\w|\.\d)", "$1,$2");
        }

        #endregion

        public double Task1(string text)
        {
            text = NormalizeDecimals(text);
            int sentences = Regex.Matches(text, @"[.!?]+").Count;
            if (sentences == 0)
                return 0;

            int words = GetWords(text).Length;
            int punctuation = text.Count(c => char.IsPunctuation(c)
                && c != '-' && c != '\'' && c != '’');

            return (double)(words + punctuation) / sentences;
        }

        public int Task2(string text, int vowels)
        {
            int answer = 0;
            foreach (string word in GetWords(text))
            {
                int count = word.ToLowerInvariant().Count(c => VowelLetters.Contains(c));
                if (Math.Max(1, count) == vowels)
                    answer++;
            }

            return answer;
        }

        public string Task3(string text, string[,] table)
        {
            if (string.IsNullOrWhiteSpace(text) || table.GetLength(0) == 0 || table.GetLength(1) != 2)
                return null!;

            // Подставляем коды за один проход, чтобы не шифровать их повторно.
            return Regex.Replace(NormalizeDecimals(text), WordPattern, match =>
            {
                for (int i = 0; i < table.GetLength(0); i++)
                {
                    if (match.Value == table[i, 0])
                        return table[i, 1];
                }

                return match.Value;
            }).TrimEnd();
        }

        public int Task4(string text)
        {
            int answer = 0;
            foreach (char c in text)
                answer += ConvertCharToInt(c);

            return answer;
        }

        public int Task5(char[][] symbols, out char[][] letters)
        {
            if (symbols.Length == 0)
            {
                letters = null!;
                return 0;
            }

            int answer = 0;
            letters = new char[symbols.Length][];
            for (int i = 0; i < symbols.Length; i++)
            {
                letters[i] = symbols[i].Where(char.IsLetter).Distinct().ToArray();
                answer = Math.Max(answer, letters[i].Length);
            }

            return answer;
        }
    }
}
