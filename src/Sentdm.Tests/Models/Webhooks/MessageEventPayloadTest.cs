using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Webhooks;

public class MessageEventPayloadTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MessageEventPayload
        {
            MessageStatus = "message_status",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AgentID = "agent_id",
            Body = "body",
            Channel = "channel",
            ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Currency = "currency",
            MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            OutboundNumber = "outbound_number",
            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Price = 0,
            Reason = "reason",
            ReasonCode = "reason_code",
            ScheduleReason = "schedule_reason",
            ScheduledAt = "scheduled_at",
            Segments = 0,
            SentAgentID = "sent_agent_id",
            SentInstanceID = "sent_instance_id",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
            UpdatedAt = "updated_at",
        };

        string expectedMessageStatus = "message_status";
        string expectedAccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedAgentID = "agent_id";
        string expectedBody = "body";
        string expectedChannel = "channel";
        string expectedChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedCurrency = "currency";
        string expectedMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedOutboundNumber = "outbound_number";
        string expectedParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        double expectedPrice = 0;
        string expectedReason = "reason";
        string expectedReasonCode = "reason_code";
        string expectedScheduleReason = "schedule_reason";
        string expectedScheduledAt = "scheduled_at";
        int expectedSegments = 0;
        string expectedSentAgentID = "sent_agent_id";
        string expectedSentInstanceID = "sent_instance_id";
        string expectedTemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedTemplateName = "template_name";
        string expectedUpdatedAt = "updated_at";

        Assert.Equal(expectedMessageStatus, model.MessageStatus);
        Assert.Equal(expectedAccountID, model.AccountID);
        Assert.Equal(expectedAgentID, model.AgentID);
        Assert.Equal(expectedBody, model.Body);
        Assert.Equal(expectedChannel, model.Channel);
        Assert.Equal(expectedChargeID, model.ChargeID);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedMessageID, model.MessageID);
        Assert.Equal(expectedOutboundNumber, model.OutboundNumber);
        Assert.Equal(expectedParentMessageID, model.ParentMessageID);
        Assert.Equal(expectedPrice, model.Price);
        Assert.Equal(expectedReason, model.Reason);
        Assert.Equal(expectedReasonCode, model.ReasonCode);
        Assert.Equal(expectedScheduleReason, model.ScheduleReason);
        Assert.Equal(expectedScheduledAt, model.ScheduledAt);
        Assert.Equal(expectedSegments, model.Segments);
        Assert.Equal(expectedSentAgentID, model.SentAgentID);
        Assert.Equal(expectedSentInstanceID, model.SentInstanceID);
        Assert.Equal(expectedTemplateID, model.TemplateID);
        Assert.Equal(expectedTemplateName, model.TemplateName);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MessageEventPayload
        {
            MessageStatus = "message_status",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AgentID = "agent_id",
            Body = "body",
            Channel = "channel",
            ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Currency = "currency",
            MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            OutboundNumber = "outbound_number",
            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Price = 0,
            Reason = "reason",
            ReasonCode = "reason_code",
            ScheduleReason = "schedule_reason",
            ScheduledAt = "scheduled_at",
            Segments = 0,
            SentAgentID = "sent_agent_id",
            SentInstanceID = "sent_instance_id",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
            UpdatedAt = "updated_at",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageEventPayload>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MessageEventPayload
        {
            MessageStatus = "message_status",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AgentID = "agent_id",
            Body = "body",
            Channel = "channel",
            ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Currency = "currency",
            MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            OutboundNumber = "outbound_number",
            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Price = 0,
            Reason = "reason",
            ReasonCode = "reason_code",
            ScheduleReason = "schedule_reason",
            ScheduledAt = "scheduled_at",
            Segments = 0,
            SentAgentID = "sent_agent_id",
            SentInstanceID = "sent_instance_id",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
            UpdatedAt = "updated_at",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageEventPayload>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedMessageStatus = "message_status";
        string expectedAccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedAgentID = "agent_id";
        string expectedBody = "body";
        string expectedChannel = "channel";
        string expectedChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedCurrency = "currency";
        string expectedMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedOutboundNumber = "outbound_number";
        string expectedParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        double expectedPrice = 0;
        string expectedReason = "reason";
        string expectedReasonCode = "reason_code";
        string expectedScheduleReason = "schedule_reason";
        string expectedScheduledAt = "scheduled_at";
        int expectedSegments = 0;
        string expectedSentAgentID = "sent_agent_id";
        string expectedSentInstanceID = "sent_instance_id";
        string expectedTemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedTemplateName = "template_name";
        string expectedUpdatedAt = "updated_at";

        Assert.Equal(expectedMessageStatus, deserialized.MessageStatus);
        Assert.Equal(expectedAccountID, deserialized.AccountID);
        Assert.Equal(expectedAgentID, deserialized.AgentID);
        Assert.Equal(expectedBody, deserialized.Body);
        Assert.Equal(expectedChannel, deserialized.Channel);
        Assert.Equal(expectedChargeID, deserialized.ChargeID);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedMessageID, deserialized.MessageID);
        Assert.Equal(expectedOutboundNumber, deserialized.OutboundNumber);
        Assert.Equal(expectedParentMessageID, deserialized.ParentMessageID);
        Assert.Equal(expectedPrice, deserialized.Price);
        Assert.Equal(expectedReason, deserialized.Reason);
        Assert.Equal(expectedReasonCode, deserialized.ReasonCode);
        Assert.Equal(expectedScheduleReason, deserialized.ScheduleReason);
        Assert.Equal(expectedScheduledAt, deserialized.ScheduledAt);
        Assert.Equal(expectedSegments, deserialized.Segments);
        Assert.Equal(expectedSentAgentID, deserialized.SentAgentID);
        Assert.Equal(expectedSentInstanceID, deserialized.SentInstanceID);
        Assert.Equal(expectedTemplateID, deserialized.TemplateID);
        Assert.Equal(expectedTemplateName, deserialized.TemplateName);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MessageEventPayload
        {
            MessageStatus = "message_status",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AgentID = "agent_id",
            Body = "body",
            Channel = "channel",
            ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Currency = "currency",
            MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            OutboundNumber = "outbound_number",
            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Price = 0,
            Reason = "reason",
            ReasonCode = "reason_code",
            ScheduleReason = "schedule_reason",
            ScheduledAt = "scheduled_at",
            Segments = 0,
            SentAgentID = "sent_agent_id",
            SentInstanceID = "sent_instance_id",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
            UpdatedAt = "updated_at",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MessageEventPayload
        {
            MessageStatus = "message_status",
            AgentID = "agent_id",
            Body = "body",
            ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Currency = "currency",
            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Price = 0,
            Reason = "reason",
            ReasonCode = "reason_code",
            ScheduleReason = "schedule_reason",
            ScheduledAt = "scheduled_at",
            Segments = 0,
            SentAgentID = "sent_agent_id",
            SentInstanceID = "sent_instance_id",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
        };

        Assert.Null(model.AccountID);
        Assert.False(model.RawData.ContainsKey("account_id"));
        Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));
        Assert.Null(model.MessageID);
        Assert.False(model.RawData.ContainsKey("message_id"));
        Assert.Null(model.OutboundNumber);
        Assert.False(model.RawData.ContainsKey("outbound_number"));
        Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new MessageEventPayload
        {
            MessageStatus = "message_status",
            AgentID = "agent_id",
            Body = "body",
            ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Currency = "currency",
            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Price = 0,
            Reason = "reason",
            ReasonCode = "reason_code",
            ScheduleReason = "schedule_reason",
            ScheduledAt = "scheduled_at",
            Segments = 0,
            SentAgentID = "sent_agent_id",
            SentInstanceID = "sent_instance_id",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new MessageEventPayload
        {
            MessageStatus = "message_status",
            AgentID = "agent_id",
            Body = "body",
            ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Currency = "currency",
            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Price = 0,
            Reason = "reason",
            ReasonCode = "reason_code",
            ScheduleReason = "schedule_reason",
            ScheduledAt = "scheduled_at",
            Segments = 0,
            SentAgentID = "sent_agent_id",
            SentInstanceID = "sent_instance_id",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",

            // Null should be interpreted as omitted for these properties
            AccountID = null,
            Channel = null,
            MessageID = null,
            OutboundNumber = null,
            UpdatedAt = null,
        };

        Assert.Null(model.AccountID);
        Assert.False(model.RawData.ContainsKey("account_id"));
        Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));
        Assert.Null(model.MessageID);
        Assert.False(model.RawData.ContainsKey("message_id"));
        Assert.Null(model.OutboundNumber);
        Assert.False(model.RawData.ContainsKey("outbound_number"));
        Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MessageEventPayload
        {
            MessageStatus = "message_status",
            AgentID = "agent_id",
            Body = "body",
            ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Currency = "currency",
            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Price = 0,
            Reason = "reason",
            ReasonCode = "reason_code",
            ScheduleReason = "schedule_reason",
            ScheduledAt = "scheduled_at",
            Segments = 0,
            SentAgentID = "sent_agent_id",
            SentInstanceID = "sent_instance_id",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",

            // Null should be interpreted as omitted for these properties
            AccountID = null,
            Channel = null,
            MessageID = null,
            OutboundNumber = null,
            UpdatedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MessageEventPayload
        {
            MessageStatus = "message_status",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Channel = "channel",
            MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            OutboundNumber = "outbound_number",
            UpdatedAt = "updated_at",
        };

        Assert.Null(model.AgentID);
        Assert.False(model.RawData.ContainsKey("agent_id"));
        Assert.Null(model.Body);
        Assert.False(model.RawData.ContainsKey("body"));
        Assert.Null(model.ChargeID);
        Assert.False(model.RawData.ContainsKey("charge_id"));
        Assert.Null(model.Currency);
        Assert.False(model.RawData.ContainsKey("currency"));
        Assert.Null(model.ParentMessageID);
        Assert.False(model.RawData.ContainsKey("parent_message_id"));
        Assert.Null(model.Price);
        Assert.False(model.RawData.ContainsKey("price"));
        Assert.Null(model.Reason);
        Assert.False(model.RawData.ContainsKey("reason"));
        Assert.Null(model.ReasonCode);
        Assert.False(model.RawData.ContainsKey("reason_code"));
        Assert.Null(model.ScheduleReason);
        Assert.False(model.RawData.ContainsKey("schedule_reason"));
        Assert.Null(model.ScheduledAt);
        Assert.False(model.RawData.ContainsKey("scheduled_at"));
        Assert.Null(model.Segments);
        Assert.False(model.RawData.ContainsKey("segments"));
        Assert.Null(model.SentAgentID);
        Assert.False(model.RawData.ContainsKey("sent_agent_id"));
        Assert.Null(model.SentInstanceID);
        Assert.False(model.RawData.ContainsKey("sent_instance_id"));
        Assert.Null(model.TemplateID);
        Assert.False(model.RawData.ContainsKey("template_id"));
        Assert.Null(model.TemplateName);
        Assert.False(model.RawData.ContainsKey("template_name"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new MessageEventPayload
        {
            MessageStatus = "message_status",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Channel = "channel",
            MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            OutboundNumber = "outbound_number",
            UpdatedAt = "updated_at",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new MessageEventPayload
        {
            MessageStatus = "message_status",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Channel = "channel",
            MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            OutboundNumber = "outbound_number",
            UpdatedAt = "updated_at",

            AgentID = null,
            Body = null,
            ChargeID = null,
            Currency = null,
            ParentMessageID = null,
            Price = null,
            Reason = null,
            ReasonCode = null,
            ScheduleReason = null,
            ScheduledAt = null,
            Segments = null,
            SentAgentID = null,
            SentInstanceID = null,
            TemplateID = null,
            TemplateName = null,
        };

        Assert.Null(model.AgentID);
        Assert.True(model.RawData.ContainsKey("agent_id"));
        Assert.Null(model.Body);
        Assert.True(model.RawData.ContainsKey("body"));
        Assert.Null(model.ChargeID);
        Assert.True(model.RawData.ContainsKey("charge_id"));
        Assert.Null(model.Currency);
        Assert.True(model.RawData.ContainsKey("currency"));
        Assert.Null(model.ParentMessageID);
        Assert.True(model.RawData.ContainsKey("parent_message_id"));
        Assert.Null(model.Price);
        Assert.True(model.RawData.ContainsKey("price"));
        Assert.Null(model.Reason);
        Assert.True(model.RawData.ContainsKey("reason"));
        Assert.Null(model.ReasonCode);
        Assert.True(model.RawData.ContainsKey("reason_code"));
        Assert.Null(model.ScheduleReason);
        Assert.True(model.RawData.ContainsKey("schedule_reason"));
        Assert.Null(model.ScheduledAt);
        Assert.True(model.RawData.ContainsKey("scheduled_at"));
        Assert.Null(model.Segments);
        Assert.True(model.RawData.ContainsKey("segments"));
        Assert.Null(model.SentAgentID);
        Assert.True(model.RawData.ContainsKey("sent_agent_id"));
        Assert.Null(model.SentInstanceID);
        Assert.True(model.RawData.ContainsKey("sent_instance_id"));
        Assert.Null(model.TemplateID);
        Assert.True(model.RawData.ContainsKey("template_id"));
        Assert.Null(model.TemplateName);
        Assert.True(model.RawData.ContainsKey("template_name"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MessageEventPayload
        {
            MessageStatus = "message_status",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Channel = "channel",
            MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            OutboundNumber = "outbound_number",
            UpdatedAt = "updated_at",

            AgentID = null,
            Body = null,
            ChargeID = null,
            Currency = null,
            ParentMessageID = null,
            Price = null,
            Reason = null,
            ReasonCode = null,
            ScheduleReason = null,
            ScheduledAt = null,
            Segments = null,
            SentAgentID = null,
            SentInstanceID = null,
            TemplateID = null,
            TemplateName = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MessageEventPayload
        {
            MessageStatus = "message_status",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AgentID = "agent_id",
            Body = "body",
            Channel = "channel",
            ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Currency = "currency",
            MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            OutboundNumber = "outbound_number",
            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Price = 0,
            Reason = "reason",
            ReasonCode = "reason_code",
            ScheduleReason = "schedule_reason",
            ScheduledAt = "scheduled_at",
            Segments = 0,
            SentAgentID = "sent_agent_id",
            SentInstanceID = "sent_instance_id",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
            UpdatedAt = "updated_at",
        };

        MessageEventPayload copied = new(model);

        Assert.Equal(model, copied);
    }
}
