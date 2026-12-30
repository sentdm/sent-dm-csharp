using System;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateVersionChannelTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateVersionChannel
        {
            Channel = "channel",
            Live = true,
            Reason = "reason",
            Reviewer = "reviewer",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedChannel = "channel";
        bool expectedLive = true;
        string expectedReason = "reason";
        string expectedReviewer = "reviewer";
        string expectedStatus = "status";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedChannel, model.Channel);
        Assert.Equal(expectedLive, model.Live);
        Assert.Equal(expectedReason, model.Reason);
        Assert.Equal(expectedReviewer, model.Reviewer);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateVersionChannel
        {
            Channel = "channel",
            Live = true,
            Reason = "reason",
            Reviewer = "reviewer",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateVersionChannel>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateVersionChannel
        {
            Channel = "channel",
            Live = true,
            Reason = "reason",
            Reviewer = "reviewer",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateVersionChannel>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedChannel = "channel";
        bool expectedLive = true;
        string expectedReason = "reason";
        string expectedReviewer = "reviewer";
        string expectedStatus = "status";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedChannel, deserialized.Channel);
        Assert.Equal(expectedLive, deserialized.Live);
        Assert.Equal(expectedReason, deserialized.Reason);
        Assert.Equal(expectedReviewer, deserialized.Reviewer);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateVersionChannel
        {
            Channel = "channel",
            Live = true,
            Reason = "reason",
            Reviewer = "reviewer",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateVersionChannel { Reason = "reason", Reviewer = "reviewer" };

        Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Live);
        Assert.False(model.RawData.ContainsKey("live"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
        Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateVersionChannel { Reason = "reason", Reviewer = "reviewer" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TemplateVersionChannel
        {
            Reason = "reason",
            Reviewer = "reviewer",

            // Null should be interpreted as omitted for these properties
            Channel = null,
            Live = null,
            Status = null,
            UpdatedAt = null,
        };

        Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Live);
        Assert.False(model.RawData.ContainsKey("live"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
        Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateVersionChannel
        {
            Reason = "reason",
            Reviewer = "reviewer",

            // Null should be interpreted as omitted for these properties
            Channel = null,
            Live = null,
            Status = null,
            UpdatedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateVersionChannel
        {
            Channel = "channel",
            Live = true,
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.Reason);
        Assert.False(model.RawData.ContainsKey("reason"));
        Assert.Null(model.Reviewer);
        Assert.False(model.RawData.ContainsKey("reviewer"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateVersionChannel
        {
            Channel = "channel",
            Live = true,
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplateVersionChannel
        {
            Channel = "channel",
            Live = true,
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            Reason = null,
            Reviewer = null,
        };

        Assert.Null(model.Reason);
        Assert.True(model.RawData.ContainsKey("reason"));
        Assert.Null(model.Reviewer);
        Assert.True(model.RawData.ContainsKey("reviewer"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateVersionChannel
        {
            Channel = "channel",
            Live = true,
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            Reason = null,
            Reviewer = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateVersionChannel
        {
            Channel = "channel",
            Live = true,
            Reason = "reason",
            Reviewer = "reviewer",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        TemplateVersionChannel copied = new(model);

        Assert.Equal(model, copied);
    }
}
