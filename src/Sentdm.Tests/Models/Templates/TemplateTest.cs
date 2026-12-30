using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Template
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyKeywords = ["string"],
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            Channels = ["string"],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedByAgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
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
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
            Versions =
            [
                new()
                {
                    ChannelDefinitions = new Dictionary<string, AnyTemplateDefinition>()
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
                    Channels =
                    [
                        new()
                        {
                            Channel = "channel",
                            Live = true,
                            Reason = "reason",
                            Reviewer = "reviewer",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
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
                    Status = "status",
                    SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Version = 0,
                },
            ],
        };

        string expectedCustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedAutoReplyAction = "auto_reply_action";
        string expectedAutoReplyChannel = "auto_reply_channel";
        List<string> expectedAutoReplyKeywords = ["string"];
        string expectedAutoReplyNumberType = "auto_reply_number_type";
        string expectedAutoReplySender = "auto_reply_sender";
        string expectedCategory = "category";
        List<string> expectedChannels = ["string"];
        string expectedContentFormat = "content_format";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCreatedByAgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        AnyTemplateDefinition expectedDefinition = new TemplateDefinition()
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
        List<TemplateVersion> expectedVersions =
        [
            new()
            {
                ChannelDefinitions = new Dictionary<string, AnyTemplateDefinition>()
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
                Channels =
                [
                    new()
                    {
                        Channel = "channel",
                        Live = true,
                        Reason = "reason",
                        Reviewer = "reviewer",
                        Status = "status",
                        UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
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
                Status = "status",
                SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = 0,
            },
        ];

        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAutoReplyAction, model.AutoReplyAction);
        Assert.Equal(expectedAutoReplyChannel, model.AutoReplyChannel);
        Assert.NotNull(model.AutoReplyKeywords);
        Assert.Equal(expectedAutoReplyKeywords.Count, model.AutoReplyKeywords.Count);
        for (int i = 0; i < expectedAutoReplyKeywords.Count; i++)
        {
            Assert.Equal(expectedAutoReplyKeywords[i], model.AutoReplyKeywords[i]);
        }
        Assert.Equal(expectedAutoReplyNumberType, model.AutoReplyNumberType);
        Assert.Equal(expectedAutoReplySender, model.AutoReplySender);
        Assert.Equal(expectedCategory, model.Category);
        Assert.NotNull(model.Channels);
        Assert.Equal(expectedChannels.Count, model.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], model.Channels[i]);
        }
        Assert.Equal(expectedContentFormat, model.ContentFormat);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreatedByAgentID, model.CreatedByAgentID);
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
        Assert.NotNull(model.Versions);
        Assert.Equal(expectedVersions.Count, model.Versions.Count);
        for (int i = 0; i < expectedVersions.Count; i++)
        {
            Assert.Equal(expectedVersions[i], model.Versions[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Template
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyKeywords = ["string"],
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            Channels = ["string"],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedByAgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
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
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
            Versions =
            [
                new()
                {
                    ChannelDefinitions = new Dictionary<string, AnyTemplateDefinition>()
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
                    Channels =
                    [
                        new()
                        {
                            Channel = "channel",
                            Live = true,
                            Reason = "reason",
                            Reviewer = "reviewer",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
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
                    Status = "status",
                    SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Version = 0,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Template>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Template
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyKeywords = ["string"],
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            Channels = ["string"],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedByAgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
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
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
            Versions =
            [
                new()
                {
                    ChannelDefinitions = new Dictionary<string, AnyTemplateDefinition>()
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
                    Channels =
                    [
                        new()
                        {
                            Channel = "channel",
                            Live = true,
                            Reason = "reason",
                            Reviewer = "reviewer",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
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
                    Status = "status",
                    SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Version = 0,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Template>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedAutoReplyAction = "auto_reply_action";
        string expectedAutoReplyChannel = "auto_reply_channel";
        List<string> expectedAutoReplyKeywords = ["string"];
        string expectedAutoReplyNumberType = "auto_reply_number_type";
        string expectedAutoReplySender = "auto_reply_sender";
        string expectedCategory = "category";
        List<string> expectedChannels = ["string"];
        string expectedContentFormat = "content_format";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCreatedByAgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        AnyTemplateDefinition expectedDefinition = new TemplateDefinition()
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
        List<TemplateVersion> expectedVersions =
        [
            new()
            {
                ChannelDefinitions = new Dictionary<string, AnyTemplateDefinition>()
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
                Channels =
                [
                    new()
                    {
                        Channel = "channel",
                        Live = true,
                        Reason = "reason",
                        Reviewer = "reviewer",
                        Status = "status",
                        UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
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
                Status = "status",
                SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = 0,
            },
        ];

        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAutoReplyAction, deserialized.AutoReplyAction);
        Assert.Equal(expectedAutoReplyChannel, deserialized.AutoReplyChannel);
        Assert.NotNull(deserialized.AutoReplyKeywords);
        Assert.Equal(expectedAutoReplyKeywords.Count, deserialized.AutoReplyKeywords.Count);
        for (int i = 0; i < expectedAutoReplyKeywords.Count; i++)
        {
            Assert.Equal(expectedAutoReplyKeywords[i], deserialized.AutoReplyKeywords[i]);
        }
        Assert.Equal(expectedAutoReplyNumberType, deserialized.AutoReplyNumberType);
        Assert.Equal(expectedAutoReplySender, deserialized.AutoReplySender);
        Assert.Equal(expectedCategory, deserialized.Category);
        Assert.NotNull(deserialized.Channels);
        Assert.Equal(expectedChannels.Count, deserialized.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], deserialized.Channels[i]);
        }
        Assert.Equal(expectedContentFormat, deserialized.ContentFormat);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreatedByAgentID, deserialized.CreatedByAgentID);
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
        Assert.NotNull(deserialized.Versions);
        Assert.Equal(expectedVersions.Count, deserialized.Versions.Count);
        for (int i = 0; i < expectedVersions.Count; i++)
        {
            Assert.Equal(expectedVersions[i], deserialized.Versions[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Template
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyKeywords = ["string"],
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            Channels = ["string"],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedByAgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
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
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
            Versions =
            [
                new()
                {
                    ChannelDefinitions = new Dictionary<string, AnyTemplateDefinition>()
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
                    Channels =
                    [
                        new()
                        {
                            Channel = "channel",
                            Live = true,
                            Reason = "reason",
                            Reviewer = "reviewer",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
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
                    Status = "status",
                    SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Version = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Template
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyKeywords = ["string"],
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Channels = ["string"],
            CreatedByAgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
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
            Slug = "slug",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Category);
        Assert.False(model.RawData.ContainsKey("category"));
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
        Assert.Null(model.Versions);
        Assert.False(model.RawData.ContainsKey("versions"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Template
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyKeywords = ["string"],
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Channels = ["string"],
            CreatedByAgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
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
            Slug = "slug",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Template
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyKeywords = ["string"],
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Channels = ["string"],
            CreatedByAgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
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
            Slug = "slug",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],

            // Null should be interpreted as omitted for these properties
            ID = null,
            Category = null,
            ContentFormat = null,
            CreatedAt = null,
            IsPublished = null,
            Language = null,
            Name = null,
            Status = null,
            Versions = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Category);
        Assert.False(model.RawData.ContainsKey("category"));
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
        Assert.Null(model.Versions);
        Assert.False(model.RawData.ContainsKey("versions"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Template
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyKeywords = ["string"],
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Channels = ["string"],
            CreatedByAgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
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
            Slug = "slug",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],

            // Null should be interpreted as omitted for these properties
            ID = null,
            Category = null,
            ContentFormat = null,
            CreatedAt = null,
            IsPublished = null,
            Language = null,
            Name = null,
            Status = null,
            Versions = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Template
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Category = "category",
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPublished = true,
            Language = "language",
            Name = "name",
            Status = "status",
            Versions =
            [
                new()
                {
                    ChannelDefinitions = new Dictionary<string, AnyTemplateDefinition>()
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
                    Channels =
                    [
                        new()
                        {
                            Channel = "channel",
                            Live = true,
                            Reason = "reason",
                            Reviewer = "reviewer",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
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
                    Status = "status",
                    SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Version = 0,
                },
            ],
        };

        Assert.Null(model.AutoReplyAction);
        Assert.False(model.RawData.ContainsKey("auto_reply_action"));
        Assert.Null(model.AutoReplyChannel);
        Assert.False(model.RawData.ContainsKey("auto_reply_channel"));
        Assert.Null(model.AutoReplyKeywords);
        Assert.False(model.RawData.ContainsKey("auto_reply_keywords"));
        Assert.Null(model.AutoReplyNumberType);
        Assert.False(model.RawData.ContainsKey("auto_reply_number_type"));
        Assert.Null(model.AutoReplySender);
        Assert.False(model.RawData.ContainsKey("auto_reply_sender"));
        Assert.Null(model.Channels);
        Assert.False(model.RawData.ContainsKey("channels"));
        Assert.Null(model.CreatedByAgentID);
        Assert.False(model.RawData.ContainsKey("created_by_agent_id"));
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
        var model = new Template
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Category = "category",
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPublished = true,
            Language = "language",
            Name = "name",
            Status = "status",
            Versions =
            [
                new()
                {
                    ChannelDefinitions = new Dictionary<string, AnyTemplateDefinition>()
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
                    Channels =
                    [
                        new()
                        {
                            Channel = "channel",
                            Live = true,
                            Reason = "reason",
                            Reviewer = "reviewer",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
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
                    Status = "status",
                    SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Version = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Template
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Category = "category",
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPublished = true,
            Language = "language",
            Name = "name",
            Status = "status",
            Versions =
            [
                new()
                {
                    ChannelDefinitions = new Dictionary<string, AnyTemplateDefinition>()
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
                    Channels =
                    [
                        new()
                        {
                            Channel = "channel",
                            Live = true,
                            Reason = "reason",
                            Reviewer = "reviewer",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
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
                    Status = "status",
                    SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Version = 0,
                },
            ],

            AutoReplyAction = null,
            AutoReplyChannel = null,
            AutoReplyKeywords = null,
            AutoReplyNumberType = null,
            AutoReplySender = null,
            Channels = null,
            CreatedByAgentID = null,
            Definition = null,
            Slug = null,
            UpdatedAt = null,
            Variables = null,
        };

        Assert.Null(model.AutoReplyAction);
        Assert.True(model.RawData.ContainsKey("auto_reply_action"));
        Assert.Null(model.AutoReplyChannel);
        Assert.True(model.RawData.ContainsKey("auto_reply_channel"));
        Assert.Null(model.AutoReplyKeywords);
        Assert.True(model.RawData.ContainsKey("auto_reply_keywords"));
        Assert.Null(model.AutoReplyNumberType);
        Assert.True(model.RawData.ContainsKey("auto_reply_number_type"));
        Assert.Null(model.AutoReplySender);
        Assert.True(model.RawData.ContainsKey("auto_reply_sender"));
        Assert.Null(model.Channels);
        Assert.True(model.RawData.ContainsKey("channels"));
        Assert.Null(model.CreatedByAgentID);
        Assert.True(model.RawData.ContainsKey("created_by_agent_id"));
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
        var model = new Template
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Category = "category",
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPublished = true,
            Language = "language",
            Name = "name",
            Status = "status",
            Versions =
            [
                new()
                {
                    ChannelDefinitions = new Dictionary<string, AnyTemplateDefinition>()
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
                    Channels =
                    [
                        new()
                        {
                            Channel = "channel",
                            Live = true,
                            Reason = "reason",
                            Reviewer = "reviewer",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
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
                    Status = "status",
                    SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Version = 0,
                },
            ],

            AutoReplyAction = null,
            AutoReplyChannel = null,
            AutoReplyKeywords = null,
            AutoReplyNumberType = null,
            AutoReplySender = null,
            Channels = null,
            CreatedByAgentID = null,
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
        var model = new Template
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyKeywords = ["string"],
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            Channels = ["string"],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedByAgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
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
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables = ["string"],
            Versions =
            [
                new()
                {
                    ChannelDefinitions = new Dictionary<string, AnyTemplateDefinition>()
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
                    Channels =
                    [
                        new()
                        {
                            Channel = "channel",
                            Live = true,
                            Reason = "reason",
                            Reviewer = "reviewer",
                            Status = "status",
                            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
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
                    Status = "status",
                    SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Version = 0,
                },
            ],
        };

        Template copied = new(model);

        Assert.Equal(model, copied);
    }
}
