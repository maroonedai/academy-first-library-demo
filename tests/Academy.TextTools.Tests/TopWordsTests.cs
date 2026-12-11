namespace Academy.TextTools.Tests;

public class TopWordsTests
{
    [Fact]
    public void Orders_by_count_then_word()
    {
        var top = TextStats.TopWords("b a c b a b", 3);

        Assert.Equal([new("b", 3), new("a", 2), new("c", 1)], top);
    }

    [Fact]
    public void Lowercases_words()
    {
        var top = TextStats.TopWords("The the THE", 5);

        Assert.Equal([new WordCount("the", 3)], top);
    }

    [Fact]
    public void Breaks_ties_with_ordinal_order()
    {
        var top = TextStats.TopWords("pear apple fig", 2);

        Assert.Equal([new("apple", 1), new("fig", 1)], top);
    }

    [Fact]
    public void Returns_every_word_when_count_is_larger()
    {
        var top = TextStats.TopWords("one two", 10);

        Assert.Equal(2, top.Count);
    }

    [Fact]
    public void Returns_empty_list_for_text_without_words() =>
        Assert.Empty(TextStats.TopWords("...", 3));

    [Fact]
    public void Null_text_is_rejected() =>
        Assert.Throws<ArgumentNullException>(() => TextStats.TopWords(null!, 1));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Count_below_one_is_rejected(int count) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TextStats.TopWords("a", count));
}
