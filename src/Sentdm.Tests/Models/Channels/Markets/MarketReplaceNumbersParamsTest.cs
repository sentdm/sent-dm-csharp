using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Channels.Markets;
using Sentdm.Models.Channels.Sms;

namespace Sentdm.Tests.Models.Channels.Markets;

public class MarketReplaceNumbersParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new MarketReplaceNumbersParams
        {
            Channel = MarketReplaceNumbersParamsChannel.Sms,Country = "US",Type = MarketReplaceNumbersParamsType.TenDlc,Numbers =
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
            ],CampaignID = "8f14e45f-ceea-467f-a8f0-7c2a3d1b9e01",Sandbox = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        ApiEnum<string, MarketReplaceNumbersParamsChannel> expectedChannel = MarketReplaceNumbersParamsChannel.Sms;
        string expectedCountry = "US";
        ApiEnum<string, MarketReplaceNumbersParamsType> expectedType = MarketReplaceNumbersParamsType.TenDlc;
        List<SmsNumberRequest> expectedNumbers =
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
        ];
        string expectedCampaignID = "8f14e45f-ceea-467f-a8f0-7c2a3d1b9e01";
        bool expectedSandbox = false;
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedChannel, parameters.Channel);
        Assert.Equal(expectedCountry, parameters.Country);
        Assert.Equal(expectedType, parameters.Type);
        Assert.Equal(expectedNumbers.Count, parameters.Numbers.Count);
        for (int i = 0; i < expectedNumbers.Count; i++)
        {
            Assert.Equal(expectedNumbers[i], parameters.Numbers[i]);
        }
        Assert.Equal(expectedCampaignID, parameters.CampaignID);
        Assert.Equal(expectedSandbox, parameters.Sandbox);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new MarketReplaceNumbersParams
        {
            Channel = MarketReplaceNumbersParamsChannel.Sms,Country = "US",Type = MarketReplaceNumbersParamsType.TenDlc,Numbers =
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
            ],CampaignID = "8f14e45f-ceea-467f-a8f0-7c2a3d1b9e01",
        };

        Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new MarketReplaceNumbersParams
        {
            Channel = MarketReplaceNumbersParamsChannel.Sms,Country = "US",Type = MarketReplaceNumbersParamsType.TenDlc,Numbers =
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
            ],CampaignID = "8f14e45f-ceea-467f-a8f0-7c2a3d1b9e01",

            // Null should be interpreted as omitted for these properties
            Sandbox = null,IdempotencyKey = null,XProfileID = null,
        };

        Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new MarketReplaceNumbersParams
        {
            Channel = MarketReplaceNumbersParamsChannel.Sms,Country = "US",Type = MarketReplaceNumbersParamsType.TenDlc,Numbers =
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
            ],Sandbox = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.CampaignID);
        Assert.False(parameters.RawBodyData.ContainsKey("campaign_id"));

    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {


        var parameters = new MarketReplaceNumbersParams
        {
            Channel = MarketReplaceNumbersParamsChannel.Sms,Country = "US",Type = MarketReplaceNumbersParamsType.TenDlc,Numbers =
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
            ],Sandbox = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            CampaignID = null,
        };

        Assert.Null(parameters.CampaignID);
        Assert.True(parameters.RawBodyData.ContainsKey("campaign_id"));

    }

    [Fact]
    public void Url_Works()
    {
        MarketReplaceNumbersParams parameters = new()
        {
            Channel = MarketReplaceNumbersParamsChannel.Sms,
            Country = "US",
            Type = MarketReplaceNumbersParamsType.TenDlc,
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
        };

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/channels/sms/US/TEN_DLC/numbers"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        MarketReplaceNumbersParams parameters = new()
        {
            Channel = MarketReplaceNumbersParamsChannel.Sms,
            Country = "US",
            Type = MarketReplaceNumbersParamsType.TenDlc,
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
        var parameters = new MarketReplaceNumbersParams
        {
            Channel = MarketReplaceNumbersParamsChannel.Sms,
            Country = "US",
            Type = MarketReplaceNumbersParamsType.TenDlc,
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
            CampaignID = "8f14e45f-ceea-467f-a8f0-7c2a3d1b9e01",
            Sandbox = false,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        MarketReplaceNumbersParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class MarketReplaceNumbersParamsChannelTest : TestBase
{
    [Theory][InlineData(MarketReplaceNumbersParamsChannel.Sms)]
    public void Validation_Works(MarketReplaceNumbersParamsChannel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketReplaceNumbersParamsChannel> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketReplaceNumbersParamsChannel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(MarketReplaceNumbersParamsChannel.Sms)]
    public void SerializationRoundtrip_Works(
        MarketReplaceNumbersParamsChannel rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketReplaceNumbersParamsChannel> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketReplaceNumbersParamsChannel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketReplaceNumbersParamsChannel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketReplaceNumbersParamsChannel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class MarketReplaceNumbersParamsTypeTest : TestBase
{
    [Theory][InlineData(MarketReplaceNumbersParamsType.Local)][InlineData(MarketReplaceNumbersParamsType.TollFree)][InlineData(MarketReplaceNumbersParamsType.ShortCode)][InlineData(MarketReplaceNumbersParamsType.Alphanumeric)][InlineData(MarketReplaceNumbersParamsType.TenDlc)][InlineData(MarketReplaceNumbersParamsType.Mobile)][InlineData(MarketReplaceNumbersParamsType.V10Dlc)]
    public void Validation_Works(MarketReplaceNumbersParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketReplaceNumbersParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketReplaceNumbersParamsType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(MarketReplaceNumbersParamsType.Local)][InlineData(MarketReplaceNumbersParamsType.TollFree)][InlineData(MarketReplaceNumbersParamsType.ShortCode)][InlineData(MarketReplaceNumbersParamsType.Alphanumeric)][InlineData(MarketReplaceNumbersParamsType.TenDlc)][InlineData(MarketReplaceNumbersParamsType.Mobile)][InlineData(MarketReplaceNumbersParamsType.V10Dlc)]
    public void SerializationRoundtrip_Works(
        MarketReplaceNumbersParamsType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketReplaceNumbersParamsType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketReplaceNumbersParamsType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketReplaceNumbersParamsType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketReplaceNumbersParamsType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}