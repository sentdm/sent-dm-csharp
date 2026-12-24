using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Templates;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Templates;

public class ApiResponseOfTemplatesListTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ApiResponseOfTemplatesList
        {
            Data = new()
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
                        ChannelDefinitions = new Dictionary<string, ChannelDefinition>()
                        {
                            {
                                "foo",
                                new TemplateDefinition()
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
                        Channels = ["string"],
                        ContentFormat = "content_format",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Definition = new TemplateDefinition()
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
                            ChannelDefinitions = new Dictionary<string, PendingChannelDefinition>()
                            {
                                {
                                    "foo",
                                    new TemplateDefinition()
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
                            Definition = new TemplateDefinition()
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
            },
            Error = new()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
                DocUrl = "doc_url",
                Message = "message",
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = true,
        };

        TemplatesList expectedData = new()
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
                    ChannelDefinitions = new Dictionary<string, ChannelDefinition>()
                    {
                        {
                            "foo",
                            new TemplateDefinition()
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
                    Definition = new TemplateDefinition()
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
                        ChannelDefinitions = new Dictionary<string, PendingChannelDefinition>()
                        {
                            {
                                "foo",
                                new TemplateDefinition()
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
                        Definition = new TemplateDefinition()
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
        ErrorDetail expectedError = new()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
            DocUrl = "doc_url",
            Message = "message",
        };
        ApiMeta expectedMeta = new()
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
        var model = new ApiResponseOfTemplatesList
        {
            Data = new()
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
                        ChannelDefinitions = new Dictionary<string, ChannelDefinition>()
                        {
                            {
                                "foo",
                                new TemplateDefinition()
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
                        Channels = ["string"],
                        ContentFormat = "content_format",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Definition = new TemplateDefinition()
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
                            ChannelDefinitions = new Dictionary<string, PendingChannelDefinition>()
                            {
                                {
                                    "foo",
                                    new TemplateDefinition()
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
                            Definition = new TemplateDefinition()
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
            },
            Error = new()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
                DocUrl = "doc_url",
                Message = "message",
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfTemplatesList>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ApiResponseOfTemplatesList
        {
            Data = new()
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
                        ChannelDefinitions = new Dictionary<string, ChannelDefinition>()
                        {
                            {
                                "foo",
                                new TemplateDefinition()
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
                        Channels = ["string"],
                        ContentFormat = "content_format",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Definition = new TemplateDefinition()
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
                            ChannelDefinitions = new Dictionary<string, PendingChannelDefinition>()
                            {
                                {
                                    "foo",
                                    new TemplateDefinition()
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
                            Definition = new TemplateDefinition()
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
            },
            Error = new()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
                DocUrl = "doc_url",
                Message = "message",
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfTemplatesList>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        TemplatesList expectedData = new()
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
                    ChannelDefinitions = new Dictionary<string, ChannelDefinition>()
                    {
                        {
                            "foo",
                            new TemplateDefinition()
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
                    Definition = new TemplateDefinition()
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
                        ChannelDefinitions = new Dictionary<string, PendingChannelDefinition>()
                        {
                            {
                                "foo",
                                new TemplateDefinition()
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
                        Definition = new TemplateDefinition()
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
        ErrorDetail expectedError = new()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
            DocUrl = "doc_url",
            Message = "message",
        };
        ApiMeta expectedMeta = new()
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
        var model = new ApiResponseOfTemplatesList
        {
            Data = new()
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
                        ChannelDefinitions = new Dictionary<string, ChannelDefinition>()
                        {
                            {
                                "foo",
                                new TemplateDefinition()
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
                        Channels = ["string"],
                        ContentFormat = "content_format",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Definition = new TemplateDefinition()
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
                            ChannelDefinitions = new Dictionary<string, PendingChannelDefinition>()
                            {
                                {
                                    "foo",
                                    new TemplateDefinition()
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
                            Definition = new TemplateDefinition()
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
            },
            Error = new()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
                DocUrl = "doc_url",
                Message = "message",
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ApiResponseOfTemplatesList
        {
            Data = new()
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
                        ChannelDefinitions = new Dictionary<string, ChannelDefinition>()
                        {
                            {
                                "foo",
                                new TemplateDefinition()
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
                        Channels = ["string"],
                        ContentFormat = "content_format",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Definition = new TemplateDefinition()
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
                            ChannelDefinitions = new Dictionary<string, PendingChannelDefinition>()
                            {
                                {
                                    "foo",
                                    new TemplateDefinition()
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
                            Definition = new TemplateDefinition()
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
            },
            Error = new()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        Assert.Null(model.Meta);
        Assert.False(model.RawData.ContainsKey("meta"));
        Assert.Null(model.Success);
        Assert.False(model.RawData.ContainsKey("success"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new ApiResponseOfTemplatesList
        {
            Data = new()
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
                        ChannelDefinitions = new Dictionary<string, ChannelDefinition>()
                        {
                            {
                                "foo",
                                new TemplateDefinition()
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
                        Channels = ["string"],
                        ContentFormat = "content_format",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Definition = new TemplateDefinition()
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
                            ChannelDefinitions = new Dictionary<string, PendingChannelDefinition>()
                            {
                                {
                                    "foo",
                                    new TemplateDefinition()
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
                            Definition = new TemplateDefinition()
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
            },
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
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new ApiResponseOfTemplatesList
        {
            Data = new()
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
                        ChannelDefinitions = new Dictionary<string, ChannelDefinition>()
                        {
                            {
                                "foo",
                                new TemplateDefinition()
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
                        Channels = ["string"],
                        ContentFormat = "content_format",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Definition = new TemplateDefinition()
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
                            ChannelDefinitions = new Dictionary<string, PendingChannelDefinition>()
                            {
                                {
                                    "foo",
                                    new TemplateDefinition()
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
                            Definition = new TemplateDefinition()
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
            },
            Error = new()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
                DocUrl = "doc_url",
                Message = "message",
            },

            // Null should be interpreted as omitted for these properties
            Meta = null,
            Success = null,
        };

        Assert.Null(model.Meta);
        Assert.False(model.RawData.ContainsKey("meta"));
        Assert.Null(model.Success);
        Assert.False(model.RawData.ContainsKey("success"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ApiResponseOfTemplatesList
        {
            Data = new()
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
                        ChannelDefinitions = new Dictionary<string, ChannelDefinition>()
                        {
                            {
                                "foo",
                                new TemplateDefinition()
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
                        Channels = ["string"],
                        ContentFormat = "content_format",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Definition = new TemplateDefinition()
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
                            ChannelDefinitions = new Dictionary<string, PendingChannelDefinition>()
                            {
                                {
                                    "foo",
                                    new TemplateDefinition()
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
                            Definition = new TemplateDefinition()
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
            },
            Error = new()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
                DocUrl = "doc_url",
                Message = "message",
            },

            // Null should be interpreted as omitted for these properties
            Meta = null,
            Success = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ApiResponseOfTemplatesList
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = true,
        };

        Assert.Null(model.Data);
        Assert.False(model.RawData.ContainsKey("data"));
        Assert.Null(model.Error);
        Assert.False(model.RawData.ContainsKey("error"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ApiResponseOfTemplatesList
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ApiResponseOfTemplatesList
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = true,

            Data = null,
            Error = null,
        };

        Assert.Null(model.Data);
        Assert.True(model.RawData.ContainsKey("data"));
        Assert.Null(model.Error);
        Assert.True(model.RawData.ContainsKey("error"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ApiResponseOfTemplatesList
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = true,

            Data = null,
            Error = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ApiResponseOfTemplatesList
        {
            Data = new()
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
                        ChannelDefinitions = new Dictionary<string, ChannelDefinition>()
                        {
                            {
                                "foo",
                                new TemplateDefinition()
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
                        Channels = ["string"],
                        ContentFormat = "content_format",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Definition = new TemplateDefinition()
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
                            ChannelDefinitions = new Dictionary<string, PendingChannelDefinition>()
                            {
                                {
                                    "foo",
                                    new TemplateDefinition()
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
                            Definition = new TemplateDefinition()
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
            },
            Error = new()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>() { { "foo", ["string"] } },
                DocUrl = "doc_url",
                Message = "message",
            },
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },
            Success = true,
        };

        ApiResponseOfTemplatesList copied = new(model);

        Assert.Equal(model, copied);
    }
}
