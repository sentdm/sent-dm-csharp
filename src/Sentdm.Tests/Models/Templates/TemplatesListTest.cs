using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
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
                    ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
                    {
                        {
                            "foo",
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
                            }
                        },
                    },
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
                    Pending = new()
                    {
                        ChannelDefinitions = new Dictionary<
                            string,
                            Templates::PendingChannelDefinition
                        >()
                        {
                            {
                                "foo",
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
                                            Media =
                                            [
                                                new() { MediaType = "mediaType", Url = "url" },
                                            ],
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
                                }
                            },
                        },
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
                        Reason = "reason",
                        Status = "status",
                        Version = 0,
                    },
                    Slug = "slug",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Variables = ["string"],
                    Version = 0,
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
        List<Templates::TemplateTemplate> expectedTemplates =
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
                ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
                {
                    {
                        "foo",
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
                        }
                    },
                },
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
                Pending = new()
                {
                    ChannelDefinitions = new Dictionary<
                        string,
                        Templates::PendingChannelDefinition
                    >()
                    {
                        {
                            "foo",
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
                            }
                        },
                    },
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
                    Reason = "reason",
                    Status = "status",
                    Version = 0,
                },
                Slug = "slug",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Variables = ["string"],
                Version = 0,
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
                    ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
                    {
                        {
                            "foo",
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
                            }
                        },
                    },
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
                    Pending = new()
                    {
                        ChannelDefinitions = new Dictionary<
                            string,
                            Templates::PendingChannelDefinition
                        >()
                        {
                            {
                                "foo",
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
                                            Media =
                                            [
                                                new() { MediaType = "mediaType", Url = "url" },
                                            ],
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
                                }
                            },
                        },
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
                        Reason = "reason",
                        Status = "status",
                        Version = 0,
                    },
                    Slug = "slug",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Variables = ["string"],
                    Version = 0,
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
                    ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
                    {
                        {
                            "foo",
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
                            }
                        },
                    },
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
                    Pending = new()
                    {
                        ChannelDefinitions = new Dictionary<
                            string,
                            Templates::PendingChannelDefinition
                        >()
                        {
                            {
                                "foo",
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
                                            Media =
                                            [
                                                new() { MediaType = "mediaType", Url = "url" },
                                            ],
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
                                }
                            },
                        },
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
                        Reason = "reason",
                        Status = "status",
                        Version = 0,
                    },
                    Slug = "slug",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Variables = ["string"],
                    Version = 0,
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
        List<Templates::TemplateTemplate> expectedTemplates =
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
                ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
                {
                    {
                        "foo",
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
                        }
                    },
                },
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
                Pending = new()
                {
                    ChannelDefinitions = new Dictionary<
                        string,
                        Templates::PendingChannelDefinition
                    >()
                    {
                        {
                            "foo",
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
                            }
                        },
                    },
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
                    Reason = "reason",
                    Status = "status",
                    Version = 0,
                },
                Slug = "slug",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Variables = ["string"],
                Version = 0,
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
                    ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
                    {
                        {
                            "foo",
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
                            }
                        },
                    },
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
                    Pending = new()
                    {
                        ChannelDefinitions = new Dictionary<
                            string,
                            Templates::PendingChannelDefinition
                        >()
                        {
                            {
                                "foo",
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
                                            Media =
                                            [
                                                new() { MediaType = "mediaType", Url = "url" },
                                            ],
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
                                }
                            },
                        },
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
                        Reason = "reason",
                        Status = "status",
                        Version = 0,
                    },
                    Slug = "slug",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Variables = ["string"],
                    Version = 0,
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
                    ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
                    {
                        {
                            "foo",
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
                            }
                        },
                    },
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
                    Pending = new()
                    {
                        ChannelDefinitions = new Dictionary<
                            string,
                            Templates::PendingChannelDefinition
                        >()
                        {
                            {
                                "foo",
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
                                            Media =
                                            [
                                                new() { MediaType = "mediaType", Url = "url" },
                                            ],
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
                                }
                            },
                        },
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
                        Reason = "reason",
                        Status = "status",
                        Version = 0,
                    },
                    Slug = "slug",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Variables = ["string"],
                    Version = 0,
                },
            ],
        };

        Templates::TemplatesList copied = new(model);

        Assert.Equal(model, copied);
    }
}
