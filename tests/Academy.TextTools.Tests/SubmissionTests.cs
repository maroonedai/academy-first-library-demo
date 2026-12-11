namespace Academy.TextTools.Tests;

public class SubmissionTests
{
    [Fact]
    public void Counts_accented_words_once_each()
    {
        Assert.Equal(4, TextStats.CountWords("canción, día y noche"));
    }

    [Fact]
    public void Keeps_an_apostrophe_inside_a_word()
    {
        Assert.Equal(2, TextStats.CountWords("don't stop"));
    }

    [Fact]
    public void Returns_every_word_when_fewer_than_requested()
    {
        var top = TextStats.TopWords("b a a", 10);

        Assert.Equal([new WordCount("a", 2), new WordCount("b", 1)], top);
    }
}
