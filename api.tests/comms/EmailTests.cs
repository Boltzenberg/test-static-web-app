using System.Text.Json;
using Boltzenberg.Functions.Comms;
using Xunit;

namespace ApiTests.Comms
{
    public class EmailTests
    {
        [Theory]
        [InlineData("a\nb", "a<br>b")]
        [InlineData("a\r\nb", "a<br>b")]
        [InlineData("a\rb", "a<br>b")]
        [InlineData("a\n\nb", "a<br><br>b")]
        [InlineData("a\r\n\r\nb", "a<br><br>b")]
        [InlineData("no breaks", "no breaks")]
        [InlineData("", "")]
        public void ToHtml_ConvertsAllLineBreakStyles(string input, string expected)
        {
            Assert.Equal(expected, Email.ToHtml(input));
        }

        [Fact]
        public void ToHtml_EscapesMarkup()
        {
            Assert.Equal("&lt;script&gt;alert(1)&lt;/script&gt;<br>Tom &amp; Jerry",
                Email.ToHtml("<script>alert(1)</script>\nTom & Jerry"));
        }

        [Fact]
        public void BuildPayloadJson_IncludesTextAndHtmlParts()
        {
            string json = Email.BuildPayloadJson(
                "Secret Santa",
                [new Tuple<string, string>("Bob", "bob@example.com")],
                "Subject",
                "line1\nline2 <b>");

            using var doc = JsonDocument.Parse(json);
            var msg = doc.RootElement.GetProperty("Messages")[0];
            Assert.Equal("line1\nline2 <b>", msg.GetProperty("TextPart").GetString());
            Assert.Equal("line1<br>line2 &lt;b&gt;", msg.GetProperty("HTMLPart").GetString());
            Assert.Equal("Subject", msg.GetProperty("Subject").GetString());
            Assert.Equal("bob@example.com", msg.GetProperty("To")[0].GetProperty("Email").GetString());
        }
    }
}
