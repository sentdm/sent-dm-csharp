using System.Threading.Tasks;
using Sentdm.Models.Channels.Sms;

namespace Sentdm.Tests.Services.Channels;

public class SmsServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Create_Works()
    {
        var apiResponseOfChannelMarket = await this.client.Channels.Sms.Create(new(

        )
        {
            Country = "US",
            NumberType = NumberType.TenDlc,
        }, TestContext.Current.CancellationToken);
        apiResponseOfChannelMarket.Validate();
    }
}