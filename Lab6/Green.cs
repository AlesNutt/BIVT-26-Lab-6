using System;
using System.Collections.Generic;

namespace Lab6
{
    public class Green
    {
        #region place for your methods (2+)

        // Splits text into words. A word consists only of letters, hyphens and apostrophes.
        // A token that contains digits (for example "1600s", "16th", "-123") is not a word.
        public string[] GetWords(string text)
        {
            if (text == null)
                return null;

            List<string> words = new List<string>();
            int start = -1;

            for (int i = 0; i <= text.Length; i++)
            {
                bool inToken = i < text.Length &&
                               (char.IsLetterOrDigit(text[i]) || text[i] == '-' || text[i] == '\'');

                if (inToken)
                {
                    if (start == -1)
                        start = i;
                }
                else if (start != -1)
                {
                    string token = text.Substring(start, i - start);
                    bool onlyWordChars = true;
                    bool hasLetter = false;

                    foreach (char c in token)
                    {
                        if (char.IsLetter(c))
                            hasLetter = true;
                        else if (c != '-' && c != '\'')
                            onlyWordChars = false;
                    }

                    if (onlyWordChars && hasLetter)
                        words.Add(token);

                    start = -1;
                }
            }

            return words.ToArray();
        }

        // Alphabetical key of a character; Ё is placed between Е and Ж
        private static int LetterKey(char c)
        {
            c = char.ToLowerInvariant(c);
            if (c == 'ё')
                return 'е' * 2 + 1;
            return c * 2;
        }

        // Own comparison of two strings without library compare/sort methods.
        // Returns -1, 0 or 1. If one string is a prefix of the other, the shorter goes first.
        public int CompareStrings(string str1, string str2)
        {
            if (str1 == null && str2 == null) return 0;
            if (str1 == null) return -1;
            if (str2 == null) return 1;

            int length = str1.Length < str2.Length ? str1.Length : str2.Length;

            for (int i = 0; i < length; i++)
            {
                int k1 = LetterKey(str1[i]);
                int k2 = LetterKey(str2[i]);

                if (k1 < k2) return -1;
                if (k1 > k2) return 1;
            }

            if (str1.Length < str2.Length) return -1;
            if (str1.Length > str2.Length) return 1;
            return 0;
        }

        #endregion

        public (char, double)[] Task1(string text)
        {
            (char, double)[] answer = null;

            // code here

            if (text == null)
                return null;

            string alphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";

            int[] counts = new int[alphabet.Length];
            int total = 0;

            foreach (char c in text)
            {
                if (char.IsLetter(c))
                    total++;

                char letter = char.ToLowerInvariant(c);
                int index = alphabet.IndexOf(letter);

                if (index >= 0)
                    counts[index]++;
            }

            if (total == 0)
                return new (char, double)[0];

            List<(char, double)> result = new List<(char, double)>();

            for (int i = 0; i < alphabet.Length; i++)
            {
                if (counts[i] > 0)
                {
                    result.Add((alphabet[i], (double)counts[i] / total));
                }
            }

            answer = result.ToArray();

            // end

            return answer;
        }

        public char[] Task2(string text)
        {
            char[] answer = null;

            // code here

            if (text == null)
                return null;

            string[] words = GetWords(text);

            if (words == null)
                return null;

            if (words.Length == 0)
                return new char[0];

            Dictionary<char, int> counts = new Dictionary<char, int>();

            foreach (string word in words)
            {
                char letter = char.ToLowerInvariant(word[0]);

                if (counts.ContainsKey(letter))
                    counts[letter]++;
                else
                    counts[letter] = 1;
            }

            List<char> result = new List<char>(counts.Keys);

            result.Sort((a, b) =>
            {
                int comparison = counts[b].CompareTo(counts[a]);

                if (comparison != 0)
                    return comparison;

                return CompareStrings(a.ToString(), b.ToString());
            });

            answer = result.ToArray();

            // end

            return answer;
        }

        public string[] Task3(string text, string sequence)
        {
            string[] answer = null;

            // code here

            if (text == null || sequence == null)
                return null;

            if (sequence.Length == 0)
                return new string[0];

            string[] words = GetWords(text);

            if (words == null)
                return null;

            List<string> result = new List<string>();

            foreach (string word in words)
            {
                // Contains is case-sensitive, as the task requires
                if (word.Contains(sequence) && !result.Contains(word))
                    result.Add(word);   // skip duplicates, keep order of first appearance
            }

            answer = result.ToArray();

            // end

            return answer;
        }

        public string[] Task4(string surnames)
        {
            string[] answer = null;

            // code here

            if (surnames == null)
                return null;

            if (string.IsNullOrWhiteSpace(surnames))
                return new string[0];

            // Split by commas and remove spaces around each surname
            string[] names = surnames.Split(',');
            List<string> result = new List<string>();

            foreach (string name in names)
            {
                string surname = name.Trim();

                if (surname.Length == 0)   // an empty surname is invalid input
                    return null;

                result.Add(surname);
            }

            // Bubble sort: compare neighbours and swap if they are in the wrong order
            for (int i = 0; i < result.Count - 1; i++)
            {
                for (int j = 0; j < result.Count - i - 1; j++)
                {
                    // "> 0" keeps equal surnames in their original order (stable sort)
                    if (CompareStrings(result[j], result[j + 1]) > 0)
                    {
                        string temp = result[j];
                        result[j] = result[j + 1];
                        result[j + 1] = temp;
                    }
                }
            }

            answer = result.ToArray();

            // end

            return answer;
        }
               public (int, double) Task5(char[][] symbols, out string[][] sentences)
        {
            (int, double) answer = (0, 0d);
            sentences = null;

            // code here

            if (symbols == null || symbols.Length == 0)
                return answer;

            sentences = new string[symbols.Length][];
            int max = 0;
            int total = 0;

            for (int i = 0; i < symbols.Length; i++)
            {
                List<string> list = new List<string>();
                string current = "";

                if (symbols[i] != null)
                {
                    for (int j = 0; j < symbols[i].Length; j++)
                    {
                        char c = symbols[i][j];

                        bool isEnd = c == '.' || c == '!' || c == '?';

                        // Replace decimal point between digits (e.g., "1.6" -> "1,6") and don't split the sentence
                        if (c == '.' && j > 0 && j + 1 < symbols[i].Length &&
                            char.IsDigit(symbols[i][j - 1]) && char.IsDigit(symbols[i][j + 1]))
                        {
                            isEnd = false;
                            current += ',';
                        }
                        else
                        {
                            current += c;
                        }

                        // "?!" or "..." count as one sentence ending
                        bool nextIsEnd = false;
                        if (j + 1 < symbols[i].Length)
                        {
                            char n = symbols[i][j + 1];
                            nextIsEnd = n == '.' || n == '!' || n == '?';
                        }

                        if (isEnd && !nextIsEnd)
                        {
                            // Attach closing quote if it immediately follows '.', '!', '?'
                            if (j + 1 < symbols[i].Length && (symbols[i][j + 1] == '"' || symbols[i][j + 1] == '»'))
                            {
                                j++;
                                current += symbols[i][j];
                            }

                            string sentence = current.Trim();
                            if (sentence.Length > 0)
                                list.Add(sentence);
                            current = "";
                        }
                    }
                }

                sentences[i] = list.ToArray();
                total += list.Count;
                if (list.Count > max)
                    max = list.Count;
            }

            answer = (max, (double)total / symbols.Length);

            // end

            return answer;
        }
    }
}

