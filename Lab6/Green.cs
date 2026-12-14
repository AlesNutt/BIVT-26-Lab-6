using System;
using System.Collections.Generic;
namespace Lab6
{
    public class Green
    {
        #region  place for your methods (2+)


        #endregion
        
        public (char, double)[] Task1(string text)
        {
            (char, double)[] answer = null;
            
            // code here

if (string.IsNullOrEmpty(text))
    return null;

string alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

int[] counts = new int[alphabet.Length];
int total = 0;

foreach (char c in text)
{
    if (char.IsLetter(c))
        total++;

    char letter = char.ToUpperInvariant(c);
    int index = alphabet.IndexOf(letter);

    if (index >= 0)
        counts[index]++;
}

if (total == 0)
    return null;

List<(char, double)> result =
    new List<(char, double)>();

for (int i = 0; i < alphabet.Length; i++)
{
    if (counts[i] > 0)
    {
        result.Add((
            alphabet[i],
            (double)counts[i] / total
        ));
    }
}

if (result.Count == 0)
    return null;

answer = result.ToArray();

            
            // end

            return answer;
        }
        public char[] Task2(string text)
        {
            char[] answer = null;
            
            // code here

            
if (string.IsNullOrEmpty(text))
    return null;

string[] words = GetWords(text);

if (words == null || words.Length == 0)
    return null;

Dictionary<char, int> counts =
    new Dictionary<char, int>();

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

if (result.Count == 0)
    return null;

answer = result.ToArray();

            // end

            return answer;
        }
        public string[] Task3(string text, string sequence)
        {
            string[] answer = null;
            
            // code here

            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(sequence))
    return null;

string[] words = GetWords(text);

if (words == null || words.Length == 0)
    return null;

List<string> result = new List<string>();

foreach (string word in words)
{
    // Contains is case-sensitive, as the task requires
    if (word.Contains(sequence) && !result.Contains(word))
        result.Add(word);   // skip duplicates, keep order of first appearance
}

if (result.Count == 0)
    return null;

answer = result.ToArray();
            // end

            return answer;
        }
        public string[] Task4(string surnames)
        {
            string[] answer = null;
            
            // code here
        // Empty input: return the default value (null)
if (string.IsNullOrWhiteSpace(surnames))
    return null;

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
// No messages: return the default values
if (symbols == null || symbols.Length == 0)
    return answer;

sentences = new string[symbols.Length][];
int max = 0;     // largest number of sentences in one message
int total = 0;   // number of sentences in all messages

for (int i = 0; i < symbols.Length; i++)
{
    List<string> list = new List<string>();
    string current = "";

    if (symbols[i] != null)
    {
        for (int j = 0; j < symbols[i].Length; j++)
        {
            char c = symbols[i][j];
            current += c;

            bool isEnd = c == '.' || c == '!' || c == '?';

            // "?!" or "..." count as one sentence ending
            bool nextIsEnd = false;
            if (j + 1 < symbols[i].Length)
            {
                char n = symbols[i][j + 1];
                nextIsEnd = n == '.' || n == '!' || n == '?';
            }

            if (isEnd && !nextIsEnd)
            {
                string sentence = current.Trim();   // remove extra spaces
                if (sentence.Length > 0)
                    list.Add(sentence);
                current = "";
            }
        }
    }
    // anything left in "current" has no ending mark, so it is ignored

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
