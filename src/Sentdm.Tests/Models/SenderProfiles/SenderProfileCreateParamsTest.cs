using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using ChannelsSms = Sentdm.Models.Channels.Sms;
using Sentdm.Models.SenderProfiles;

namespace Sentdm.Tests.Models.SenderProfiles;

public class SenderProfileCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new SenderProfileCreateParams
        {
            AgentTemplateID = null,Billing = null,Channels = new SenderProfileSenderProfileChannels(

            )
            {
                Rcs = JsonSerializer.Deserialize<JsonElement>("{}"),
                Sms = new SenderProfileSms()
                {
                    Country = "US",
                    NumberType = NumberType.TenDlc,
                    AreaCodes =
                    [
                        "string"
                    ],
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
                Whatsapp = new SenderProfileWhatsapp()
                {
                    WabaID = "P",
                    PhoneNumberID = "x",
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
                    EntityType = ChannelsSms::EntityType.PrivateProfit,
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
                                "xxxxxxxxxxxxxxxxxxxx"
                            ],
                            UseCaseValue = ChannelsSms::UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },Description = null,Name = "Example Retail",Notifications = null,Sandbox = false,ShortName = "Example",IdempotencyKey = "req_abc123_retry1",
        };

        SenderProfileCreateParamsChannels expectedChannels = new SenderProfileSenderProfileChannels(

        )
        {
            Rcs = JsonSerializer.Deserialize<JsonElement>("{}"),
            Sms = new SenderProfileSms()
            {
                Country = "US",
                NumberType = NumberType.TenDlc,
                AreaCodes =
                [
                    "string"
                ],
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
            Whatsapp = new SenderProfileWhatsapp()
            {
                WabaID = "P",
                PhoneNumberID = "x",
            },
        };
        ChannelsSms::MarketCompliance expectedCompliance = new()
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
                EntityType = ChannelsSms::EntityType.PrivateProfit,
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
                            "xxxxxxxxxxxxxxxxxxxx"
                        ],
                        UseCaseValue = ChannelsSms::UseCaseUseCase.Marketing,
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
        Assert.Null(parameters.Billing);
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
            AgentTemplateID = null,Billing = null,Channels = new SenderProfileSenderProfileChannels(

            )
            {
                Rcs = JsonSerializer.Deserialize<JsonElement>("{}"),
                Sms = new SenderProfileSms()
                {
                    Country = "US",
                    NumberType = NumberType.TenDlc,
                    AreaCodes =
                    [
                        "string"
                    ],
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
                Whatsapp = new SenderProfileWhatsapp()
                {
                    WabaID = "P",
                    PhoneNumberID = "x",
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
            AgentTemplateID = null,Billing = null,Channels = new SenderProfileSenderProfileChannels(

            )
            {
                Rcs = JsonSerializer.Deserialize<JsonElement>("{}"),
                Sms = new SenderProfileSms()
                {
                    Country = "US",
                    NumberType = NumberType.TenDlc,
                    AreaCodes =
                    [
                        "string"
                    ],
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
                Whatsapp = new SenderProfileWhatsapp()
                {
                    WabaID = "P",
                    PhoneNumberID = "x",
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
                    EntityType = ChannelsSms::EntityType.PrivateProfit,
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
                                "xxxxxxxxxxxxxxxxxxxx"
                            ],
                            UseCaseValue = ChannelsSms::UseCaseUseCase.Marketing,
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
                    EntityType = ChannelsSms::EntityType.PrivateProfit,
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
                                "xxxxxxxxxxxxxxxxxxxx"
                            ],
                            UseCaseValue = ChannelsSms::UseCaseUseCase.Marketing,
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
            Billing = null,
            Channels = new SenderProfileSenderProfileChannels()
            {
                Rcs = JsonSerializer.Deserialize<JsonElement>("{}"),
                Sms = new SenderProfileSms()
                {
                    Country = "US",
                    NumberType = NumberType.TenDlc,
                    AreaCodes =
                    [
                        "string"
                    ],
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
                Whatsapp = new SenderProfileWhatsapp()
                {
                    WabaID = "P",
                    PhoneNumberID = "x",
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
                    EntityType = ChannelsSms::EntityType.PrivateProfit,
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
                                "xxxxxxxxxxxxxxxxxxxx"
                            ],
                            UseCaseValue = ChannelsSms::UseCaseUseCase.Marketing,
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

public class BillingTest : TestBase
{
    [Fact]
    public void SenderProfileBillingRequestValidationWorks()
    {
        Billing value = new SenderProfileBillingRequest() { Inherit = true };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Billing value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void SenderProfileBillingRequestSerializationRoundtripWorks()
    {
        Billing value = new SenderProfileBillingRequest() { Inherit = true };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Billing>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Billing value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Billing>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SenderProfileCreateParamsChannelsTest : TestBase
{
    [Fact]
    public void SenderProfileValidationWorks()
    {
        SenderProfileCreateParamsChannels value = new SenderProfileSenderProfileChannels(

        )
        {
            Rcs = JsonSerializer.Deserialize<JsonElement>("{}"),
            Sms = new SenderProfileSms()
            {
                Country = "xx",
                NumberType = NumberType.TenDlc,
                AreaCodes =
                [
                    "string"
                ],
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
            Whatsapp = new SenderProfileWhatsapp()
            {
                WabaID = "P",
                PhoneNumberID = "x",
            },
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        SenderProfileCreateParamsChannels value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void SenderProfileSerializationRoundtripWorks()
    {
        SenderProfileCreateParamsChannels value = new SenderProfileSenderProfileChannels(

        )
        {
            Rcs = JsonSerializer.Deserialize<JsonElement>("{}"),
            Sms = new SenderProfileSms()
            {
                Country = "xx",
                NumberType = NumberType.TenDlc,
                AreaCodes =
                [
                    "string"
                ],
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
            Whatsapp = new SenderProfileWhatsapp()
            {
                WabaID = "P",
                PhoneNumberID = "x",
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SenderProfileCreateParamsChannels>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        SenderProfileCreateParamsChannels value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SenderProfileCreateParamsChannels>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class NotificationsTest : TestBase
{
    [Theory][InlineData(Notifications.Organization)][InlineData(Notifications.SenderProfile)][InlineData(Notifications.OrganizationAndSenderProfile)]
    public void Validation_Works(Notifications rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Notifications> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Notifications>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(Notifications.Organization)][InlineData(Notifications.SenderProfile)][InlineData(Notifications.OrganizationAndSenderProfile)]
    public void SerializationRoundtrip_Works(Notifications rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Notifications> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Notifications>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Notifications>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Notifications>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}