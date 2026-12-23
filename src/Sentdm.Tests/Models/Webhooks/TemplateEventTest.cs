using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Webhooks;

public class TemplateEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateEvent
        {
            Event = "event",Field = "field",Payload = new WebhookTemplateEventPayload(

            )
            {
                Status = "status",
                WhatsappTemplateID = "whatsapp_template_id",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                Category = "category",
                Channel = "channel",
                Language = "language",
                Reason = "reason",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                Version = 0,
            },RequestID = "request_id",Timestamp = "timestamp",
        };

        string expectedEvent = "event";
        string expectedField = "field";
        TemplateEventPayload expectedPayload = new WebhookTemplateEventPayload()
        {
            Status = "status",
            WhatsappTemplateID = "whatsapp_template_id",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            Category = "category",
            Channel = "channel",
            Language = "language",
            Reason = "reason",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
            Version = 0,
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
        var model = new TemplateEvent
        {
            Event = "event",Field = "field",Payload = new WebhookTemplateEventPayload(

            )
            {
                Status = "status",
                WhatsappTemplateID = "whatsapp_template_id",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                Category = "category",
                Channel = "channel",
                Language = "language",
                Reason = "reason",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                Version = 0,
            },RequestID = "request_id",Timestamp = "timestamp",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateEvent>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateEvent
        {
            Event = "event",Field = "field",Payload = new WebhookTemplateEventPayload(

            )
            {
                Status = "status",
                WhatsappTemplateID = "whatsapp_template_id",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                Category = "category",
                Channel = "channel",
                Language = "language",
                Reason = "reason",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                Version = 0,
            },RequestID = "request_id",Timestamp = "timestamp",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateEvent>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedEvent = "event";
        string expectedField = "field";
        TemplateEventPayload expectedPayload = new WebhookTemplateEventPayload()
        {
            Status = "status",
            WhatsappTemplateID = "whatsapp_template_id",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            Category = "category",
            Channel = "channel",
            Language = "language",
            Reason = "reason",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
            Version = 0,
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
        var model = new TemplateEvent
        {
            Event = "event",Field = "field",Payload = new WebhookTemplateEventPayload(

            )
            {
                Status = "status",
                WhatsappTemplateID = "whatsapp_template_id",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                Category = "category",
                Channel = "channel",
                Language = "language",
                Reason = "reason",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                Version = 0,
            },RequestID = "request_id",Timestamp = "timestamp",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateEvent
        {
            Event = "event",Payload = new WebhookTemplateEventPayload()
            {
                Status = "status",
                WhatsappTemplateID = "whatsapp_template_id",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                Category = "category",
                Channel = "channel",
                Language = "language",
                Reason = "reason",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                Version = 0,
            },RequestID = "request_id",
        };

        Assert.Null(model.Field);
        Assert.False(model.RawData.ContainsKey("field"));Assert.Null(model.Timestamp);
        Assert.False(model.RawData.ContainsKey("timestamp"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateEvent
        {
            Event = "event",Payload = new WebhookTemplateEventPayload()
            {
                Status = "status",
                WhatsappTemplateID = "whatsapp_template_id",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                Category = "category",
                Channel = "channel",
                Language = "language",
                Reason = "reason",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                Version = 0,
            },RequestID = "request_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TemplateEvent
        {
            Event = "event",Payload = new WebhookTemplateEventPayload()
            {
                Status = "status",
                WhatsappTemplateID = "whatsapp_template_id",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                Category = "category",
                Channel = "channel",
                Language = "language",
                Reason = "reason",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                Version = 0,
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
        var model = new TemplateEvent
        {
            Event = "event",Payload = new WebhookTemplateEventPayload()
            {
                Status = "status",
                WhatsappTemplateID = "whatsapp_template_id",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                Category = "category",
                Channel = "channel",
                Language = "language",
                Reason = "reason",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                Version = 0,
            },RequestID = "request_id",

            // Null should be interpreted as omitted for these properties
            Field = null,Timestamp = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateEvent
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
        var model = new TemplateEvent
        {
            Field = "field",Timestamp = "timestamp",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplateEvent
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
        var model = new TemplateEvent
        {
            Field = "field",Timestamp = "timestamp",

            Event = null,Payload = null,RequestID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateEvent
        {
            Event = "event",Field = "field",Payload = new WebhookTemplateEventPayload(

            )
            {
                Status = "status",
                WhatsappTemplateID = "whatsapp_template_id",
                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                Category = "category",
                Channel = "channel",
                Language = "language",
                Reason = "reason",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                Version = 0,
            },RequestID = "request_id",Timestamp = "timestamp",
        };

        TemplateEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateEventPayloadTest : TestBase
{
    [Fact]
    public void TemplateEventValidationWorks()
    {
        TemplateEventPayload value = new WebhookTemplateEventPayload()
        {
            Status = "status",
            WhatsappTemplateID = "whatsapp_template_id",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            Category = "category",
            Channel = "channel",
            Language = "language",
            Reason = "reason",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
            Version = 0,
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        TemplateEventPayload value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void TemplateEventSerializationRoundtripWorks()
    {
        TemplateEventPayload value = new WebhookTemplateEventPayload()
        {
            Status = "status",
            WhatsappTemplateID = "whatsapp_template_id",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            Category = "category",
            Channel = "channel",
            Language = "language",
            Reason = "reason",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
            Version = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateEventPayload>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        TemplateEventPayload value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateEventPayload>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}