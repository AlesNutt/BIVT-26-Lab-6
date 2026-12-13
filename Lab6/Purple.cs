using System;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)
        public static string Reverse(string text, int start, int end)
        {
            char[] chars = text.ToCharArray();
            while (start > end)
            {
                char temp = chars[start];
                chars[start] = chars[end];
                chars[end] = temp;
                start++;
                end--;
            }
            return new string(chars);
        }
        public static string AddSpaces(string input, int lineSize)
        {
            string[] words = input.Split(' ');

            if (words.Length == 1)
                return input;

            int i = 0;

            while (input.Length < lineSize)
            {
                words[i] += " ";
                i = (i + 1) % (words.Length - 1);
                input = string.Join(" ", words);
            }

            return input;
        }
        static char[] GetUnmatchedCodes(string text, int n)
        {
            char[] codes = new char[n];
            int k = 0;

            for (int i = 32; i <= 126 && k < n; i++)
            {
                if (!text.Contains((char)i))
                {
                    codes[k] = (char)i;
                    k++;
                }
            }

            Array.Resize(ref codes, k);
            return codes;
        }
        static string[] GetWords(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (!char.IsLetter(text[i]))
                    text = text.Replace(text[i], ' ');
            }

            return text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        }
        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here
            int i = 0;

            while (i < text.Length)
            {
                if (!char.IsLetter(text[i]))
                {
                    i++;
                    continue;
                }

                int start = i;

                while (i < text.Length && char.IsLetter(text[i]))
                    i++;

                text = Reverse(text, start, i - 1);
            }
            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            string[] words = text.Split(' ');
            string[] lines = new string[words.Length];

            string line = words[0];
            int k = 0;

            for (int i = 1; i < words.Length; i++)
            {
                if (line.Length + words[i].Length + 1 <= lineSize)
                {
                    line += " " + words[i];
                }
                else
                {
                    lines[k] = AddSpaces(line, lineSize);
                    k++;
                    line = words[i];
                }
            }

            lines[k] = AddSpaces(line, lineSize);
            k++;

            string[] result = new string[k];

            for (int i = 0; i < k; i++)
            {
                result[i] = lines[i];
            }
            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            char[] codes = GetUnmatchedCodes(text, n);
            table = new (string, char)[codes.Length];

            string original = text;
            int k = 0;

            for (int i = 0; i < codes.Length; i++)
            {
                string best = "";
                int max = 0;

                for (int j = 0; j < original.Length - 1; j++)
                {
                    string pair = original.Substring(j, 2);

                    if (!char.IsLetter(pair[0]) ||
                        !char.IsLetter(pair[1]))
                        continue;

                    int count = 0;

                    for (int p = 0; p < original.Length - 1; p++)
                    {
                        if (original.Substring(p, 2) == pair)
                            count++;
                    }

                    if (count > max)
                    {
                        max = count;
                        best = pair;
                    }
                }

                if (best == "")
                    break;

                table[k] = (best, codes[i]);
                k++;

                text = text.Replace(best, codes[i].ToString());
                original = original.Replace(best, "  ");
            }

            Array.Resize(ref table, k);
            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            string[] words = GetWords(text);
            string vowels = "аеёиоуыэюя";
            int[] counts = new int[text.Length + 1];
            int max = 0;

            for (int i = 0; i < words.Length; i++)
            {
                int count = 0;
                string word = words[i].ToLower();

                for (int j = 0; j < word.Length; j++)
                {
                    if (vowels.Contains(word[j]))
                        count++;
                }

                if (count == 0)
                    count = 1;

                counts[count]++;

                if (count > max)
                    max = count;
            }

            int[,] result = new int[max, 2];

            for (int i = 0; i < max; i++)
            {
                result[i, 0] = i + 1;
                result[i, 1] = counts[i + 1];
            }
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            texts = new string[symbols.Length];
            int count = 0;

            for (int i = 0; i < symbols.Length; i++)
            {
                texts[i] = new string(symbols[i]);

                texts[i] = texts[i].Replace(". ", ".\n");
                texts[i] = texts[i].Replace("! ", "!\n");
                texts[i] = texts[i].Replace("? ", "?\n");

                string[] allWords = GetWords(texts[i].ToLower());

                for (int j = 0; j < allWords.Length; j++)
                {
                    bool found = false;

                    for (int k = 0; k < words[i].Length; k++)
                    {
                        if (words[i][k] == allWords[j])
                            found = true;
                    }

                    if (!found)
                    {
                        Array.Resize(ref words[i], words[i].Length + 1);
                        words[i][words[i].Length - 1] = allWords[j];
                        count++;
                    }
                }
            }
            // end

            return answer;
        }
    }
}
