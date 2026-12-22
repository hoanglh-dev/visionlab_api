using BusinessObject.Helpers;

namespace VisionLab.Api.Tests;

public class SlugHelperTests
{
    [Theory]
    [InlineData("Hello World", "hello-world")]
    [InlineData("Đại học Cần Thơ", "dai-hoc-can-tho")]
    [InlineData("A/B: C# & .NET", "a-b-c-net")]
    [InlineData("  ", "item")]
    [InlineData("!!!", "item")]
    public void Generate_normalizes_text(string input, string expected)
        => Assert.Equal(expected, SlugHelper.Generate(input));

    [Fact]
    public void Generate_truncates_long_input_at_a_word_boundary()
    {
        var slug = SlugHelper.Generate(string.Join(" ", Enumerable.Repeat("research", 30)));

        Assert.True(slug.Length <= 100);
        Assert.False(slug.StartsWith('-'));
        Assert.False(slug.EndsWith('-'));
    }
}
