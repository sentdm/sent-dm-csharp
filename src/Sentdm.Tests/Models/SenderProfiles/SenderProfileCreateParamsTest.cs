using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Models.Channels.Sms;
using Sentdm.Models.SenderProfiles;

namespace Sentdm.Tests.Models.SenderProfiles;

public class SenderProfileCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new SenderProfileCreateParams
        {
            AgentTemplateID = null,Billing = new()
            {
                Inherit = true
            },Channels = new()
            {
                Rcs = new()
                {
                    Description = "P",
                    AgentUseCase = "P",
                    BannerUrl = "https://",
                    BillingCategory = "billing_category",
                    BrandColor = "#e1cb97",
                    BrandEmail = "P",
                    BrandName = "P",
                    BrandPhoneNumber = "P",
                    BriefCompanyDescription = "P",
                    CompanyEin = "P",
                    ContactNameAndTitle = "P",
                    CustomerSupportEmail = "P",
                    CustomerSupportPhoneNumber = "P",
                    DisplayName = "P",
                    EntityType = "P",
                    HelpMessage = "P",
                    HostingRegion = "hosting_region",
                    LogoUrl = "https://",
                    OfficialAddress = new()
                    {
                        City = "city",
                        Country = "country",
                        PostalCode = "postal_code",
                        State = "state",
                        Street = "street",
                    },
                    OptInProcessDescription = "P",
                    OptInScreenshotUrl = "opt_in_screenshot_url",
                    PrivacyPolicyUrl = "https://",
                    SampleMessages =
                    [
                        "string"
                    ],
                    StartMessage = "P",
                    StopMessage = "P",
                    TermsAndConditionsUrl = "https://",
                    WebsiteUrl = "https://",
                },
                Sms = new()
                {
                    Country = "US",
                    AreaCodes =
                    [
                        "string"
                    ],
                    NumberType = "TEN_DLC",
                    Numbers =
                    [
                        new()
                        {
                            AreaCode = "area_code",
                            Quantity = 1,
                        },
                    ],
                    SenderValue = "sender_value",
                },
                Whatsapp = new()
                {
                    PhoneNumberID = "x",
                    WabaID = "P",
                },
            },Compliance = new()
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
                                JsonSerializer.Deserialize<JsonElement>("{}")
                            ],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },Description = null,Name = "Example Retail",Notifications = null,Sandbox = false,ShortName = "Example",IdempotencyKey = "req_abc123_retry1",
        };

        SenderProfileBillingRequest expectedBilling = new() { Inherit = true };
        SenderProfileChannels expectedChannels = new()
        {
            Rcs = new()
            {
                Description = "P",
                AgentUseCase = "P",
                BannerUrl = "https://",
                BillingCategory = "billing_category",
                BrandColor = "#e1cb97",
                BrandEmail = "P",
                BrandName = "P",
                BrandPhoneNumber = "P",
                BriefCompanyDescription = "P",
                CompanyEin = "P",
                ContactNameAndTitle = "P",
                CustomerSupportEmail = "P",
                CustomerSupportPhoneNumber = "P",
                DisplayName = "P",
                EntityType = "P",
                HelpMessage = "P",
                HostingRegion = "hosting_region",
                LogoUrl = "https://",
                OfficialAddress = new()
                {
                    City = "city",
                    Country = "country",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                },
                OptInProcessDescription = "P",
                OptInScreenshotUrl = "opt_in_screenshot_url",
                PrivacyPolicyUrl = "https://",
                SampleMessages =
                [
                    "string"
                ],
                StartMessage = "P",
                StopMessage = "P",
                TermsAndConditionsUrl = "https://",
                WebsiteUrl = "https://",
            },
            Sms = new()
            {
                Country = "US",
                AreaCodes =
                [
                    "string"
                ],
                NumberType = "TEN_DLC",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        Quantity = 1,
                    },
                ],
                SenderValue = "sender_value",
            },
            Whatsapp = new()
            {
                PhoneNumberID = "x",
                WabaID = "P",
            },
        };
        MarketCompliance expectedCompliance = new()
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
                            JsonSerializer.Deserialize<JsonElement>("{}")
                        ],
                        UseCaseValue = UseCaseUseCase.Marketing,
                    },
                ],
                Volume = "volume",
            },
        };
        string expectedName = "Example Retail";
        bool expectedSandbox = false;
        string expectedShortName = "Example";
        string expectedIdempotencyKey = "req_abc123_retry1";

        Assert.Null(parameters.AgentTemplateID);
        Assert.Equal(expectedBilling, parameters.Billing);
        Assert.Equal(expectedChannels, parameters.Channels);
        Assert.Equal(expectedCompliance, parameters.Compliance);
        Assert.Null(parameters.Description);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Null(parameters.Notifications);
        Assert.Equal(expectedSandbox, parameters.Sandbox);
        Assert.Equal(expectedShortName, parameters.ShortName);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new SenderProfileCreateParams
        {
            AgentTemplateID = null,Billing = new()
            {
                Inherit = true
            },Channels = new()
            {
                Rcs = new()
                {
                    Description = "P",
                    AgentUseCase = "P",
                    BannerUrl = "https://",
                    BillingCategory = "billing_category",
                    BrandColor = "#e1cb97",
                    BrandEmail = "P",
                    BrandName = "P",
                    BrandPhoneNumber = "P",
                    BriefCompanyDescription = "P",
                    CompanyEin = "P",
                    ContactNameAndTitle = "P",
                    CustomerSupportEmail = "P",
                    CustomerSupportPhoneNumber = "P",
                    DisplayName = "P",
                    EntityType = "P",
                    HelpMessage = "P",
                    HostingRegion = "hosting_region",
                    LogoUrl = "https://",
                    OfficialAddress = new()
                    {
                        City = "city",
                        Country = "country",
                        PostalCode = "postal_code",
                        State = "state",
                        Street = "street",
                    },
                    OptInProcessDescription = "P",
                    OptInScreenshotUrl = "opt_in_screenshot_url",
                    PrivacyPolicyUrl = "https://",
                    SampleMessages =
                    [
                        "string"
                    ],
                    StartMessage = "P",
                    StopMessage = "P",
                    TermsAndConditionsUrl = "https://",
                    WebsiteUrl = "https://",
                },
                Sms = new()
                {
                    Country = "US",
                    AreaCodes =
                    [
                        "string"
                    ],
                    NumberType = "TEN_DLC",
                    Numbers =
                    [
                        new()
                        {
                            AreaCode = "area_code",
                            Quantity = 1,
                        },
                    ],
                    SenderValue = "sender_value",
                },
                Whatsapp = new()
                {
                    PhoneNumberID = "x",
                    WabaID = "P",
                },
            },Description = null,Notifications = null,
        };

        Assert.Null(parameters.Compliance);
        Assert.False(parameters.RawBodyData.ContainsKey("compliance"));Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.ShortName);
        Assert.False(parameters.RawBodyData.ContainsKey("short_name"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new SenderProfileCreateParams
        {
            AgentTemplateID = null,Billing = new()
            {
                Inherit = true
            },Channels = new()
            {
                Rcs = new()
                {
                    Description = "P",
                    AgentUseCase = "P",
                    BannerUrl = "https://",
                    BillingCategory = "billing_category",
                    BrandColor = "#e1cb97",
                    BrandEmail = "P",
                    BrandName = "P",
                    BrandPhoneNumber = "P",
                    BriefCompanyDescription = "P",
                    CompanyEin = "P",
                    ContactNameAndTitle = "P",
                    CustomerSupportEmail = "P",
                    CustomerSupportPhoneNumber = "P",
                    DisplayName = "P",
                    EntityType = "P",
                    HelpMessage = "P",
                    HostingRegion = "hosting_region",
                    LogoUrl = "https://",
                    OfficialAddress = new()
                    {
                        City = "city",
                        Country = "country",
                        PostalCode = "postal_code",
                        State = "state",
                        Street = "street",
                    },
                    OptInProcessDescription = "P",
                    OptInScreenshotUrl = "opt_in_screenshot_url",
                    PrivacyPolicyUrl = "https://",
                    SampleMessages =
                    [
                        "string"
                    ],
                    StartMessage = "P",
                    StopMessage = "P",
                    TermsAndConditionsUrl = "https://",
                    WebsiteUrl = "https://",
                },
                Sms = new()
                {
                    Country = "US",
                    AreaCodes =
                    [
                        "string"
                    ],
                    NumberType = "TEN_DLC",
                    Numbers =
                    [
                        new()
                        {
                            AreaCode = "area_code",
                            Quantity = 1,
                        },
                    ],
                    SenderValue = "sender_value",
                },
                Whatsapp = new()
                {
                    PhoneNumberID = "x",
                    WabaID = "P",
                },
            },Description = null,Notifications = null,

            // Null should be interpreted as omitted for these properties
            Compliance = null,Name = null,Sandbox = null,ShortName = null,IdempotencyKey = null,
        };

        Assert.Null(parameters.Compliance);
        Assert.False(parameters.RawBodyData.ContainsKey("compliance"));Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.ShortName);
        Assert.False(parameters.RawBodyData.ContainsKey("short_name"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));

    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new SenderProfileCreateParams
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
                                JsonSerializer.Deserialize<JsonElement>("{}")
                            ],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },Name = "Example Retail",Sandbox = false,ShortName = "Example",IdempotencyKey = "req_abc123_retry1",
        };

        Assert.Null(parameters.AgentTemplateID);
        Assert.False(parameters.RawBodyData.ContainsKey("agent_template_id"));Assert.Null(parameters.Billing);
        Assert.False(parameters.RawBodyData.ContainsKey("billing"));Assert.Null(parameters.Channels);
        Assert.False(parameters.RawBodyData.ContainsKey("channels"));Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));Assert.Null(parameters.Notifications);
        Assert.False(parameters.RawBodyData.ContainsKey("notifications"));

    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {


        var parameters = new SenderProfileCreateParams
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
                                JsonSerializer.Deserialize<JsonElement>("{}")
                            ],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },Name = "Example Retail",Sandbox = false,ShortName = "Example",IdempotencyKey = "req_abc123_retry1",

            AgentTemplateID = null,Billing = null,Channels = null,Description = null,Notifications = null,
        };

        Assert.Null(parameters.AgentTemplateID);
        Assert.True(parameters.RawBodyData.ContainsKey("agent_template_id"));Assert.Null(parameters.Billing);
        Assert.True(parameters.RawBodyData.ContainsKey("billing"));Assert.Null(parameters.Channels);
        Assert.True(parameters.RawBodyData.ContainsKey("channels"));Assert.Null(parameters.Description);
        Assert.True(parameters.RawBodyData.ContainsKey("description"));Assert.Null(parameters.Notifications);
        Assert.True(parameters.RawBodyData.ContainsKey("notifications"));

    }

    [Fact]
    public void Url_Works()
    {
        SenderProfileCreateParams parameters = new();

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/sender-profiles"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        SenderProfileCreateParams parameters = new()
        {
            IdempotencyKey = "req_abc123_retry1"
        };

        parameters.AddHeadersToRequest(
            requestMessage,
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.Equal(["req_abc123_retry1"], requestMessage.Headers.GetValues("Idempotency-Key"));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new SenderProfileCreateParams
        {
            AgentTemplateID = null,
            Billing = new() { Inherit = true },
            Channels = new()
            {
                Rcs = new()
                {
                    Description = "P",
                    AgentUseCase = "P",
                    BannerUrl = "https://",
                    BillingCategory = "billing_category",
                    BrandColor = "#e1cb97",
                    BrandEmail = "P",
                    BrandName = "P",
                    BrandPhoneNumber = "P",
                    BriefCompanyDescription = "P",
                    CompanyEin = "P",
                    ContactNameAndTitle = "P",
                    CustomerSupportEmail = "P",
                    CustomerSupportPhoneNumber = "P",
                    DisplayName = "P",
                    EntityType = "P",
                    HelpMessage = "P",
                    HostingRegion = "hosting_region",
                    LogoUrl = "https://",
                    OfficialAddress = new()
                    {
                        City = "city",
                        Country = "country",
                        PostalCode = "postal_code",
                        State = "state",
                        Street = "street",
                    },
                    OptInProcessDescription = "P",
                    OptInScreenshotUrl = "opt_in_screenshot_url",
                    PrivacyPolicyUrl = "https://",
                    SampleMessages =
                    [
                        "string"
                    ],
                    StartMessage = "P",
                    StopMessage = "P",
                    TermsAndConditionsUrl = "https://",
                    WebsiteUrl = "https://",
                },
                Sms = new()
                {
                    Country = "US",
                    AreaCodes =
                    [
                        "string"
                    ],
                    NumberType = "TEN_DLC",
                    Numbers =
                    [
                        new()
                        {
                            AreaCode = "area_code",
                            Quantity = 1,
                        },
                    ],
                    SenderValue = "sender_value",
                },
                Whatsapp = new()
                {
                    PhoneNumberID = "x",
                    WabaID = "P",
                },
            },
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
                                JsonSerializer.Deserialize<JsonElement>("{}")
                            ],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },
            Description = null,
            Name = "Example Retail",
            Notifications = null,
            Sandbox = false,
            ShortName = "Example",
            IdempotencyKey = "req_abc123_retry1",
        };

        SenderProfileCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}