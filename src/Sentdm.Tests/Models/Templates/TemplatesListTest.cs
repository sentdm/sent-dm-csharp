using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Webhooks;
using Templates = Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplatesListTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesList
        {
            Pagination = new()
            {
                Cursors = new() { After = "after", Before = "before" },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
            Templates =
            [
                new()
                {
                    CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoReplyAction = "auto_reply_action",
                    AutoReplyChannel = "auto_reply_channel",
                    AutoReplyNumberType = "auto_reply_number_type",
                    AutoReplySender = "auto_reply_sender",
                    Category = "category",
                    ChannelStatuses =
                    [
                        new()
                        {
                            Channel = "channel",
                            Reason = "reason",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Channels = ["string"],
                    ContentFormat = "content_format",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Definition = new Templates::TemplateDefinition()
                    {
                        Body = new()
                        {
                            Mms = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                                Media = [new() { MediaType = "mediaType", Url = "url" }],
                                Subject = "subject",
                            },
                            MultiChannel = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Rcs = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Sms = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Whatsapp = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                        },
                        AuthenticationConfig = new()
                        {
                            AddSecurityRecommendation = true,
                            CodeExpirationMinutes = 0,
                        },
                        Buttons =
                        [
                            new()
                            {
                                Props = new()
                                {
                                    ActiveFor = 1,
                                    CountryCode = "x",
                                    OfferCode = "x",
                                    PhoneNumber = "x",
                                    QuickReplyType = "x",
                                    Text = "text",
                                    Url = "url",
                                    UrlType = "x",
                                    Variables =
                                    [
                                        new()
                                        {
                                            Name = "x",
                                            Props = new()
                                            {
                                                MediaType = "x",
                                                Sample = "x",
                                                Url = "x",
                                                VariableType = "x",
                                                Alt = "alt",
                                                Regex = "regex",
                                                ShortUrl = "shortUrl",
                                            },
                                            Type = "x",
                                            ID = 0,
                                        },
                                    ],
                                    AutofillText = "autofillText",
                                    OtpType = "otpType",
                                    PackageName = "packageName",
                                    SignatureHash = "signatureHash",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        DefinitionVersion = "definitionVersion",
                        Footer = new()
                        {
                            Template = "P",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                        Header = new()
                        {
                            Template = "template",
                            ExampleUrl = "example_url",
                            Location = new()
                            {
                                Address = "x",
                                Latitude = "x",
                                Longitude = "x",
                                Name = "x",
                            },
                            StaticResource = true,
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                    },
                    IsPublished = true,
                    Language = "language",
                    Name = "name",
                    Slug = "slug",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Variables = ["string"],
                },
            ],
        };

        PaginationMeta expectedPagination = new()
        {
            Cursors = new() { After = "after", Before = "before" },
            HasMore = true,
            Page = 0,
            PageSize = 0,
            TotalCount = 0,
            TotalPages = 0,
        };
        List<Templates::TemplatesListTemplate> expectedTemplates =
        [
            new()
            {
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                AutoReplyChannel = "auto_reply_channel",
                AutoReplyNumberType = "auto_reply_number_type",
                AutoReplySender = "auto_reply_sender",
                Category = "category",
                ChannelStatuses =
                [
                    new()
                    {
                        Channel = "channel",
                        Reason = "reason",
                        Status = "status",
                        UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                Channels = ["string"],
                ContentFormat = "content_format",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Definition = new Templates::TemplateDefinition()
                {
                    Body = new()
                    {
                        Mms = new()
                        {
                            Template = "template",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                            Media = [new() { MediaType = "mediaType", Url = "url" }],
                            Subject = "subject",
                        },
                        MultiChannel = new()
                        {
                            Template = "template",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                        Rcs = new()
                        {
                            Template = "template",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                        Sms = new()
                        {
                            Template = "template",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                        Whatsapp = new()
                        {
                            Template = "template",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                    },
                    AuthenticationConfig = new()
                    {
                        AddSecurityRecommendation = true,
                        CodeExpirationMinutes = 0,
                    },
                    Buttons =
                    [
                        new()
                        {
                            Props = new()
                            {
                                ActiveFor = 1,
                                CountryCode = "x",
                                OfferCode = "x",
                                PhoneNumber = "x",
                                QuickReplyType = "x",
                                Text = "text",
                                Url = "url",
                                UrlType = "x",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                                AutofillText = "autofillText",
                                OtpType = "otpType",
                                PackageName = "packageName",
                                SignatureHash = "signatureHash",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                    DefinitionVersion = "definitionVersion",
                    Footer = new()
                    {
                        Template = "P",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Header = new()
                    {
                        Template = "template",
                        ExampleUrl = "example_url",
                        Location = new()
                        {
                            Address = "x",
                            Latitude = "x",
                            Longitude = "x",
                            Name = "x",
                        },
                        StaticResource = true,
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                },
                IsPublished = true,
                Language = "language",
                Name = "name",
                Slug = "slug",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Variables = ["string"],
            },
        ];

        Assert.Equal(expectedPagination, model.Pagination);
        Assert.NotNull(model.Templates);
        Assert.Equal(expectedTemplates.Count, model.Templates.Count);
        for (int i = 0; i < expectedTemplates.Count; i++)
        {
            Assert.Equal(expectedTemplates[i], model.Templates[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesList
        {
            Pagination = new()
            {
                Cursors = new() { After = "after", Before = "before" },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
            Templates =
            [
                new()
                {
                    CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoReplyAction = "auto_reply_action",
                    AutoReplyChannel = "auto_reply_channel",
                    AutoReplyNumberType = "auto_reply_number_type",
                    AutoReplySender = "auto_reply_sender",
                    Category = "category",
                    ChannelStatuses =
                    [
                        new()
                        {
                            Channel = "channel",
                            Reason = "reason",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Channels = ["string"],
                    ContentFormat = "content_format",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Definition = new Templates::TemplateDefinition()
                    {
                        Body = new()
                        {
                            Mms = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                                Media = [new() { MediaType = "mediaType", Url = "url" }],
                                Subject = "subject",
                            },
                            MultiChannel = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Rcs = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Sms = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Whatsapp = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                        },
                        AuthenticationConfig = new()
                        {
                            AddSecurityRecommendation = true,
                            CodeExpirationMinutes = 0,
                        },
                        Buttons =
                        [
                            new()
                            {
                                Props = new()
                                {
                                    ActiveFor = 1,
                                    CountryCode = "x",
                                    OfferCode = "x",
                                    PhoneNumber = "x",
                                    QuickReplyType = "x",
                                    Text = "text",
                                    Url = "url",
                                    UrlType = "x",
                                    Variables =
                                    [
                                        new()
                                        {
                                            Name = "x",
                                            Props = new()
                                            {
                                                MediaType = "x",
                                                Sample = "x",
                                                Url = "x",
                                                VariableType = "x",
                                                Alt = "alt",
                                                Regex = "regex",
                                                ShortUrl = "shortUrl",
                                            },
                                            Type = "x",
                                            ID = 0,
                                        },
                                    ],
                                    AutofillText = "autofillText",
                                    OtpType = "otpType",
                                    PackageName = "packageName",
                                    SignatureHash = "signatureHash",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        DefinitionVersion = "definitionVersion",
                        Footer = new()
                        {
                            Template = "P",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                        Header = new()
                        {
                            Template = "template",
                            ExampleUrl = "example_url",
                            Location = new()
                            {
                                Address = "x",
                                Latitude = "x",
                                Longitude = "x",
                                Name = "x",
                            },
                            StaticResource = true,
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                    },
                    IsPublished = true,
                    Language = "language",
                    Name = "name",
                    Slug = "slug",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Variables = ["string"],
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::TemplatesList>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesList
        {
            Pagination = new()
            {
                Cursors = new() { After = "after", Before = "before" },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
            Templates =
            [
                new()
                {
                    CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoReplyAction = "auto_reply_action",
                    AutoReplyChannel = "auto_reply_channel",
                    AutoReplyNumberType = "auto_reply_number_type",
                    AutoReplySender = "auto_reply_sender",
                    Category = "category",
                    ChannelStatuses =
                    [
                        new()
                        {
                            Channel = "channel",
                            Reason = "reason",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Channels = ["string"],
                    ContentFormat = "content_format",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Definition = new Templates::TemplateDefinition()
                    {
                        Body = new()
                        {
                            Mms = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                                Media = [new() { MediaType = "mediaType", Url = "url" }],
                                Subject = "subject",
                            },
                            MultiChannel = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Rcs = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Sms = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Whatsapp = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                        },
                        AuthenticationConfig = new()
                        {
                            AddSecurityRecommendation = true,
                            CodeExpirationMinutes = 0,
                        },
                        Buttons =
                        [
                            new()
                            {
                                Props = new()
                                {
                                    ActiveFor = 1,
                                    CountryCode = "x",
                                    OfferCode = "x",
                                    PhoneNumber = "x",
                                    QuickReplyType = "x",
                                    Text = "text",
                                    Url = "url",
                                    UrlType = "x",
                                    Variables =
                                    [
                                        new()
                                        {
                                            Name = "x",
                                            Props = new()
                                            {
                                                MediaType = "x",
                                                Sample = "x",
                                                Url = "x",
                                                VariableType = "x",
                                                Alt = "alt",
                                                Regex = "regex",
                                                ShortUrl = "shortUrl",
                                            },
                                            Type = "x",
                                            ID = 0,
                                        },
                                    ],
                                    AutofillText = "autofillText",
                                    OtpType = "otpType",
                                    PackageName = "packageName",
                                    SignatureHash = "signatureHash",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        DefinitionVersion = "definitionVersion",
                        Footer = new()
                        {
                            Template = "P",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                        Header = new()
                        {
                            Template = "template",
                            ExampleUrl = "example_url",
                            Location = new()
                            {
                                Address = "x",
                                Latitude = "x",
                                Longitude = "x",
                                Name = "x",
                            },
                            StaticResource = true,
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                    },
                    IsPublished = true,
                    Language = "language",
                    Name = "name",
                    Slug = "slug",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Variables = ["string"],
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::TemplatesList>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        PaginationMeta expectedPagination = new()
        {
            Cursors = new() { After = "after", Before = "before" },
            HasMore = true,
            Page = 0,
            PageSize = 0,
            TotalCount = 0,
            TotalPages = 0,
        };
        List<Templates::TemplatesListTemplate> expectedTemplates =
        [
            new()
            {
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                AutoReplyChannel = "auto_reply_channel",
                AutoReplyNumberType = "auto_reply_number_type",
                AutoReplySender = "auto_reply_sender",
                Category = "category",
                ChannelStatuses =
                [
                    new()
                    {
                        Channel = "channel",
                        Reason = "reason",
                        Status = "status",
                        UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                Channels = ["string"],
                ContentFormat = "content_format",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Definition = new Templates::TemplateDefinition()
                {
                    Body = new()
                    {
                        Mms = new()
                        {
                            Template = "template",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                            Media = [new() { MediaType = "mediaType", Url = "url" }],
                            Subject = "subject",
                        },
                        MultiChannel = new()
                        {
                            Template = "template",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                        Rcs = new()
                        {
                            Template = "template",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                        Sms = new()
                        {
                            Template = "template",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                        Whatsapp = new()
                        {
                            Template = "template",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                    },
                    AuthenticationConfig = new()
                    {
                        AddSecurityRecommendation = true,
                        CodeExpirationMinutes = 0,
                    },
                    Buttons =
                    [
                        new()
                        {
                            Props = new()
                            {
                                ActiveFor = 1,
                                CountryCode = "x",
                                OfferCode = "x",
                                PhoneNumber = "x",
                                QuickReplyType = "x",
                                Text = "text",
                                Url = "url",
                                UrlType = "x",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                                AutofillText = "autofillText",
                                OtpType = "otpType",
                                PackageName = "packageName",
                                SignatureHash = "signatureHash",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                    DefinitionVersion = "definitionVersion",
                    Footer = new()
                    {
                        Template = "P",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Header = new()
                    {
                        Template = "template",
                        ExampleUrl = "example_url",
                        Location = new()
                        {
                            Address = "x",
                            Latitude = "x",
                            Longitude = "x",
                            Name = "x",
                        },
                        StaticResource = true,
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                },
                IsPublished = true,
                Language = "language",
                Name = "name",
                Slug = "slug",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Variables = ["string"],
            },
        ];

        Assert.Equal(expectedPagination, deserialized.Pagination);
        Assert.NotNull(deserialized.Templates);
        Assert.Equal(expectedTemplates.Count, deserialized.Templates.Count);
        for (int i = 0; i < expectedTemplates.Count; i++)
        {
            Assert.Equal(expectedTemplates[i], deserialized.Templates[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesList
        {
            Pagination = new()
            {
                Cursors = new() { After = "after", Before = "before" },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
            Templates =
            [
                new()
                {
                    CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoReplyAction = "auto_reply_action",
                    AutoReplyChannel = "auto_reply_channel",
                    AutoReplyNumberType = "auto_reply_number_type",
                    AutoReplySender = "auto_reply_sender",
                    Category = "category",
                    ChannelStatuses =
                    [
                        new()
                        {
                            Channel = "channel",
                            Reason = "reason",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Channels = ["string"],
                    ContentFormat = "content_format",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Definition = new Templates::TemplateDefinition()
                    {
                        Body = new()
                        {
                            Mms = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                                Media = [new() { MediaType = "mediaType", Url = "url" }],
                                Subject = "subject",
                            },
                            MultiChannel = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Rcs = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Sms = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Whatsapp = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                        },
                        AuthenticationConfig = new()
                        {
                            AddSecurityRecommendation = true,
                            CodeExpirationMinutes = 0,
                        },
                        Buttons =
                        [
                            new()
                            {
                                Props = new()
                                {
                                    ActiveFor = 1,
                                    CountryCode = "x",
                                    OfferCode = "x",
                                    PhoneNumber = "x",
                                    QuickReplyType = "x",
                                    Text = "text",
                                    Url = "url",
                                    UrlType = "x",
                                    Variables =
                                    [
                                        new()
                                        {
                                            Name = "x",
                                            Props = new()
                                            {
                                                MediaType = "x",
                                                Sample = "x",
                                                Url = "x",
                                                VariableType = "x",
                                                Alt = "alt",
                                                Regex = "regex",
                                                ShortUrl = "shortUrl",
                                            },
                                            Type = "x",
                                            ID = 0,
                                        },
                                    ],
                                    AutofillText = "autofillText",
                                    OtpType = "otpType",
                                    PackageName = "packageName",
                                    SignatureHash = "signatureHash",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        DefinitionVersion = "definitionVersion",
                        Footer = new()
                        {
                            Template = "P",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                        Header = new()
                        {
                            Template = "template",
                            ExampleUrl = "example_url",
                            Location = new()
                            {
                                Address = "x",
                                Latitude = "x",
                                Longitude = "x",
                                Name = "x",
                            },
                            StaticResource = true,
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                    },
                    IsPublished = true,
                    Language = "language",
                    Name = "name",
                    Slug = "slug",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Variables = ["string"],
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesList { };

        Assert.Null(model.Pagination);
        Assert.False(model.RawData.ContainsKey("pagination"));
        Assert.Null(model.Templates);
        Assert.False(model.RawData.ContainsKey("templates"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesList { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesList
        {
            // Null should be interpreted as omitted for these properties
            Pagination = null,
            Templates = null,
        };

        Assert.Null(model.Pagination);
        Assert.False(model.RawData.ContainsKey("pagination"));
        Assert.Null(model.Templates);
        Assert.False(model.RawData.ContainsKey("templates"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesList
        {
            // Null should be interpreted as omitted for these properties
            Pagination = null,
            Templates = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesList
        {
            Pagination = new()
            {
                Cursors = new() { After = "after", Before = "before" },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
            Templates =
            [
                new()
                {
                    CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoReplyAction = "auto_reply_action",
                    AutoReplyChannel = "auto_reply_channel",
                    AutoReplyNumberType = "auto_reply_number_type",
                    AutoReplySender = "auto_reply_sender",
                    Category = "category",
                    ChannelStatuses =
                    [
                        new()
                        {
                            Channel = "channel",
                            Reason = "reason",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Channels = ["string"],
                    ContentFormat = "content_format",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Definition = new Templates::TemplateDefinition()
                    {
                        Body = new()
                        {
                            Mms = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                                Media = [new() { MediaType = "mediaType", Url = "url" }],
                                Subject = "subject",
                            },
                            MultiChannel = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Rcs = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Sms = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                            Whatsapp = new()
                            {
                                Template = "template",
                                Type = "type",
                                Variables =
                                [
                                    new()
                                    {
                                        Name = "x",
                                        Props = new()
                                        {
                                            MediaType = "x",
                                            Sample = "x",
                                            Url = "x",
                                            VariableType = "x",
                                            Alt = "alt",
                                            Regex = "regex",
                                            ShortUrl = "shortUrl",
                                        },
                                        Type = "x",
                                        ID = 0,
                                    },
                                ],
                            },
                        },
                        AuthenticationConfig = new()
                        {
                            AddSecurityRecommendation = true,
                            CodeExpirationMinutes = 0,
                        },
                        Buttons =
                        [
                            new()
                            {
                                Props = new()
                                {
                                    ActiveFor = 1,
                                    CountryCode = "x",
                                    OfferCode = "x",
                                    PhoneNumber = "x",
                                    QuickReplyType = "x",
                                    Text = "text",
                                    Url = "url",
                                    UrlType = "x",
                                    Variables =
                                    [
                                        new()
                                        {
                                            Name = "x",
                                            Props = new()
                                            {
                                                MediaType = "x",
                                                Sample = "x",
                                                Url = "x",
                                                VariableType = "x",
                                                Alt = "alt",
                                                Regex = "regex",
                                                ShortUrl = "shortUrl",
                                            },
                                            Type = "x",
                                            ID = 0,
                                        },
                                    ],
                                    AutofillText = "autofillText",
                                    OtpType = "otpType",
                                    PackageName = "packageName",
                                    SignatureHash = "signatureHash",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        DefinitionVersion = "definitionVersion",
                        Footer = new()
                        {
                            Template = "P",
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                        Header = new()
                        {
                            Template = "template",
                            ExampleUrl = "example_url",
                            Location = new()
                            {
                                Address = "x",
                                Latitude = "x",
                                Longitude = "x",
                                Name = "x",
                            },
                            StaticResource = true,
                            Type = "type",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                        },
                    },
                    IsPublished = true,
                    Language = "language",
                    Name = "name",
                    Slug = "slug",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Variables = ["string"],
                },
            ],
        };

        Templates::TemplatesList copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplate
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            ChannelStatuses =
            [
                new()
                {
                    Channel = "channel",
                    Reason = "reason",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Channels = ["string"],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Definition = new Templates::TemplateDefinition()
            {
                Body = new()
                {
                    Mms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        Media = [new() { MediaType = "mediaType", Url = "url" }],
                        Subject = "subject",
                    },
                    MultiChannel = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Rcs = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Sms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Whatsapp = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                },
                AuthenticationConfig = new()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new()
                    {
                        Props = new()
                        {
                            ActiveFor = 1,
                            CountryCode = "x",
                            OfferCode = "x",
                            PhoneNumber = "x",
                            QuickReplyType = "x",
                            Text = "text",
                            Url = "url",
                            UrlType = "x",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                            AutofillText = "autofillText",
                            OtpType = "otpType",
                            PackageName = "packageName",
                            SignatureHash = "signatureHash",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                DefinitionVersion = "definitionVersion",
                Footer = new()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Header = new()
                {
                    Template = "template",
                    ExampleUrl = "example_url",
                    Location = new()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
            },
            IsPublished = true,
            Language = "language",
            Name = "name",
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
        };

        string expectedCustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedAutoReplyAction = "auto_reply_action";
        string expectedAutoReplyChannel = "auto_reply_channel";
        string expectedAutoReplyNumberType = "auto_reply_number_type";
        string expectedAutoReplySender = "auto_reply_sender";
        string expectedCategory = "category";
        List<Templates::ChannelStatus> expectedChannelStatuses =
        [
            new()
            {
                Channel = "channel",
                Reason = "reason",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        ];
        List<string> expectedChannels = ["string"];
        string expectedContentFormat = "content_format";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Templates::TemplatesListTemplateDefinition expectedDefinition =
            new Templates::TemplateDefinition()
            {
                Body = new()
                {
                    Mms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        Media = [new() { MediaType = "mediaType", Url = "url" }],
                        Subject = "subject",
                    },
                    MultiChannel = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Rcs = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Sms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Whatsapp = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                },
                AuthenticationConfig = new()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new()
                    {
                        Props = new()
                        {
                            ActiveFor = 1,
                            CountryCode = "x",
                            OfferCode = "x",
                            PhoneNumber = "x",
                            QuickReplyType = "x",
                            Text = "text",
                            Url = "url",
                            UrlType = "x",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                            AutofillText = "autofillText",
                            OtpType = "otpType",
                            PackageName = "packageName",
                            SignatureHash = "signatureHash",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                DefinitionVersion = "definitionVersion",
                Footer = new()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Header = new()
                {
                    Template = "template",
                    ExampleUrl = "example_url",
                    Location = new()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
            };
        bool expectedIsPublished = true;
        string expectedLanguage = "language";
        string expectedName = "name";
        string expectedSlug = "slug";
        string expectedStatus = "status";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<string> expectedVariables = ["string"];

        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAutoReplyAction, model.AutoReplyAction);
        Assert.Equal(expectedAutoReplyChannel, model.AutoReplyChannel);
        Assert.Equal(expectedAutoReplyNumberType, model.AutoReplyNumberType);
        Assert.Equal(expectedAutoReplySender, model.AutoReplySender);
        Assert.Equal(expectedCategory, model.Category);
        Assert.NotNull(model.ChannelStatuses);
        Assert.Equal(expectedChannelStatuses.Count, model.ChannelStatuses.Count);
        for (int i = 0; i < expectedChannelStatuses.Count; i++)
        {
            Assert.Equal(expectedChannelStatuses[i], model.ChannelStatuses[i]);
        }
        Assert.NotNull(model.Channels);
        Assert.Equal(expectedChannels.Count, model.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], model.Channels[i]);
        }
        Assert.Equal(expectedContentFormat, model.ContentFormat);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDefinition, model.Definition);
        Assert.Equal(expectedIsPublished, model.IsPublished);
        Assert.Equal(expectedLanguage, model.Language);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedSlug, model.Slug);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.NotNull(model.Variables);
        Assert.Equal(expectedVariables.Count, model.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.Equal(expectedVariables[i], model.Variables[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplate
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            ChannelStatuses =
            [
                new()
                {
                    Channel = "channel",
                    Reason = "reason",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Channels = ["string"],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Definition = new Templates::TemplateDefinition()
            {
                Body = new()
                {
                    Mms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        Media = [new() { MediaType = "mediaType", Url = "url" }],
                        Subject = "subject",
                    },
                    MultiChannel = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Rcs = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Sms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Whatsapp = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                },
                AuthenticationConfig = new()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new()
                    {
                        Props = new()
                        {
                            ActiveFor = 1,
                            CountryCode = "x",
                            OfferCode = "x",
                            PhoneNumber = "x",
                            QuickReplyType = "x",
                            Text = "text",
                            Url = "url",
                            UrlType = "x",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                            AutofillText = "autofillText",
                            OtpType = "otpType",
                            PackageName = "packageName",
                            SignatureHash = "signatureHash",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                DefinitionVersion = "definitionVersion",
                Footer = new()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Header = new()
                {
                    Template = "template",
                    ExampleUrl = "example_url",
                    Location = new()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
            },
            IsPublished = true,
            Language = "language",
            Name = "name",
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::TemplatesListTemplate>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplate
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            ChannelStatuses =
            [
                new()
                {
                    Channel = "channel",
                    Reason = "reason",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Channels = ["string"],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Definition = new Templates::TemplateDefinition()
            {
                Body = new()
                {
                    Mms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        Media = [new() { MediaType = "mediaType", Url = "url" }],
                        Subject = "subject",
                    },
                    MultiChannel = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Rcs = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Sms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Whatsapp = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                },
                AuthenticationConfig = new()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new()
                    {
                        Props = new()
                        {
                            ActiveFor = 1,
                            CountryCode = "x",
                            OfferCode = "x",
                            PhoneNumber = "x",
                            QuickReplyType = "x",
                            Text = "text",
                            Url = "url",
                            UrlType = "x",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                            AutofillText = "autofillText",
                            OtpType = "otpType",
                            PackageName = "packageName",
                            SignatureHash = "signatureHash",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                DefinitionVersion = "definitionVersion",
                Footer = new()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Header = new()
                {
                    Template = "template",
                    ExampleUrl = "example_url",
                    Location = new()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
            },
            IsPublished = true,
            Language = "language",
            Name = "name",
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::TemplatesListTemplate>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedAutoReplyAction = "auto_reply_action";
        string expectedAutoReplyChannel = "auto_reply_channel";
        string expectedAutoReplyNumberType = "auto_reply_number_type";
        string expectedAutoReplySender = "auto_reply_sender";
        string expectedCategory = "category";
        List<Templates::ChannelStatus> expectedChannelStatuses =
        [
            new()
            {
                Channel = "channel",
                Reason = "reason",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        ];
        List<string> expectedChannels = ["string"];
        string expectedContentFormat = "content_format";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Templates::TemplatesListTemplateDefinition expectedDefinition =
            new Templates::TemplateDefinition()
            {
                Body = new()
                {
                    Mms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        Media = [new() { MediaType = "mediaType", Url = "url" }],
                        Subject = "subject",
                    },
                    MultiChannel = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Rcs = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Sms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Whatsapp = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                },
                AuthenticationConfig = new()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new()
                    {
                        Props = new()
                        {
                            ActiveFor = 1,
                            CountryCode = "x",
                            OfferCode = "x",
                            PhoneNumber = "x",
                            QuickReplyType = "x",
                            Text = "text",
                            Url = "url",
                            UrlType = "x",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                            AutofillText = "autofillText",
                            OtpType = "otpType",
                            PackageName = "packageName",
                            SignatureHash = "signatureHash",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                DefinitionVersion = "definitionVersion",
                Footer = new()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Header = new()
                {
                    Template = "template",
                    ExampleUrl = "example_url",
                    Location = new()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
            };
        bool expectedIsPublished = true;
        string expectedLanguage = "language";
        string expectedName = "name";
        string expectedSlug = "slug";
        string expectedStatus = "status";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<string> expectedVariables = ["string"];

        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAutoReplyAction, deserialized.AutoReplyAction);
        Assert.Equal(expectedAutoReplyChannel, deserialized.AutoReplyChannel);
        Assert.Equal(expectedAutoReplyNumberType, deserialized.AutoReplyNumberType);
        Assert.Equal(expectedAutoReplySender, deserialized.AutoReplySender);
        Assert.Equal(expectedCategory, deserialized.Category);
        Assert.NotNull(deserialized.ChannelStatuses);
        Assert.Equal(expectedChannelStatuses.Count, deserialized.ChannelStatuses.Count);
        for (int i = 0; i < expectedChannelStatuses.Count; i++)
        {
            Assert.Equal(expectedChannelStatuses[i], deserialized.ChannelStatuses[i]);
        }
        Assert.NotNull(deserialized.Channels);
        Assert.Equal(expectedChannels.Count, deserialized.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], deserialized.Channels[i]);
        }
        Assert.Equal(expectedContentFormat, deserialized.ContentFormat);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDefinition, deserialized.Definition);
        Assert.Equal(expectedIsPublished, deserialized.IsPublished);
        Assert.Equal(expectedLanguage, deserialized.Language);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedSlug, deserialized.Slug);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.NotNull(deserialized.Variables);
        Assert.Equal(expectedVariables.Count, deserialized.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.Equal(expectedVariables[i], deserialized.Variables[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplate
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            ChannelStatuses =
            [
                new()
                {
                    Channel = "channel",
                    Reason = "reason",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Channels = ["string"],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Definition = new Templates::TemplateDefinition()
            {
                Body = new()
                {
                    Mms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        Media = [new() { MediaType = "mediaType", Url = "url" }],
                        Subject = "subject",
                    },
                    MultiChannel = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Rcs = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Sms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Whatsapp = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                },
                AuthenticationConfig = new()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new()
                    {
                        Props = new()
                        {
                            ActiveFor = 1,
                            CountryCode = "x",
                            OfferCode = "x",
                            PhoneNumber = "x",
                            QuickReplyType = "x",
                            Text = "text",
                            Url = "url",
                            UrlType = "x",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                            AutofillText = "autofillText",
                            OtpType = "otpType",
                            PackageName = "packageName",
                            SignatureHash = "signatureHash",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                DefinitionVersion = "definitionVersion",
                Footer = new()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Header = new()
                {
                    Template = "template",
                    ExampleUrl = "example_url",
                    Location = new()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
            },
            IsPublished = true,
            Language = "language",
            Name = "name",
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplate
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Channels = ["string"],
            Definition = new Templates::TemplateDefinition()
            {
                Body = new()
                {
                    Mms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        Media = [new() { MediaType = "mediaType", Url = "url" }],
                        Subject = "subject",
                    },
                    MultiChannel = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Rcs = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Sms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Whatsapp = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                },
                AuthenticationConfig = new()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new()
                    {
                        Props = new()
                        {
                            ActiveFor = 1,
                            CountryCode = "x",
                            OfferCode = "x",
                            PhoneNumber = "x",
                            QuickReplyType = "x",
                            Text = "text",
                            Url = "url",
                            UrlType = "x",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                            AutofillText = "autofillText",
                            OtpType = "otpType",
                            PackageName = "packageName",
                            SignatureHash = "signatureHash",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                DefinitionVersion = "definitionVersion",
                Footer = new()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Header = new()
                {
                    Template = "template",
                    ExampleUrl = "example_url",
                    Location = new()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
            },
            Slug = "slug",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Category);
        Assert.False(model.RawData.ContainsKey("category"));
        Assert.Null(model.ChannelStatuses);
        Assert.False(model.RawData.ContainsKey("channel_statuses"));
        Assert.Null(model.ContentFormat);
        Assert.False(model.RawData.ContainsKey("content_format"));
        Assert.Null(model.CreatedAt);
        Assert.False(model.RawData.ContainsKey("created_at"));
        Assert.Null(model.IsPublished);
        Assert.False(model.RawData.ContainsKey("is_published"));
        Assert.Null(model.Language);
        Assert.False(model.RawData.ContainsKey("language"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplate
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Channels = ["string"],
            Definition = new Templates::TemplateDefinition()
            {
                Body = new()
                {
                    Mms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        Media = [new() { MediaType = "mediaType", Url = "url" }],
                        Subject = "subject",
                    },
                    MultiChannel = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Rcs = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Sms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Whatsapp = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                },
                AuthenticationConfig = new()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new()
                    {
                        Props = new()
                        {
                            ActiveFor = 1,
                            CountryCode = "x",
                            OfferCode = "x",
                            PhoneNumber = "x",
                            QuickReplyType = "x",
                            Text = "text",
                            Url = "url",
                            UrlType = "x",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                            AutofillText = "autofillText",
                            OtpType = "otpType",
                            PackageName = "packageName",
                            SignatureHash = "signatureHash",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                DefinitionVersion = "definitionVersion",
                Footer = new()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Header = new()
                {
                    Template = "template",
                    ExampleUrl = "example_url",
                    Location = new()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
            },
            Slug = "slug",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplate
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Channels = ["string"],
            Definition = new Templates::TemplateDefinition()
            {
                Body = new()
                {
                    Mms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        Media = [new() { MediaType = "mediaType", Url = "url" }],
                        Subject = "subject",
                    },
                    MultiChannel = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Rcs = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Sms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Whatsapp = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                },
                AuthenticationConfig = new()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new()
                    {
                        Props = new()
                        {
                            ActiveFor = 1,
                            CountryCode = "x",
                            OfferCode = "x",
                            PhoneNumber = "x",
                            QuickReplyType = "x",
                            Text = "text",
                            Url = "url",
                            UrlType = "x",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                            AutofillText = "autofillText",
                            OtpType = "otpType",
                            PackageName = "packageName",
                            SignatureHash = "signatureHash",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                DefinitionVersion = "definitionVersion",
                Footer = new()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Header = new()
                {
                    Template = "template",
                    ExampleUrl = "example_url",
                    Location = new()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
            },
            Slug = "slug",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],

            // Null should be interpreted as omitted for these properties
            ID = null,
            Category = null,
            ChannelStatuses = null,
            ContentFormat = null,
            CreatedAt = null,
            IsPublished = null,
            Language = null,
            Name = null,
            Status = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Category);
        Assert.False(model.RawData.ContainsKey("category"));
        Assert.Null(model.ChannelStatuses);
        Assert.False(model.RawData.ContainsKey("channel_statuses"));
        Assert.Null(model.ContentFormat);
        Assert.False(model.RawData.ContainsKey("content_format"));
        Assert.Null(model.CreatedAt);
        Assert.False(model.RawData.ContainsKey("created_at"));
        Assert.Null(model.IsPublished);
        Assert.False(model.RawData.ContainsKey("is_published"));
        Assert.Null(model.Language);
        Assert.False(model.RawData.ContainsKey("language"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplate
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Channels = ["string"],
            Definition = new Templates::TemplateDefinition()
            {
                Body = new()
                {
                    Mms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        Media = [new() { MediaType = "mediaType", Url = "url" }],
                        Subject = "subject",
                    },
                    MultiChannel = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Rcs = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Sms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Whatsapp = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                },
                AuthenticationConfig = new()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new()
                    {
                        Props = new()
                        {
                            ActiveFor = 1,
                            CountryCode = "x",
                            OfferCode = "x",
                            PhoneNumber = "x",
                            QuickReplyType = "x",
                            Text = "text",
                            Url = "url",
                            UrlType = "x",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                            AutofillText = "autofillText",
                            OtpType = "otpType",
                            PackageName = "packageName",
                            SignatureHash = "signatureHash",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                DefinitionVersion = "definitionVersion",
                Footer = new()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Header = new()
                {
                    Template = "template",
                    ExampleUrl = "example_url",
                    Location = new()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
            },
            Slug = "slug",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],

            // Null should be interpreted as omitted for these properties
            ID = null,
            Category = null,
            ChannelStatuses = null,
            ContentFormat = null,
            CreatedAt = null,
            IsPublished = null,
            Language = null,
            Name = null,
            Status = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplate
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Category = "category",
            ChannelStatuses =
            [
                new()
                {
                    Channel = "channel",
                    Reason = "reason",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPublished = true,
            Language = "language",
            Name = "name",
            Status = "status",
        };

        Assert.Null(model.AutoReplyAction);
        Assert.False(model.RawData.ContainsKey("auto_reply_action"));
        Assert.Null(model.AutoReplyChannel);
        Assert.False(model.RawData.ContainsKey("auto_reply_channel"));
        Assert.Null(model.AutoReplyNumberType);
        Assert.False(model.RawData.ContainsKey("auto_reply_number_type"));
        Assert.Null(model.AutoReplySender);
        Assert.False(model.RawData.ContainsKey("auto_reply_sender"));
        Assert.Null(model.Channels);
        Assert.False(model.RawData.ContainsKey("channels"));
        Assert.Null(model.Definition);
        Assert.False(model.RawData.ContainsKey("definition"));
        Assert.Null(model.Slug);
        Assert.False(model.RawData.ContainsKey("slug"));
        Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));
        Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplate
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Category = "category",
            ChannelStatuses =
            [
                new()
                {
                    Channel = "channel",
                    Reason = "reason",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPublished = true,
            Language = "language",
            Name = "name",
            Status = "status",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Templates::TemplatesListTemplate
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Category = "category",
            ChannelStatuses =
            [
                new()
                {
                    Channel = "channel",
                    Reason = "reason",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPublished = true,
            Language = "language",
            Name = "name",
            Status = "status",

            AutoReplyAction = null,
            AutoReplyChannel = null,
            AutoReplyNumberType = null,
            AutoReplySender = null,
            Channels = null,
            Definition = null,
            Slug = null,
            UpdatedAt = null,
            Variables = null,
        };

        Assert.Null(model.AutoReplyAction);
        Assert.True(model.RawData.ContainsKey("auto_reply_action"));
        Assert.Null(model.AutoReplyChannel);
        Assert.True(model.RawData.ContainsKey("auto_reply_channel"));
        Assert.Null(model.AutoReplyNumberType);
        Assert.True(model.RawData.ContainsKey("auto_reply_number_type"));
        Assert.Null(model.AutoReplySender);
        Assert.True(model.RawData.ContainsKey("auto_reply_sender"));
        Assert.Null(model.Channels);
        Assert.True(model.RawData.ContainsKey("channels"));
        Assert.Null(model.Definition);
        Assert.True(model.RawData.ContainsKey("definition"));
        Assert.Null(model.Slug);
        Assert.True(model.RawData.ContainsKey("slug"));
        Assert.Null(model.UpdatedAt);
        Assert.True(model.RawData.ContainsKey("updated_at"));
        Assert.Null(model.Variables);
        Assert.True(model.RawData.ContainsKey("variables"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplate
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Category = "category",
            ChannelStatuses =
            [
                new()
                {
                    Channel = "channel",
                    Reason = "reason",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPublished = true,
            Language = "language",
            Name = "name",
            Status = "status",

            AutoReplyAction = null,
            AutoReplyChannel = null,
            AutoReplyNumberType = null,
            AutoReplySender = null,
            Channels = null,
            Definition = null,
            Slug = null,
            UpdatedAt = null,
            Variables = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplate
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            ChannelStatuses =
            [
                new()
                {
                    Channel = "channel",
                    Reason = "reason",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Channels = ["string"],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Definition = new Templates::TemplateDefinition()
            {
                Body = new()
                {
                    Mms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        Media = [new() { MediaType = "mediaType", Url = "url" }],
                        Subject = "subject",
                    },
                    MultiChannel = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Rcs = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Sms = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                    Whatsapp = new()
                    {
                        Template = "template",
                        Type = "type",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                    },
                },
                AuthenticationConfig = new()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new()
                    {
                        Props = new()
                        {
                            ActiveFor = 1,
                            CountryCode = "x",
                            OfferCode = "x",
                            PhoneNumber = "x",
                            QuickReplyType = "x",
                            Text = "text",
                            Url = "url",
                            UrlType = "x",
                            Variables =
                            [
                                new()
                                {
                                    Name = "x",
                                    Props = new()
                                    {
                                        MediaType = "x",
                                        Sample = "x",
                                        Url = "x",
                                        VariableType = "x",
                                        Alt = "alt",
                                        Regex = "regex",
                                        ShortUrl = "shortUrl",
                                    },
                                    Type = "x",
                                    ID = 0,
                                },
                            ],
                            AutofillText = "autofillText",
                            OtpType = "otpType",
                            PackageName = "packageName",
                            SignatureHash = "signatureHash",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                DefinitionVersion = "definitionVersion",
                Footer = new()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Header = new()
                {
                    Template = "template",
                    ExampleUrl = "example_url",
                    Location = new()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
            },
            IsPublished = true,
            Language = "language",
            Name = "name",
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
        };

        Templates::TemplatesListTemplate copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ChannelStatusTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::ChannelStatus
        {
            Channel = "channel",
            Reason = "reason",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedChannel = "channel";
        string expectedReason = "reason";
        string expectedStatus = "status";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedChannel, model.Channel);
        Assert.Equal(expectedReason, model.Reason);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::ChannelStatus
        {
            Channel = "channel",
            Reason = "reason",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::ChannelStatus>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::ChannelStatus
        {
            Channel = "channel",
            Reason = "reason",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::ChannelStatus>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedChannel = "channel";
        string expectedReason = "reason";
        string expectedStatus = "status";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedChannel, deserialized.Channel);
        Assert.Equal(expectedReason, deserialized.Reason);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::ChannelStatus
        {
            Channel = "channel",
            Reason = "reason",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::ChannelStatus { Reason = "reason" };

        Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
        Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::ChannelStatus { Reason = "reason" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::ChannelStatus
        {
            Reason = "reason",

            // Null should be interpreted as omitted for these properties
            Channel = null,
            Status = null,
            UpdatedAt = null,
        };

        Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
        Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::ChannelStatus
        {
            Reason = "reason",

            // Null should be interpreted as omitted for these properties
            Channel = null,
            Status = null,
            UpdatedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::ChannelStatus
        {
            Channel = "channel",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.Reason);
        Assert.False(model.RawData.ContainsKey("reason"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::ChannelStatus
        {
            Channel = "channel",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Templates::ChannelStatus
        {
            Channel = "channel",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            Reason = null,
        };

        Assert.Null(model.Reason);
        Assert.True(model.RawData.ContainsKey("reason"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::ChannelStatus
        {
            Channel = "channel",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            Reason = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::ChannelStatus
        {
            Channel = "channel",
            Reason = "reason",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Templates::ChannelStatus copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionTest : TestBase
{
    [Fact]
    public void TemplateValidationWorks()
    {
        Templates::TemplatesListTemplateDefinition value = new Templates::TemplateDefinition()
        {
            Body = new()
            {
                Mms = new()
                {
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                    Media = [new() { MediaType = "mediaType", Url = "url" }],
                    Subject = "subject",
                },
                MultiChannel = new()
                {
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Rcs = new()
                {
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Sms = new()
                {
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Whatsapp = new()
                {
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
            },
            AuthenticationConfig = new()
            {
                AddSecurityRecommendation = true,
                CodeExpirationMinutes = 0,
            },
            Buttons =
            [
                new()
                {
                    Props = new()
                    {
                        ActiveFor = 1,
                        CountryCode = "x",
                        OfferCode = "x",
                        PhoneNumber = "x",
                        QuickReplyType = "x",
                        Text = "text",
                        Url = "url",
                        UrlType = "x",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        AutofillText = "autofillText",
                        OtpType = "otpType",
                        PackageName = "packageName",
                        SignatureHash = "signatureHash",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
            DefinitionVersion = "definitionVersion",
            Footer = new()
            {
                Template = "P",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            MediaType = "x",
                            Sample = "x",
                            Url = "x",
                            VariableType = "x",
                            Alt = "alt",
                            Regex = "regex",
                            ShortUrl = "shortUrl",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },
            Header = new()
            {
                Template = "template",
                ExampleUrl = "example_url",
                Location = new()
                {
                    Address = "x",
                    Latitude = "x",
                    Longitude = "x",
                    Name = "x",
                },
                StaticResource = true,
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            MediaType = "x",
                            Sample = "x",
                            Url = "x",
                            VariableType = "x",
                            Alt = "alt",
                            Regex = "regex",
                            ShortUrl = "shortUrl",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },
        };
        value.Validate();
    }

    [Fact]
    public void StlMessageValidationWorks()
    {
        Templates::TemplatesListTemplateDefinition value =
            new Templates::TemplatesListTemplateDefinitionStlMessage()
            {
                Body = "x",
                StlVersion = Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0,
                Auth = new()
                {
                    Code = "code",
                    Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
                    Apps =
                    [
                        new()
                        {
                            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                            SignatureHash = "+6fxAv1b/zE",
                        },
                    ],
                    Delivery =
                        Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
                    ExpiryMinutes = 1,
                    Label = "label",
                    SecurityNote = true,
                },
                Buttons =
                [
                    new()
                    {
                        Label = "x",
                        Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
                        Code = "code",
                        Event = new()
                        {
                            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Title = "title",
                            Body = "body",
                        },
                        FlowID = "269125115713",
                        Location = new()
                        {
                            Latitude = -90,
                            Longitude = -180,
                            Address = "address",
                            Name = "name",
                        },
                        Open =
                            Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Card = new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Layout = new()
                    {
                        MediaHeight =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                        Orientation =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
                    },
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
                Carousel = new()
                {
                    Cards =
                    [
                        new()
                        {
                            Body = "body",
                            Buttons =
                            [
                                new()
                                {
                                    Label = "x",
                                    Type =
                                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                    Code = "code",
                                    Event = new()
                                    {
                                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                        Title = "title",
                                        Body = "body",
                                    },
                                    FlowID = "269125115713",
                                    Location = new()
                                    {
                                        Latitude = -90,
                                        Longitude = -180,
                                        Address = "address",
                                        Name = "name",
                                    },
                                    Open =
                                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                    Payload = "payload",
                                    Phone = "phone",
                                    Size =
                                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                },
                            ],
                            Media = new()
                            {
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Thumbnail = "https://example.com",
                            },
                            Title = "title",
                        },
                        new()
                        {
                            Body = "body",
                            Buttons =
                            [
                                new()
                                {
                                    Label = "x",
                                    Type =
                                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                    Code = "code",
                                    Event = new()
                                    {
                                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                        Title = "title",
                                        Body = "body",
                                    },
                                    FlowID = "269125115713",
                                    Location = new()
                                    {
                                        Latitude = -90,
                                        Longitude = -180,
                                        Address = "address",
                                        Name = "name",
                                    },
                                    Open =
                                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                    Payload = "payload",
                                    Phone = "phone",
                                    Size =
                                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                },
                            ],
                            Media = new()
                            {
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Thumbnail = "https://example.com",
                            },
                            Title = "title",
                        },
                    ],
                    Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
                },
                Contact = new() { Name = "name", Phone = "phone" },
                Footer = "footer",
                Format = Templates::TemplatesListTemplateDefinitionStlMessageFormat.Plain,
                Header = "header",
                Link = new("https://example.com"),
                List = new(
                    [
                        new()
                        {
                            Items =
                            [
                                new()
                                {
                                    ID = "id",
                                    Title = "title",
                                    Image = "https://example.com",
                                    Subtitle = "subtitle",
                                },
                            ],
                            Multiple = true,
                            Title = "title",
                        },
                    ]
                ),
                Location = new()
                {
                    Latitude = -90,
                    Longitude = -180,
                    Address = "address",
                    Name = "name",
                },
                Media =
                [
                    new()
                    {
                        Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                ],
                Offer = new()
                {
                    Countdown = true,
                    Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
                Subject = "x",
                Template = new()
                {
                    Category =
                        Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
                    Name = "name",
                    Variables = new Dictionary<
                        string,
                        Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
                    >()
                    {
                        {
                            "foo",
                            new()
                            {
                                Example = "example",
                                Default = "default",
                                Pattern = "x",
                            }
                        },
                    },
                },
            };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::TemplatesListTemplateDefinition value = JsonSerializer.Deserialize<JsonElement>(
            "{}"
        );
        value.Validate();
    }

    [Fact]
    public void TemplateSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinition value = new Templates::TemplateDefinition()
        {
            Body = new()
            {
                Mms = new()
                {
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                    Media = [new() { MediaType = "mediaType", Url = "url" }],
                    Subject = "subject",
                },
                MultiChannel = new()
                {
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Rcs = new()
                {
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Sms = new()
                {
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
                Whatsapp = new()
                {
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new()
                        {
                            Name = "x",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "x",
                                Url = "x",
                                VariableType = "x",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "x",
                            ID = 0,
                        },
                    ],
                },
            },
            AuthenticationConfig = new()
            {
                AddSecurityRecommendation = true,
                CodeExpirationMinutes = 0,
            },
            Buttons =
            [
                new()
                {
                    Props = new()
                    {
                        ActiveFor = 1,
                        CountryCode = "x",
                        OfferCode = "x",
                        PhoneNumber = "x",
                        QuickReplyType = "x",
                        Text = "text",
                        Url = "url",
                        UrlType = "x",
                        Variables =
                        [
                            new()
                            {
                                Name = "x",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "x",
                                    Url = "x",
                                    VariableType = "x",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "x",
                                ID = 0,
                            },
                        ],
                        AutofillText = "autofillText",
                        OtpType = "otpType",
                        PackageName = "packageName",
                        SignatureHash = "signatureHash",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
            DefinitionVersion = "definitionVersion",
            Footer = new()
            {
                Template = "P",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            MediaType = "x",
                            Sample = "x",
                            Url = "x",
                            VariableType = "x",
                            Alt = "alt",
                            Regex = "regex",
                            ShortUrl = "shortUrl",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },
            Header = new()
            {
                Template = "template",
                ExampleUrl = "example_url",
                Location = new()
                {
                    Address = "x",
                    Latitude = "x",
                    Longitude = "x",
                    Name = "x",
                },
                StaticResource = true,
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            MediaType = "x",
                            Sample = "x",
                            Url = "x",
                            VariableType = "x",
                            Alt = "alt",
                            Regex = "regex",
                            ShortUrl = "shortUrl",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StlMessageSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinition value =
            new Templates::TemplatesListTemplateDefinitionStlMessage()
            {
                Body = "x",
                StlVersion = Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0,
                Auth = new()
                {
                    Code = "code",
                    Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
                    Apps =
                    [
                        new()
                        {
                            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                            SignatureHash = "+6fxAv1b/zE",
                        },
                    ],
                    Delivery =
                        Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
                    ExpiryMinutes = 1,
                    Label = "label",
                    SecurityNote = true,
                },
                Buttons =
                [
                    new()
                    {
                        Label = "x",
                        Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
                        Code = "code",
                        Event = new()
                        {
                            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Title = "title",
                            Body = "body",
                        },
                        FlowID = "269125115713",
                        Location = new()
                        {
                            Latitude = -90,
                            Longitude = -180,
                            Address = "address",
                            Name = "name",
                        },
                        Open =
                            Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Card = new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Layout = new()
                    {
                        MediaHeight =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                        Orientation =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
                    },
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
                Carousel = new()
                {
                    Cards =
                    [
                        new()
                        {
                            Body = "body",
                            Buttons =
                            [
                                new()
                                {
                                    Label = "x",
                                    Type =
                                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                    Code = "code",
                                    Event = new()
                                    {
                                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                        Title = "title",
                                        Body = "body",
                                    },
                                    FlowID = "269125115713",
                                    Location = new()
                                    {
                                        Latitude = -90,
                                        Longitude = -180,
                                        Address = "address",
                                        Name = "name",
                                    },
                                    Open =
                                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                    Payload = "payload",
                                    Phone = "phone",
                                    Size =
                                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                },
                            ],
                            Media = new()
                            {
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Thumbnail = "https://example.com",
                            },
                            Title = "title",
                        },
                        new()
                        {
                            Body = "body",
                            Buttons =
                            [
                                new()
                                {
                                    Label = "x",
                                    Type =
                                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                    Code = "code",
                                    Event = new()
                                    {
                                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                        Title = "title",
                                        Body = "body",
                                    },
                                    FlowID = "269125115713",
                                    Location = new()
                                    {
                                        Latitude = -90,
                                        Longitude = -180,
                                        Address = "address",
                                        Name = "name",
                                    },
                                    Open =
                                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                    Payload = "payload",
                                    Phone = "phone",
                                    Size =
                                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                },
                            ],
                            Media = new()
                            {
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Thumbnail = "https://example.com",
                            },
                            Title = "title",
                        },
                    ],
                    Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
                },
                Contact = new() { Name = "name", Phone = "phone" },
                Footer = "footer",
                Format = Templates::TemplatesListTemplateDefinitionStlMessageFormat.Plain,
                Header = "header",
                Link = new("https://example.com"),
                List = new(
                    [
                        new()
                        {
                            Items =
                            [
                                new()
                                {
                                    ID = "id",
                                    Title = "title",
                                    Image = "https://example.com",
                                    Subtitle = "subtitle",
                                },
                            ],
                            Multiple = true,
                            Title = "title",
                        },
                    ]
                ),
                Location = new()
                {
                    Latitude = -90,
                    Longitude = -180,
                    Address = "address",
                    Name = "name",
                },
                Media =
                [
                    new()
                    {
                        Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                ],
                Offer = new()
                {
                    Countdown = true,
                    Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
                Subject = "x",
                Template = new()
                {
                    Category =
                        Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
                    Name = "name",
                    Variables = new Dictionary<
                        string,
                        Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
                    >()
                    {
                        {
                            "foo",
                            new()
                            {
                                Example = "example",
                                Default = "default",
                                Pattern = "x",
                            }
                        },
                    },
                },
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinition value = JsonSerializer.Deserialize<JsonElement>(
            "{}"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery =
                    Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Card = new()
            {
                Body = "body",
                Buttons =
                [
                    new()
                    {
                        Label = "x",
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                        Code = "code",
                        Event = new()
                        {
                            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Title = "title",
                            Body = "body",
                        },
                        FlowID = "269125115713",
                        Location = new()
                        {
                            Latitude = -90,
                            Longitude = -180,
                            Address = "address",
                            Name = "name",
                        },
                        Open =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                    Orientation =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
                Title = "title",
            },
            Carousel = new()
            {
                Cards =
                [
                    new()
                    {
                        Body = "body",
                        Buttons =
                        [
                            new()
                            {
                                Label = "x",
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                Code = "code",
                                Event = new()
                                {
                                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Title = "title",
                                    Body = "body",
                                },
                                FlowID = "269125115713",
                                Location = new()
                                {
                                    Latitude = -90,
                                    Longitude = -180,
                                    Address = "address",
                                    Name = "name",
                                },
                                Open =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                    new()
                    {
                        Body = "body",
                        Buttons =
                        [
                            new()
                            {
                                Label = "x",
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                Code = "code",
                                Event = new()
                                {
                                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Title = "title",
                                    Body = "body",
                                },
                                FlowID = "269125115713",
                                Location = new()
                                {
                                    Latitude = -90,
                                    Longitude = -180,
                                    Address = "address",
                                    Name = "name",
                                },
                                Open =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::TemplatesListTemplateDefinitionStlMessageFormat.Plain,
            Header = "header",
            Link = new("https://example.com"),
            List = new(
                [
                    new()
                    {
                        Items =
                        [
                            new()
                            {
                                ID = "id",
                                Title = "title",
                                Image = "https://example.com",
                                Subtitle = "subtitle",
                            },
                        ],
                        Multiple = true,
                        Title = "title",
                    },
                ]
            ),
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Media =
            [
                new()
                {
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
            ],
            Offer = new()
            {
                Countdown = true,
                Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
            Subject = "x",
            Template = new()
            {
                Category =
                    Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
                Name = "name",
                Variables = new Dictionary<
                    string,
                    Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
                >()
                {
                    {
                        "foo",
                        new()
                        {
                            Example = "example",
                            Default = "default",
                            Pattern = "x",
                        }
                    },
                },
            },
        };

        string expectedBody = "x";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageStlVersion
        > expectedStlVersion = Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0;
        Templates::TemplatesListTemplateDefinitionStlMessageAuth expectedAuth = new()
        {
            Code = "code",
            Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };
        List<Templates::TemplatesListTemplateDefinitionStlMessageButton> expectedButtons =
        [
            new()
            {
                Label = "x",
                Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
                Code = "code",
                Event = new()
                {
                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Title = "title",
                    Body = "body",
                },
                FlowID = "269125115713",
                Location = new()
                {
                    Latitude = -90,
                    Longitude = -180,
                    Address = "address",
                    Name = "name",
                },
                Open = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
                Payload = "payload",
                Phone = "phone",
                Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        ];
        Templates::TemplatesListTemplateDefinitionStlMessageCard expectedCard = new()
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };
        Templates::TemplatesListTemplateDefinitionStlMessageCarousel expectedCarousel = new()
        {
            Cards =
            [
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
        };
        Templates::TemplatesListTemplateDefinitionStlMessageContact expectedContact = new()
        {
            Name = "name",
            Phone = "phone",
        };
        string expectedFooter = "footer";
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageFormat> expectedFormat =
            Templates::TemplatesListTemplateDefinitionStlMessageFormat.Plain;
        string expectedHeader = "header";
        Templates::TemplatesListTemplateDefinitionStlMessageLink expectedLink = new(
            "https://example.com"
        );
        Templates::TemplatesListTemplateDefinitionStlMessageList expectedList = new(
            [
                new()
                {
                    Items =
                    [
                        new()
                        {
                            ID = "id",
                            Title = "title",
                            Image = "https://example.com",
                            Subtitle = "subtitle",
                        },
                    ],
                    Multiple = true,
                    Title = "title",
                },
            ]
        );
        Templates::TemplatesListTemplateDefinitionStlMessageLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        List<Templates::TemplatesListTemplateDefinitionStlMessageMedia> expectedMedia =
        [
            new()
            {
                Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
        ];
        Templates::TemplatesListTemplateDefinitionStlMessageOffer expectedOffer = new()
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };
        string expectedSubject = "x";
        Templates::TemplatesListTemplateDefinitionStlMessageTemplate expectedTemplate = new()
        {
            Category =
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
            >()
            {
                {
                    "foo",
                    new()
                    {
                        Example = "example",
                        Default = "default",
                        Pattern = "x",
                    }
                },
            },
        };

        Assert.Equal(expectedBody, model.Body);
        Assert.Equal(expectedStlVersion, model.StlVersion);
        Assert.Equal(expectedAuth, model.Auth);
        Assert.NotNull(model.Buttons);
        Assert.Equal(expectedButtons.Count, model.Buttons.Count);
        for (int i = 0; i < expectedButtons.Count; i++)
        {
            Assert.Equal(expectedButtons[i], model.Buttons[i]);
        }
        Assert.Equal(expectedCard, model.Card);
        Assert.Equal(expectedCarousel, model.Carousel);
        Assert.Equal(expectedContact, model.Contact);
        Assert.Equal(expectedFooter, model.Footer);
        Assert.Equal(expectedFormat, model.Format);
        Assert.Equal(expectedHeader, model.Header);
        Assert.Equal(expectedLink, model.Link);
        Assert.Equal(expectedList, model.List);
        Assert.Equal(expectedLocation, model.Location);
        Assert.NotNull(model.Media);
        Assert.Equal(expectedMedia.Count, model.Media.Count);
        for (int i = 0; i < expectedMedia.Count; i++)
        {
            Assert.Equal(expectedMedia[i], model.Media[i]);
        }
        Assert.Equal(expectedOffer, model.Offer);
        Assert.Equal(expectedSubject, model.Subject);
        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery =
                    Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Card = new()
            {
                Body = "body",
                Buttons =
                [
                    new()
                    {
                        Label = "x",
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                        Code = "code",
                        Event = new()
                        {
                            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Title = "title",
                            Body = "body",
                        },
                        FlowID = "269125115713",
                        Location = new()
                        {
                            Latitude = -90,
                            Longitude = -180,
                            Address = "address",
                            Name = "name",
                        },
                        Open =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                    Orientation =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
                Title = "title",
            },
            Carousel = new()
            {
                Cards =
                [
                    new()
                    {
                        Body = "body",
                        Buttons =
                        [
                            new()
                            {
                                Label = "x",
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                Code = "code",
                                Event = new()
                                {
                                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Title = "title",
                                    Body = "body",
                                },
                                FlowID = "269125115713",
                                Location = new()
                                {
                                    Latitude = -90,
                                    Longitude = -180,
                                    Address = "address",
                                    Name = "name",
                                },
                                Open =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                    new()
                    {
                        Body = "body",
                        Buttons =
                        [
                            new()
                            {
                                Label = "x",
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                Code = "code",
                                Event = new()
                                {
                                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Title = "title",
                                    Body = "body",
                                },
                                FlowID = "269125115713",
                                Location = new()
                                {
                                    Latitude = -90,
                                    Longitude = -180,
                                    Address = "address",
                                    Name = "name",
                                },
                                Open =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::TemplatesListTemplateDefinitionStlMessageFormat.Plain,
            Header = "header",
            Link = new("https://example.com"),
            List = new(
                [
                    new()
                    {
                        Items =
                        [
                            new()
                            {
                                ID = "id",
                                Title = "title",
                                Image = "https://example.com",
                                Subtitle = "subtitle",
                            },
                        ],
                        Multiple = true,
                        Title = "title",
                    },
                ]
            ),
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Media =
            [
                new()
                {
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
            ],
            Offer = new()
            {
                Countdown = true,
                Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
            Subject = "x",
            Template = new()
            {
                Category =
                    Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
                Name = "name",
                Variables = new Dictionary<
                    string,
                    Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
                >()
                {
                    {
                        "foo",
                        new()
                        {
                            Example = "example",
                            Default = "default",
                            Pattern = "x",
                        }
                    },
                },
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessage>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery =
                    Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Card = new()
            {
                Body = "body",
                Buttons =
                [
                    new()
                    {
                        Label = "x",
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                        Code = "code",
                        Event = new()
                        {
                            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Title = "title",
                            Body = "body",
                        },
                        FlowID = "269125115713",
                        Location = new()
                        {
                            Latitude = -90,
                            Longitude = -180,
                            Address = "address",
                            Name = "name",
                        },
                        Open =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                    Orientation =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
                Title = "title",
            },
            Carousel = new()
            {
                Cards =
                [
                    new()
                    {
                        Body = "body",
                        Buttons =
                        [
                            new()
                            {
                                Label = "x",
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                Code = "code",
                                Event = new()
                                {
                                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Title = "title",
                                    Body = "body",
                                },
                                FlowID = "269125115713",
                                Location = new()
                                {
                                    Latitude = -90,
                                    Longitude = -180,
                                    Address = "address",
                                    Name = "name",
                                },
                                Open =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                    new()
                    {
                        Body = "body",
                        Buttons =
                        [
                            new()
                            {
                                Label = "x",
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                Code = "code",
                                Event = new()
                                {
                                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Title = "title",
                                    Body = "body",
                                },
                                FlowID = "269125115713",
                                Location = new()
                                {
                                    Latitude = -90,
                                    Longitude = -180,
                                    Address = "address",
                                    Name = "name",
                                },
                                Open =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::TemplatesListTemplateDefinitionStlMessageFormat.Plain,
            Header = "header",
            Link = new("https://example.com"),
            List = new(
                [
                    new()
                    {
                        Items =
                        [
                            new()
                            {
                                ID = "id",
                                Title = "title",
                                Image = "https://example.com",
                                Subtitle = "subtitle",
                            },
                        ],
                        Multiple = true,
                        Title = "title",
                    },
                ]
            ),
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Media =
            [
                new()
                {
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
            ],
            Offer = new()
            {
                Countdown = true,
                Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
            Subject = "x",
            Template = new()
            {
                Category =
                    Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
                Name = "name",
                Variables = new Dictionary<
                    string,
                    Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
                >()
                {
                    {
                        "foo",
                        new()
                        {
                            Example = "example",
                            Default = "default",
                            Pattern = "x",
                        }
                    },
                },
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessage>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedBody = "x";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageStlVersion
        > expectedStlVersion = Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0;
        Templates::TemplatesListTemplateDefinitionStlMessageAuth expectedAuth = new()
        {
            Code = "code",
            Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };
        List<Templates::TemplatesListTemplateDefinitionStlMessageButton> expectedButtons =
        [
            new()
            {
                Label = "x",
                Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
                Code = "code",
                Event = new()
                {
                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Title = "title",
                    Body = "body",
                },
                FlowID = "269125115713",
                Location = new()
                {
                    Latitude = -90,
                    Longitude = -180,
                    Address = "address",
                    Name = "name",
                },
                Open = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
                Payload = "payload",
                Phone = "phone",
                Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        ];
        Templates::TemplatesListTemplateDefinitionStlMessageCard expectedCard = new()
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };
        Templates::TemplatesListTemplateDefinitionStlMessageCarousel expectedCarousel = new()
        {
            Cards =
            [
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
        };
        Templates::TemplatesListTemplateDefinitionStlMessageContact expectedContact = new()
        {
            Name = "name",
            Phone = "phone",
        };
        string expectedFooter = "footer";
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageFormat> expectedFormat =
            Templates::TemplatesListTemplateDefinitionStlMessageFormat.Plain;
        string expectedHeader = "header";
        Templates::TemplatesListTemplateDefinitionStlMessageLink expectedLink = new(
            "https://example.com"
        );
        Templates::TemplatesListTemplateDefinitionStlMessageList expectedList = new(
            [
                new()
                {
                    Items =
                    [
                        new()
                        {
                            ID = "id",
                            Title = "title",
                            Image = "https://example.com",
                            Subtitle = "subtitle",
                        },
                    ],
                    Multiple = true,
                    Title = "title",
                },
            ]
        );
        Templates::TemplatesListTemplateDefinitionStlMessageLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        List<Templates::TemplatesListTemplateDefinitionStlMessageMedia> expectedMedia =
        [
            new()
            {
                Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
        ];
        Templates::TemplatesListTemplateDefinitionStlMessageOffer expectedOffer = new()
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };
        string expectedSubject = "x";
        Templates::TemplatesListTemplateDefinitionStlMessageTemplate expectedTemplate = new()
        {
            Category =
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
            >()
            {
                {
                    "foo",
                    new()
                    {
                        Example = "example",
                        Default = "default",
                        Pattern = "x",
                    }
                },
            },
        };

        Assert.Equal(expectedBody, deserialized.Body);
        Assert.Equal(expectedStlVersion, deserialized.StlVersion);
        Assert.Equal(expectedAuth, deserialized.Auth);
        Assert.NotNull(deserialized.Buttons);
        Assert.Equal(expectedButtons.Count, deserialized.Buttons.Count);
        for (int i = 0; i < expectedButtons.Count; i++)
        {
            Assert.Equal(expectedButtons[i], deserialized.Buttons[i]);
        }
        Assert.Equal(expectedCard, deserialized.Card);
        Assert.Equal(expectedCarousel, deserialized.Carousel);
        Assert.Equal(expectedContact, deserialized.Contact);
        Assert.Equal(expectedFooter, deserialized.Footer);
        Assert.Equal(expectedFormat, deserialized.Format);
        Assert.Equal(expectedHeader, deserialized.Header);
        Assert.Equal(expectedLink, deserialized.Link);
        Assert.Equal(expectedList, deserialized.List);
        Assert.Equal(expectedLocation, deserialized.Location);
        Assert.NotNull(deserialized.Media);
        Assert.Equal(expectedMedia.Count, deserialized.Media.Count);
        for (int i = 0; i < expectedMedia.Count; i++)
        {
            Assert.Equal(expectedMedia[i], deserialized.Media[i]);
        }
        Assert.Equal(expectedOffer, deserialized.Offer);
        Assert.Equal(expectedSubject, deserialized.Subject);
        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery =
                    Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Card = new()
            {
                Body = "body",
                Buttons =
                [
                    new()
                    {
                        Label = "x",
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                        Code = "code",
                        Event = new()
                        {
                            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Title = "title",
                            Body = "body",
                        },
                        FlowID = "269125115713",
                        Location = new()
                        {
                            Latitude = -90,
                            Longitude = -180,
                            Address = "address",
                            Name = "name",
                        },
                        Open =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                    Orientation =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
                Title = "title",
            },
            Carousel = new()
            {
                Cards =
                [
                    new()
                    {
                        Body = "body",
                        Buttons =
                        [
                            new()
                            {
                                Label = "x",
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                Code = "code",
                                Event = new()
                                {
                                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Title = "title",
                                    Body = "body",
                                },
                                FlowID = "269125115713",
                                Location = new()
                                {
                                    Latitude = -90,
                                    Longitude = -180,
                                    Address = "address",
                                    Name = "name",
                                },
                                Open =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                    new()
                    {
                        Body = "body",
                        Buttons =
                        [
                            new()
                            {
                                Label = "x",
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                Code = "code",
                                Event = new()
                                {
                                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Title = "title",
                                    Body = "body",
                                },
                                FlowID = "269125115713",
                                Location = new()
                                {
                                    Latitude = -90,
                                    Longitude = -180,
                                    Address = "address",
                                    Name = "name",
                                },
                                Open =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::TemplatesListTemplateDefinitionStlMessageFormat.Plain,
            Header = "header",
            Link = new("https://example.com"),
            List = new(
                [
                    new()
                    {
                        Items =
                        [
                            new()
                            {
                                ID = "id",
                                Title = "title",
                                Image = "https://example.com",
                                Subtitle = "subtitle",
                            },
                        ],
                        Multiple = true,
                        Title = "title",
                    },
                ]
            ),
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Media =
            [
                new()
                {
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
            ],
            Offer = new()
            {
                Countdown = true,
                Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
            Subject = "x",
            Template = new()
            {
                Category =
                    Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
                Name = "name",
                Variables = new Dictionary<
                    string,
                    Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
                >()
                {
                    {
                        "foo",
                        new()
                        {
                            Example = "example",
                            Default = "default",
                            Pattern = "x",
                        }
                    },
                },
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0,
        };

        Assert.Null(model.Auth);
        Assert.False(model.RawData.ContainsKey("auth"));
        Assert.Null(model.Buttons);
        Assert.False(model.RawData.ContainsKey("buttons"));
        Assert.Null(model.Card);
        Assert.False(model.RawData.ContainsKey("card"));
        Assert.Null(model.Carousel);
        Assert.False(model.RawData.ContainsKey("carousel"));
        Assert.Null(model.Contact);
        Assert.False(model.RawData.ContainsKey("contact"));
        Assert.Null(model.Footer);
        Assert.False(model.RawData.ContainsKey("footer"));
        Assert.Null(model.Format);
        Assert.False(model.RawData.ContainsKey("format"));
        Assert.Null(model.Header);
        Assert.False(model.RawData.ContainsKey("header"));
        Assert.Null(model.Link);
        Assert.False(model.RawData.ContainsKey("link"));
        Assert.Null(model.List);
        Assert.False(model.RawData.ContainsKey("list"));
        Assert.Null(model.Location);
        Assert.False(model.RawData.ContainsKey("location"));
        Assert.Null(model.Media);
        Assert.False(model.RawData.ContainsKey("media"));
        Assert.Null(model.Offer);
        Assert.False(model.RawData.ContainsKey("offer"));
        Assert.Null(model.Subject);
        Assert.False(model.RawData.ContainsKey("subject"));
        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0,

            // Null should be interpreted as omitted for these properties
            Auth = null,
            Buttons = null,
            Card = null,
            Carousel = null,
            Contact = null,
            Footer = null,
            Format = null,
            Header = null,
            Link = null,
            List = null,
            Location = null,
            Media = null,
            Offer = null,
            Subject = null,
            Template = null,
        };

        Assert.Null(model.Auth);
        Assert.False(model.RawData.ContainsKey("auth"));
        Assert.Null(model.Buttons);
        Assert.False(model.RawData.ContainsKey("buttons"));
        Assert.Null(model.Card);
        Assert.False(model.RawData.ContainsKey("card"));
        Assert.Null(model.Carousel);
        Assert.False(model.RawData.ContainsKey("carousel"));
        Assert.Null(model.Contact);
        Assert.False(model.RawData.ContainsKey("contact"));
        Assert.Null(model.Footer);
        Assert.False(model.RawData.ContainsKey("footer"));
        Assert.Null(model.Format);
        Assert.False(model.RawData.ContainsKey("format"));
        Assert.Null(model.Header);
        Assert.False(model.RawData.ContainsKey("header"));
        Assert.Null(model.Link);
        Assert.False(model.RawData.ContainsKey("link"));
        Assert.Null(model.List);
        Assert.False(model.RawData.ContainsKey("list"));
        Assert.Null(model.Location);
        Assert.False(model.RawData.ContainsKey("location"));
        Assert.Null(model.Media);
        Assert.False(model.RawData.ContainsKey("media"));
        Assert.Null(model.Offer);
        Assert.False(model.RawData.ContainsKey("offer"));
        Assert.Null(model.Subject);
        Assert.False(model.RawData.ContainsKey("subject"));
        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0,

            // Null should be interpreted as omitted for these properties
            Auth = null,
            Buttons = null,
            Card = null,
            Carousel = null,
            Contact = null,
            Footer = null,
            Format = null,
            Header = null,
            Link = null,
            List = null,
            Location = null,
            Media = null,
            Offer = null,
            Subject = null,
            Template = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery =
                    Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Card = new()
            {
                Body = "body",
                Buttons =
                [
                    new()
                    {
                        Label = "x",
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                        Code = "code",
                        Event = new()
                        {
                            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Title = "title",
                            Body = "body",
                        },
                        FlowID = "269125115713",
                        Location = new()
                        {
                            Latitude = -90,
                            Longitude = -180,
                            Address = "address",
                            Name = "name",
                        },
                        Open =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                    Orientation =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
                Title = "title",
            },
            Carousel = new()
            {
                Cards =
                [
                    new()
                    {
                        Body = "body",
                        Buttons =
                        [
                            new()
                            {
                                Label = "x",
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                Code = "code",
                                Event = new()
                                {
                                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Title = "title",
                                    Body = "body",
                                },
                                FlowID = "269125115713",
                                Location = new()
                                {
                                    Latitude = -90,
                                    Longitude = -180,
                                    Address = "address",
                                    Name = "name",
                                },
                                Open =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                    new()
                    {
                        Body = "body",
                        Buttons =
                        [
                            new()
                            {
                                Label = "x",
                                Type =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                                Code = "code",
                                Event = new()
                                {
                                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                    Title = "title",
                                    Body = "body",
                                },
                                FlowID = "269125115713",
                                Location = new()
                                {
                                    Latitude = -90,
                                    Longitude = -180,
                                    Address = "address",
                                    Name = "name",
                                },
                                Open =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::TemplatesListTemplateDefinitionStlMessageFormat.Plain,
            Header = "header",
            Link = new("https://example.com"),
            List = new(
                [
                    new()
                    {
                        Items =
                        [
                            new()
                            {
                                ID = "id",
                                Title = "title",
                                Image = "https://example.com",
                                Subtitle = "subtitle",
                            },
                        ],
                        Multiple = true,
                        Title = "title",
                    },
                ]
            ),
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Media =
            [
                new()
                {
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
            ],
            Offer = new()
            {
                Countdown = true,
                Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
            Subject = "x",
            Template = new()
            {
                Category =
                    Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
                Name = "name",
                Variables = new Dictionary<
                    string,
                    Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
                >()
                {
                    {
                        "foo",
                        new()
                        {
                            Example = "example",
                            Default = "default",
                            Pattern = "x",
                        }
                    },
                },
            },
        };

        Templates::TemplatesListTemplateDefinitionStlMessage copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageStlVersionTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageStlVersion rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageStlVersion> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageStlVersion>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageStlVersion rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageStlVersion> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageStlVersion>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageStlVersion>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageStlVersion>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageAuthTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };

        string expectedCode = "code";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod
        > expectedMethod = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp;
        List<Templates::TemplatesListTemplateDefinitionStlMessageAuthApp> expectedApps =
        [
            new()
            {
                PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                SignatureHash = "+6fxAv1b/zE",
            },
        ];
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery
        > expectedDelivery =
            Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode;
        long expectedExpiryMinutes = 1;
        string expectedLabel = "label";
        bool expectedSecurityNote = true;

        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedMethod, model.Method);
        Assert.NotNull(model.Apps);
        Assert.Equal(expectedApps.Count, model.Apps.Count);
        for (int i = 0; i < expectedApps.Count; i++)
        {
            Assert.Equal(expectedApps[i], model.Apps[i]);
        }
        Assert.Equal(expectedDelivery, model.Delivery);
        Assert.Equal(expectedExpiryMinutes, model.ExpiryMinutes);
        Assert.Equal(expectedLabel, model.Label);
        Assert.Equal(expectedSecurityNote, model.SecurityNote);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageAuth>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageAuth>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedCode = "code";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod
        > expectedMethod = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp;
        List<Templates::TemplatesListTemplateDefinitionStlMessageAuthApp> expectedApps =
        [
            new()
            {
                PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                SignatureHash = "+6fxAv1b/zE",
            },
        ];
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery
        > expectedDelivery =
            Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode;
        long expectedExpiryMinutes = 1;
        string expectedLabel = "label";
        bool expectedSecurityNote = true;

        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedMethod, deserialized.Method);
        Assert.NotNull(deserialized.Apps);
        Assert.Equal(expectedApps.Count, deserialized.Apps.Count);
        for (int i = 0; i < expectedApps.Count; i++)
        {
            Assert.Equal(expectedApps[i], deserialized.Apps[i]);
        }
        Assert.Equal(expectedDelivery, deserialized.Delivery);
        Assert.Equal(expectedExpiryMinutes, deserialized.ExpiryMinutes);
        Assert.Equal(expectedLabel, deserialized.Label);
        Assert.Equal(expectedSecurityNote, deserialized.SecurityNote);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
        };

        Assert.Null(model.Apps);
        Assert.False(model.RawData.ContainsKey("apps"));
        Assert.Null(model.Delivery);
        Assert.False(model.RawData.ContainsKey("delivery"));
        Assert.Null(model.ExpiryMinutes);
        Assert.False(model.RawData.ContainsKey("expiryMinutes"));
        Assert.Null(model.Label);
        Assert.False(model.RawData.ContainsKey("label"));
        Assert.Null(model.SecurityNote);
        Assert.False(model.RawData.ContainsKey("securityNote"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,

            // Null should be interpreted as omitted for these properties
            Apps = null,
            Delivery = null,
            ExpiryMinutes = null,
            Label = null,
            SecurityNote = null,
        };

        Assert.Null(model.Apps);
        Assert.False(model.RawData.ContainsKey("apps"));
        Assert.Null(model.Delivery);
        Assert.False(model.RawData.ContainsKey("delivery"));
        Assert.Null(model.ExpiryMinutes);
        Assert.False(model.RawData.ContainsKey("expiryMinutes"));
        Assert.Null(model.Label);
        Assert.False(model.RawData.ContainsKey("label"));
        Assert.Null(model.SecurityNote);
        Assert.False(model.RawData.ContainsKey("securityNote"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,

            // Null should be interpreted as omitted for these properties
            Apps = null,
            Delivery = null,
            ExpiryMinutes = null,
            Label = null,
            SecurityNote = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };

        Templates::TemplatesListTemplateDefinitionStlMessageAuth copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageAuthMethodTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageAuthMethod>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageAuthAppTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuthApp
        {
            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
            SignatureHash = "+6fxAv1b/zE",
        };

        string expectedPackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a";
        string expectedSignatureHash = "+6fxAv1b/zE";

        Assert.Equal(expectedPackageName, model.PackageName);
        Assert.Equal(expectedSignatureHash, model.SignatureHash);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuthApp
        {
            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
            SignatureHash = "+6fxAv1b/zE",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageAuthApp>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuthApp
        {
            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
            SignatureHash = "+6fxAv1b/zE",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageAuthApp>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedPackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a";
        string expectedSignatureHash = "+6fxAv1b/zE";

        Assert.Equal(expectedPackageName, deserialized.PackageName);
        Assert.Equal(expectedSignatureHash, deserialized.SignatureHash);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuthApp
        {
            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
            SignatureHash = "+6fxAv1b/zE",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageAuthApp
        {
            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
            SignatureHash = "+6fxAv1b/zE",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageAuthApp copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageAuthDeliveryTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.OneTap)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery.OneTap)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageAuthDelivery>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageButtonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string expectedLabel = "x";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageButtonType
        > expectedType = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply;
        string expectedCode = "code";
        Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen
        > expectedOpen = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageButtonSize
        > expectedSize = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full;
        JsonElement expectedUrl = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedLabel, model.Label);
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedEvent, model.Event);
        Assert.Equal(expectedFlowID, model.FlowID);
        Assert.Equal(expectedLocation, model.Location);
        Assert.Equal(expectedOpen, model.Open);
        Assert.Equal(expectedPayload, model.Payload);
        Assert.Equal(expectedPhone, model.Phone);
        Assert.Equal(expectedSize, model.Size);
        Assert.NotNull(model.Url);
        Assert.True(JsonElement.DeepEquals(expectedUrl, model.Url.Value));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageButton>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageButton>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedLabel = "x";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageButtonType
        > expectedType = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply;
        string expectedCode = "code";
        Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen
        > expectedOpen = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageButtonSize
        > expectedSize = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full;
        JsonElement expectedUrl = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedLabel, deserialized.Label);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedEvent, deserialized.Event);
        Assert.Equal(expectedFlowID, deserialized.FlowID);
        Assert.Equal(expectedLocation, deserialized.Location);
        Assert.Equal(expectedOpen, deserialized.Open);
        Assert.Equal(expectedPayload, deserialized.Payload);
        Assert.Equal(expectedPhone, deserialized.Phone);
        Assert.Equal(expectedSize, deserialized.Size);
        Assert.NotNull(deserialized.Url);
        Assert.True(JsonElement.DeepEquals(expectedUrl, deserialized.Url.Value));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
        };

        Assert.Null(model.Code);
        Assert.False(model.RawData.ContainsKey("code"));
        Assert.Null(model.Event);
        Assert.False(model.RawData.ContainsKey("event"));
        Assert.Null(model.FlowID);
        Assert.False(model.RawData.ContainsKey("flowId"));
        Assert.Null(model.Location);
        Assert.False(model.RawData.ContainsKey("location"));
        Assert.Null(model.Open);
        Assert.False(model.RawData.ContainsKey("open"));
        Assert.Null(model.Payload);
        Assert.False(model.RawData.ContainsKey("payload"));
        Assert.Null(model.Phone);
        Assert.False(model.RawData.ContainsKey("phone"));
        Assert.Null(model.Size);
        Assert.False(model.RawData.ContainsKey("size"));
        Assert.Null(model.Url);
        Assert.False(model.RawData.ContainsKey("url"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,

            // Null should be interpreted as omitted for these properties
            Code = null,
            Event = null,
            FlowID = null,
            Location = null,
            Open = null,
            Payload = null,
            Phone = null,
            Size = null,
            Url = null,
        };

        Assert.Null(model.Code);
        Assert.False(model.RawData.ContainsKey("code"));
        Assert.Null(model.Event);
        Assert.False(model.RawData.ContainsKey("event"));
        Assert.Null(model.FlowID);
        Assert.False(model.RawData.ContainsKey("flowId"));
        Assert.Null(model.Location);
        Assert.False(model.RawData.ContainsKey("location"));
        Assert.Null(model.Open);
        Assert.False(model.RawData.ContainsKey("open"));
        Assert.Null(model.Payload);
        Assert.False(model.RawData.ContainsKey("payload"));
        Assert.Null(model.Phone);
        Assert.False(model.RawData.ContainsKey("phone"));
        Assert.Null(model.Size);
        Assert.False(model.RawData.ContainsKey("size"));
        Assert.Null(model.Url);
        Assert.False(model.RawData.ContainsKey("url"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,

            // Null should be interpreted as omitted for these properties
            Code = null,
            Event = null,
            FlowID = null,
            Location = null,
            Open = null,
            Payload = null,
            Phone = null,
            Size = null,
            Url = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open = Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Templates::TemplatesListTemplateDefinitionStlMessageButton copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageButtonTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Url)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Call)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.CopyCode)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.ShareLocation)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.ViewLocation)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Calendar)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Flow)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageButtonType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Reply)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Url)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Call)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.CopyCode)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.ShareLocation)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.ViewLocation)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Calendar)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonType.Flow)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageButtonType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonType> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageButtonEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        DateTimeOffset expectedEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedTitle = "title";
        string expectedBody = "body";

        Assert.Equal(expectedEnd, model.End);
        Assert.Equal(expectedStart, model.Start);
        Assert.Equal(expectedTitle, model.Title);
        Assert.Equal(expectedBody, model.Body);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedTitle = "title";
        string expectedBody = "body";

        Assert.Equal(expectedEnd, deserialized.End);
        Assert.Equal(expectedStart, deserialized.Start);
        Assert.Equal(expectedTitle, deserialized.Title);
        Assert.Equal(expectedBody, deserialized.Body);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
        };

        Assert.Null(model.Body);
        Assert.False(model.RawData.ContainsKey("body"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",

            // Null should be interpreted as omitted for these properties
            Body = null,
        };

        Assert.Null(model.Body);
        Assert.False(model.RawData.ContainsKey("body"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",

            // Null should be interpreted as omitted for these properties
            Body = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageButtonEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageButtonLocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude expectedLatitude =
            -90;
        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude expectedLongitude =
            -180;
        string expectedAddress = "address";
        string expectedName = "name";

        Assert.Equal(expectedLatitude, model.Latitude);
        Assert.Equal(expectedLongitude, model.Longitude);
        Assert.Equal(expectedAddress, model.Address);
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude expectedLatitude =
            -90;
        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude expectedLongitude =
            -180;
        string expectedAddress = "address";
        string expectedName = "name";

        Assert.Equal(expectedLatitude, deserialized.Latitude);
        Assert.Equal(expectedLongitude, deserialized.Longitude);
        Assert.Equal(expectedAddress, deserialized.Address);
        Assert.Equal(expectedName, deserialized.Name);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
        };

        Assert.Null(model.Address);
        Assert.False(model.RawData.ContainsKey("address"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,

            // Null should be interpreted as omitted for these properties
            Address = null,
            Name = null,
        };

        Assert.Null(model.Address);
        Assert.False(model.RawData.ContainsKey("address"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,

            // Null should be interpreted as omitted for these properties
            Address = null,
            Name = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageButtonLocationLatitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude value = -90;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude value = -90;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageButtonLocationLongitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude value = -180;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude value = -180;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageButtonOpenTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Webview)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen.Webview)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonOpen>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageButtonSizeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Half)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Tall)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageButtonSize rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonSize> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonSize>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Full)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Half)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageButtonSize.Tall)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageButtonSize rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonSize> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonSize>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonSize>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageButtonSize>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        string expectedBody = "body";
        List<Templates::TemplatesListTemplateDefinitionStlMessageCardButton> expectedButtons =
        [
            new()
            {
                Label = "x",
                Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                Code = "code",
                Event = new()
                {
                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Title = "title",
                    Body = "body",
                },
                FlowID = "269125115713",
                Location = new()
                {
                    Latitude = -90,
                    Longitude = -180,
                    Address = "address",
                    Name = "name",
                },
                Open = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                Payload = "payload",
                Phone = "phone",
                Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        ];
        Templates::TemplatesListTemplateDefinitionStlMessageCardLayout expectedLayout = new()
        {
            MediaHeight =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
        };
        Templates::TemplatesListTemplateDefinitionStlMessageCardMedia expectedMedia = new()
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };
        string expectedTitle = "title";

        Assert.Equal(expectedBody, model.Body);
        Assert.NotNull(model.Buttons);
        Assert.Equal(expectedButtons.Count, model.Buttons.Count);
        for (int i = 0; i < expectedButtons.Count; i++)
        {
            Assert.Equal(expectedButtons[i], model.Buttons[i]);
        }
        Assert.Equal(expectedLayout, model.Layout);
        Assert.Equal(expectedMedia, model.Media);
        Assert.Equal(expectedTitle, model.Title);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCard>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCard>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedBody = "body";
        List<Templates::TemplatesListTemplateDefinitionStlMessageCardButton> expectedButtons =
        [
            new()
            {
                Label = "x",
                Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                Code = "code",
                Event = new()
                {
                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Title = "title",
                    Body = "body",
                },
                FlowID = "269125115713",
                Location = new()
                {
                    Latitude = -90,
                    Longitude = -180,
                    Address = "address",
                    Name = "name",
                },
                Open = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                Payload = "payload",
                Phone = "phone",
                Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        ];
        Templates::TemplatesListTemplateDefinitionStlMessageCardLayout expectedLayout = new()
        {
            MediaHeight =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
        };
        Templates::TemplatesListTemplateDefinitionStlMessageCardMedia expectedMedia = new()
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };
        string expectedTitle = "title";

        Assert.Equal(expectedBody, deserialized.Body);
        Assert.NotNull(deserialized.Buttons);
        Assert.Equal(expectedButtons.Count, deserialized.Buttons.Count);
        for (int i = 0; i < expectedButtons.Count; i++)
        {
            Assert.Equal(expectedButtons[i], deserialized.Buttons[i]);
        }
        Assert.Equal(expectedLayout, deserialized.Layout);
        Assert.Equal(expectedMedia, deserialized.Media);
        Assert.Equal(expectedTitle, deserialized.Title);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCard { };

        Assert.Null(model.Body);
        Assert.False(model.RawData.ContainsKey("body"));
        Assert.Null(model.Buttons);
        Assert.False(model.RawData.ContainsKey("buttons"));
        Assert.Null(model.Layout);
        Assert.False(model.RawData.ContainsKey("layout"));
        Assert.Null(model.Media);
        Assert.False(model.RawData.ContainsKey("media"));
        Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCard { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCard
        {
            // Null should be interpreted as omitted for these properties
            Body = null,
            Buttons = null,
            Layout = null,
            Media = null,
            Title = null,
        };

        Assert.Null(model.Body);
        Assert.False(model.RawData.ContainsKey("body"));
        Assert.Null(model.Buttons);
        Assert.False(model.RawData.ContainsKey("buttons"));
        Assert.Null(model.Layout);
        Assert.False(model.RawData.ContainsKey("layout"));
        Assert.Null(model.Media);
        Assert.False(model.RawData.ContainsKey("media"));
        Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCard
        {
            // Null should be interpreted as omitted for these properties
            Body = null,
            Buttons = null,
            Layout = null,
            Media = null,
            Title = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open =
                        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageCard copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardButtonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string expectedLabel = "x";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType
        > expectedType = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply;
        string expectedCode = "code";
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation expectedLocation =
            new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen
        > expectedOpen = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize
        > expectedSize = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full;
        JsonElement expectedUrl = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedLabel, model.Label);
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedEvent, model.Event);
        Assert.Equal(expectedFlowID, model.FlowID);
        Assert.Equal(expectedLocation, model.Location);
        Assert.Equal(expectedOpen, model.Open);
        Assert.Equal(expectedPayload, model.Payload);
        Assert.Equal(expectedPhone, model.Phone);
        Assert.Equal(expectedSize, model.Size);
        Assert.NotNull(model.Url);
        Assert.True(JsonElement.DeepEquals(expectedUrl, model.Url.Value));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardButton>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardButton>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedLabel = "x";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType
        > expectedType = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply;
        string expectedCode = "code";
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation expectedLocation =
            new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen
        > expectedOpen = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize
        > expectedSize = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full;
        JsonElement expectedUrl = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedLabel, deserialized.Label);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedEvent, deserialized.Event);
        Assert.Equal(expectedFlowID, deserialized.FlowID);
        Assert.Equal(expectedLocation, deserialized.Location);
        Assert.Equal(expectedOpen, deserialized.Open);
        Assert.Equal(expectedPayload, deserialized.Payload);
        Assert.Equal(expectedPhone, deserialized.Phone);
        Assert.Equal(expectedSize, deserialized.Size);
        Assert.NotNull(deserialized.Url);
        Assert.True(JsonElement.DeepEquals(expectedUrl, deserialized.Url.Value));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
        };

        Assert.Null(model.Code);
        Assert.False(model.RawData.ContainsKey("code"));
        Assert.Null(model.Event);
        Assert.False(model.RawData.ContainsKey("event"));
        Assert.Null(model.FlowID);
        Assert.False(model.RawData.ContainsKey("flowId"));
        Assert.Null(model.Location);
        Assert.False(model.RawData.ContainsKey("location"));
        Assert.Null(model.Open);
        Assert.False(model.RawData.ContainsKey("open"));
        Assert.Null(model.Payload);
        Assert.False(model.RawData.ContainsKey("payload"));
        Assert.Null(model.Phone);
        Assert.False(model.RawData.ContainsKey("phone"));
        Assert.Null(model.Size);
        Assert.False(model.RawData.ContainsKey("size"));
        Assert.Null(model.Url);
        Assert.False(model.RawData.ContainsKey("url"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,

            // Null should be interpreted as omitted for these properties
            Code = null,
            Event = null,
            FlowID = null,
            Location = null,
            Open = null,
            Payload = null,
            Phone = null,
            Size = null,
            Url = null,
        };

        Assert.Null(model.Code);
        Assert.False(model.RawData.ContainsKey("code"));
        Assert.Null(model.Event);
        Assert.False(model.RawData.ContainsKey("event"));
        Assert.Null(model.FlowID);
        Assert.False(model.RawData.ContainsKey("flowId"));
        Assert.Null(model.Location);
        Assert.False(model.RawData.ContainsKey("location"));
        Assert.Null(model.Open);
        Assert.False(model.RawData.ContainsKey("open"));
        Assert.Null(model.Payload);
        Assert.False(model.RawData.ContainsKey("payload"));
        Assert.Null(model.Phone);
        Assert.False(model.RawData.ContainsKey("phone"));
        Assert.Null(model.Size);
        Assert.False(model.RawData.ContainsKey("size"));
        Assert.Null(model.Url);
        Assert.False(model.RawData.ContainsKey("url"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,

            // Null should be interpreted as omitted for these properties
            Code = null,
            Event = null,
            FlowID = null,
            Location = null,
            Open = null,
            Payload = null,
            Phone = null,
            Size = null,
            Url = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Templates::TemplatesListTemplateDefinitionStlMessageCardButton copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardButtonTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Url)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Call)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.CopyCode)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.ShareLocation)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.ViewLocation)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Calendar)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Flow)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Url)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Call)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.CopyCode)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.ShareLocation)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.ViewLocation)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Calendar)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType.Flow)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardButtonEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        DateTimeOffset expectedEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedTitle = "title";
        string expectedBody = "body";

        Assert.Equal(expectedEnd, model.End);
        Assert.Equal(expectedStart, model.Start);
        Assert.Equal(expectedTitle, model.Title);
        Assert.Equal(expectedBody, model.Body);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedTitle = "title";
        string expectedBody = "body";

        Assert.Equal(expectedEnd, deserialized.End);
        Assert.Equal(expectedStart, deserialized.Start);
        Assert.Equal(expectedTitle, deserialized.Title);
        Assert.Equal(expectedBody, deserialized.Body);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
        };

        Assert.Null(model.Body);
        Assert.False(model.RawData.ContainsKey("body"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",

            // Null should be interpreted as omitted for these properties
            Body = null,
        };

        Assert.Null(model.Body);
        Assert.False(model.RawData.ContainsKey("body"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",

            // Null should be interpreted as omitted for these properties
            Body = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardButtonLocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude expectedLatitude =
            -90;
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude expectedLongitude =
            -180;
        string expectedAddress = "address";
        string expectedName = "name";

        Assert.Equal(expectedLatitude, model.Latitude);
        Assert.Equal(expectedLongitude, model.Longitude);
        Assert.Equal(expectedAddress, model.Address);
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude expectedLatitude =
            -90;
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude expectedLongitude =
            -180;
        string expectedAddress = "address";
        string expectedName = "name";

        Assert.Equal(expectedLatitude, deserialized.Latitude);
        Assert.Equal(expectedLongitude, deserialized.Longitude);
        Assert.Equal(expectedAddress, deserialized.Address);
        Assert.Equal(expectedName, deserialized.Name);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
        };

        Assert.Null(model.Address);
        Assert.False(model.RawData.ContainsKey("address"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,

            // Null should be interpreted as omitted for these properties
            Address = null,
            Name = null,
        };

        Assert.Null(model.Address);
        Assert.False(model.RawData.ContainsKey("address"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,

            // Null should be interpreted as omitted for these properties
            Address = null,
            Name = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude value = -90;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude value = -90;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude value =
            -180;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude value =
            -180;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardButtonOpenTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Webview)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Webview)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonOpen>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardButtonSizeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Half)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Tall)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Half)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize.Tall)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardButtonSize>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardLayoutTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardLayout
        {
            MediaHeight =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
        };

        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight
        > expectedMediaHeight =
            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short;
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation
        > expectedOrientation =
            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical;

        Assert.Equal(expectedMediaHeight, model.MediaHeight);
        Assert.Equal(expectedOrientation, model.Orientation);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardLayout
        {
            MediaHeight =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardLayout>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardLayout
        {
            MediaHeight =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardLayout>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight
        > expectedMediaHeight =
            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short;
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation
        > expectedOrientation =
            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical;

        Assert.Equal(expectedMediaHeight, deserialized.MediaHeight);
        Assert.Equal(expectedOrientation, deserialized.Orientation);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardLayout
        {
            MediaHeight =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardLayout { };

        Assert.Null(model.MediaHeight);
        Assert.False(model.RawData.ContainsKey("mediaHeight"));
        Assert.Null(model.Orientation);
        Assert.False(model.RawData.ContainsKey("orientation"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardLayout { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardLayout
        {
            // Null should be interpreted as omitted for these properties
            MediaHeight = null,
            Orientation = null,
        };

        Assert.Null(model.MediaHeight);
        Assert.False(model.RawData.ContainsKey("mediaHeight"));
        Assert.Null(model.Orientation);
        Assert.False(model.RawData.ContainsKey("orientation"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardLayout
        {
            // Null should be interpreted as omitted for these properties
            MediaHeight = null,
            Orientation = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardLayout
        {
            MediaHeight =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
        };

        Templates::TemplatesListTemplateDefinitionStlMessageCardLayout copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeightTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Medium)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Tall)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Medium)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Tall)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardLayoutOrientationTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical)]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Horizontal
    )]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical)]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Horizontal
    )]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardMediaTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType
        > expectedType = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image;
        Templates::TemplatesListTemplateDefinitionStlMessageCardMediaUrl expectedUrl =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedThumbnail, model.Thumbnail);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardMedia>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardMedia>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType
        > expectedType = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image;
        Templates::TemplatesListTemplateDefinitionStlMessageCardMediaUrl expectedUrl =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedThumbnail, deserialized.Thumbnail);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(model.Thumbnail);
        Assert.False(model.RawData.ContainsKey("thumbnail"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),

            // Null should be interpreted as omitted for these properties
            Thumbnail = null,
        };

        Assert.Null(model.Thumbnail);
        Assert.False(model.RawData.ContainsKey("thumbnail"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),

            // Null should be interpreted as omitted for these properties
            Thumbnail = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageCardMedia copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardMediaTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Video)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Audio)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Document)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Animation)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Sticker)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Voice)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.VideoNote)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.LivePhoto)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Image)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Video)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Audio)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Document)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Animation)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Sticker)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.Voice)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.VideoNote)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType.LivePhoto)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCardMediaType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCardMediaUrlTest : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCardMediaUrl value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCardMediaUrl value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCardMediaUrl value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardMediaUrl>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCardMediaUrl value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCardMediaUrl>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarousel
        {
            Cards =
            [
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
        };

        List<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard> expectedCards =
        [
            new()
            {
                Body = "body",
                Buttons =
                [
                    new()
                    {
                        Label = "x",
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                        Code = "code",
                        Event = new()
                        {
                            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Title = "title",
                            Body = "body",
                        },
                        FlowID = "269125115713",
                        Location = new()
                        {
                            Latitude = -90,
                            Longitude = -180,
                            Address = "address",
                            Name = "name",
                        },
                        Open =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Media = new()
                {
                    Type =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
                Title = "title",
            },
            new()
            {
                Body = "body",
                Buttons =
                [
                    new()
                    {
                        Label = "x",
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                        Code = "code",
                        Event = new()
                        {
                            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Title = "title",
                            Body = "body",
                        },
                        FlowID = "269125115713",
                        Location = new()
                        {
                            Latitude = -90,
                            Longitude = -180,
                            Address = "address",
                            Name = "name",
                        },
                        Open =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Media = new()
                {
                    Type =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
                Title = "title",
            },
        ];
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth
        > expectedWidth = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small;

        Assert.Equal(expectedCards.Count, model.Cards.Count);
        for (int i = 0; i < expectedCards.Count; i++)
        {
            Assert.Equal(expectedCards[i], model.Cards[i]);
        }
        Assert.Equal(expectedWidth, model.Width);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarousel
        {
            Cards =
            [
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarousel>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarousel
        {
            Cards =
            [
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarousel>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard> expectedCards =
        [
            new()
            {
                Body = "body",
                Buttons =
                [
                    new()
                    {
                        Label = "x",
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                        Code = "code",
                        Event = new()
                        {
                            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Title = "title",
                            Body = "body",
                        },
                        FlowID = "269125115713",
                        Location = new()
                        {
                            Latitude = -90,
                            Longitude = -180,
                            Address = "address",
                            Name = "name",
                        },
                        Open =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Media = new()
                {
                    Type =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
                Title = "title",
            },
            new()
            {
                Body = "body",
                Buttons =
                [
                    new()
                    {
                        Label = "x",
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                        Code = "code",
                        Event = new()
                        {
                            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Title = "title",
                            Body = "body",
                        },
                        FlowID = "269125115713",
                        Location = new()
                        {
                            Latitude = -90,
                            Longitude = -180,
                            Address = "address",
                            Name = "name",
                        },
                        Open =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Media = new()
                {
                    Type =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
                Title = "title",
            },
        ];
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth
        > expectedWidth = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small;

        Assert.Equal(expectedCards.Count, deserialized.Cards.Count);
        for (int i = 0; i < expectedCards.Count; i++)
        {
            Assert.Equal(expectedCards[i], deserialized.Cards[i]);
        }
        Assert.Equal(expectedWidth, deserialized.Width);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarousel
        {
            Cards =
            [
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarousel
        {
            Cards =
            [
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
        };

        Assert.Null(model.Width);
        Assert.False(model.RawData.ContainsKey("width"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarousel
        {
            Cards =
            [
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarousel
        {
            Cards =
            [
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Width = null,
        };

        Assert.Null(model.Width);
        Assert.False(model.RawData.ContainsKey("width"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarousel
        {
            Cards =
            [
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Width = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarousel
        {
            Cards =
            [
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
                new()
                {
                    Body = "body",
                    Buttons =
                    [
                        new()
                        {
                            Label = "x",
                            Type =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                            Code = "code",
                            Event = new()
                            {
                                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                Title = "title",
                                Body = "body",
                            },
                            FlowID = "269125115713",
                            Location = new()
                            {
                                Latitude = -90,
                                Longitude = -180,
                                Address = "address",
                                Name = "name",
                            },
                            Open =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
        };

        Templates::TemplatesListTemplateDefinitionStlMessageCarousel copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselCardTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Media = new()
            {
                Type =
                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        string expectedBody = "body";
        List<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton> expectedButtons =
        [
            new()
            {
                Label = "x",
                Type =
                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                Code = "code",
                Event = new()
                {
                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Title = "title",
                    Body = "body",
                },
                FlowID = "269125115713",
                Location = new()
                {
                    Latitude = -90,
                    Longitude = -180,
                    Address = "address",
                    Name = "name",
                },
                Open =
                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                Payload = "payload",
                Phone = "phone",
                Size =
                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        ];
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia expectedMedia = new()
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };
        string expectedTitle = "title";

        Assert.Equal(expectedBody, model.Body);
        Assert.NotNull(model.Buttons);
        Assert.Equal(expectedButtons.Count, model.Buttons.Count);
        for (int i = 0; i < expectedButtons.Count; i++)
        {
            Assert.Equal(expectedButtons[i], model.Buttons[i]);
        }
        Assert.Equal(expectedMedia, model.Media);
        Assert.Equal(expectedTitle, model.Title);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Media = new()
            {
                Type =
                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Media = new()
            {
                Type =
                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedBody = "body";
        List<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton> expectedButtons =
        [
            new()
            {
                Label = "x",
                Type =
                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                Code = "code",
                Event = new()
                {
                    End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Title = "title",
                    Body = "body",
                },
                FlowID = "269125115713",
                Location = new()
                {
                    Latitude = -90,
                    Longitude = -180,
                    Address = "address",
                    Name = "name",
                },
                Open =
                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                Payload = "payload",
                Phone = "phone",
                Size =
                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        ];
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia expectedMedia = new()
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };
        string expectedTitle = "title";

        Assert.Equal(expectedBody, deserialized.Body);
        Assert.NotNull(deserialized.Buttons);
        Assert.Equal(expectedButtons.Count, deserialized.Buttons.Count);
        for (int i = 0; i < expectedButtons.Count; i++)
        {
            Assert.Equal(expectedButtons[i], deserialized.Buttons[i]);
        }
        Assert.Equal(expectedMedia, deserialized.Media);
        Assert.Equal(expectedTitle, deserialized.Title);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Media = new()
            {
                Type =
                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard { };

        Assert.Null(model.Body);
        Assert.False(model.RawData.ContainsKey("body"));
        Assert.Null(model.Buttons);
        Assert.False(model.RawData.ContainsKey("buttons"));
        Assert.Null(model.Media);
        Assert.False(model.RawData.ContainsKey("media"));
        Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard
        {
            // Null should be interpreted as omitted for these properties
            Body = null,
            Buttons = null,
            Media = null,
            Title = null,
        };

        Assert.Null(model.Body);
        Assert.False(model.RawData.ContainsKey("body"));
        Assert.Null(model.Buttons);
        Assert.False(model.RawData.ContainsKey("buttons"));
        Assert.Null(model.Media);
        Assert.False(model.RawData.ContainsKey("media"));
        Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard
        {
            // Null should be interpreted as omitted for these properties
            Body = null,
            Buttons = null,
            Media = null,
            Title = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
                    Code = "code",
                    Event = new()
                    {
                        End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Title = "title",
                        Body = "body",
                    },
                    FlowID = "269125115713",
                    Location = new()
                    {
                        Latitude = -90,
                        Longitude = -180,
                        Address = "address",
                        Name = "name",
                    },
                    Open =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size =
                        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Media = new()
            {
                Type =
                    Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCard copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open =
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string expectedLabel = "x";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType
        > expectedType =
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply;
        string expectedCode = "code";
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent expectedEvent =
            new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            };
        string expectedFlowID = "269125115713";
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation expectedLocation =
            new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen
        > expectedOpen =
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize
        > expectedSize =
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full;
        JsonElement expectedUrl = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedLabel, model.Label);
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedEvent, model.Event);
        Assert.Equal(expectedFlowID, model.FlowID);
        Assert.Equal(expectedLocation, model.Location);
        Assert.Equal(expectedOpen, model.Open);
        Assert.Equal(expectedPayload, model.Payload);
        Assert.Equal(expectedPhone, model.Phone);
        Assert.Equal(expectedSize, model.Size);
        Assert.NotNull(model.Url);
        Assert.True(JsonElement.DeepEquals(expectedUrl, model.Url.Value));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open =
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open =
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedLabel = "x";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType
        > expectedType =
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply;
        string expectedCode = "code";
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent expectedEvent =
            new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            };
        string expectedFlowID = "269125115713";
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation expectedLocation =
            new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen
        > expectedOpen =
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize
        > expectedSize =
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full;
        JsonElement expectedUrl = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedLabel, deserialized.Label);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedEvent, deserialized.Event);
        Assert.Equal(expectedFlowID, deserialized.FlowID);
        Assert.Equal(expectedLocation, deserialized.Location);
        Assert.Equal(expectedOpen, deserialized.Open);
        Assert.Equal(expectedPayload, deserialized.Payload);
        Assert.Equal(expectedPhone, deserialized.Phone);
        Assert.Equal(expectedSize, deserialized.Size);
        Assert.NotNull(deserialized.Url);
        Assert.True(JsonElement.DeepEquals(expectedUrl, deserialized.Url.Value));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open =
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
        };

        Assert.Null(model.Code);
        Assert.False(model.RawData.ContainsKey("code"));
        Assert.Null(model.Event);
        Assert.False(model.RawData.ContainsKey("event"));
        Assert.Null(model.FlowID);
        Assert.False(model.RawData.ContainsKey("flowId"));
        Assert.Null(model.Location);
        Assert.False(model.RawData.ContainsKey("location"));
        Assert.Null(model.Open);
        Assert.False(model.RawData.ContainsKey("open"));
        Assert.Null(model.Payload);
        Assert.False(model.RawData.ContainsKey("payload"));
        Assert.Null(model.Phone);
        Assert.False(model.RawData.ContainsKey("phone"));
        Assert.Null(model.Size);
        Assert.False(model.RawData.ContainsKey("size"));
        Assert.Null(model.Url);
        Assert.False(model.RawData.ContainsKey("url"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,

            // Null should be interpreted as omitted for these properties
            Code = null,
            Event = null,
            FlowID = null,
            Location = null,
            Open = null,
            Payload = null,
            Phone = null,
            Size = null,
            Url = null,
        };

        Assert.Null(model.Code);
        Assert.False(model.RawData.ContainsKey("code"));
        Assert.Null(model.Event);
        Assert.False(model.RawData.ContainsKey("event"));
        Assert.Null(model.FlowID);
        Assert.False(model.RawData.ContainsKey("flowId"));
        Assert.Null(model.Location);
        Assert.False(model.RawData.ContainsKey("location"));
        Assert.Null(model.Open);
        Assert.False(model.RawData.ContainsKey("open"));
        Assert.Null(model.Payload);
        Assert.False(model.RawData.ContainsKey("payload"));
        Assert.Null(model.Phone);
        Assert.False(model.RawData.ContainsKey("phone"));
        Assert.Null(model.Size);
        Assert.False(model.RawData.ContainsKey("size"));
        Assert.Null(model.Url);
        Assert.False(model.RawData.ContainsKey("url"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,

            // Null should be interpreted as omitted for these properties
            Code = null,
            Event = null,
            FlowID = null,
            Location = null,
            Open = null,
            Payload = null,
            Phone = null,
            Size = null,
            Url = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
            Code = "code",
            Event = new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            },
            FlowID = "269125115713",
            Location = new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            },
            Open =
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButton copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Url)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Call)]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.CopyCode
    )]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.ShareLocation
    )]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.ViewLocation
    )]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Calendar
    )]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Flow)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Url)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Call)]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.CopyCode
    )]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.ShareLocation
    )]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.ViewLocation
    )]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Calendar
    )]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Flow)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        DateTimeOffset expectedEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedTitle = "title";
        string expectedBody = "body";

        Assert.Equal(expectedEnd, model.End);
        Assert.Equal(expectedStart, model.Start);
        Assert.Equal(expectedTitle, model.Title);
        Assert.Equal(expectedBody, model.Body);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedTitle = "title";
        string expectedBody = "body";

        Assert.Equal(expectedEnd, deserialized.End);
        Assert.Equal(expectedStart, deserialized.Start);
        Assert.Equal(expectedTitle, deserialized.Title);
        Assert.Equal(expectedBody, deserialized.Body);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
        };

        Assert.Null(model.Body);
        Assert.False(model.RawData.ContainsKey("body"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",

            // Null should be interpreted as omitted for these properties
            Body = null,
        };

        Assert.Null(model.Body);
        Assert.False(model.RawData.ContainsKey("body"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",

            // Null should be interpreted as omitted for these properties
            Body = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };

        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude expectedLatitude =
            -90;
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude expectedLongitude =
            -180;
        string expectedAddress = "address";
        string expectedName = "name";

        Assert.Equal(expectedLatitude, model.Latitude);
        Assert.Equal(expectedLongitude, model.Longitude);
        Assert.Equal(expectedAddress, model.Address);
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude expectedLatitude =
            -90;
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude expectedLongitude =
            -180;
        string expectedAddress = "address";
        string expectedName = "name";

        Assert.Equal(expectedLatitude, deserialized.Latitude);
        Assert.Equal(expectedLongitude, deserialized.Longitude);
        Assert.Equal(expectedAddress, deserialized.Address);
        Assert.Equal(expectedName, deserialized.Name);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model =
            new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation
            {
                Latitude = -90,
                Longitude = -180,
            };

        Assert.Null(model.Address);
        Assert.False(model.RawData.ContainsKey("address"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation
            {
                Latitude = -90,
                Longitude = -180,
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model =
            new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation
            {
                Latitude = -90,
                Longitude = -180,

                // Null should be interpreted as omitted for these properties
                Address = null,
                Name = null,
            };

        Assert.Null(model.Address);
        Assert.False(model.RawData.ContainsKey("address"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model =
            new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation
            {
                Latitude = -90,
                Longitude = -180,

                // Null should be interpreted as omitted for these properties
                Address = null,
                Name = null,
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };

        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitudeTest
    : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude value =
            -90;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude value =
            -90;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitudeTest
    : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude value =
            -180;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude value =
            -180;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpenTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Webview)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Webview)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSizeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Half)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Tall)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Half)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Tall)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselCardMediaTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType
        > expectedType =
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image;
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl expectedUrl =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedThumbnail, model.Thumbnail);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType
        > expectedType =
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image;
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl expectedUrl =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedThumbnail, deserialized.Thumbnail);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(model.Thumbnail);
        Assert.False(model.RawData.ContainsKey("thumbnail"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),

            // Null should be interpreted as omitted for these properties
            Thumbnail = null,
        };

        Assert.Null(model.Thumbnail);
        Assert.False(model.RawData.ContainsKey("thumbnail"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),

            // Null should be interpreted as omitted for these properties
            Thumbnail = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMedia copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselCardMediaTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Video)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Audio)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Document)]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Animation
    )]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Sticker)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Voice)]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.VideoNote
    )]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.LivePhoto
    )]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Video)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Audio)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Document)]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Animation
    )]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Sticker)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Voice)]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.VideoNote
    )]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.LivePhoto
    )]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrlTest : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageCarouselWidthTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Medium)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth.Medium)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageCarouselWidth>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageContactTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageContact
        {
            Name = "name",
            Phone = "phone",
        };

        string expectedName = "name";
        string expectedPhone = "phone";

        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPhone, model.Phone);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageContact
        {
            Name = "name",
            Phone = "phone",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageContact>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageContact
        {
            Name = "name",
            Phone = "phone",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageContact>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedName = "name";
        string expectedPhone = "phone";

        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPhone, deserialized.Phone);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageContact
        {
            Name = "name",
            Phone = "phone",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageContact
        {
            Name = "name",
        };

        Assert.Null(model.Phone);
        Assert.False(model.RawData.ContainsKey("phone"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageContact
        {
            Name = "name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageContact
        {
            Name = "name",

            // Null should be interpreted as omitted for these properties
            Phone = null,
        };

        Assert.Null(model.Phone);
        Assert.False(model.RawData.ContainsKey("phone"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageContact
        {
            Name = "name",

            // Null should be interpreted as omitted for these properties
            Phone = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageContact
        {
            Name = "name",
            Phone = "phone",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageContact copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageFormatTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageFormat.Plain)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageFormat.Markdown)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageFormat rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageFormat> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageFormat>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageFormat.Plain)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageFormat.Markdown)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageFormat rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageFormat> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageFormat>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageFormat>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageFormat>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageLinkTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLink
        {
            Url = "https://example.com",
        };

        string expectedUrl = "https://example.com";

        Assert.Equal(expectedUrl, model.Url);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLink
        {
            Url = "https://example.com",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageLink>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLink
        {
            Url = "https://example.com",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageLink>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedUrl = "https://example.com";

        Assert.Equal(expectedUrl, deserialized.Url);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLink
        {
            Url = "https://example.com",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLink
        {
            Url = "https://example.com",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageLink copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageListTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageList
        {
            Sections =
            [
                new()
                {
                    Items =
                    [
                        new()
                        {
                            ID = "id",
                            Title = "title",
                            Image = "https://example.com",
                            Subtitle = "subtitle",
                        },
                    ],
                    Multiple = true,
                    Title = "title",
                },
            ],
        };

        List<Templates::TemplatesListTemplateDefinitionStlMessageListSection> expectedSections =
        [
            new()
            {
                Items =
                [
                    new()
                    {
                        ID = "id",
                        Title = "title",
                        Image = "https://example.com",
                        Subtitle = "subtitle",
                    },
                ],
                Multiple = true,
                Title = "title",
            },
        ];

        Assert.Equal(expectedSections.Count, model.Sections.Count);
        for (int i = 0; i < expectedSections.Count; i++)
        {
            Assert.Equal(expectedSections[i], model.Sections[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageList
        {
            Sections =
            [
                new()
                {
                    Items =
                    [
                        new()
                        {
                            ID = "id",
                            Title = "title",
                            Image = "https://example.com",
                            Subtitle = "subtitle",
                        },
                    ],
                    Multiple = true,
                    Title = "title",
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageList>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageList
        {
            Sections =
            [
                new()
                {
                    Items =
                    [
                        new()
                        {
                            ID = "id",
                            Title = "title",
                            Image = "https://example.com",
                            Subtitle = "subtitle",
                        },
                    ],
                    Multiple = true,
                    Title = "title",
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageList>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<Templates::TemplatesListTemplateDefinitionStlMessageListSection> expectedSections =
        [
            new()
            {
                Items =
                [
                    new()
                    {
                        ID = "id",
                        Title = "title",
                        Image = "https://example.com",
                        Subtitle = "subtitle",
                    },
                ],
                Multiple = true,
                Title = "title",
            },
        ];

        Assert.Equal(expectedSections.Count, deserialized.Sections.Count);
        for (int i = 0; i < expectedSections.Count; i++)
        {
            Assert.Equal(expectedSections[i], deserialized.Sections[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageList
        {
            Sections =
            [
                new()
                {
                    Items =
                    [
                        new()
                        {
                            ID = "id",
                            Title = "title",
                            Image = "https://example.com",
                            Subtitle = "subtitle",
                        },
                    ],
                    Multiple = true,
                    Title = "title",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageList
        {
            Sections =
            [
                new()
                {
                    Items =
                    [
                        new()
                        {
                            ID = "id",
                            Title = "title",
                            Image = "https://example.com",
                            Subtitle = "subtitle",
                        },
                    ],
                    Multiple = true,
                    Title = "title",
                },
            ],
        };

        Templates::TemplatesListTemplateDefinitionStlMessageList copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageListSectionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSection
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
            Multiple = true,
            Title = "title",
        };

        List<Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem> expectedItems =
        [
            new()
            {
                ID = "id",
                Title = "title",
                Image = "https://example.com",
                Subtitle = "subtitle",
            },
        ];
        bool expectedMultiple = true;
        string expectedTitle = "title";

        Assert.Equal(expectedItems.Count, model.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], model.Items[i]);
        }
        Assert.Equal(expectedMultiple, model.Multiple);
        Assert.Equal(expectedTitle, model.Title);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSection
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
            Multiple = true,
            Title = "title",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageListSection>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSection
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
            Multiple = true,
            Title = "title",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageListSection>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem> expectedItems =
        [
            new()
            {
                ID = "id",
                Title = "title",
                Image = "https://example.com",
                Subtitle = "subtitle",
            },
        ];
        bool expectedMultiple = true;
        string expectedTitle = "title";

        Assert.Equal(expectedItems.Count, deserialized.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], deserialized.Items[i]);
        }
        Assert.Equal(expectedMultiple, deserialized.Multiple);
        Assert.Equal(expectedTitle, deserialized.Title);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSection
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
            Multiple = true,
            Title = "title",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSection
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
        };

        Assert.Null(model.Multiple);
        Assert.False(model.RawData.ContainsKey("multiple"));
        Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSection
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSection
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Multiple = null,
            Title = null,
        };

        Assert.Null(model.Multiple);
        Assert.False(model.RawData.ContainsKey("multiple"));
        Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSection
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Multiple = null,
            Title = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSection
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
            Multiple = true,
            Title = "title",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageListSection copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageListSectionItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        string expectedID = "id";
        string expectedTitle = "title";
        string expectedImage = "https://example.com";
        string expectedSubtitle = "subtitle";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedTitle, model.Title);
        Assert.Equal(expectedImage, model.Image);
        Assert.Equal(expectedSubtitle, model.Subtitle);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedTitle = "title";
        string expectedImage = "https://example.com";
        string expectedSubtitle = "subtitle";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedTitle, deserialized.Title);
        Assert.Equal(expectedImage, deserialized.Image);
        Assert.Equal(expectedSubtitle, deserialized.Subtitle);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem
        {
            ID = "id",
            Title = "title",
        };

        Assert.Null(model.Image);
        Assert.False(model.RawData.ContainsKey("image"));
        Assert.Null(model.Subtitle);
        Assert.False(model.RawData.ContainsKey("subtitle"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem
        {
            ID = "id",
            Title = "title",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem
        {
            ID = "id",
            Title = "title",

            // Null should be interpreted as omitted for these properties
            Image = null,
            Subtitle = null,
        };

        Assert.Null(model.Image);
        Assert.False(model.RawData.ContainsKey("image"));
        Assert.Null(model.Subtitle);
        Assert.False(model.RawData.ContainsKey("subtitle"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem
        {
            ID = "id",
            Title = "title",

            // Null should be interpreted as omitted for these properties
            Image = null,
            Subtitle = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageListSectionItem copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageLocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageLocationLatitude expectedLatitude = -90;
        Templates::TemplatesListTemplateDefinitionStlMessageLocationLongitude expectedLongitude =
            -180;
        string expectedAddress = "address";
        string expectedName = "name";

        Assert.Equal(expectedLatitude, model.Latitude);
        Assert.Equal(expectedLongitude, model.Longitude);
        Assert.Equal(expectedAddress, model.Address);
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageLocation>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageLocation>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        Templates::TemplatesListTemplateDefinitionStlMessageLocationLatitude expectedLatitude = -90;
        Templates::TemplatesListTemplateDefinitionStlMessageLocationLongitude expectedLongitude =
            -180;
        string expectedAddress = "address";
        string expectedName = "name";

        Assert.Equal(expectedLatitude, deserialized.Latitude);
        Assert.Equal(expectedLongitude, deserialized.Longitude);
        Assert.Equal(expectedAddress, deserialized.Address);
        Assert.Equal(expectedName, deserialized.Name);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
        };

        Assert.Null(model.Address);
        Assert.False(model.RawData.ContainsKey("address"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,

            // Null should be interpreted as omitted for these properties
            Address = null,
            Name = null,
        };

        Assert.Null(model.Address);
        Assert.False(model.RawData.ContainsKey("address"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,

            // Null should be interpreted as omitted for these properties
            Address = null,
            Name = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageLocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageLocationLatitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageLocationLatitude value = -90;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageLocationLatitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageLocationLatitude value = -90;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageLocationLatitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageLocationLongitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageLocationLongitude value = -180;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageLocationLongitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageLocationLongitude value = -180;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageLocationLongitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageMediaTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageMediaType
        > expectedType = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image;
        Templates::TemplatesListTemplateDefinitionStlMessageMediaUrl expectedUrl =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedThumbnail, model.Thumbnail);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageMedia>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageMedia>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageMediaType
        > expectedType = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image;
        Templates::TemplatesListTemplateDefinitionStlMessageMediaUrl expectedUrl =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedThumbnail, deserialized.Thumbnail);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(model.Thumbnail);
        Assert.False(model.RawData.ContainsKey("thumbnail"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),

            // Null should be interpreted as omitted for these properties
            Thumbnail = null,
        };

        Assert.Null(model.Thumbnail);
        Assert.False(model.RawData.ContainsKey("thumbnail"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),

            // Null should be interpreted as omitted for these properties
            Thumbnail = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageMedia
        {
            Type = Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageMedia copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageMediaTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Video)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Audio)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Document)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Animation)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Sticker)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Voice)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.VideoNote)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.LivePhoto)]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageMediaType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageMediaType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageMediaType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Image)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Video)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Audio)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Document)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Animation)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Sticker)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.Voice)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.VideoNote)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageMediaType.LivePhoto)]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageMediaType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageMediaType> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageMediaType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageMediaType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageMediaType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageMediaUrlTest : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageMediaUrl value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageMediaUrl value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageMediaUrl value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageMediaUrl>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageMediaUrl value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageMediaUrl>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageOfferTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageOffer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        bool expectedCountdown = true;
        Templates::TemplatesListTemplateDefinitionStlMessageOfferExpiry expectedExpiry =
            JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedCountdown, model.Countdown);
        Assert.Equal(expectedExpiry, model.Expiry);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageOffer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageOffer>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageOffer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageOffer>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        bool expectedCountdown = true;
        Templates::TemplatesListTemplateDefinitionStlMessageOfferExpiry expectedExpiry =
            JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedCountdown, deserialized.Countdown);
        Assert.Equal(expectedExpiry, deserialized.Expiry);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageOffer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageOffer { };

        Assert.Null(model.Countdown);
        Assert.False(model.RawData.ContainsKey("countdown"));
        Assert.Null(model.Expiry);
        Assert.False(model.RawData.ContainsKey("expiry"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageOffer { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageOffer
        {
            // Null should be interpreted as omitted for these properties
            Countdown = null,
            Expiry = null,
        };

        Assert.Null(model.Countdown);
        Assert.False(model.RawData.ContainsKey("countdown"));
        Assert.Null(model.Expiry);
        Assert.False(model.RawData.ContainsKey("expiry"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageOffer
        {
            // Null should be interpreted as omitted for these properties
            Countdown = null,
            Expiry = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageOffer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Templates::TemplatesListTemplateDefinitionStlMessageOffer copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageOfferExpiryTest : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageOfferExpiry value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageOfferExpiry value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageOfferExpiry value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageOfferExpiry>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplatesListTemplateDefinitionStlMessageOfferExpiry value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageOfferExpiry>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageTemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplate
        {
            Category =
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
            >()
            {
                {
                    "foo",
                    new()
                    {
                        Example = "example",
                        Default = "default",
                        Pattern = "x",
                    }
                },
            },
        };

        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory
        > expectedCategory =
            Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing;
        string expectedName = "name";
        Dictionary<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
        > expectedVariables = new()
        {
            {
                "foo",
                new()
                {
                    Example = "example",
                    Default = "default",
                    Pattern = "x",
                }
            },
        };

        Assert.Equal(expectedCategory, model.Category);
        Assert.Equal(expectedName, model.Name);
        Assert.NotNull(model.Variables);
        Assert.Equal(expectedVariables.Count, model.Variables.Count);
        foreach (var item in expectedVariables)
        {
            Assert.True(model.Variables.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Variables[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplate
        {
            Category =
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
            >()
            {
                {
                    "foo",
                    new()
                    {
                        Example = "example",
                        Default = "default",
                        Pattern = "x",
                    }
                },
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageTemplate>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplate
        {
            Category =
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
            >()
            {
                {
                    "foo",
                    new()
                    {
                        Example = "example",
                        Default = "default",
                        Pattern = "x",
                    }
                },
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageTemplate>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory
        > expectedCategory =
            Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing;
        string expectedName = "name";
        Dictionary<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
        > expectedVariables = new()
        {
            {
                "foo",
                new()
                {
                    Example = "example",
                    Default = "default",
                    Pattern = "x",
                }
            },
        };

        Assert.Equal(expectedCategory, deserialized.Category);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.NotNull(deserialized.Variables);
        Assert.Equal(expectedVariables.Count, deserialized.Variables.Count);
        foreach (var item in expectedVariables)
        {
            Assert.True(deserialized.Variables.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Variables[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplate
        {
            Category =
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
            >()
            {
                {
                    "foo",
                    new()
                    {
                        Example = "example",
                        Default = "default",
                        Pattern = "x",
                    }
                },
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplate { };

        Assert.Null(model.Category);
        Assert.False(model.RawData.ContainsKey("category"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplate { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplate
        {
            // Null should be interpreted as omitted for these properties
            Category = null,
            Name = null,
            Variables = null,
        };

        Assert.Null(model.Category);
        Assert.False(model.RawData.ContainsKey("category"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplate
        {
            // Null should be interpreted as omitted for these properties
            Category = null,
            Name = null,
            Variables = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplate
        {
            Category =
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
            >()
            {
                {
                    "foo",
                    new()
                    {
                        Example = "example",
                        Default = "default",
                        Pattern = "x",
                    }
                },
            },
        };

        Templates::TemplatesListTemplateDefinitionStlMessageTemplate copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplatesListTemplateDefinitionStlMessageTemplateCategoryTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Utility)]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Authentication
    )]
    public void Validation_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing)]
    [InlineData(Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Utility)]
    [InlineData(
        Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory.Authentication
    )]
    public void SerializationRoundtrip_Works(
        Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplatesListTemplateDefinitionStlMessageTemplateCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesListTemplateDefinitionStlMessageTemplateVariablesItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        string expectedExample = "example";
        string expectedDefault = "default";
        string expectedPattern = "x";

        Assert.Equal(expectedExample, model.Example);
        Assert.Equal(expectedDefault, model.Default);
        Assert.Equal(expectedPattern, model.Pattern);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedExample = "example";
        string expectedDefault = "default";
        string expectedPattern = "x";

        Assert.Equal(expectedExample, deserialized.Example);
        Assert.Equal(expectedDefault, deserialized.Default);
        Assert.Equal(expectedPattern, deserialized.Pattern);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
        {
            Example = "example",
        };

        Assert.Null(model.Default);
        Assert.False(model.RawData.ContainsKey("default"));
        Assert.Null(model.Pattern);
        Assert.False(model.RawData.ContainsKey("pattern"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
        {
            Example = "example",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
        {
            Example = "example",

            // Null should be interpreted as omitted for these properties
            Default = null,
            Pattern = null,
        };

        Assert.Null(model.Default);
        Assert.False(model.RawData.ContainsKey("default"));
        Assert.Null(model.Pattern);
        Assert.False(model.RawData.ContainsKey("pattern"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
        {
            Example = "example",

            // Null should be interpreted as omitted for these properties
            Default = null,
            Pattern = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        Templates::TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}
