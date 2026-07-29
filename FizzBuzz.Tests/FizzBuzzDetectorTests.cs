using FizzBuzz.Core;

namespace FizzBuzz.Tests
{
    public class FizzBuzzDetectorTests
    {
        private readonly FizzBuzzDetector _detector;

        public FizzBuzzDetectorTests()
        {
            _detector = new FizzBuzzDetector();
        }

        [Fact]
        public void GetOverlappings_ShouldMatchProvidedExample()
        {
            string input =
                @"Mary had a little lamb
                Little lamb, little lamb
                Mary had a little lamb
                It's fleece was white as snow";

            string expected =
                @"Mary had Fizz little Buzz
                Fizz lamb, little Fizz
                Buzz had Fizz little lamb
                FizzBuzz fleece was Fizz as Buzz";

            var result = _detector.GetOverlappings(input);

            Assert.Equal(expected, result.OutputString);
            Assert.Equal(9, result.Count);
        }

        [Fact]
        public void GetOverlappings_ShouldReplaceThirdAndFifthWords()
        {
            string input = "Mary had a little lamb";

            var result = _detector.GetOverlappings(input);

            Assert.Equal("Mary had Fizz little Buzz", result.OutputString);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void GetOverlappings_ShouldHandleWordsContainingApostrophe()
        {
            string input = "Hello world it's";

            var result = _detector.GetOverlappings(input);

            Assert.Equal("Hello world Fizz", result.OutputString);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void GetOverlappings_ShouldReplaceFifteenthWordWithFizzBuzz()
        {
            string input = "one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen";

            var result = _detector.GetOverlappings(input);

            Assert.Equal(
                "one two Fizz four Buzz Fizz seven eight Fizz Buzz eleven Fizz thirteen fourteen FizzBuzz",
                result.OutputString);

            Assert.Equal(7, result.Count);
        }

        [Fact]
        public void GetOverlappings_ShouldKeepPunctuation()
        {
            string input = "Hello, world! test.";

            var result = _detector.GetOverlappings(input);

            Assert.Equal("Hello, world! Fizz.", result.OutputString);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void GetOverlappings_ShouldKeepMultipleSpaces()
        {
            string input = "Hello     world     test";

            var result = _detector.GetOverlappings(input);

            Assert.Equal("Hello     world     Fizz", result.OutputString);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void GetOverlappings_ShouldKeepNewLines()
        {
            string input = "Hello\nworld\ntest";

            var result = _detector.GetOverlappings(input);

            Assert.Equal("Hello\nworld\nFizz", result.OutputString);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void GetOverlappings_ShouldKeepTabs()
        {
            string input = "Hello\tworld\ttest";

            var result = _detector.GetOverlappings(input);

            Assert.Equal("Hello\tworld\tFizz", result.OutputString);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void GetOverlappings_ShouldIgnoreSymbolsOnly()
        {
            string input = "!!! ??? ,,,";

            var result = _detector.GetOverlappings(input);

            Assert.Equal("!!! ??? ,,,", result.OutputString);
            Assert.Equal(0, result.Count);
        }

        [Fact]
        public void GetOverlappings_ShouldTreatNumbersAsWords()
        {
            string input = "123 456 789";

            var result = _detector.GetOverlappings(input);

            Assert.Equal("123 456 Fizz", result.OutputString);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void GetOverlappings_ShouldKeepPrefixAndSuffix()
        {
            string input = "(Hello) [World] {Test}";

            var result = _detector.GetOverlappings(input);

            Assert.Equal("(Hello) [World] {Fizz}", result.OutputString);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void GetOverlappings_ShouldKeepTrailingWhitespaces()
        {
            string input = "Hello World Test   ";

            var result = _detector.GetOverlappings(input);

            Assert.Equal("Hello World Fizz   ", result.OutputString);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void GetOverlappings_ShouldThrowArgumentNullException_WhenInputIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => _detector.GetOverlappings(null!));
        }
    }
}
