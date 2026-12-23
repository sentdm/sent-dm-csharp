using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Voice.Agents;

namespace Sentdm.Tests.Models.Voice.Agents;

public class AgentCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new AgentCreateParams
        {
            Audio = null,Fallback = null,Greeting = "Thanks for calling Example. How can I help?",Limits = null,Name = "Receptionist",Sandbox = false,SessionType = SessionType.Text,Speech = null,Tools =
            [
                "hangup", "transfer"
            ],Transcripts = null,TransferTargets =
            [
                new()
                {
                    Kind = "number",
                    Value = "+12125550100",
                },
            ],WebsocketUrl = "wss://agent.example.com/calls",IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string expectedGreeting = "Thanks for calling Example. How can I help?";
        string expectedName = "Receptionist";
        bool expectedSandbox = false;
        ApiEnum<string, SessionType> expectedSessionType = SessionType.Text;
        List<string> expectedTools =
        [
            "hangup", "transfer"
        ];
        List<VoiceAgentPartySpec> expectedTransferTargets =
        [
            new()
            {
                Kind = "number",
                Value = "+12125550100",
            },
        ];
        string expectedWebsocketUrl = "wss://agent.example.com/calls";
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Null(parameters.Audio);
        Assert.Null(parameters.Fallback);
        Assert.Equal(expectedGreeting, parameters.Greeting);
        Assert.Null(parameters.Limits);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedSandbox, parameters.Sandbox);
        Assert.Equal(expectedSessionType, parameters.SessionType);
        Assert.Null(parameters.Speech);
        Assert.NotNull(parameters.Tools);
        Assert.Equal(expectedTools.Count, parameters.Tools.Count);
        for (int i = 0; i < expectedTools.Count; i++)
        {
            Assert.Equal(expectedTools[i], parameters.Tools[i]);
        }
        Assert.Null(parameters.Transcripts);
        Assert.NotNull(parameters.TransferTargets);
        Assert.Equal(expectedTransferTargets.Count, parameters.TransferTargets.Count);
        for (int i = 0; i < expectedTransferTargets.Count; i++)
        {
            Assert.Equal(expectedTransferTargets[i], parameters.TransferTargets[i]);
        }
        Assert.Equal(expectedWebsocketUrl, parameters.WebsocketUrl);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new AgentCreateParams
        {
            Audio = null,Fallback = null,Greeting = "Thanks for calling Example. How can I help?",Limits = null,Speech = null,Tools =
            [
                "hangup", "transfer"
            ],Transcripts = null,TransferTargets =
            [
                new()
                {
                    Kind = "number",
                    Value = "+12125550100",
                },
            ],WebsocketUrl = "wss://agent.example.com/calls",
        };

        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.SessionType);
        Assert.False(parameters.RawBodyData.ContainsKey("session_type"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new AgentCreateParams
        {
            Audio = null,Fallback = null,Greeting = "Thanks for calling Example. How can I help?",Limits = null,Speech = null,Tools =
            [
                "hangup", "transfer"
            ],Transcripts = null,TransferTargets =
            [
                new()
                {
                    Kind = "number",
                    Value = "+12125550100",
                },
            ],WebsocketUrl = "wss://agent.example.com/calls",

            // Null should be interpreted as omitted for these properties
            Name = null,Sandbox = null,SessionType = null,IdempotencyKey = null,XProfileID = null,
        };

        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.SessionType);
        Assert.False(parameters.RawBodyData.ContainsKey("session_type"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new AgentCreateParams
        {
            Name = "Receptionist",Sandbox = false,SessionType = SessionType.Text,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.Audio);
        Assert.False(parameters.RawBodyData.ContainsKey("audio"));Assert.Null(parameters.Fallback);
        Assert.False(parameters.RawBodyData.ContainsKey("fallback"));Assert.Null(parameters.Greeting);
        Assert.False(parameters.RawBodyData.ContainsKey("greeting"));Assert.Null(parameters.Limits);
        Assert.False(parameters.RawBodyData.ContainsKey("limits"));Assert.Null(parameters.Speech);
        Assert.False(parameters.RawBodyData.ContainsKey("speech"));Assert.Null(parameters.Tools);
        Assert.False(parameters.RawBodyData.ContainsKey("tools"));Assert.Null(parameters.Transcripts);
        Assert.False(parameters.RawBodyData.ContainsKey("transcripts"));Assert.Null(parameters.TransferTargets);
        Assert.False(parameters.RawBodyData.ContainsKey("transfer_targets"));Assert.Null(parameters.WebsocketUrl);
        Assert.False(parameters.RawBodyData.ContainsKey("websocket_url"));

    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {


        var parameters = new AgentCreateParams
        {
            Name = "Receptionist",Sandbox = false,SessionType = SessionType.Text,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            Audio = null,Fallback = null,Greeting = null,Limits = null,Speech = null,Tools = null,Transcripts = null,TransferTargets = null,WebsocketUrl = null,
        };

        Assert.Null(parameters.Audio);
        Assert.True(parameters.RawBodyData.ContainsKey("audio"));Assert.Null(parameters.Fallback);
        Assert.True(parameters.RawBodyData.ContainsKey("fallback"));Assert.Null(parameters.Greeting);
        Assert.True(parameters.RawBodyData.ContainsKey("greeting"));Assert.Null(parameters.Limits);
        Assert.True(parameters.RawBodyData.ContainsKey("limits"));Assert.Null(parameters.Speech);
        Assert.True(parameters.RawBodyData.ContainsKey("speech"));Assert.Null(parameters.Tools);
        Assert.True(parameters.RawBodyData.ContainsKey("tools"));Assert.Null(parameters.Transcripts);
        Assert.True(parameters.RawBodyData.ContainsKey("transcripts"));Assert.Null(parameters.TransferTargets);
        Assert.True(parameters.RawBodyData.ContainsKey("transfer_targets"));Assert.Null(parameters.WebsocketUrl);
        Assert.True(parameters.RawBodyData.ContainsKey("websocket_url"));

    }

    [Fact]
    public void Url_Works()
    {
        AgentCreateParams parameters = new();

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/voice/agents"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        AgentCreateParams parameters = new()
        {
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
        var parameters = new AgentCreateParams
        {
            Audio = null,
            Fallback = null,
            Greeting = "Thanks for calling Example. How can I help?",
            Limits = null,
            Name = "Receptionist",
            Sandbox = false,
            SessionType = SessionType.Text,
            Speech = null,
            Tools =
            [
                "hangup", "transfer"
            ],
            Transcripts = null,
            TransferTargets =
            [
                new()
                {
                    Kind = "number",
                    Value = "+12125550100",
                },
            ],
            WebsocketUrl = "wss://agent.example.com/calls",
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        AgentCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class AudioTest : TestBase
{
    [Fact]
    public void VoiceAgentAudioSpecValidationWorks()
    {
        Audio value = new VoiceAgentAudioSpec() { SampleRate = 0 };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Audio value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void VoiceAgentAudioSpecSerializationRoundtripWorks()
    {
        Audio value = new VoiceAgentAudioSpec() { SampleRate = 0 };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Audio>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Audio value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Audio>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class FallbackTest : TestBase
{
    [Fact]
    public void VoiceAgentPartySpecValidationWorks()
    {
        Fallback value = new VoiceAgentPartySpec()
        {
            Kind = "kind",
            Value = "value",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Fallback value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void VoiceAgentPartySpecSerializationRoundtripWorks()
    {
        Fallback value = new VoiceAgentPartySpec()
        {
            Kind = "kind",
            Value = "value",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Fallback>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Fallback value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Fallback>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class LimitsTest : TestBase
{
    [Fact]
    public void VoiceAgentLimitsSpecValidationWorks()
    {
        Limits value = new VoiceAgentLimitsSpec()
        {
            AllowedCountries =
            [
                "string"
            ],
            MaxCallSeconds = 60,
            MaxConcurrentCalls = 1,
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Limits value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void VoiceAgentLimitsSpecSerializationRoundtripWorks()
    {
        Limits value = new VoiceAgentLimitsSpec()
        {
            AllowedCountries =
            [
                "string"
            ],
            MaxCallSeconds = 60,
            MaxConcurrentCalls = 1,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Limits>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Limits value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Limits>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SessionTypeTest : TestBase
{
    [Theory][InlineData(SessionType.Text)][InlineData(SessionType.Audio)]
    public void Validation_Works(SessionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SessionType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SessionType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(SessionType.Text)][InlineData(SessionType.Audio)]
    public void SerializationRoundtrip_Works(SessionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SessionType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SessionType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SessionType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SessionType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SpeechTest : TestBase
{
    [Fact]
    public void VoiceAgentSpeechSpecValidationWorks()
    {
        Speech value = new VoiceAgentSpeechSpec()
        {
            Language = "language",
            Setting = "setting",
            Voice = "voice",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Speech value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void VoiceAgentSpeechSpecSerializationRoundtripWorks()
    {
        Speech value = new VoiceAgentSpeechSpec()
        {
            Language = "language",
            Setting = "setting",
            Voice = "voice",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Speech>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Speech value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Speech>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TranscriptsTest : TestBase
{
    [Fact]
    public void VoiceAgentTranscriptsSpecValidationWorks()
    {
        Transcripts value = new VoiceAgentTranscriptsSpec()
        {
            RetentionDays = 1,
            Store = true,
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Transcripts value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void VoiceAgentTranscriptsSpecSerializationRoundtripWorks()
    {
        Transcripts value = new VoiceAgentTranscriptsSpec()
        {
            RetentionDays = 1,
            Store = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Transcripts>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Transcripts value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Transcripts>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}