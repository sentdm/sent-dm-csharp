using System.Collections.Generic;
using System.Threading.Tasks;
using Sentdm.Models.Messages;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Services;

public class MessageServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Cancel_Works()
    {
        var apiResponseOfCancelledMessage = await this.client.Messages.Cancel(
            "8ba7b830-9dad-11d1-80b4-00c04fd430c8",
            new(),
            TestContext.Current.CancellationToken
        );
        apiResponseOfCancelledMessage.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Resend_Works()
    {
        var messageSendResponse = await this.client.Messages.Resend(
            "8ba7b830-9dad-11d1-80b4-00c04fd430c8",
            new(),
            TestContext.Current.CancellationToken
        );
        messageSendResponse.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task RetrieveActivities_Works()
    {
        var apiResponseOfMessageActivities = await this.client.Messages.RetrieveActivities(
            "8ba7b830-9dad-11d1-80b4-00c04fd430c8",
            new(),
            TestContext.Current.CancellationToken
        );
        apiResponseOfMessageActivities.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task RetrieveStatus_Works()
    {
        var apiResponseOfMessage = await this.client.Messages.RetrieveStatus(
            "8ba7b830-9dad-11d1-80b4-00c04fd430c8",
            new(),
            TestContext.Current.CancellationToken
        );
        apiResponseOfMessage.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Send_Works()
    {
        var messageSendResponse = await this.client.Messages.Send(
            new()
            {
                Body = new()
                {
                    Sandbox = true,
                    Template = new UnionMember0()
                    {
                        ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                        Name = "order_confirmation",
                        Parameters = new Dictionary<string, string>()
                        {
                            { "name", "John Doe" },
                            { "order_id", "12345" },
                        },
                        Slug = "slug",
                    },
                    AgentID = null,
                    Channel = ["sms", "whatsapp"],
                    Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                    {
                        {
                            "foo",
                            [
                                new()
                                {
                                    Country = "country",
                                    From = ["S?oC\"5\"7pRt9"],
                                    Strategy = "strategy",
                                },
                            ]
                        },
                    },
                    MediaUrls = ["string"],
                    ScheduledAt = null,
                    Subject = null,
                    Text = null,
                    To = ["+14155551234", "+14155555678"],
                },
            },
            TestContext.Current.CancellationToken
        );
        messageSendResponse.Validate();
    }
}
