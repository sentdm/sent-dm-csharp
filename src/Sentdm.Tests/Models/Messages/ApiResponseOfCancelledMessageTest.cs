using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Messages;
using Webhooks = Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Messages;

public class ApiResponseOfCancelledMessageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ApiResponseOfCancelledMessage
        {
            Data = new CancelledMessage()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ActiveContactPrice = 0,
                Channel = "channel",
                ContactID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Direction = "direction",
                Events =
                [
                    new()
                    {
                        Status = "status",
                        Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Description = "description",
                        Reason = "reason",
                        ReasonCode = "reason_code",
                    },
                ],
                MessageBody = new MessageMessageBody()
                {
                    Buttons =
                    [
                        new()
                        {
                            Event = new SentDmServicesCommonEntitiesMessageButtonEvent(

                            )
                            {
                                Description = "description",
                                End = "end",
                                Start = "start",
                                Title = "title",
                            },
                            Location = new SentDmServicesCommonEntitiesMessageButtonLocation(

                            )
                            {
                                Label = "label",
                                Latitude = "latitude",
                                Longitude = "longitude",
                            },
                            PostbackData = "postbackData",
                            Text = "text",
                            Type = "type",
                            Value = "value",
                            Webview = "webview",
                        },
                    ],
                    CardCount = 0,
                    CardMedia =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Content = "content",
                    FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

                    )
                    {
                        Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        FlowID = "flowId",
                        InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    },
                    Footer = "footer",
                    Header = "header",
                    HeaderMedia = new MessageHeaderMedia()
                    {
                        Type = "type",
                        Url = "url",
                    },
                    Media =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Subject = "subject",
                },
                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Phone = "phone",
                PhoneInternational = "phone_international",
                Price = 0,
                Reason = "reason",
                ReasonCode = "reason_code",
                RegionCode = "region_code",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = "status",
                TemplateCategory = "template_category",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
            },Error = new Webhooks::ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        Data expectedData = new CancelledMessage()
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ActiveContactPrice = 0,
            Channel = "channel",
            ContactID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Direction = "direction",
            Events =
            [
                new()
                {
                    Status = "status",
                    Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    Reason = "reason",
                    ReasonCode = "reason_code",
                },
            ],
            MessageBody = new MessageMessageBody()
            {
                Buttons =
                [
                    new()
                    {
                        Event = new SentDmServicesCommonEntitiesMessageButtonEvent(

                        )
                        {
                            Description = "description",
                            End = "end",
                            Start = "start",
                            Title = "title",
                        },
                        Location = new SentDmServicesCommonEntitiesMessageButtonLocation(

                        )
                        {
                            Label = "label",
                            Latitude = "latitude",
                            Longitude = "longitude",
                        },
                        PostbackData = "postbackData",
                        Text = "text",
                        Type = "type",
                        Value = "value",
                        Webview = "webview",
                    },
                ],
                CardCount = 0,
                CardMedia =
                [
                    new()
                    {
                        MediaType = "mediaType",
                        MimeType = "mimeType",
                        SizeBytes = 0,
                        SourceHashSha256 = "sourceHashSha256",
                        ThumbnailUrl = "thumbnailUrl",
                        Url = "url",
                    },
                ],
                Content = "content",
                FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

                )
                {
                    Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    FlowID = "flowId",
                    InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                },
                Footer = "footer",
                Header = "header",
                HeaderMedia = new MessageHeaderMedia()
                {
                    Type = "type",
                    Url = "url",
                },
                Media =
                [
                    new()
                    {
                        MediaType = "mediaType",
                        MimeType = "mimeType",
                        SizeBytes = 0,
                        SourceHashSha256 = "sourceHashSha256",
                        ThumbnailUrl = "thumbnailUrl",
                        Url = "url",
                    },
                ],
                Subject = "subject",
            },
            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Phone = "phone",
            PhoneInternational = "phone_international",
            Price = 0,
            Reason = "reason",
            ReasonCode = "reason_code",
            RegionCode = "region_code",
            ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = "status",
            TemplateCategory = "template_category",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
        };
        Error expectedError = new Webhooks::ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        Webhooks::ApiMeta expectedMeta = new()
        {
            RequestID = "request_id",
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Version = "version",
        };
        bool expectedSuccess = true;

        Assert.Equal(expectedData, model.Data);
        Assert.Equal(expectedError, model.Error);
        Assert.Equal(expectedMeta, model.Meta);
        Assert.Equal(expectedSuccess, model.Success);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ApiResponseOfCancelledMessage
        {
            Data = new CancelledMessage()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ActiveContactPrice = 0,
                Channel = "channel",
                ContactID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Direction = "direction",
                Events =
                [
                    new()
                    {
                        Status = "status",
                        Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Description = "description",
                        Reason = "reason",
                        ReasonCode = "reason_code",
                    },
                ],
                MessageBody = new MessageMessageBody()
                {
                    Buttons =
                    [
                        new()
                        {
                            Event = new SentDmServicesCommonEntitiesMessageButtonEvent(

                            )
                            {
                                Description = "description",
                                End = "end",
                                Start = "start",
                                Title = "title",
                            },
                            Location = new SentDmServicesCommonEntitiesMessageButtonLocation(

                            )
                            {
                                Label = "label",
                                Latitude = "latitude",
                                Longitude = "longitude",
                            },
                            PostbackData = "postbackData",
                            Text = "text",
                            Type = "type",
                            Value = "value",
                            Webview = "webview",
                        },
                    ],
                    CardCount = 0,
                    CardMedia =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Content = "content",
                    FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

                    )
                    {
                        Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        FlowID = "flowId",
                        InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    },
                    Footer = "footer",
                    Header = "header",
                    HeaderMedia = new MessageHeaderMedia()
                    {
                        Type = "type",
                        Url = "url",
                    },
                    Media =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Subject = "subject",
                },
                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Phone = "phone",
                PhoneInternational = "phone_international",
                Price = 0,
                Reason = "reason",
                ReasonCode = "reason_code",
                RegionCode = "region_code",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = "status",
                TemplateCategory = "template_category",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
            },Error = new Webhooks::ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfCancelledMessage>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ApiResponseOfCancelledMessage
        {
            Data = new CancelledMessage()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ActiveContactPrice = 0,
                Channel = "channel",
                ContactID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Direction = "direction",
                Events =
                [
                    new()
                    {
                        Status = "status",
                        Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Description = "description",
                        Reason = "reason",
                        ReasonCode = "reason_code",
                    },
                ],
                MessageBody = new MessageMessageBody()
                {
                    Buttons =
                    [
                        new()
                        {
                            Event = new SentDmServicesCommonEntitiesMessageButtonEvent(

                            )
                            {
                                Description = "description",
                                End = "end",
                                Start = "start",
                                Title = "title",
                            },
                            Location = new SentDmServicesCommonEntitiesMessageButtonLocation(

                            )
                            {
                                Label = "label",
                                Latitude = "latitude",
                                Longitude = "longitude",
                            },
                            PostbackData = "postbackData",
                            Text = "text",
                            Type = "type",
                            Value = "value",
                            Webview = "webview",
                        },
                    ],
                    CardCount = 0,
                    CardMedia =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Content = "content",
                    FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

                    )
                    {
                        Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        FlowID = "flowId",
                        InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    },
                    Footer = "footer",
                    Header = "header",
                    HeaderMedia = new MessageHeaderMedia()
                    {
                        Type = "type",
                        Url = "url",
                    },
                    Media =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Subject = "subject",
                },
                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Phone = "phone",
                PhoneInternational = "phone_international",
                Price = 0,
                Reason = "reason",
                ReasonCode = "reason_code",
                RegionCode = "region_code",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = "status",
                TemplateCategory = "template_category",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
            },Error = new Webhooks::ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfCancelledMessage>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        Data expectedData = new CancelledMessage()
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ActiveContactPrice = 0,
            Channel = "channel",
            ContactID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Direction = "direction",
            Events =
            [
                new()
                {
                    Status = "status",
                    Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    Reason = "reason",
                    ReasonCode = "reason_code",
                },
            ],
            MessageBody = new MessageMessageBody()
            {
                Buttons =
                [
                    new()
                    {
                        Event = new SentDmServicesCommonEntitiesMessageButtonEvent(

                        )
                        {
                            Description = "description",
                            End = "end",
                            Start = "start",
                            Title = "title",
                        },
                        Location = new SentDmServicesCommonEntitiesMessageButtonLocation(

                        )
                        {
                            Label = "label",
                            Latitude = "latitude",
                            Longitude = "longitude",
                        },
                        PostbackData = "postbackData",
                        Text = "text",
                        Type = "type",
                        Value = "value",
                        Webview = "webview",
                    },
                ],
                CardCount = 0,
                CardMedia =
                [
                    new()
                    {
                        MediaType = "mediaType",
                        MimeType = "mimeType",
                        SizeBytes = 0,
                        SourceHashSha256 = "sourceHashSha256",
                        ThumbnailUrl = "thumbnailUrl",
                        Url = "url",
                    },
                ],
                Content = "content",
                FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

                )
                {
                    Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    FlowID = "flowId",
                    InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                },
                Footer = "footer",
                Header = "header",
                HeaderMedia = new MessageHeaderMedia()
                {
                    Type = "type",
                    Url = "url",
                },
                Media =
                [
                    new()
                    {
                        MediaType = "mediaType",
                        MimeType = "mimeType",
                        SizeBytes = 0,
                        SourceHashSha256 = "sourceHashSha256",
                        ThumbnailUrl = "thumbnailUrl",
                        Url = "url",
                    },
                ],
                Subject = "subject",
            },
            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Phone = "phone",
            PhoneInternational = "phone_international",
            Price = 0,
            Reason = "reason",
            ReasonCode = "reason_code",
            RegionCode = "region_code",
            ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = "status",
            TemplateCategory = "template_category",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
        };
        Error expectedError = new Webhooks::ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        Webhooks::ApiMeta expectedMeta = new()
        {
            RequestID = "request_id",
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Version = "version",
        };
        bool expectedSuccess = true;

        Assert.Equal(expectedData, deserialized.Data);
        Assert.Equal(expectedError, deserialized.Error);
        Assert.Equal(expectedMeta, deserialized.Meta);
        Assert.Equal(expectedSuccess, deserialized.Success);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ApiResponseOfCancelledMessage
        {
            Data = new CancelledMessage()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ActiveContactPrice = 0,
                Channel = "channel",
                ContactID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Direction = "direction",
                Events =
                [
                    new()
                    {
                        Status = "status",
                        Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Description = "description",
                        Reason = "reason",
                        ReasonCode = "reason_code",
                    },
                ],
                MessageBody = new MessageMessageBody()
                {
                    Buttons =
                    [
                        new()
                        {
                            Event = new SentDmServicesCommonEntitiesMessageButtonEvent(

                            )
                            {
                                Description = "description",
                                End = "end",
                                Start = "start",
                                Title = "title",
                            },
                            Location = new SentDmServicesCommonEntitiesMessageButtonLocation(

                            )
                            {
                                Label = "label",
                                Latitude = "latitude",
                                Longitude = "longitude",
                            },
                            PostbackData = "postbackData",
                            Text = "text",
                            Type = "type",
                            Value = "value",
                            Webview = "webview",
                        },
                    ],
                    CardCount = 0,
                    CardMedia =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Content = "content",
                    FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

                    )
                    {
                        Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        FlowID = "flowId",
                        InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    },
                    Footer = "footer",
                    Header = "header",
                    HeaderMedia = new MessageHeaderMedia()
                    {
                        Type = "type",
                        Url = "url",
                    },
                    Media =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Subject = "subject",
                },
                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Phone = "phone",
                PhoneInternational = "phone_international",
                Price = 0,
                Reason = "reason",
                ReasonCode = "reason_code",
                RegionCode = "region_code",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = "status",
                TemplateCategory = "template_category",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
            },Error = new Webhooks::ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ApiResponseOfCancelledMessage
        {
            Data = new CancelledMessage()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ActiveContactPrice = 0,
                Channel = "channel",
                ContactID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Direction = "direction",
                Events =
                [
                    new()
                    {
                        Status = "status",
                        Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Description = "description",
                        Reason = "reason",
                        ReasonCode = "reason_code",
                    },
                ],
                MessageBody = new MessageMessageBody()
                {
                    Buttons =
                    [
                        new()
                        {
                            Event = new SentDmServicesCommonEntitiesMessageButtonEvent(

                            )
                            {
                                Description = "description",
                                End = "end",
                                Start = "start",
                                Title = "title",
                            },
                            Location = new SentDmServicesCommonEntitiesMessageButtonLocation(

                            )
                            {
                                Label = "label",
                                Latitude = "latitude",
                                Longitude = "longitude",
                            },
                            PostbackData = "postbackData",
                            Text = "text",
                            Type = "type",
                            Value = "value",
                            Webview = "webview",
                        },
                    ],
                    CardCount = 0,
                    CardMedia =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Content = "content",
                    FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

                    )
                    {
                        Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        FlowID = "flowId",
                        InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    },
                    Footer = "footer",
                    Header = "header",
                    HeaderMedia = new MessageHeaderMedia()
                    {
                        Type = "type",
                        Url = "url",
                    },
                    Media =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Subject = "subject",
                },
                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Phone = "phone",
                PhoneInternational = "phone_international",
                Price = 0,
                Reason = "reason",
                ReasonCode = "reason_code",
                RegionCode = "region_code",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = "status",
                TemplateCategory = "template_category",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
            },Error = new Webhooks::ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        Assert.Null(model.Meta);
        Assert.False(model.RawData.ContainsKey("meta"));Assert.Null(model.Success);
        Assert.False(model.RawData.ContainsKey("success"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new ApiResponseOfCancelledMessage
        {
            Data = new CancelledMessage()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ActiveContactPrice = 0,
                Channel = "channel",
                ContactID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Direction = "direction",
                Events =
                [
                    new()
                    {
                        Status = "status",
                        Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Description = "description",
                        Reason = "reason",
                        ReasonCode = "reason_code",
                    },
                ],
                MessageBody = new MessageMessageBody()
                {
                    Buttons =
                    [
                        new()
                        {
                            Event = new SentDmServicesCommonEntitiesMessageButtonEvent(

                            )
                            {
                                Description = "description",
                                End = "end",
                                Start = "start",
                                Title = "title",
                            },
                            Location = new SentDmServicesCommonEntitiesMessageButtonLocation(

                            )
                            {
                                Label = "label",
                                Latitude = "latitude",
                                Longitude = "longitude",
                            },
                            PostbackData = "postbackData",
                            Text = "text",
                            Type = "type",
                            Value = "value",
                            Webview = "webview",
                        },
                    ],
                    CardCount = 0,
                    CardMedia =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Content = "content",
                    FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

                    )
                    {
                        Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        FlowID = "flowId",
                        InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    },
                    Footer = "footer",
                    Header = "header",
                    HeaderMedia = new MessageHeaderMedia()
                    {
                        Type = "type",
                        Url = "url",
                    },
                    Media =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Subject = "subject",
                },
                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Phone = "phone",
                PhoneInternational = "phone_international",
                Price = 0,
                Reason = "reason",
                ReasonCode = "reason_code",
                RegionCode = "region_code",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = "status",
                TemplateCategory = "template_category",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
            },Error = new Webhooks::ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new ApiResponseOfCancelledMessage
        {
            Data = new CancelledMessage()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ActiveContactPrice = 0,
                Channel = "channel",
                ContactID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Direction = "direction",
                Events =
                [
                    new()
                    {
                        Status = "status",
                        Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Description = "description",
                        Reason = "reason",
                        ReasonCode = "reason_code",
                    },
                ],
                MessageBody = new MessageMessageBody()
                {
                    Buttons =
                    [
                        new()
                        {
                            Event = new SentDmServicesCommonEntitiesMessageButtonEvent(

                            )
                            {
                                Description = "description",
                                End = "end",
                                Start = "start",
                                Title = "title",
                            },
                            Location = new SentDmServicesCommonEntitiesMessageButtonLocation(

                            )
                            {
                                Label = "label",
                                Latitude = "latitude",
                                Longitude = "longitude",
                            },
                            PostbackData = "postbackData",
                            Text = "text",
                            Type = "type",
                            Value = "value",
                            Webview = "webview",
                        },
                    ],
                    CardCount = 0,
                    CardMedia =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Content = "content",
                    FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

                    )
                    {
                        Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        FlowID = "flowId",
                        InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    },
                    Footer = "footer",
                    Header = "header",
                    HeaderMedia = new MessageHeaderMedia()
                    {
                        Type = "type",
                        Url = "url",
                    },
                    Media =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Subject = "subject",
                },
                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Phone = "phone",
                PhoneInternational = "phone_international",
                Price = 0,
                Reason = "reason",
                ReasonCode = "reason_code",
                RegionCode = "region_code",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = "status",
                TemplateCategory = "template_category",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
            },Error = new Webhooks::ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },

            // Null should be interpreted as omitted for these properties
            Meta = null,Success = null,
        };

        Assert.Null(model.Meta);
        Assert.False(model.RawData.ContainsKey("meta"));Assert.Null(model.Success);
        Assert.False(model.RawData.ContainsKey("success"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ApiResponseOfCancelledMessage
        {
            Data = new CancelledMessage()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ActiveContactPrice = 0,
                Channel = "channel",
                ContactID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Direction = "direction",
                Events =
                [
                    new()
                    {
                        Status = "status",
                        Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Description = "description",
                        Reason = "reason",
                        ReasonCode = "reason_code",
                    },
                ],
                MessageBody = new MessageMessageBody()
                {
                    Buttons =
                    [
                        new()
                        {
                            Event = new SentDmServicesCommonEntitiesMessageButtonEvent(

                            )
                            {
                                Description = "description",
                                End = "end",
                                Start = "start",
                                Title = "title",
                            },
                            Location = new SentDmServicesCommonEntitiesMessageButtonLocation(

                            )
                            {
                                Label = "label",
                                Latitude = "latitude",
                                Longitude = "longitude",
                            },
                            PostbackData = "postbackData",
                            Text = "text",
                            Type = "type",
                            Value = "value",
                            Webview = "webview",
                        },
                    ],
                    CardCount = 0,
                    CardMedia =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Content = "content",
                    FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

                    )
                    {
                        Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        FlowID = "flowId",
                        InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    },
                    Footer = "footer",
                    Header = "header",
                    HeaderMedia = new MessageHeaderMedia()
                    {
                        Type = "type",
                        Url = "url",
                    },
                    Media =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Subject = "subject",
                },
                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Phone = "phone",
                PhoneInternational = "phone_international",
                Price = 0,
                Reason = "reason",
                ReasonCode = "reason_code",
                RegionCode = "region_code",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = "status",
                TemplateCategory = "template_category",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
            },Error = new Webhooks::ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },

            // Null should be interpreted as omitted for these properties
            Meta = null,Success = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ApiResponseOfCancelledMessage
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        Assert.Null(model.Data);
        Assert.False(model.RawData.ContainsKey("data"));Assert.Null(model.Error);
        Assert.False(model.RawData.ContainsKey("error"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ApiResponseOfCancelledMessage
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ApiResponseOfCancelledMessage
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,

            Data = null,Error = null,
        };

        Assert.Null(model.Data);
        Assert.True(model.RawData.ContainsKey("data"));Assert.Null(model.Error);
        Assert.True(model.RawData.ContainsKey("error"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ApiResponseOfCancelledMessage
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,

            Data = null,Error = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ApiResponseOfCancelledMessage
        {
            Data = new CancelledMessage()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ActiveContactPrice = 0,
                Channel = "channel",
                ContactID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Direction = "direction",
                Events =
                [
                    new()
                    {
                        Status = "status",
                        Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Description = "description",
                        Reason = "reason",
                        ReasonCode = "reason_code",
                    },
                ],
                MessageBody = new MessageMessageBody()
                {
                    Buttons =
                    [
                        new()
                        {
                            Event = new SentDmServicesCommonEntitiesMessageButtonEvent(

                            )
                            {
                                Description = "description",
                                End = "end",
                                Start = "start",
                                Title = "title",
                            },
                            Location = new SentDmServicesCommonEntitiesMessageButtonLocation(

                            )
                            {
                                Label = "label",
                                Latitude = "latitude",
                                Longitude = "longitude",
                            },
                            PostbackData = "postbackData",
                            Text = "text",
                            Type = "type",
                            Value = "value",
                            Webview = "webview",
                        },
                    ],
                    CardCount = 0,
                    CardMedia =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Content = "content",
                    FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

                    )
                    {
                        Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        FlowID = "flowId",
                        InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    },
                    Footer = "footer",
                    Header = "header",
                    HeaderMedia = new MessageHeaderMedia()
                    {
                        Type = "type",
                        Url = "url",
                    },
                    Media =
                    [
                        new()
                        {
                            MediaType = "mediaType",
                            MimeType = "mimeType",
                            SizeBytes = 0,
                            SourceHashSha256 = "sourceHashSha256",
                            ThumbnailUrl = "thumbnailUrl",
                            Url = "url",
                        },
                    ],
                    Subject = "subject",
                },
                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Phone = "phone",
                PhoneInternational = "phone_international",
                Price = 0,
                Reason = "reason",
                ReasonCode = "reason_code",
                RegionCode = "region_code",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = "status",
                TemplateCategory = "template_category",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateName = "template_name",
            },Error = new Webhooks::ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        ApiResponseOfCancelledMessage copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DataTest : TestBase
{
    [Fact]
    public void CancelledMessageValidationWorks()
    {
        Data value = new CancelledMessage()
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ActiveContactPrice = 0,
            Channel = "channel",
            ContactID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Direction = "direction",
            Events =
            [
                new()
                {
                    Status = "status",
                    Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    Reason = "reason",
                    ReasonCode = "reason_code",
                },
            ],
            MessageBody = new MessageMessageBody()
            {
                Buttons =
                [
                    new()
                    {
                        Event = new SentDmServicesCommonEntitiesMessageButtonEvent(

                        )
                        {
                            Description = "description",
                            End = "end",
                            Start = "start",
                            Title = "title",
                        },
                        Location = new SentDmServicesCommonEntitiesMessageButtonLocation(

                        )
                        {
                            Label = "label",
                            Latitude = "latitude",
                            Longitude = "longitude",
                        },
                        PostbackData = "postbackData",
                        Text = "text",
                        Type = "type",
                        Value = "value",
                        Webview = "webview",
                    },
                ],
                CardCount = 0,
                CardMedia =
                [
                    new()
                    {
                        MediaType = "mediaType",
                        MimeType = "mimeType",
                        SizeBytes = 0,
                        SourceHashSha256 = "sourceHashSha256",
                        ThumbnailUrl = "thumbnailUrl",
                        Url = "url",
                    },
                ],
                Content = "content",
                FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

                )
                {
                    Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    FlowID = "flowId",
                    InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                },
                Footer = "footer",
                Header = "header",
                HeaderMedia = new MessageHeaderMedia()
                {
                    Type = "type",
                    Url = "url",
                },
                Media =
                [
                    new()
                    {
                        MediaType = "mediaType",
                        MimeType = "mimeType",
                        SizeBytes = 0,
                        SourceHashSha256 = "sourceHashSha256",
                        ThumbnailUrl = "thumbnailUrl",
                        Url = "url",
                    },
                ],
                Subject = "subject",
            },
            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Phone = "phone",
            PhoneInternational = "phone_international",
            Price = 0,
            Reason = "reason",
            ReasonCode = "reason_code",
            RegionCode = "region_code",
            ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = "status",
            TemplateCategory = "template_category",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Data value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void CancelledMessageSerializationRoundtripWorks()
    {
        Data value = new CancelledMessage()
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ActiveContactPrice = 0,
            Channel = "channel",
            ContactID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Direction = "direction",
            Events =
            [
                new()
                {
                    Status = "status",
                    Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    Reason = "reason",
                    ReasonCode = "reason_code",
                },
            ],
            MessageBody = new MessageMessageBody()
            {
                Buttons =
                [
                    new()
                    {
                        Event = new SentDmServicesCommonEntitiesMessageButtonEvent(

                        )
                        {
                            Description = "description",
                            End = "end",
                            Start = "start",
                            Title = "title",
                        },
                        Location = new SentDmServicesCommonEntitiesMessageButtonLocation(

                        )
                        {
                            Label = "label",
                            Latitude = "latitude",
                            Longitude = "longitude",
                        },
                        PostbackData = "postbackData",
                        Text = "text",
                        Type = "type",
                        Value = "value",
                        Webview = "webview",
                    },
                ],
                CardCount = 0,
                CardMedia =
                [
                    new()
                    {
                        MediaType = "mediaType",
                        MimeType = "mimeType",
                        SizeBytes = 0,
                        SourceHashSha256 = "sourceHashSha256",
                        ThumbnailUrl = "thumbnailUrl",
                        Url = "url",
                    },
                ],
                Content = "content",
                FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

                )
                {
                    Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    FlowID = "flowId",
                    InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                },
                Footer = "footer",
                Header = "header",
                HeaderMedia = new MessageHeaderMedia()
                {
                    Type = "type",
                    Url = "url",
                },
                Media =
                [
                    new()
                    {
                        MediaType = "mediaType",
                        MimeType = "mimeType",
                        SizeBytes = 0,
                        SourceHashSha256 = "sourceHashSha256",
                        ThumbnailUrl = "thumbnailUrl",
                        Url = "url",
                    },
                ],
                Subject = "subject",
            },
            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Phone = "phone",
            PhoneInternational = "phone_international",
            Price = 0,
            Reason = "reason",
            ReasonCode = "reason_code",
            RegionCode = "region_code",
            ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = "status",
            TemplateCategory = "template_category",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateName = "template_name",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Data value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ErrorTest : TestBase
{
    [Fact]
    public void DetailValidationWorks()
    {
        Error value = new Webhooks::ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Error value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void DetailSerializationRoundtripWorks()
    {
        Error value = new Webhooks::ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Error value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}