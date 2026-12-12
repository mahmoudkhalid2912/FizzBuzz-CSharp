using FizzBuzz;

namespace FizzBuzzTests;

public class FizzBuzzDetectorTests
{
    private readonly FizzBuzzDetector _detector = new FizzBuzzDetector();

    [Fact]
    public void GetOverlappings_WithSingleWord_ReturnsSameWord()
    {
        var result = _detector.getOverlappings("Mahmoud");

        Assert.Equal("Mahmoud", result.Output);
        Assert.Equal(0, result.Count);
    }

    [Fact]
    public void GetOverlappings_ReplacesEveryThirdAndFifthWord()
    {
        var result = _detector.getOverlappings(
            "Mahmoud wants to work at Akvelon and achieve his goals through learning coding every day");

        Assert.Equal(
            "Mahmoud wants Fizz work Buzz Fizz and achieve Fizz Buzz through Fizz coding every FizzBuzz",
            result.Output);

        Assert.Equal(7, result.Count);
    }

    [Fact]
    public void GetOverlappings_ReplacesEveryFifteenthWordWithFizzBuzz()
    {
        var result = _detector.getOverlappings(
            "ab cd ef gh ij kl mn op qr st uv wx yz aa bb cc");

        Assert.Equal(
            "ab cd Fizz gh Buzz Fizz mn op Fizz Buzz uv Fizz yz aa FizzBuzz cc",
            result.Output);

        Assert.Equal(7, result.Count);
    }

    [Fact]
    public void GetOverlappings_PreservesApostrophe()
    {
        var result = _detector.getOverlappings(
            "Mahmoud's dream is to work at Akvelon!");

        Assert.Equal(
            "Mahmoud's dream Fizz to Buzz Fizz Akvelon!",
            result.Output);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetOverlappings_PreservesMultipleSpaces()
    {
        var result = _detector.getOverlappings(
            "Mahmoud   wants    to   work at Akvelon");

        Assert.Equal(
            "Mahmoud   wants    Fizz   work Buzz Fizz",
            result.Output);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetOverlappings_PreservesTabsAndNewLines()
    {
        var result = _detector.getOverlappings(
            "Mahmoud\twants to\nwork at Akvelon");

        Assert.Equal(
            "Mahmoud\twants Fizz\nwork Buzz Fizz",
            result.Output);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetOverlappings_ProcessesNumbersAsWords()
    {
        var result = _detector.getOverlappings(
            "Mahmoud wants to work at Akvelon 2027");

        Assert.Equal(
            "Mahmoud wants Fizz work Buzz Fizz 2027",
            result.Output);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetOverlappings_SkipsSymbolsWhenCountingWords()
    {
        var result = _detector.getOverlappings(
            "Mahmoud !!! wants @@@ to work at Akvelon");

        Assert.Equal(
            "Mahmoud !!! wants @@@ Fizz work Buzz Fizz",
            result.Output);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetOverlappings_WithNullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => _detector.getOverlappings(null!));
    }

    [Fact]
    public void GetOverlappings_WithInputShorterThanSevenCharacters_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => _detector.getOverlappings("Hello"));
    }

    [Fact]
    public void GetOverlappings_WithInputLongerThanOneHundredCharacters_ThrowsArgumentException()
    {
        string input = new string('a', 101);

        Assert.Throws<ArgumentException>(
            () => _detector.getOverlappings(input));
    }

    [Fact]
    public void GetOverlappings_WithMinimumValidLength_ProcessesInput()
    {
        var result = _detector.getOverlappings("1234567");

        Assert.Equal("1234567", result.Output);
        Assert.Equal(0, result.Count);
    }

    [Fact]
    public void GetOverlappings_WithMaximumValidLength_ProcessesInput()
    {
        string input = new string('a', 100);

        var result = _detector.getOverlappings(input);

        Assert.Equal(input, result.Output);
        Assert.Equal(0, result.Count);
    }
}