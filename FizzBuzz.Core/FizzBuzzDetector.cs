using FizzBuzz.Core.Models;
using System.Text;

namespace FizzBuzz.Core
{
    /// <summary>
    /// Detects Fizz, Buzz, and FizzBuzz word overlaps in a text.
    /// </summary>
    public class FizzBuzzDetector
    {
        /// <summary>
        /// Processes the input string, replacing every 3rd alphanumeric word with "Fizz",
        /// every 5th with "Buzz", and every 15th with "FizzBuzz".
        /// Non-alphanumeric affixes are preserved. Whitespaces and symbol-only tokens are skipped.
        /// </summary>
        /// <param name="inputString">The input string to process. Cannot be null.</param>
        /// <returns>A <see cref="FizzBuzzResult"/> with the modified string and replacement count.</returns>
        /// <exception cref="ArgumentNullException">Thrown when inputString is null.</exception>
        public FizzBuzzResult GetOverlappings(string inputString)
        {
            if (inputString == null)
                throw new ArgumentNullException(nameof(inputString));

            StringBuilder outputString = new StringBuilder();
            int count = 0;
            int wordIndex = 0;

            for (int i = 0; i < inputString.Length;)
            {
                while (i < inputString.Length && IsWhitespace(inputString[i]))
                {
                    outputString.Append(inputString[i]);
                    i++;
                }

                if (i >= inputString.Length)
                    return new FizzBuzzResult(outputString.ToString(), count);

                int end = i;
                while (end < inputString.Length && !IsWhitespace(inputString[end]))
                    end++;
                end--;

                StringBuilder prefix = new StringBuilder();
                int start = i;
                // Preserve leading symbols such as '(' or '"' before replacing the word.
                while (start <= end && !IsLetterOrDigit(inputString[start]))
                {
                    prefix.Append(inputString[start]);
                    start++;
                }

                StringBuilder suffix = new StringBuilder();
                int wordEnd = end;
                // Preserve trailing punctuation such as '.', ',', ')' after replacement.
                while (wordEnd >= start && !IsLetterOrDigit(inputString[wordEnd]))
                {
                    suffix.Insert(0, inputString[wordEnd]);
                    wordEnd--;
                }

                if (wordEnd >= start)
                {
                    wordIndex++;

                    string? replacement = null;
                    if (wordIndex % 15 == 0)
                    {
                        replacement = "FizzBuzz";
                        count++;
                    }
                    else if (wordIndex % 3 == 0)
                    {
                        replacement = "Fizz";
                        count++;
                    }
                    else if (wordIndex % 5 == 0)
                    {
                        replacement = "Buzz";
                        count++;
                    }

                    if (replacement != null)
                    {
                        outputString.Append(prefix).Append(replacement).Append(suffix);
                    }
                    else
                    {
                        for (int j = i; j <= end; j++)
                            outputString.Append(inputString[j]);
                    }

                    i = end + 1;
                }
                else
                {
                    for (int j = i; j <= end; j++)
                        outputString.Append(inputString[j]);

                    i = end + 1;
                }
            }

            return new FizzBuzzResult(outputString.ToString(), count);
        }

        /// <summary>
        /// Determines whether the specified character is an ASCII letter or digit.
        /// </summary>
        private bool IsLetterOrDigit(char c)
            => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9');

        /// <summary>
        /// Determines whether the specified character is treated as whitespace.
        /// </summary>
        private bool IsWhitespace(char ch)
            => ch == ' ' || ch == '\n' || ch == '\r' || ch == '\t';
    }
}
