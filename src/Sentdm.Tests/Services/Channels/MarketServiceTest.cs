using System.Text.Json;
using System.Threading.Tasks;
using Sentdm.Models.Channels.Sms;

namespace Sentdm.Tests.Services.Channels;

public class MarketServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Retrieve_Works()
    {
        var apiResponseOfChannelMarket = await this.client.Channels.Markets.Retrieve(
            "TEN_DLC",
            new() { Channel = "sms", Country = "US" },
            TestContext.Current.CancellationToken
        );
        apiResponseOfChannelMarket.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Update_Works()
    {
        var apiResponseOfChannelMarket = await this.client.Channels.Markets.Update(
            "TEN_DLC",
            new()
            {
                Channel = "sms",
                Country = "US",
                Body = new()
                {
                    Compliance = new()
                    {
                        Brand = new()
                        {
                            BusinessName = "xxx",
                            City = "city",
                            ContactEmail = "dev@stainless.com",
                            ContactName = "contact_name",
                            ContactPhone = "contact_phone",
                            Country = "country",
                            EinIssuingCountry = "ein_issuing_country",
                            EntityType = EntityType.PrivateProfit,
                            Inherit = true,
                            LegalName = "legal_name",
                            PostalCode = "postal_code",
                            State = "state",
                            Street = "street",
                            TaxID = "xx",
                            TaxIDType = "tax_id_type",
                            Website = "website",
                        },
                        Campaign = new()
                        {
                            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                            HelpKeywords = "help_keywords",
                            HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                            Inherit = true,
                            MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                            OptInKeywords = "opt_in_keywords",
                            OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                            OptOutKeywords = "opt_out_keywords",
                            OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                            PrivacyPolicyLink = "privacy_policy_link",
                            TermsAndConditionsLink = "terms_and_conditions_link",
                            UseCases =
                            [
                                new()
                                {
                                    SampleMessages =
                                    [
                                        JsonSerializer.Deserialize<JsonElement>("{}"),
                                    ],
                                    UseCaseValue = UseCaseUseCase.Marketing,
                                },
                            ],
                            Volume = "volume",
                        },
                    },
                    Sandbox = false,
                },
            },
            TestContext.Current.CancellationToken
        );
        apiResponseOfChannelMarket.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task List_Works()
    {
        var apiResponseOfListOfChannelMarket = await this.client.Channels.Markets.List(
            "channel",
            new(),
            TestContext.Current.CancellationToken
        );
        apiResponseOfListOfChannelMarket.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task AddNumbers_Works()
    {
        var apiResponseOfChannelMarket = await this.client.Channels.Markets.AddNumbers(
            "TEN_DLC",
            new()
            {
                Channel = "sms",
                Country = "US",
                Numbers =
                [
                    new() { AreaCode = "415", Quantity = 2 },
                    new() { AreaCode = "212", Quantity = 1 },
                ],
                IdempotencyKey = "req_abc123_retry1",
            },
            TestContext.Current.CancellationToken
        );
        apiResponseOfChannelMarket.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task ListNumbers_Works()
    {
        var apiResponseOfMarketNumbers = await this.client.Channels.Markets.ListNumbers(
            "type",
            new() { Channel = "channel", Country = "country" },
            TestContext.Current.CancellationToken
        );
        apiResponseOfMarketNumbers.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task ReplaceNumbers_Works()
    {
        var apiResponseOfChannelMarket = await this.client.Channels.Markets.ReplaceNumbers(
            "TEN_DLC",
            new()
            {
                Channel = "sms",
                Country = "US",
                Numbers =
                [
                    new() { AreaCode = "415", Quantity = 2 },
                    new() { AreaCode = "212", Quantity = 1 },
                ],
            },
            TestContext.Current.CancellationToken
        );
        apiResponseOfChannelMarket.Validate();
    }
}
