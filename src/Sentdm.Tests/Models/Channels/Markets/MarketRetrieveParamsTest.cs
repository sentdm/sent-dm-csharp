using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Markets = Sentdm.Models.Channels.Markets;

namespace Sentdm.Tests.Models.Channels.Markets;

public class MarketRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new Markets::MarketRetrieveParams
        {
            Channel = Markets::Channel.Sms,Country = "US",Type = Markets::Type.TenDlc,XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        ApiEnum<string, Markets::Channel> expectedChannel = Markets::Channel.Sms;
        string expectedCountry = "US";
        ApiEnum<string, Markets::Type> expectedType = Markets::Type.TenDlc;
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedChannel, parameters.Channel);
        Assert.Equal(expectedCountry, parameters.Country);
        Assert.Equal(expectedType, parameters.Type);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new Markets::MarketRetrieveParams
        {
            Channel = Markets::Channel.Sms,Country = "US",Type = Markets::Type.TenDlc,
        };

        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new Markets::MarketRetrieveParams
        {
            Channel = Markets::Channel.Sms,Country = "US",Type = Markets::Type.TenDlc,

            // Null should be interpreted as omitted for these properties
            XProfileID = null,
        };

        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void Url_Works()
    {
        Markets::MarketRetrieveParams parameters = new()
        {
            Channel = Markets::Channel.Sms,
            Country = "US",
            Type = Markets::Type.TenDlc,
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
        Markets::MarketRetrieveParams parameters = new()
        {
            Channel = Markets::Channel.Sms,
            Country = "US",
            Type = Markets::Type.TenDlc,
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
        var parameters = new Markets::MarketRetrieveParams
        {
            Channel = Markets::Channel.Sms,
            Country = "US",
            Type = Markets::Type.TenDlc,
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Markets::MarketRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ChannelTest : TestBase
{
    [Theory][InlineData(Markets::Channel.Sms)]
    public void Validation_Works(Markets::Channel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Markets::Channel> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Markets::Channel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(Markets::Channel.Sms)]
    public void SerializationRoundtrip_Works(Markets::Channel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Markets::Channel> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Markets::Channel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Markets::Channel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Markets::Channel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TypeTest : TestBase
{
    [Theory][InlineData(Markets::Type.Local)][InlineData(Markets::Type.TollFree)][InlineData(Markets::Type.ShortCode)][InlineData(Markets::Type.Alphanumeric)][InlineData(Markets::Type.TenDlc)][InlineData(Markets::Type.Mobile)][InlineData(Markets::Type.V10Dlc)]
    public void Validation_Works(Markets::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Markets::Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Markets::Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(Markets::Type.Local)][InlineData(Markets::Type.TollFree)][InlineData(Markets::Type.ShortCode)][InlineData(Markets::Type.Alphanumeric)][InlineData(Markets::Type.TenDlc)][InlineData(Markets::Type.Mobile)][InlineData(Markets::Type.V10Dlc)]
    public void SerializationRoundtrip_Works(Markets::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Markets::Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Markets::Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Markets::Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Markets::Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}