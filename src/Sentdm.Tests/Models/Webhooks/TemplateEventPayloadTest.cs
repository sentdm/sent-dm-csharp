using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Webhooks;

public class TemplateEventPayloadTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateEventPayload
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

        string expectedStatus = "status";
        string expectedWhatsappTemplateID = "whatsapp_template_id";
        string expectedAccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedAutoReplyAction = "auto_reply_action";
        string expectedCategory = "category";
        string expectedChannel = "channel";
        string expectedLanguage = "language";
        string expectedReason = "reason";
        string expectedTemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedTemplateName = "template_name";
        int expectedVersion = 0;

        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedWhatsappTemplateID, model.WhatsappTemplateID);
        Assert.Equal(expectedAccountID, model.AccountID);
        Assert.Equal(expectedAutoReplyAction, model.AutoReplyAction);
        Assert.Equal(expectedCategory, model.Category);
        Assert.Equal(expectedChannel, model.Channel);
        Assert.Equal(expectedLanguage, model.Language);
        Assert.Equal(expectedReason, model.Reason);
        Assert.Equal(expectedTemplateID, model.TemplateID);
        Assert.Equal(expectedTemplateName, model.TemplateName);
        Assert.Equal(expectedVersion, model.Version);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateEventPayload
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateEventPayload>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateEventPayload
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateEventPayload>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedStatus = "status";
        string expectedWhatsappTemplateID = "whatsapp_template_id";
        string expectedAccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedAutoReplyAction = "auto_reply_action";
        string expectedCategory = "category";
        string expectedChannel = "channel";
        string expectedLanguage = "language";
        string expectedReason = "reason";
        string expectedTemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedTemplateName = "template_name";
        int expectedVersion = 0;

        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedWhatsappTemplateID, deserialized.WhatsappTemplateID);
        Assert.Equal(expectedAccountID, deserialized.AccountID);
        Assert.Equal(expectedAutoReplyAction, deserialized.AutoReplyAction);
        Assert.Equal(expectedCategory, deserialized.Category);
        Assert.Equal(expectedChannel, deserialized.Channel);
        Assert.Equal(expectedLanguage, deserialized.Language);
        Assert.Equal(expectedReason, deserialized.Reason);
        Assert.Equal(expectedTemplateID, deserialized.TemplateID);
        Assert.Equal(expectedTemplateName, deserialized.TemplateName);
        Assert.Equal(expectedVersion, deserialized.Version);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateEventPayload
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

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateEventPayload
        {
            Status = "status",
            WhatsappTemplateID = "whatsapp_template_id",
            AutoReplyAction = "auto_reply_action",
            Channel = "channel",
            Reason = "reason",
            Version = 0,
        };

        Assert.Null(model.AccountID);
        Assert.False(model.RawData.ContainsKey("account_id"));
        Assert.Null(model.Category);
        Assert.False(model.RawData.ContainsKey("category"));
        Assert.Null(model.Language);
        Assert.False(model.RawData.ContainsKey("language"));
        Assert.Null(model.TemplateID);
        Assert.False(model.RawData.ContainsKey("template_id"));
        Assert.Null(model.TemplateName);
        Assert.False(model.RawData.ContainsKey("template_name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateEventPayload
        {
            Status = "status",
            WhatsappTemplateID = "whatsapp_template_id",
            AutoReplyAction = "auto_reply_action",
            Channel = "channel",
            Reason = "reason",
            Version = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TemplateEventPayload
        {
            Status = "status",
            WhatsappTemplateID = "whatsapp_template_id",
            AutoReplyAction = "auto_reply_action",
            Channel = "channel",
            Reason = "reason",
            Version = 0,

            // Null should be interpreted as omitted for these properties
            AccountID = null,
            Category = null,
            Language = null,
            TemplateID = null,
            TemplateName = null,
        };

        Assert.Null(model.AccountID);
        Assert.False(model.RawData.ContainsKey("account_id"));
        Assert.Null(model.Category);
        Assert.False(model.RawData.ContainsKey("category"));
        Assert.Null(model.Language);
        Assert.False(model.RawData.ContainsKey("language"));
        Assert.Null(model.TemplateID);
        Assert.False(model.RawData.ContainsKey("template_id"));
        Assert.Null(model.TemplateName);
        Assert.False(model.RawData.ContainsKey("template_name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateEventPayload
        {
            Status = "status",
            WhatsappTemplateID = "whatsapp_template_id",
            AutoReplyAction = "auto_reply_action",
            Channel = "channel",
            Reason = "reason",
            Version = 0,

            // Null should be interpreted as omitted for these properties
            AccountID = null,
            Category = null,
            Language = null,
            TemplateID = null,
            TemplateName = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateEventPayload
        {
            Status = "status",
            WhatsappTemplateID = "whatsapp_template_id",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Category = "category",
            Language = "language",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
        };

        Assert.Null(model.AutoReplyAction);
        Assert.False(model.RawData.ContainsKey("auto_reply_action"));
        Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Reason);
        Assert.False(model.RawData.ContainsKey("reason"));
        Assert.Null(model.Version);
        Assert.False(model.RawData.ContainsKey("version"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateEventPayload
        {
            Status = "status",
            WhatsappTemplateID = "whatsapp_template_id",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Category = "category",
            Language = "language",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplateEventPayload
        {
            Status = "status",
            WhatsappTemplateID = "whatsapp_template_id",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Category = "category",
            Language = "language",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",

            AutoReplyAction = null,
            Channel = null,
            Reason = null,
            Version = null,
        };

        Assert.Null(model.AutoReplyAction);
        Assert.True(model.RawData.ContainsKey("auto_reply_action"));
        Assert.Null(model.Channel);
        Assert.True(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Reason);
        Assert.True(model.RawData.ContainsKey("reason"));
        Assert.Null(model.Version);
        Assert.True(model.RawData.ContainsKey("version"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateEventPayload
        {
            Status = "status",
            WhatsappTemplateID = "whatsapp_template_id",
            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Category = "category",
            Language = "language",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",

            AutoReplyAction = null,
            Channel = null,
            Reason = null,
            Version = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateEventPayload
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

        TemplateEventPayload copied = new(model);

        Assert.Equal(model, copied);
    }
}
