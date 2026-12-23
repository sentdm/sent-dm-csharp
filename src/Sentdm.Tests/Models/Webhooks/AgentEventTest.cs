using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Webhooks;

public class AgentEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AgentEvent
        {
            Event = "event",Field = "field",Payload = new AgentEventPayload()
            {
                EventID = "event_id",
                OccurredAt = "occurred_at",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Actor = "actor",
                AgentID = "agent_id",
                AgentName = "agent_name",
                AgentVersion = 0,
                ContactID = "contact_id",
                ContactPhoneNumber = "contact_phone_number",
                Data = JsonSerializer.Deserialize<JsonElement>("{}"),
                InstanceID = "instance_id",
                Sequence = 0,
            },RequestID = "request_id",Timestamp = "timestamp",
        };

        string expectedEvent = "event";
        string expectedField = "field";
        Payload expectedPayload = new AgentEventPayload()
        {
            EventID = "event_id",
            OccurredAt = "occurred_at",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Actor = "actor",
            AgentID = "agent_id",
            AgentName = "agent_name",
            AgentVersion = 0,
            ContactID = "contact_id",
            ContactPhoneNumber = "contact_phone_number",
            Data = JsonSerializer.Deserialize<JsonElement>("{}"),
            InstanceID = "instance_id",
            Sequence = 0,
        };
        string expectedRequestID = "request_id";
        string expectedTimestamp = "timestamp";

        Assert.Equal(expectedEvent, model.Event);
        Assert.Equal(expectedField, model.Field);
        Assert.Equal(expectedPayload, model.Payload);
        Assert.Equal(expectedRequestID, model.RequestID);
        Assert.Equal(expectedTimestamp, model.Timestamp);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AgentEvent
        {
            Event = "event",Field = "field",Payload = new AgentEventPayload()
            {
                EventID = "event_id",
                OccurredAt = "occurred_at",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Actor = "actor",
                AgentID = "agent_id",
                AgentName = "agent_name",
                AgentVersion = 0,
                ContactID = "contact_id",
                ContactPhoneNumber = "contact_phone_number",
                Data = JsonSerializer.Deserialize<JsonElement>("{}"),
                InstanceID = "instance_id",
                Sequence = 0,
            },RequestID = "request_id",Timestamp = "timestamp",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AgentEvent>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AgentEvent
        {
            Event = "event",Field = "field",Payload = new AgentEventPayload()
            {
                EventID = "event_id",
                OccurredAt = "occurred_at",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Actor = "actor",
                AgentID = "agent_id",
                AgentName = "agent_name",
                AgentVersion = 0,
                ContactID = "contact_id",
                ContactPhoneNumber = "contact_phone_number",
                Data = JsonSerializer.Deserialize<JsonElement>("{}"),
                InstanceID = "instance_id",
                Sequence = 0,
            },RequestID = "request_id",Timestamp = "timestamp",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AgentEvent>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedEvent = "event";
        string expectedField = "field";
        Payload expectedPayload = new AgentEventPayload()
        {
            EventID = "event_id",
            OccurredAt = "occurred_at",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Actor = "actor",
            AgentID = "agent_id",
            AgentName = "agent_name",
            AgentVersion = 0,
            ContactID = "contact_id",
            ContactPhoneNumber = "contact_phone_number",
            Data = JsonSerializer.Deserialize<JsonElement>("{}"),
            InstanceID = "instance_id",
            Sequence = 0,
        };
        string expectedRequestID = "request_id";
        string expectedTimestamp = "timestamp";

        Assert.Equal(expectedEvent, deserialized.Event);
        Assert.Equal(expectedField, deserialized.Field);
        Assert.Equal(expectedPayload, deserialized.Payload);
        Assert.Equal(expectedRequestID, deserialized.RequestID);
        Assert.Equal(expectedTimestamp, deserialized.Timestamp);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AgentEvent
        {
            Event = "event",Field = "field",Payload = new AgentEventPayload()
            {
                EventID = "event_id",
                OccurredAt = "occurred_at",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Actor = "actor",
                AgentID = "agent_id",
                AgentName = "agent_name",
                AgentVersion = 0,
                ContactID = "contact_id",
                ContactPhoneNumber = "contact_phone_number",
                Data = JsonSerializer.Deserialize<JsonElement>("{}"),
                InstanceID = "instance_id",
                Sequence = 0,
            },RequestID = "request_id",Timestamp = "timestamp",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AgentEvent
        {
            Event = "event",Payload = new AgentEventPayload()
            {
                EventID = "event_id",
                OccurredAt = "occurred_at",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Actor = "actor",
                AgentID = "agent_id",
                AgentName = "agent_name",
                AgentVersion = 0,
                ContactID = "contact_id",
                ContactPhoneNumber = "contact_phone_number",
                Data = JsonSerializer.Deserialize<JsonElement>("{}"),
                InstanceID = "instance_id",
                Sequence = 0,
            },RequestID = "request_id",
        };

        Assert.Null(model.Field);
        Assert.False(model.RawData.ContainsKey("field"));Assert.Null(model.Timestamp);
        Assert.False(model.RawData.ContainsKey("timestamp"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new AgentEvent
        {
            Event = "event",Payload = new AgentEventPayload()
            {
                EventID = "event_id",
                OccurredAt = "occurred_at",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Actor = "actor",
                AgentID = "agent_id",
                AgentName = "agent_name",
                AgentVersion = 0,
                ContactID = "contact_id",
                ContactPhoneNumber = "contact_phone_number",
                Data = JsonSerializer.Deserialize<JsonElement>("{}"),
                InstanceID = "instance_id",
                Sequence = 0,
            },RequestID = "request_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new AgentEvent
        {
            Event = "event",Payload = new AgentEventPayload()
            {
                EventID = "event_id",
                OccurredAt = "occurred_at",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Actor = "actor",
                AgentID = "agent_id",
                AgentName = "agent_name",
                AgentVersion = 0,
                ContactID = "contact_id",
                ContactPhoneNumber = "contact_phone_number",
                Data = JsonSerializer.Deserialize<JsonElement>("{}"),
                InstanceID = "instance_id",
                Sequence = 0,
            },RequestID = "request_id",

            // Null should be interpreted as omitted for these properties
            Field = null,Timestamp = null,
        };

        Assert.Null(model.Field);
        Assert.False(model.RawData.ContainsKey("field"));Assert.Null(model.Timestamp);
        Assert.False(model.RawData.ContainsKey("timestamp"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AgentEvent
        {
            Event = "event",Payload = new AgentEventPayload()
            {
                EventID = "event_id",
                OccurredAt = "occurred_at",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Actor = "actor",
                AgentID = "agent_id",
                AgentName = "agent_name",
                AgentVersion = 0,
                ContactID = "contact_id",
                ContactPhoneNumber = "contact_phone_number",
                Data = JsonSerializer.Deserialize<JsonElement>("{}"),
                InstanceID = "instance_id",
                Sequence = 0,
            },RequestID = "request_id",

            // Null should be interpreted as omitted for these properties
            Field = null,Timestamp = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AgentEvent
        {
            Field = "field",Timestamp = "timestamp",
        };

        Assert.Null(model.Event);
        Assert.False(model.RawData.ContainsKey("event"));Assert.Null(model.Payload);
        Assert.False(model.RawData.ContainsKey("payload"));Assert.Null(model.RequestID);
        Assert.False(model.RawData.ContainsKey("request_id"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AgentEvent
        {
            Field = "field",Timestamp = "timestamp",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AgentEvent
        {
            Field = "field",Timestamp = "timestamp",

            Event = null,Payload = null,RequestID = null,
        };

        Assert.Null(model.Event);
        Assert.True(model.RawData.ContainsKey("event"));Assert.Null(model.Payload);
        Assert.True(model.RawData.ContainsKey("payload"));Assert.Null(model.RequestID);
        Assert.True(model.RawData.ContainsKey("request_id"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AgentEvent
        {
            Field = "field",Timestamp = "timestamp",

            Event = null,Payload = null,RequestID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AgentEvent
        {
            Event = "event",Field = "field",Payload = new AgentEventPayload()
            {
                EventID = "event_id",
                OccurredAt = "occurred_at",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Actor = "actor",
                AgentID = "agent_id",
                AgentName = "agent_name",
                AgentVersion = 0,
                ContactID = "contact_id",
                ContactPhoneNumber = "contact_phone_number",
                Data = JsonSerializer.Deserialize<JsonElement>("{}"),
                InstanceID = "instance_id",
                Sequence = 0,
            },RequestID = "request_id",Timestamp = "timestamp",
        };

        AgentEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PayloadTest : TestBase
{
    [Fact]
    public void AgentEventValidationWorks()
    {
        Payload value = new AgentEventPayload()
        {
            EventID = "event_id",
            OccurredAt = "occurred_at",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Actor = "actor",
            AgentID = "agent_id",
            AgentName = "agent_name",
            AgentVersion = 0,
            ContactID = "contact_id",
            ContactPhoneNumber = "contact_phone_number",
            Data = JsonSerializer.Deserialize<JsonElement>("{}"),
            InstanceID = "instance_id",
            Sequence = 0,
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Payload value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void AgentEventSerializationRoundtripWorks()
    {
        Payload value = new AgentEventPayload()
        {
            EventID = "event_id",
            OccurredAt = "occurred_at",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Actor = "actor",
            AgentID = "agent_id",
            AgentName = "agent_name",
            AgentVersion = 0,
            ContactID = "contact_id",
            ContactPhoneNumber = "contact_phone_number",
            Data = JsonSerializer.Deserialize<JsonElement>("{}"),
            InstanceID = "instance_id",
            Sequence = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Payload>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Payload value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Payload>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}