using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Channels.Markets;
using Sentdm.Models.Channels.Sms;

namespace Sentdm.Tests.Models.Channels.Markets;

public class MarketUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new MarketUpdateParams
        {
            Channel = MarketUpdateParamsChannel.Sms,Country = "US",Type = MarketUpdateParamsType.TenDlc,Compliance = new(

            )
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
                                "xxxxxxxxxxxxxxxxxxxx"
                            ],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },Sandbox = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        ApiEnum<string, MarketUpdateParamsChannel> expectedChannel = MarketUpdateParamsChannel.Sms;
        string expectedCountry = "US";
        ApiEnum<string, MarketUpdateParamsType> expectedType = MarketUpdateParamsType.TenDlc;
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
                            "xxxxxxxxxxxxxxxxxxxx"
                        ],
                        UseCaseValue = UseCaseUseCase.Marketing,
                    },
                ],
                Volume = "volume",
            },
        };
        bool expectedSandbox = false;
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedChannel, parameters.Channel);
        Assert.Equal(expectedCountry, parameters.Country);
        Assert.Equal(expectedType, parameters.Type);
        Assert.Equal(expectedCompliance, parameters.Compliance);
        Assert.Equal(expectedSandbox, parameters.Sandbox);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new MarketUpdateParams
        {
            Channel = MarketUpdateParamsChannel.Sms,Country = "US",Type = MarketUpdateParamsType.TenDlc,
        };

        Assert.Null(parameters.Compliance);
        Assert.False(parameters.RawBodyData.ContainsKey("compliance"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new MarketUpdateParams
        {
            Channel = MarketUpdateParamsChannel.Sms,Country = "US",Type = MarketUpdateParamsType.TenDlc,

            // Null should be interpreted as omitted for these properties
            Compliance = null,Sandbox = null,IdempotencyKey = null,XProfileID = null,
        };

        Assert.Null(parameters.Compliance);
        Assert.False(parameters.RawBodyData.ContainsKey("compliance"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void Url_Works()
    {
        MarketUpdateParams parameters = new()
        {
            Channel = MarketUpdateParamsChannel.Sms,
            Country = "US",
            Type = MarketUpdateParamsType.TenDlc,
        };

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/channels/sms/US/TEN_DLC"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        MarketUpdateParams parameters = new()
        {
            Channel = MarketUpdateParamsChannel.Sms,
            Country = "US",
            Type = MarketUpdateParamsType.TenDlc,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        parameters.AddHeadersToRequest(
            requestMessage,
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.Equal(["req_abc123_retry1"], requestMessage.Headers.GetValues("Idempotency-Key"));Assert.Equal(["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"], requestMessage.Headers.GetValues("x-profile-id"));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new MarketUpdateParams
        {
            Channel = MarketUpdateParamsChannel.Sms,
            Country = "US",
            Type = MarketUpdateParamsType.TenDlc,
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
                                "xxxxxxxxxxxxxxxxxxxx"
                            ],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },
            Sandbox = false,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        MarketUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class MarketUpdateParamsChannelTest : TestBase
{
    [Theory][InlineData(MarketUpdateParamsChannel.Sms)]
    public void Validation_Works(MarketUpdateParamsChannel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketUpdateParamsChannel> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketUpdateParamsChannel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(MarketUpdateParamsChannel.Sms)]
    public void SerializationRoundtrip_Works(MarketUpdateParamsChannel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketUpdateParamsChannel> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketUpdateParamsChannel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketUpdateParamsChannel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketUpdateParamsChannel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class MarketUpdateParamsTypeTest : TestBase
{
    [Theory][InlineData(MarketUpdateParamsType.Local)][InlineData(MarketUpdateParamsType.TollFree)][InlineData(MarketUpdateParamsType.ShortCode)][InlineData(MarketUpdateParamsType.Alphanumeric)][InlineData(MarketUpdateParamsType.TenDlc)][InlineData(MarketUpdateParamsType.Mobile)][InlineData(MarketUpdateParamsType.V10Dlc)]
    public void Validation_Works(MarketUpdateParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketUpdateParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketUpdateParamsType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(MarketUpdateParamsType.Local)][InlineData(MarketUpdateParamsType.TollFree)][InlineData(MarketUpdateParamsType.ShortCode)][InlineData(MarketUpdateParamsType.Alphanumeric)][InlineData(MarketUpdateParamsType.TenDlc)][InlineData(MarketUpdateParamsType.Mobile)][InlineData(MarketUpdateParamsType.V10Dlc)]
    public void SerializationRoundtrip_Works(MarketUpdateParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketUpdateParamsType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketUpdateParamsType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketUpdateParamsType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketUpdateParamsType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}