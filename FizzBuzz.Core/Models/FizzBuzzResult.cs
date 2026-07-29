namespace FizzBuzz.Core.Models
{
    /// <summary>
    /// Represents the result of the FizzBuzz detection process.
    /// </summary>
    public class FizzBuzzResult
    {
        public FizzBuzzResult(string outputString, int count)
        {
            OutputString = outputString;
            Count = count;
        }

        /// <summary>
        /// Gets the processed output string.
        /// </summary>
        public string OutputString { get; } = string.Empty;

        /// <summary>
        /// Gets the total number of Fizz, Buzz and FizzBuzz replacements.
        /// </summary>
        public int Count { get; }
    }
}
