using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Calls = Sentdm.Models.Voice.Calls;

namespace Sentdm.Tests.Models.Voice.Calls;

public class CallRecordParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new Calls::CallRecordParams
        {
            ID = "call_9f2ab000-0000-4000-8000-000000000001",Action = Calls::Action.Start,Sandbox = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string expectedID = "call_9f2ab000-0000-4000-8000-000000000001";
        ApiEnum<string, Calls::Action> expectedAction = Calls::Action.Start;
        bool expectedSandbox = false;
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedAction, parameters.Action);
        Assert.Equal(expectedSandbox, parameters.Sandbox);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new Calls::CallRecordParams
        {
            ID = "call_9f2ab000-0000-4000-8000-000000000001",
        };

        Assert.Null(parameters.Action);
        Assert.False(parameters.RawBodyData.ContainsKey("action"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new Calls::CallRecordParams
        {
            ID = "call_9f2ab000-0000-4000-8000-000000000001",

            // Null should be interpreted as omitted for these properties
            Action = null,Sandbox = null,IdempotencyKey = null,XProfileID = null,
        };

        Assert.Null(parameters.Action);
        Assert.False(parameters.RawBodyData.ContainsKey("action"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void Url_Works()
    {
        Calls::CallRecordParams parameters = new()
        {
            ID = "call_9f2ab000-0000-4000-8000-000000000001"
        };

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/voice/calls/call_9f2ab000-0000-4000-8000-000000000001/recordings"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        Calls::CallRecordParams parameters = new()
        {
            ID = "call_9f2ab000-0000-4000-8000-000000000001",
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
        var parameters = new Calls::CallRecordParams
        {
            ID = "call_9f2ab000-0000-4000-8000-000000000001",
            Action = Calls::Action.Start,
            Sandbox = false,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Calls::CallRecordParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ActionTest : TestBase
{
    [Theory][InlineData(Calls::Action.Start)][InlineData(Calls::Action.Stop)]
    public void Validation_Works(Calls::Action rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Calls::Action> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Calls::Action>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(Calls::Action.Start)][InlineData(Calls::Action.Stop)]
    public void SerializationRoundtrip_Works(Calls::Action rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Calls::Action> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Calls::Action>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Calls::Action>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Calls::Action>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}