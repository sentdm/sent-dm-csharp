using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Messages;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Messages;

public class MessageSendResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MessageSendResponse
        {
            Data = new()
            {
                Recipients =
                [
                    new()
                    {
                        Body = "body",
                        Channel = "channel",
                        MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        To = "to",
                    },
                ],
                Status = Status.Queued,
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = Success.True,
            Error = new()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        MessageSendResult expectedData = new()
        {
            Recipients =
            [
                new()
                {
                    Body = "body",
                    Channel = "channel",
                    MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    To = "to",
                },
            ],
            Status = Status.Queued,
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
            ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        ApiMeta expectedMeta = new()
        {
            RequestID = "request_id",
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Version = "version",
        };
        ApiEnum<bool, Success> expectedSuccess = Success.True;
        ErrorDetail expectedError = new()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
            DocUrl = "doc_url",
            Message = "message",
        };

        Assert.Equal(expectedData, model.Data);
        Assert.Equal(expectedMeta, model.Meta);
        Assert.Equal(expectedSuccess, model.Success);
        Assert.Equal(expectedError, model.Error);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MessageSendResponse
        {
            Data = new()
            {
                Recipients =
                [
                    new()
                    {
                        Body = "body",
                        Channel = "channel",
                        MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        To = "to",
                    },
                ],
                Status = Status.Queued,
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = Success.True,
            Error = new()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageSendResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MessageSendResponse
        {
            Data = new()
            {
                Recipients =
                [
                    new()
                    {
                        Body = "body",
                        Channel = "channel",
                        MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        To = "to",
                    },
                ],
                Status = Status.Queued,
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = Success.True,
            Error = new()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageSendResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        MessageSendResult expectedData = new()
        {
            Recipients =
            [
                new()
                {
                    Body = "body",
                    Channel = "channel",
                    MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    To = "to",
                },
            ],
            Status = Status.Queued,
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
            ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        ApiMeta expectedMeta = new()
        {
            RequestID = "request_id",
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Version = "version",
        };
        ApiEnum<bool, Success> expectedSuccess = Success.True;
        ErrorDetail expectedError = new()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
            DocUrl = "doc_url",
            Message = "message",
        };

        Assert.Equal(expectedData, deserialized.Data);
        Assert.Equal(expectedMeta, deserialized.Meta);
        Assert.Equal(expectedSuccess, deserialized.Success);
        Assert.Equal(expectedError, deserialized.Error);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MessageSendResponse
        {
            Data = new()
            {
                Recipients =
                [
                    new()
                    {
                        Body = "body",
                        Channel = "channel",
                        MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        To = "to",
                    },
                ],
                Status = Status.Queued,
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = Success.True,
            Error = new()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MessageSendResponse
        {
            Data = new()
            {
                Recipients =
                [
                    new()
                    {
                        Body = "body",
                        Channel = "channel",
                        MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        To = "to",
                    },
                ],
                Status = Status.Queued,
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = Success.True,
        };

        Assert.Null(model.Error);
        Assert.False(model.RawData.ContainsKey("error"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new MessageSendResponse
        {
            Data = new()
            {
                Recipients =
                [
                    new()
                    {
                        Body = "body",
                        Channel = "channel",
                        MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        To = "to",
                    },
                ],
                Status = Status.Queued,
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = Success.True,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new MessageSendResponse
        {
            Data = new()
            {
                Recipients =
                [
                    new()
                    {
                        Body = "body",
                        Channel = "channel",
                        MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        To = "to",
                    },
                ],
                Status = Status.Queued,
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = Success.True,

            Error = null,
        };

        Assert.Null(model.Error);
        Assert.True(model.RawData.ContainsKey("error"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MessageSendResponse
        {
            Data = new()
            {
                Recipients =
                [
                    new()
                    {
                        Body = "body",
                        Channel = "channel",
                        MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        To = "to",
                    },
                ],
                Status = Status.Queued,
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = Success.True,

            Error = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MessageSendResponse
        {
            Data = new()
            {
                Recipients =
                [
                    new()
                    {
                        Body = "body",
                        Channel = "channel",
                        MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        To = "to",
                    },
                ],
                Status = Status.Queued,
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = Success.True,
            Error = new()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        MessageSendResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SuccessTest : TestBase
{
    [Theory]
    [InlineData(Success.True)]
    public void Validation_Works(Success rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<bool, Success> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<bool, Success>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Success.True)]
    public void SerializationRoundtrip_Works(Success rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<bool, Success> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<bool, Success>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<bool, Success>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<bool, Success>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
