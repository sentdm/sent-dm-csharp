using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Channels.Markets;

namespace Sentdm.Tests.Models.Channels.Markets;

public class MarketListNumbersParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new MarketListNumbersParams
        {
            Channel = MarketListNumbersParamsChannel.Sms,Country = "se",Type = MarketListNumbersParamsType.Local,CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        ApiEnum<string, MarketListNumbersParamsChannel> expectedChannel = MarketListNumbersParamsChannel.Sms;
        string expectedCountry = "se";
        ApiEnum<string, MarketListNumbersParamsType> expectedType = MarketListNumbersParamsType.Local;
        string expectedCampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedChannel, parameters.Channel);
        Assert.Equal(expectedCountry, parameters.Country);
        Assert.Equal(expectedType, parameters.Type);
        Assert.Equal(expectedCampaignID, parameters.CampaignID);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new MarketListNumbersParams
        {
            Channel = MarketListNumbersParamsChannel.Sms,Country = "se",Type = MarketListNumbersParamsType.Local,CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new MarketListNumbersParams
        {
            Channel = MarketListNumbersParamsChannel.Sms,Country = "se",Type = MarketListNumbersParamsType.Local,CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            // Null should be interpreted as omitted for these properties
            XProfileID = null,
        };

        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new MarketListNumbersParams
        {
            Channel = MarketListNumbersParamsChannel.Sms,Country = "se",Type = MarketListNumbersParamsType.Local,XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.CampaignID);
        Assert.False(parameters.RawQueryData.ContainsKey("campaign_id"));

    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {


        var parameters = new MarketListNumbersParams
        {
            Channel = MarketListNumbersParamsChannel.Sms,Country = "se",Type = MarketListNumbersParamsType.Local,XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            CampaignID = null,
        };

        Assert.Null(parameters.CampaignID);
        Assert.True(parameters.RawQueryData.ContainsKey("campaign_id"));

    }

    [Fact]
    public void Url_Works()
    {
        MarketListNumbersParams parameters = new()
        {
            Channel = MarketListNumbersParamsChannel.Sms,
            Country = "se",
            Type = MarketListNumbersParamsType.Local,
            CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/channels/sms/se/LOCAL/numbers?campaign_id=182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        MarketListNumbersParams parameters = new()
        {
            Channel = MarketListNumbersParamsChannel.Sms,
            Country = "se",
            Type = MarketListNumbersParamsType.Local,
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        parameters.AddHeadersToRequest(
            requestMessage,
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.Equal(["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"], requestMessage.Headers.GetValues("x-profile-id"));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new MarketListNumbersParams
        {
            Channel = MarketListNumbersParamsChannel.Sms,
            Country = "se",
            Type = MarketListNumbersParamsType.Local,
            CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        MarketListNumbersParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class MarketListNumbersParamsChannelTest : TestBase
{
    [Theory][InlineData(MarketListNumbersParamsChannel.Sms)]
    public void Validation_Works(MarketListNumbersParamsChannel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketListNumbersParamsChannel> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketListNumbersParamsChannel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(MarketListNumbersParamsChannel.Sms)]
    public void SerializationRoundtrip_Works(
        MarketListNumbersParamsChannel rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketListNumbersParamsChannel> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketListNumbersParamsChannel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketListNumbersParamsChannel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketListNumbersParamsChannel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class MarketListNumbersParamsTypeTest : TestBase
{
    [Theory][InlineData(MarketListNumbersParamsType.Local)][InlineData(MarketListNumbersParamsType.TollFree)][InlineData(MarketListNumbersParamsType.ShortCode)][InlineData(MarketListNumbersParamsType.Alphanumeric)][InlineData(MarketListNumbersParamsType.TenDlc)][InlineData(MarketListNumbersParamsType.Mobile)][InlineData(MarketListNumbersParamsType.V10Dlc)]
    public void Validation_Works(MarketListNumbersParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketListNumbersParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketListNumbersParamsType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(MarketListNumbersParamsType.Local)][InlineData(MarketListNumbersParamsType.TollFree)][InlineData(MarketListNumbersParamsType.ShortCode)][InlineData(MarketListNumbersParamsType.Alphanumeric)][InlineData(MarketListNumbersParamsType.TenDlc)][InlineData(MarketListNumbersParamsType.Mobile)][InlineData(MarketListNumbersParamsType.V10Dlc)]
    public void SerializationRoundtrip_Works(
        MarketListNumbersParamsType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketListNumbersParamsType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketListNumbersParamsType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketListNumbersParamsType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketListNumbersParamsType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}