using FizzBuzz.Core;

namespace FizzBuzz.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter input text:");
            string? input = Console.ReadLine();

            if (input == null)
            {
                Console.WriteLine("Input cannot be null.");
                return;
            }

            try
            {
                var detector = new FizzBuzzDetector();
                var result = detector.GetOverlappings(input);

                Console.WriteLine($"Output: {result.OutputString}");

                Console.WriteLine($"\nCount: {result.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
