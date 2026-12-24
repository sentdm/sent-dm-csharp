using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Channels.Voice;

namespace Sentdm.Tests.Models.Channels.Voice;

public class VoiceCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new VoiceCreateParams
        {
            Body = new()
            {
                Sandbox = true,
                CallbackUrl = "https://example.com/voice",
                AgentID = null,
                AreaCode = null,
                DefaultForAppCalls = false,
                Number = "+12125550100",
            },
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Body expectedBody = new()
        {
            Sandbox = true,
            CallbackUrl = "https://example.com/voice",
            AgentID = null,
            AreaCode = null,
            DefaultForAppCalls = false,
            Number = "+12125550100",
        };
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedBody, parameters.Body);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new VoiceCreateParams
        {
            Body = new()
            {
                Sandbox = true,
                CallbackUrl = "https://example.com/voice",
                AgentID = null,
                AreaCode = null,
                DefaultForAppCalls = false,
                Number = "+12125550100",
            },
        };

        Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));
        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new VoiceCreateParams
        {
            Body = new()
            {
                Sandbox = true,
                CallbackUrl = "https://example.com/voice",
                AgentID = null,
                AreaCode = null,
                DefaultForAppCalls = false,
                Number = "+12125550100",
            },

            // Null should be interpreted as omitted for these properties
            IdempotencyKey = null,
            XProfileID = null,
        };

        Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));
        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));
    }

    [Fact]
    public void Url_Works()
    {
        VoiceCreateParams parameters = new()
        {
            Body = new()
            {
                Sandbox = true,
                CallbackUrl = "https://example.com/voice",
                AgentID = null,
                AreaCode = null,
                DefaultForAppCalls = false,
                Number = "+12125550100",
            },
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/channels/voice"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        VoiceCreateParams parameters = new()
        {
            Body = new()
            {
                Sandbox = true,
                CallbackUrl = "https://example.com/voice",
                AgentID = null,
                AreaCode = null,
                DefaultForAppCalls = false,
                Number = "+12125550100",
            },
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "My API Key" });

        Assert.Equal(["req_abc123_retry1"], requestMessage.Headers.GetValues("Idempotency-Key"));
        Assert.Equal(
            ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
            requestMessage.Headers.GetValues("x-profile-id")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new VoiceCreateParams
        {
            Body = new()
            {
                Sandbox = true,
                CallbackUrl = "https://example.com/voice",
                AgentID = null,
                AreaCode = null,
                DefaultForAppCalls = false,
                Number = "+12125550100",
            },
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        VoiceCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class BodyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Body
        {
            Sandbox = true,
            AgentID = null,
            AreaCode = null,
            CallbackUrl = "https://example.com/voice",
            DefaultForAppCalls = false,
            Number = "+12125550100",
        };

        bool expectedSandbox = true;
        string expectedCallbackUrl = "https://example.com/voice";
        bool expectedDefaultForAppCalls = false;
        string expectedNumber = "+12125550100";

        Assert.Equal(expectedSandbox, model.Sandbox);
        Assert.Null(model.AgentID);
        Assert.Null(model.AreaCode);
        Assert.Equal(expectedCallbackUrl, model.CallbackUrl);
        Assert.Equal(expectedDefaultForAppCalls, model.DefaultForAppCalls);
        Assert.Equal(expectedNumber, model.Number);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Body
        {
            Sandbox = true,
            AgentID = null,
            AreaCode = null,
            CallbackUrl = "https://example.com/voice",
            DefaultForAppCalls = false,
            Number = "+12125550100",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Body>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Body
        {
            Sandbox = true,
            AgentID = null,
            AreaCode = null,
            CallbackUrl = "https://example.com/voice",
            DefaultForAppCalls = false,
            Number = "+12125550100",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Body>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        bool expectedSandbox = true;
        string expectedCallbackUrl = "https://example.com/voice";
        bool expectedDefaultForAppCalls = false;
        string expectedNumber = "+12125550100";

        Assert.Equal(expectedSandbox, deserialized.Sandbox);
        Assert.Null(deserialized.AgentID);
        Assert.Null(deserialized.AreaCode);
        Assert.Equal(expectedCallbackUrl, deserialized.CallbackUrl);
        Assert.Equal(expectedDefaultForAppCalls, deserialized.DefaultForAppCalls);
        Assert.Equal(expectedNumber, deserialized.Number);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Body
        {
            Sandbox = true,
            AgentID = null,
            AreaCode = null,
            CallbackUrl = "https://example.com/voice",
            DefaultForAppCalls = false,
            Number = "+12125550100",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Body
        {
            AgentID = null,
            AreaCode = null,
            CallbackUrl = "https://example.com/voice",
            DefaultForAppCalls = false,
            Number = "+12125550100",
        };

        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Body
        {
            AgentID = null,
            AreaCode = null,
            CallbackUrl = "https://example.com/voice",
            DefaultForAppCalls = false,
            Number = "+12125550100",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Body
        {
            AgentID = null,
            AreaCode = null,
            CallbackUrl = "https://example.com/voice",
            DefaultForAppCalls = false,
            Number = "+12125550100",

            // Null should be interpreted as omitted for these properties
            Sandbox = null,
        };

        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Body
        {
            AgentID = null,
            AreaCode = null,
            CallbackUrl = "https://example.com/voice",
            DefaultForAppCalls = false,
            Number = "+12125550100",

            // Null should be interpreted as omitted for these properties
            Sandbox = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Body { Sandbox = true };

        Assert.Null(model.AgentID);
        Assert.False(model.RawData.ContainsKey("agent_id"));
        Assert.Null(model.AreaCode);
        Assert.False(model.RawData.ContainsKey("area_code"));
        Assert.Null(model.CallbackUrl);
        Assert.False(model.RawData.ContainsKey("callback_url"));
        Assert.Null(model.DefaultForAppCalls);
        Assert.False(model.RawData.ContainsKey("default_for_app_calls"));
        Assert.Null(model.Number);
        Assert.False(model.RawData.ContainsKey("number"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Body { Sandbox = true };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Body
        {
            Sandbox = true,

            AgentID = null,
            AreaCode = null,
            CallbackUrl = null,
            DefaultForAppCalls = null,
            Number = null,
        };

        Assert.Null(model.AgentID);
        Assert.True(model.RawData.ContainsKey("agent_id"));
        Assert.Null(model.AreaCode);
        Assert.True(model.RawData.ContainsKey("area_code"));
        Assert.Null(model.CallbackUrl);
        Assert.True(model.RawData.ContainsKey("callback_url"));
        Assert.Null(model.DefaultForAppCalls);
        Assert.True(model.RawData.ContainsKey("default_for_app_calls"));
        Assert.Null(model.Number);
        Assert.True(model.RawData.ContainsKey("number"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Body
        {
            Sandbox = true,

            AgentID = null,
            AreaCode = null,
            CallbackUrl = null,
            DefaultForAppCalls = null,
            Number = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Body
        {
            Sandbox = true,
            AgentID = null,
            AreaCode = null,
            CallbackUrl = "https://example.com/voice",
            DefaultForAppCalls = false,
            Number = "+12125550100",
        };

        Body copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class IntersectionMember1Test : TestBase
{
    [Fact]
    public void CallbackUrlValidationWorks()
    {
        IntersectionMember1 value = new CallbackUrl("P");
        value.Validate();
    }

    [Fact]
    public void AgentIDValidationWorks()
    {
        IntersectionMember1 value = new AgentID("P");
        value.Validate();
    }

    [Fact]
    public void CallbackUrlSerializationRoundtripWorks()
    {
        IntersectionMember1 value = new CallbackUrl("P");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentIDSerializationRoundtripWorks()
    {
        IntersectionMember1 value = new AgentID("P");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CallbackUrlTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CallbackUrl { CallbackUrlValue = "P" };

        string expectedCallbackUrlValue = "P";

        Assert.Equal(expectedCallbackUrlValue, model.CallbackUrlValue);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CallbackUrl { CallbackUrlValue = "P" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CallbackUrl>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CallbackUrl { CallbackUrlValue = "P" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CallbackUrl>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCallbackUrlValue = "P";

        Assert.Equal(expectedCallbackUrlValue, deserialized.CallbackUrlValue);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CallbackUrl { CallbackUrlValue = "P" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CallbackUrl { CallbackUrlValue = "P" };

        CallbackUrl copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AgentIDTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AgentID { AgentIDValue = "P" };

        string expectedAgentIDValue = "P";

        Assert.Equal(expectedAgentIDValue, model.AgentIDValue);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AgentID { AgentIDValue = "P" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AgentID>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AgentID { AgentIDValue = "P" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AgentID>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAgentIDValue = "P";

        Assert.Equal(expectedAgentIDValue, deserialized.AgentIDValue);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AgentID { AgentIDValue = "P" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AgentID { AgentIDValue = "P" };

        AgentID copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestPropertiesTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties
            {
                AgentID = null,
                AreaCode = null,
                CallbackUrl = "https://example.com/voice",
                DefaultForAppCalls = false,
                Number = "+12125550100",
            };

        string expectedCallbackUrl = "https://example.com/voice";
        bool expectedDefaultForAppCalls = false;
        string expectedNumber = "+12125550100";

        Assert.Null(model.AgentID);
        Assert.Null(model.AreaCode);
        Assert.Equal(expectedCallbackUrl, model.CallbackUrl);
        Assert.Equal(expectedDefaultForAppCalls, model.DefaultForAppCalls);
        Assert.Equal(expectedNumber, model.Number);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties
            {
                AgentID = null,
                AreaCode = null,
                CallbackUrl = "https://example.com/voice",
                DefaultForAppCalls = false,
                Number = "+12125550100",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties
            {
                AgentID = null,
                AreaCode = null,
                CallbackUrl = "https://example.com/voice",
                DefaultForAppCalls = false,
                Number = "+12125550100",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedCallbackUrl = "https://example.com/voice";
        bool expectedDefaultForAppCalls = false;
        string expectedNumber = "+12125550100";

        Assert.Null(deserialized.AgentID);
        Assert.Null(deserialized.AreaCode);
        Assert.Equal(expectedCallbackUrl, deserialized.CallbackUrl);
        Assert.Equal(expectedDefaultForAppCalls, deserialized.DefaultForAppCalls);
        Assert.Equal(expectedNumber, deserialized.Number);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties
            {
                AgentID = null,
                AreaCode = null,
                CallbackUrl = "https://example.com/voice",
                DefaultForAppCalls = false,
                Number = "+12125550100",
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties
            { };

        Assert.Null(model.AgentID);
        Assert.False(model.RawData.ContainsKey("agent_id"));
        Assert.Null(model.AreaCode);
        Assert.False(model.RawData.ContainsKey("area_code"));
        Assert.Null(model.CallbackUrl);
        Assert.False(model.RawData.ContainsKey("callback_url"));
        Assert.Null(model.DefaultForAppCalls);
        Assert.False(model.RawData.ContainsKey("default_for_app_calls"));
        Assert.Null(model.Number);
        Assert.False(model.RawData.ContainsKey("number"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties
            { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties
            {
                AgentID = null,
                AreaCode = null,
                CallbackUrl = null,
                DefaultForAppCalls = null,
                Number = null,
            };

        Assert.Null(model.AgentID);
        Assert.True(model.RawData.ContainsKey("agent_id"));
        Assert.Null(model.AreaCode);
        Assert.True(model.RawData.ContainsKey("area_code"));
        Assert.Null(model.CallbackUrl);
        Assert.True(model.RawData.ContainsKey("callback_url"));
        Assert.Null(model.DefaultForAppCalls);
        Assert.True(model.RawData.ContainsKey("default_for_app_calls"));
        Assert.Null(model.Number);
        Assert.True(model.RawData.ContainsKey("number"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties
            {
                AgentID = null,
                AreaCode = null,
                CallbackUrl = null,
                DefaultForAppCalls = null,
                Number = null,
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties
            {
                AgentID = null,
                AreaCode = null,
                CallbackUrl = "https://example.com/voice",
                DefaultForAppCalls = false,
                Number = "+12125550100",
            };

        SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties copied =
            new(model);

        Assert.Equal(model, copied);
    }
}
