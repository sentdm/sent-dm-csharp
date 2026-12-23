using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Messages;

namespace Sentdm.Tests.Models.Messages;

public class MessageMessageBodyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MessageMessageBody
        {
            Buttons =
            [
                new()
                {
                    Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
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
            ],CardCount = 0,CardMedia =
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
            ],Content = "content",FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flowId",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Footer = "footer",Header = "header",HeaderMedia = new MessageHeaderMedia(

            )
            {
                Type = "type",
                Url = "url",
            },Media =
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
            ],Subject = "subject",
        };

        List<MessageButton> expectedButtons =
        [
            new()
            {
                Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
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
        ];
        int expectedCardCount = 0;
        List<MessageMedia> expectedCardMedia =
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
        ];
        string expectedContent = "content";
        FlowResponse expectedFlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

        )
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
            FlowID = "flowId",
            InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };
        string expectedFooter = "footer";
        string expectedHeader = "header";
        HeaderMedia expectedHeaderMedia = new MessageHeaderMedia()
        {
            Type = "type",
            Url = "url",
        };
        List<MessageMedia> expectedMedia =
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
        ];
        string expectedSubject = "subject";

        Assert.NotNull(model.Buttons);
        Assert.Equal(expectedButtons.Count, model.Buttons.Count);
        for (int i = 0; i < expectedButtons.Count; i++)
        {
            Assert.Equal(expectedButtons[i], model.Buttons[i]);
        }
        Assert.Equal(expectedCardCount, model.CardCount);
        Assert.NotNull(model.CardMedia);
        Assert.Equal(expectedCardMedia.Count, model.CardMedia.Count);
        for (int i = 0; i < expectedCardMedia.Count; i++)
        {
            Assert.Equal(expectedCardMedia[i], model.CardMedia[i]);
        }
        Assert.Equal(expectedContent, model.Content);
        Assert.Equal(expectedFlowResponse, model.FlowResponse);
        Assert.Equal(expectedFooter, model.Footer);
        Assert.Equal(expectedHeader, model.Header);
        Assert.Equal(expectedHeaderMedia, model.HeaderMedia);
        Assert.NotNull(model.Media);
        Assert.Equal(expectedMedia.Count, model.Media.Count);
        for (int i = 0; i < expectedMedia.Count; i++)
        {
            Assert.Equal(expectedMedia[i], model.Media[i]);
        }
        Assert.Equal(expectedSubject, model.Subject);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MessageMessageBody
        {
            Buttons =
            [
                new()
                {
                    Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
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
            ],CardCount = 0,CardMedia =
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
            ],Content = "content",FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flowId",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Footer = "footer",Header = "header",HeaderMedia = new MessageHeaderMedia(

            )
            {
                Type = "type",
                Url = "url",
            },Media =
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
            ],Subject = "subject",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageMessageBody>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MessageMessageBody
        {
            Buttons =
            [
                new()
                {
                    Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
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
            ],CardCount = 0,CardMedia =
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
            ],Content = "content",FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flowId",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Footer = "footer",Header = "header",HeaderMedia = new MessageHeaderMedia(

            )
            {
                Type = "type",
                Url = "url",
            },Media =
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
            ],Subject = "subject",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageMessageBody>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        List<MessageButton> expectedButtons =
        [
            new()
            {
                Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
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
        ];
        int expectedCardCount = 0;
        List<MessageMedia> expectedCardMedia =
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
        ];
        string expectedContent = "content";
        FlowResponse expectedFlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

        )
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
            FlowID = "flowId",
            InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };
        string expectedFooter = "footer";
        string expectedHeader = "header";
        HeaderMedia expectedHeaderMedia = new MessageHeaderMedia()
        {
            Type = "type",
            Url = "url",
        };
        List<MessageMedia> expectedMedia =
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
        ];
        string expectedSubject = "subject";

        Assert.NotNull(deserialized.Buttons);
        Assert.Equal(expectedButtons.Count, deserialized.Buttons.Count);
        for (int i = 0; i < expectedButtons.Count; i++)
        {
            Assert.Equal(expectedButtons[i], deserialized.Buttons[i]);
        }
        Assert.Equal(expectedCardCount, deserialized.CardCount);
        Assert.NotNull(deserialized.CardMedia);
        Assert.Equal(expectedCardMedia.Count, deserialized.CardMedia.Count);
        for (int i = 0; i < expectedCardMedia.Count; i++)
        {
            Assert.Equal(expectedCardMedia[i], deserialized.CardMedia[i]);
        }
        Assert.Equal(expectedContent, deserialized.Content);
        Assert.Equal(expectedFlowResponse, deserialized.FlowResponse);
        Assert.Equal(expectedFooter, deserialized.Footer);
        Assert.Equal(expectedHeader, deserialized.Header);
        Assert.Equal(expectedHeaderMedia, deserialized.HeaderMedia);
        Assert.NotNull(deserialized.Media);
        Assert.Equal(expectedMedia.Count, deserialized.Media.Count);
        for (int i = 0; i < expectedMedia.Count; i++)
        {
            Assert.Equal(expectedMedia[i], deserialized.Media[i]);
        }
        Assert.Equal(expectedSubject, deserialized.Subject);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MessageMessageBody
        {
            Buttons =
            [
                new()
                {
                    Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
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
            ],CardCount = 0,CardMedia =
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
            ],Content = "content",FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flowId",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Footer = "footer",Header = "header",HeaderMedia = new MessageHeaderMedia(

            )
            {
                Type = "type",
                Url = "url",
            },Media =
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
            ],Subject = "subject",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MessageMessageBody
        {
            Buttons =
            [
                new()
                {
                    Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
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
            ],CardCount = 0,CardMedia =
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
            ],FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flowId",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Footer = "footer",Header = "header",HeaderMedia = new MessageHeaderMedia(

            )
            {
                Type = "type",
                Url = "url",
            },Media =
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
            ],Subject = "subject",
        };

        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new MessageMessageBody
        {
            Buttons =
            [
                new()
                {
                    Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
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
            ],CardCount = 0,CardMedia =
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
            ],FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flowId",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Footer = "footer",Header = "header",HeaderMedia = new MessageHeaderMedia(

            )
            {
                Type = "type",
                Url = "url",
            },Media =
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
            ],Subject = "subject",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new MessageMessageBody
        {
            Buttons =
            [
                new()
                {
                    Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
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
            ],CardCount = 0,CardMedia =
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
            ],FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flowId",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Footer = "footer",Header = "header",HeaderMedia = new MessageHeaderMedia(

            )
            {
                Type = "type",
                Url = "url",
            },Media =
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
            ],Subject = "subject",

            // Null should be interpreted as omitted for these properties
            Content = null,
        };

        Assert.Null(model.Content);
        Assert.False(model.RawData.ContainsKey("content"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MessageMessageBody
        {
            Buttons =
            [
                new()
                {
                    Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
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
            ],CardCount = 0,CardMedia =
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
            ],FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flowId",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Footer = "footer",Header = "header",HeaderMedia = new MessageHeaderMedia(

            )
            {
                Type = "type",
                Url = "url",
            },Media =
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
            ],Subject = "subject",

            // Null should be interpreted as omitted for these properties
            Content = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MessageMessageBody
        {
            Content = "content",
        };

        Assert.Null(model.Buttons);
        Assert.False(model.RawData.ContainsKey("buttons"));Assert.Null(model.CardCount);
        Assert.False(model.RawData.ContainsKey("cardCount"));Assert.Null(model.CardMedia);
        Assert.False(model.RawData.ContainsKey("cardMedia"));Assert.Null(model.FlowResponse);
        Assert.False(model.RawData.ContainsKey("flowResponse"));Assert.Null(model.Footer);
        Assert.False(model.RawData.ContainsKey("footer"));Assert.Null(model.Header);
        Assert.False(model.RawData.ContainsKey("header"));Assert.Null(model.HeaderMedia);
        Assert.False(model.RawData.ContainsKey("headerMedia"));Assert.Null(model.Media);
        Assert.False(model.RawData.ContainsKey("media"));Assert.Null(model.Subject);
        Assert.False(model.RawData.ContainsKey("subject"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new MessageMessageBody
        {
            Content = "content",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new MessageMessageBody
        {
            Content = "content",

            Buttons = null,CardCount = null,CardMedia = null,FlowResponse = null,Footer = null,Header = null,HeaderMedia = null,Media = null,Subject = null,
        };

        Assert.Null(model.Buttons);
        Assert.True(model.RawData.ContainsKey("buttons"));Assert.Null(model.CardCount);
        Assert.True(model.RawData.ContainsKey("cardCount"));Assert.Null(model.CardMedia);
        Assert.True(model.RawData.ContainsKey("cardMedia"));Assert.Null(model.FlowResponse);
        Assert.True(model.RawData.ContainsKey("flowResponse"));Assert.Null(model.Footer);
        Assert.True(model.RawData.ContainsKey("footer"));Assert.Null(model.Header);
        Assert.True(model.RawData.ContainsKey("header"));Assert.Null(model.HeaderMedia);
        Assert.True(model.RawData.ContainsKey("headerMedia"));Assert.Null(model.Media);
        Assert.True(model.RawData.ContainsKey("media"));Assert.Null(model.Subject);
        Assert.True(model.RawData.ContainsKey("subject"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MessageMessageBody
        {
            Content = "content",

            Buttons = null,CardCount = null,CardMedia = null,FlowResponse = null,Footer = null,Header = null,HeaderMedia = null,Media = null,Subject = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MessageMessageBody
        {
            Buttons =
            [
                new()
                {
                    Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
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
            ],CardCount = 0,CardMedia =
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
            ],Content = "content",FlowResponse = new SentDmServicesCommonEntitiesMessageFlowResponse(

            )
            {
                Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
                FlowID = "flowId",
                InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            },Footer = "footer",Header = "header",HeaderMedia = new MessageHeaderMedia(

            )
            {
                Type = "type",
                Url = "url",
            },Media =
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
            ],Subject = "subject",
        };

        MessageMessageBody copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class FlowResponseTest : TestBase
{
    [Fact]
    public void SentDmServicesCommonEntitiesMessageValidationWorks()
    {
        FlowResponse value = new SentDmServicesCommonEntitiesMessageFlowResponse(

        )
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
            FlowID = "flowId",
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
    public void SentDmServicesCommonEntitiesMessageSerializationRoundtripWorks()
    {
        FlowResponse value = new SentDmServicesCommonEntitiesMessageFlowResponse(

        )
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
            FlowID = "flowId",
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

public class SentDmServicesCommonEntitiesMessageFlowResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageFlowResponse
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),FlowID = "flowId",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        JsonElement expectedAnswers = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedFlowID = "flowId";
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
        var model = new SentDmServicesCommonEntitiesMessageFlowResponse
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),FlowID = "flowId",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SentDmServicesCommonEntitiesMessageFlowResponse>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageFlowResponse
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),FlowID = "flowId",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SentDmServicesCommonEntitiesMessageFlowResponse>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        JsonElement expectedAnswers = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedFlowID = "flowId";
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
        var model = new SentDmServicesCommonEntitiesMessageFlowResponse
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),FlowID = "flowId",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageFlowResponse
        {
            FlowID = "flowId",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(model.Answers);
        Assert.False(model.RawData.ContainsKey("answers"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageFlowResponse
        {
            FlowID = "flowId",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageFlowResponse
        {
            FlowID = "flowId",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            // Null should be interpreted as omitted for these properties
            Answers = null,
        };

        Assert.Null(model.Answers);
        Assert.False(model.RawData.ContainsKey("answers"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageFlowResponse
        {
            FlowID = "flowId",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            // Null should be interpreted as omitted for these properties
            Answers = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageFlowResponse
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(model.FlowID);
        Assert.False(model.RawData.ContainsKey("flowId"));Assert.Null(model.InReplyTo);
        Assert.False(model.RawData.ContainsKey("inReplyTo"));Assert.Null(model.TemplateID);
        Assert.False(model.RawData.ContainsKey("templateId"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageFlowResponse
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageFlowResponse
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),

            FlowID = null,InReplyTo = null,TemplateID = null,
        };

        Assert.Null(model.FlowID);
        Assert.True(model.RawData.ContainsKey("flowId"));Assert.Null(model.InReplyTo);
        Assert.True(model.RawData.ContainsKey("inReplyTo"));Assert.Null(model.TemplateID);
        Assert.True(model.RawData.ContainsKey("templateId"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageFlowResponse
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),

            FlowID = null,InReplyTo = null,TemplateID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageFlowResponse
        {
            Answers = JsonSerializer.Deserialize<JsonElement>("{}"),FlowID = "flowId",InReplyTo = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        SentDmServicesCommonEntitiesMessageFlowResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class HeaderMediaTest : TestBase
{
    [Fact]
    public void MessageValidationWorks()
    {
        HeaderMedia value = new MessageHeaderMedia()
        {
            Type = "type",
            Url = "url",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        HeaderMedia value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void MessageSerializationRoundtripWorks()
    {
        HeaderMedia value = new MessageHeaderMedia()
        {
            Type = "type",
            Url = "url",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<HeaderMedia>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        HeaderMedia value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<HeaderMedia>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}