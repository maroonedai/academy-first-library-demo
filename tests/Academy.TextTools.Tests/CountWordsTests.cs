namespace Academy.TextTools.Tests;

public class CountWordsTests
{
    [Theory]
    [InlineData("hello world", 2)]
    [InlineData("  spaced   out  ", 2)]
    [InlineData("canción del día", 3)]
    [InlineData("don't stop", 2)]
    [InlineData("well-known", 2)]
    [InlineData("a,b", 2)]
    [InlineData("version 10 ships", 3)]
    [InlineData("'quoted'", 1)]
    public void Counts_runs_of_letters_and_digits(string text, int expected) =>
        Assert.Equal(expected, TextStats.CountWords(text));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("?!.,")]
    public void Text_without_words_has_zero(string text) =>
        Assert.Equal(0, TextStats.CountWords(text));

    [Fact]
    public void Null_text_is_rejected() =>
        Assert.Throws<ArgumentNullException>(() => TextStats.CountWords(null!));
}
