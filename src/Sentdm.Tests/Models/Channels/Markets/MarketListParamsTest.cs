using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Channels.Markets;

namespace Sentdm.Tests.Models.Channels.Markets;

public class MarketListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new MarketListParams
        {
            Channel = MarketListParamsChannel.Sms,XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        ApiEnum<string, MarketListParamsChannel> expectedChannel = MarketListParamsChannel.Sms;
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedChannel, parameters.Channel);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new MarketListParams
        {
            Channel = MarketListParamsChannel.Sms,
        };

        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new MarketListParams
        {
            Channel = MarketListParamsChannel.Sms,

            // Null should be interpreted as omitted for these properties
            XProfileID = null,
        };

        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void Url_Works()
    {
        MarketListParams parameters = new()
        {
            Channel = MarketListParamsChannel.Sms
        };

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/channels/sms"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        MarketListParams parameters = new()
        {
            Channel = MarketListParamsChannel.Sms,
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
        var parameters = new MarketListParams
        {
            Channel = MarketListParamsChannel.Sms,
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        MarketListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class MarketListParamsChannelTest : TestBase
{
    [Theory][InlineData(MarketListParamsChannel.Sms)]
    public void Validation_Works(MarketListParamsChannel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketListParamsChannel> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketListParamsChannel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(MarketListParamsChannel.Sms)]
    public void SerializationRoundtrip_Works(MarketListParamsChannel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MarketListParamsChannel> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketListParamsChannel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MarketListParamsChannel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MarketListParamsChannel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}