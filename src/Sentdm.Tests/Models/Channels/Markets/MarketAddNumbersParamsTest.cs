using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Channels.Markets;
using Sentdm.Models.Channels.Sms;

namespace Sentdm.Tests.Models.Channels.Markets;

public class MarketAddNumbersParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new MarketAddNumbersParams
        {
            Channel = MarketAddNumbersParamsChannel.Sms,Country = "US",Type = MarketAddNumbersParamsType.TenDlc,Numbers =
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
            ],IdempotencyKey = "req_abc123_retry1",CampaignID = "8f14e45f-ceea-467f-a8f0-7c2a3d1b9e01",Sandbox = false,XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        ApiEnum<string, MarketAddNumbersParamsChannel> expectedChannel = MarketAddNumbersParamsChannel.Sms;
        string expectedCountry = "US";
        ApiEnum<string, MarketAddNumbersParamsType> expectedType = MarketAddNumbersParamsType.TenDlc;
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
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedCampaignID = "8f14e45f-ceea-467f-a8f0-7c2a3d1b9e01";
        bool expectedSandbox = false;
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedChannel, parameters.Channel);
        Assert.Equal(expectedCountry, parameters.Country);
        Assert.Equal(expectedType, parameters.Type);
        Assert.Equal(expectedNumbers.Count, parameters.Numbers.Count);
        for (int i = 0; i < expectedNumbers.Count; i++)
        {
            Assert.Equal(expectedNumbers[i], parameters.Numbers[i]);
        }
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedCampaignID, parameters.CampaignID);
        Assert.Equal(expectedSandbox, parameters.Sandbox);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new MarketAddNumbersParams
        {
            Channel = MarketAddNumbersParamsChannel.Sms,Country = "US",Type = MarketAddNumbersParamsType.TenDlc,Numbers =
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
            ],IdempotencyKey = "req_abc123_retry1",CampaignID = "8f14e45f-ceea-467f-a8f0-7c2a3d1b9e01",
        };

        Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new MarketAddNumbersParams
        {
            Channel = MarketAddNumbersParamsChannel.Sms,Country = "US",Type = MarketAddNumbersParamsType.TenDlc,Numbers =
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
            ],IdempotencyKey = "req_abc123_retry1",CampaignID = "8f14e45f-ceea-467f-a8f0-7c2a3d1b9e01",

            // Null should be interpreted as omitted for these properties
            Sandbox = null,XProfileID = null,
        };

        Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new MarketAddNumbersParams
        {
            Channel = MarketAddNumbersParamsChannel.Sms,Country = "US",Type = MarketAddNumbersParamsType.TenDlc,Numbers =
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
            ],IdempotencyKey = "req_abc123_retry1",Sandbox = false,XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.CampaignID);
        Assert.False(parameters.RawBodyData.ContainsKey("campaign_id"));

    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {


        var parameters = new MarketAddNumbersParams
        {
            Channel = MarketAddNumbersParamsChannel.Sms,Country = "US",Type = MarketAddNumbersParamsType.TenDlc,Numbers =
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
            ],IdempotencyKey = "req_abc123_retry1",Sandbox = false,XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            CampaignID = null,
        };

        Assert.Null(parameters.CampaignID);
        Assert.True(parameters.RawBodyData.ContainsKey("campaign_id"));

    }

    [Fact]
    public void Url_Works()
    {
        MarketAddNumbersParams parameters = new()
        {
            Channel = MarketAddNumbersParamsChannel.Sms,
            Country = "US",
            Type = MarketAddNumbersParamsType.TenDlc,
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
        MarketAddNumbersParams parameters = new()
        {
            Channel = MarketAddNumbersParamsChannel.Sms,
            Country = "US",
            Type = MarketAddNumbersParamsType.TenDlc,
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
        var parameters = new MarketAddNumbersParams
        {
            Channel = MarketAddNumbersParamsChannel.Sms,
            Country = "US",
            Type = MarketAddNumbersParamsType.TenDlc,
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
            CampaignID = "8f14e45f-ceea-467f-a8f0-7c2a3d1b9e01",
            Sandbox = false,
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        MarketAddNumbersParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class MarketAddNumbersParamsChannelTest : TestBase
{
    [Theory][InlineData(MarketAddNumbersParamsChannel.Sms)]
    public void Validation_Works(MarketAddNumbersParamsChannel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketAddNumbersParamsChannel> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketAddNumbersParamsChannel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(MarketAddNumbersParamsChannel.Sms)]
    public void SerializationRoundtrip_Works(
        MarketAddNumbersParamsChannel rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketAddNumbersParamsChannel> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketAddNumbersParamsChannel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketAddNumbersParamsChannel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketAddNumbersParamsChannel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class MarketAddNumbersParamsTypeTest : TestBase
{
    [Theory][InlineData(MarketAddNumbersParamsType.Local)][InlineData(MarketAddNumbersParamsType.TollFree)][InlineData(MarketAddNumbersParamsType.ShortCode)][InlineData(MarketAddNumbersParamsType.Alphanumeric)][InlineData(MarketAddNumbersParamsType.TenDlc)][InlineData(MarketAddNumbersParamsType.Mobile)][InlineData(MarketAddNumbersParamsType.V10Dlc)]
    public void Validation_Works(MarketAddNumbersParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketAddNumbersParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketAddNumbersParamsType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(MarketAddNumbersParamsType.Local)][InlineData(MarketAddNumbersParamsType.TollFree)][InlineData(MarketAddNumbersParamsType.ShortCode)][InlineData(MarketAddNumbersParamsType.Alphanumeric)][InlineData(MarketAddNumbersParamsType.TenDlc)][InlineData(MarketAddNumbersParamsType.Mobile)][InlineData(MarketAddNumbersParamsType.V10Dlc)]
    public void SerializationRoundtrip_Works(
        MarketAddNumbersParamsType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketAddNumbersParamsType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketAddNumbersParamsType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketAddNumbersParamsType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketAddNumbersParamsType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}