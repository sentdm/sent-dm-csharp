using System.Threading.Tasks;
using Sentdm.Models.Channels.Markets;

namespace Sentdm.Tests.Services.Channels;

public class MarketServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Retrieve_Works()
    {
        var apiResponseOfChannelMarket = await this.client.Channels.Markets.Retrieve(Type.TenDlc,
        new()
        {
            Channel = Channel.Sms,
            Country = "US",
        }, TestContext.Current.CancellationToken);
        apiResponseOfChannelMarket.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Update_Works()
    {
        var apiResponseOfChannelMarket = await this.client.Channels.Markets.Update(MarketUpdateParamsType.TenDlc,
        new()
        {
            Channel = MarketUpdateParamsChannel.Sms,
            Country = "US",
        }, TestContext.Current.CancellationToken);
        apiResponseOfChannelMarket.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task List_Works()
    {
        var apiResponseOfListOfChannelMarket = await this.client.Channels.Markets.List(MarketListParamsChannel.Sms,
        new(), TestContext.Current.CancellationToken);
        apiResponseOfListOfChannelMarket.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task AddNumbers_Works()
    {
        var apiResponseOfChannelMarket = await this.client.Channels.Markets.AddNumbers(MarketAddNumbersParamsType.TenDlc,
        new()
        {
            Channel = MarketAddNumbersParamsChannel.Sms,
            Country = "US",
            Numbers =
            [
                new()
                {
                    AreaCode = "415",
                    Quantity = 2,
                },
                new()
                {
                    AreaCode = "212",
                    Quantity = 1,
                },
            ],
            IdempotencyKey = "req_abc123_retry1",
        }, TestContext.Current.CancellationToken);
        apiResponseOfChannelMarket.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task ListNumbers_Works()
    {
        var apiResponseOfMarketNumbers = await this.client.Channels.Markets.ListNumbers(MarketListNumbersParamsType.Local,
        new()
        {
            Channel = MarketListNumbersParamsChannel.Sms,
            Country = "se",
        }, TestContext.Current.CancellationToken);
        apiResponseOfMarketNumbers.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task ReplaceNumbers_Works()
    {
        var apiResponseOfChannelMarket = await this.client.Channels.Markets.ReplaceNumbers(MarketReplaceNumbersParamsType.TenDlc,
        new()
        {
            Channel = MarketReplaceNumbersParamsChannel.Sms,
            Country = "US",
            Numbers =
            [
                new()
                {
                    AreaCode = "415",
                    Quantity = 2,
                },
                new()
                {
                    AreaCode = "212",
                    Quantity = 1,
                },
            ],
        }, TestContext.Current.CancellationToken);
        apiResponseOfChannelMarket.Validate();
    }
}