using DataGateVPNBot.Handlers;
using Xunit;

namespace DataGateVPNBot.Tests;

public class AnnouncementCommandTests
{
    [Fact]
    public void ParseAnnouncement_Splits_Title_And_Multiline_Text()
    {
        var request = TelegramUpdateHandler.ParseAnnouncement(" Title \r\n first\nsecond ");

        Assert.NotNull(request);
        Assert.Equal("Title", request.Title);
        Assert.Equal("first\nsecond", request.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("only a title")]
    [InlineData("title\n   ")]
    public void ParseAnnouncement_Requires_Both_Parts(string? argument)
        => Assert.Null(TelegramUpdateHandler.ParseAnnouncement(argument));
}
