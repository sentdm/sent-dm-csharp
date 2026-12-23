using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Webhooks;

public class WebhookInboundMessageEventPayloadTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new WebhookInboundMessageEventPayload
        {
            InboundNumber = "inbound_number",ReceivedAt = "received_at",AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Channel = "channel",Currency = "currency",FlowResponse = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flow_id",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Media =
            [
                new()
                {
                    HashSha256 = "hash_sha256",
                    MimeType = "mime_type",
                    SizeBytes = 0,
                    Url = "url",
                },
            ],MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",OutboundNumber = "outbound_number",Price = 0,Referral = JsonSerializer.Deserialize<JsonElement>("{}"),Segments = 0,SentAgentID = "sent_agent_id",SentInstanceID = "sent_instance_id",Text = "text",UpdatedAt = "updated_at",
        };

        string expectedInboundNumber = "inbound_number";
        string expectedReceivedAt = "received_at";
        string expectedAccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedChannel = "channel";
        string expectedCurrency = "currency";
        FlowResponse expectedFlowResponse = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(

        )
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
            FlowID = "flow_id",
            InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };
        List<InboundMedia> expectedMedia =
        [
            new()
            {
                HashSha256 = "hash_sha256",
                MimeType = "mime_type",
                SizeBytes = 0,
                Url = "url",
            },
        ];
        string expectedMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedOutboundNumber = "outbound_number";
        double expectedPrice = 0;
        Referral expectedReferral = JsonSerializer.Deserialize<JsonElement>("{}");
        int expectedSegments = 0;
        string expectedSentAgentID = "sent_agent_id";
        string expectedSentInstanceID = "sent_instance_id";
        string expectedText = "text";
        string expectedUpdatedAt = "updated_at";

        Assert.Equal(expectedInboundNumber, model.InboundNumber);
        Assert.Equal(expectedReceivedAt, model.ReceivedAt);
        Assert.Equal(expectedAccountID, model.AccountID);
        Assert.Equal(expectedChannel, model.Channel);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedFlowResponse, model.FlowResponse);
        Assert.NotNull(model.Media);
        Assert.Equal(expectedMedia.Count, model.Media.Count);
        for (int i = 0; i < expectedMedia.Count; i++)
        {
            Assert.Equal(expectedMedia[i], model.Media[i]);
        }
        Assert.Equal(expectedMessageID, model.MessageID);
        Assert.Equal(expectedOutboundNumber, model.OutboundNumber);
        Assert.Equal(expectedPrice, model.Price);
        Assert.Equal(expectedReferral, model.Referral);
        Assert.Equal(expectedSegments, model.Segments);
        Assert.Equal(expectedSentAgentID, model.SentAgentID);
        Assert.Equal(expectedSentInstanceID, model.SentInstanceID);
        Assert.Equal(expectedText, model.Text);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new WebhookInboundMessageEventPayload
        {
            InboundNumber = "inbound_number",ReceivedAt = "received_at",AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Channel = "channel",Currency = "currency",FlowResponse = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flow_id",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Media =
            [
                new()
                {
                    HashSha256 = "hash_sha256",
                    MimeType = "mime_type",
                    SizeBytes = 0,
                    Url = "url",
                },
            ],MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",OutboundNumber = "outbound_number",Price = 0,Referral = JsonSerializer.Deserialize<JsonElement>("{}"),Segments = 0,SentAgentID = "sent_agent_id",SentInstanceID = "sent_instance_id",Text = "text",UpdatedAt = "updated_at",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebhookInboundMessageEventPayload>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new WebhookInboundMessageEventPayload
        {
            InboundNumber = "inbound_number",ReceivedAt = "received_at",AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Channel = "channel",Currency = "currency",FlowResponse = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flow_id",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Media =
            [
                new()
                {
                    HashSha256 = "hash_sha256",
                    MimeType = "mime_type",
                    SizeBytes = 0,
                    Url = "url",
                },
            ],MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",OutboundNumber = "outbound_number",Price = 0,Referral = JsonSerializer.Deserialize<JsonElement>("{}"),Segments = 0,SentAgentID = "sent_agent_id",SentInstanceID = "sent_instance_id",Text = "text",UpdatedAt = "updated_at",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebhookInboundMessageEventPayload>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedInboundNumber = "inbound_number";
        string expectedReceivedAt = "received_at";
        string expectedAccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedChannel = "channel";
        string expectedCurrency = "currency";
        FlowResponse expectedFlowResponse = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(

        )
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
            FlowID = "flow_id",
            InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };
        List<InboundMedia> expectedMedia =
        [
            new()
            {
                HashSha256 = "hash_sha256",
                MimeType = "mime_type",
                SizeBytes = 0,
                Url = "url",
            },
        ];
        string expectedMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedOutboundNumber = "outbound_number";
        double expectedPrice = 0;
        Referral expectedReferral = JsonSerializer.Deserialize<JsonElement>("{}");
        int expectedSegments = 0;
        string expectedSentAgentID = "sent_agent_id";
        string expectedSentInstanceID = "sent_instance_id";
        string expectedText = "text";
        string expectedUpdatedAt = "updated_at";

        Assert.Equal(expectedInboundNumber, deserialized.InboundNumber);
        Assert.Equal(expectedReceivedAt, deserialized.ReceivedAt);
        Assert.Equal(expectedAccountID, deserialized.AccountID);
        Assert.Equal(expectedChannel, deserialized.Channel);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedFlowResponse, deserialized.FlowResponse);
        Assert.NotNull(deserialized.Media);
        Assert.Equal(expectedMedia.Count, deserialized.Media.Count);
        for (int i = 0; i < expectedMedia.Count; i++)
        {
            Assert.Equal(expectedMedia[i], deserialized.Media[i]);
        }
        Assert.Equal(expectedMessageID, deserialized.MessageID);
        Assert.Equal(expectedOutboundNumber, deserialized.OutboundNumber);
        Assert.Equal(expectedPrice, deserialized.Price);
        Assert.Equal(expectedReferral, deserialized.Referral);
        Assert.Equal(expectedSegments, deserialized.Segments);
        Assert.Equal(expectedSentAgentID, deserialized.SentAgentID);
        Assert.Equal(expectedSentInstanceID, deserialized.SentInstanceID);
        Assert.Equal(expectedText, deserialized.Text);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new WebhookInboundMessageEventPayload
        {
            InboundNumber = "inbound_number",ReceivedAt = "received_at",AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Channel = "channel",Currency = "currency",FlowResponse = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flow_id",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Media =
            [
                new()
                {
                    HashSha256 = "hash_sha256",
                    MimeType = "mime_type",
                    SizeBytes = 0,
                    Url = "url",
                },
            ],MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",OutboundNumber = "outbound_number",Price = 0,Referral = JsonSerializer.Deserialize<JsonElement>("{}"),Segments = 0,SentAgentID = "sent_agent_id",SentInstanceID = "sent_instance_id",Text = "text",UpdatedAt = "updated_at",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new WebhookInboundMessageEventPayload
        {
            InboundNumber = "inbound_number",ReceivedAt = "received_at",Currency = "currency",FlowResponse = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flow_id",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Media =
            [
                new()
                {
                    HashSha256 = "hash_sha256",
                    MimeType = "mime_type",
                    SizeBytes = 0,
                    Url = "url",
                },
            ],Price = 0,Referral = JsonSerializer.Deserialize<JsonElement>("{}"),Segments = 0,SentAgentID = "sent_agent_id",SentInstanceID = "sent_instance_id",Text = "text",
        };

        Assert.Null(model.AccountID);
        Assert.False(model.RawData.ContainsKey("account_id"));Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));Assert.Null(model.MessageID);
        Assert.False(model.RawData.ContainsKey("message_id"));Assert.Null(model.OutboundNumber);
        Assert.False(model.RawData.ContainsKey("outbound_number"));Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new WebhookInboundMessageEventPayload
        {
            InboundNumber = "inbound_number",ReceivedAt = "received_at",Currency = "currency",FlowResponse = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flow_id",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Media =
            [
                new()
                {
                    HashSha256 = "hash_sha256",
                    MimeType = "mime_type",
                    SizeBytes = 0,
                    Url = "url",
                },
            ],Price = 0,Referral = JsonSerializer.Deserialize<JsonElement>("{}"),Segments = 0,SentAgentID = "sent_agent_id",SentInstanceID = "sent_instance_id",Text = "text",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new WebhookInboundMessageEventPayload
        {
            InboundNumber = "inbound_number",ReceivedAt = "received_at",Currency = "currency",FlowResponse = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flow_id",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Media =
            [
                new()
                {
                    HashSha256 = "hash_sha256",
                    MimeType = "mime_type",
                    SizeBytes = 0,
                    Url = "url",
                },
            ],Price = 0,Referral = JsonSerializer.Deserialize<JsonElement>("{}"),Segments = 0,SentAgentID = "sent_agent_id",SentInstanceID = "sent_instance_id",Text = "text",

            // Null should be interpreted as omitted for these properties
            AccountID = null,Channel = null,MessageID = null,OutboundNumber = null,UpdatedAt = null,
        };

        Assert.Null(model.AccountID);
        Assert.False(model.RawData.ContainsKey("account_id"));Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));Assert.Null(model.MessageID);
        Assert.False(model.RawData.ContainsKey("message_id"));Assert.Null(model.OutboundNumber);
        Assert.False(model.RawData.ContainsKey("outbound_number"));Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new WebhookInboundMessageEventPayload
        {
            InboundNumber = "inbound_number",ReceivedAt = "received_at",Currency = "currency",FlowResponse = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flow_id",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Media =
            [
                new()
                {
                    HashSha256 = "hash_sha256",
                    MimeType = "mime_type",
                    SizeBytes = 0,
                    Url = "url",
                },
            ],Price = 0,Referral = JsonSerializer.Deserialize<JsonElement>("{}"),Segments = 0,SentAgentID = "sent_agent_id",SentInstanceID = "sent_instance_id",Text = "text",

            // Null should be interpreted as omitted for these properties
            AccountID = null,Channel = null,MessageID = null,OutboundNumber = null,UpdatedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new WebhookInboundMessageEventPayload
        {
            InboundNumber = "inbound_number",ReceivedAt = "received_at",AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Channel = "channel",MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",OutboundNumber = "outbound_number",UpdatedAt = "updated_at",
        };

        Assert.Null(model.Currency);
        Assert.False(model.RawData.ContainsKey("currency"));Assert.Null(model.FlowResponse);
        Assert.False(model.RawData.ContainsKey("flow_response"));Assert.Null(model.Media);
        Assert.False(model.RawData.ContainsKey("media"));Assert.Null(model.Price);
        Assert.False(model.RawData.ContainsKey("price"));Assert.Null(model.Referral);
        Assert.False(model.RawData.ContainsKey("referral"));Assert.Null(model.Segments);
        Assert.False(model.RawData.ContainsKey("segments"));Assert.Null(model.SentAgentID);
        Assert.False(model.RawData.ContainsKey("sent_agent_id"));Assert.Null(model.SentInstanceID);
        Assert.False(model.RawData.ContainsKey("sent_instance_id"));Assert.Null(model.Text);
        Assert.False(model.RawData.ContainsKey("text"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new WebhookInboundMessageEventPayload
        {
            InboundNumber = "inbound_number",ReceivedAt = "received_at",AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Channel = "channel",MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",OutboundNumber = "outbound_number",UpdatedAt = "updated_at",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new WebhookInboundMessageEventPayload
        {
            InboundNumber = "inbound_number",ReceivedAt = "received_at",AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Channel = "channel",MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",OutboundNumber = "outbound_number",UpdatedAt = "updated_at",

            Currency = null,FlowResponse = null,Media = null,Price = null,Referral = null,Segments = null,SentAgentID = null,SentInstanceID = null,Text = null,
        };

        Assert.Null(model.Currency);
        Assert.True(model.RawData.ContainsKey("currency"));Assert.Null(model.FlowResponse);
        Assert.True(model.RawData.ContainsKey("flow_response"));Assert.Null(model.Media);
        Assert.True(model.RawData.ContainsKey("media"));Assert.Null(model.Price);
        Assert.True(model.RawData.ContainsKey("price"));Assert.Null(model.Referral);
        Assert.True(model.RawData.ContainsKey("referral"));Assert.Null(model.Segments);
        Assert.True(model.RawData.ContainsKey("segments"));Assert.Null(model.SentAgentID);
        Assert.True(model.RawData.ContainsKey("sent_agent_id"));Assert.Null(model.SentInstanceID);
        Assert.True(model.RawData.ContainsKey("sent_instance_id"));Assert.Null(model.Text);
        Assert.True(model.RawData.ContainsKey("text"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new WebhookInboundMessageEventPayload
        {
            InboundNumber = "inbound_number",ReceivedAt = "received_at",AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Channel = "channel",MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",OutboundNumber = "outbound_number",UpdatedAt = "updated_at",

            Currency = null,FlowResponse = null,Media = null,Price = null,Referral = null,Segments = null,SentAgentID = null,SentInstanceID = null,Text = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new WebhookInboundMessageEventPayload
        {
            InboundNumber = "inbound_number",ReceivedAt = "received_at",AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Channel = "channel",Currency = "currency",FlowResponse = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flow_id",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Media =
            [
                new()
                {
                    HashSha256 = "hash_sha256",
                    MimeType = "mime_type",
                    SizeBytes = 0,
                    Url = "url",
                },
            ],MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",OutboundNumber = "outbound_number",Price = 0,Referral = JsonSerializer.Deserialize<JsonElement>("{}"),Segments = 0,SentAgentID = "sent_agent_id",SentInstanceID = "sent_instance_id",Text = "text",UpdatedAt = "updated_at",
        };

        WebhookInboundMessageEventPayload copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class FlowResponseTest : TestBase
{
    [Fact]
    public void SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayloadValidationWorks(

    )
    {
        FlowResponse value = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(

        )
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
            FlowID = "flow_id",
            InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        FlowResponse value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayloadSerializationRoundtripWorks(

    )
    {
        FlowResponse value = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(

        )
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
            FlowID = "flow_id",
            InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<FlowResponse>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        FlowResponse value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<FlowResponse>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayloadTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),FlowID = "flow_id",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        JsonElement expectedAnswers = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedFlowID = "flow_id";
        string expectedInReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedTemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.NotNull(model.Answers);
        Assert.True(JsonElement.DeepEquals(expectedAnswers, model.Answers.Value));
        Assert.Equal(expectedFlowID, model.FlowID);
        Assert.Equal(expectedInReplyTo, model.InReplyTo);
        Assert.Equal(expectedTemplateID, model.TemplateID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),FlowID = "flow_id",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),FlowID = "flow_id",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        JsonElement expectedAnswers = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedFlowID = "flow_id";
        string expectedInReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedTemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.NotNull(deserialized.Answers);
        Assert.True(JsonElement.DeepEquals(expectedAnswers, deserialized.Answers.Value));
        Assert.Equal(expectedFlowID, deserialized.FlowID);
        Assert.Equal(expectedInReplyTo, deserialized.InReplyTo);
        Assert.Equal(expectedTemplateID, deserialized.TemplateID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),FlowID = "flow_id",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
        {
            FlowID = "flow_id",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(model.Answers);
        Assert.False(model.RawData.ContainsKey("answers"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
        {
            FlowID = "flow_id",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
        {
            FlowID = "flow_id",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            // Null should be interpreted as omitted for these properties
            Answers = null,
        };

        Assert.Null(model.Answers);
        Assert.False(model.RawData.ContainsKey("answers"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
        {
            FlowID = "flow_id",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            // Null should be interpreted as omitted for these properties
            Answers = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(model.FlowID);
        Assert.False(model.RawData.ContainsKey("flow_id"));Assert.Null(model.InReplyTo);
        Assert.False(model.RawData.ContainsKey("in_reply_to"));Assert.Null(model.TemplateID);
        Assert.False(model.RawData.ContainsKey("template_id"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),

            FlowID = null,InReplyTo = null,TemplateID = null,
        };

        Assert.Null(model.FlowID);
        Assert.True(model.RawData.ContainsKey("flow_id"));Assert.Null(model.InReplyTo);
        Assert.True(model.RawData.ContainsKey("in_reply_to"));Assert.Null(model.TemplateID);
        Assert.True(model.RawData.ContainsKey("template_id"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),

            FlowID = null,InReplyTo = null,TemplateID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),FlowID = "flow_id",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ReferralTest : TestBase
{
    [Fact]
    public void SystemTextJsonJsonElementValidationWorks()
    {
        Referral value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Referral value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void SystemTextJsonJsonElementSerializationRoundtripWorks()
    {
        Referral value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Referral>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Referral value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Referral>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}