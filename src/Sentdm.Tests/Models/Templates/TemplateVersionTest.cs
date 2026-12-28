using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Templates = Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateVersionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateVersion
        {
            ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
            {
                {
                    "foo",
                    new Templates::TemplateTemplateDefinition()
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
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Definition = new Templates::TemplateTemplateDefinition()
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
        };

        Dictionary<string, Templates::ChannelDefinition> expectedChannelDefinitions = new()
        {
            {
                "foo",
                new Templates::TemplateTemplateDefinition()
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
        };
        List<Templates::TemplateVersionChannel> expectedChannels =
        [
            new()
            {
                Channel = "channel",
                Live = true,
                Reason = "reason",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        ];
        Templates::TemplateVersionDefinition expectedDefinition =
            new Templates::TemplateTemplateDefinition()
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
        string expectedStatus = "status";
        DateTimeOffset expectedSubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        int expectedVersion = 0;

        Assert.NotNull(model.ChannelDefinitions);
        Assert.Equal(expectedChannelDefinitions.Count, model.ChannelDefinitions.Count);
        foreach (var item in expectedChannelDefinitions)
        {
            Assert.True(model.ChannelDefinitions.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.ChannelDefinitions[item.Key]);
        }
        Assert.NotNull(model.Channels);
        Assert.Equal(expectedChannels.Count, model.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], model.Channels[i]);
        }
        Assert.Equal(expectedDefinition, model.Definition);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSubmittedAt, model.SubmittedAt);
        Assert.Equal(expectedVersion, model.Version);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplateVersion
        {
            ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
            {
                {
                    "foo",
                    new Templates::TemplateTemplateDefinition()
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
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Definition = new Templates::TemplateTemplateDefinition()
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::TemplateVersion>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateVersion
        {
            ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
            {
                {
                    "foo",
                    new Templates::TemplateTemplateDefinition()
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
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Definition = new Templates::TemplateTemplateDefinition()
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::TemplateVersion>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Dictionary<string, Templates::ChannelDefinition> expectedChannelDefinitions = new()
        {
            {
                "foo",
                new Templates::TemplateTemplateDefinition()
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
        };
        List<Templates::TemplateVersionChannel> expectedChannels =
        [
            new()
            {
                Channel = "channel",
                Live = true,
                Reason = "reason",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        ];
        Templates::TemplateVersionDefinition expectedDefinition =
            new Templates::TemplateTemplateDefinition()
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
        string expectedStatus = "status";
        DateTimeOffset expectedSubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        int expectedVersion = 0;

        Assert.NotNull(deserialized.ChannelDefinitions);
        Assert.Equal(expectedChannelDefinitions.Count, deserialized.ChannelDefinitions.Count);
        foreach (var item in expectedChannelDefinitions)
        {
            Assert.True(deserialized.ChannelDefinitions.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.ChannelDefinitions[item.Key]);
        }
        Assert.NotNull(deserialized.Channels);
        Assert.Equal(expectedChannels.Count, deserialized.Channels.Count);
        for (int i = 0; i < expectedChannels.Count; i++)
        {
            Assert.Equal(expectedChannels[i], deserialized.Channels[i]);
        }
        Assert.Equal(expectedDefinition, deserialized.Definition);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSubmittedAt, deserialized.SubmittedAt);
        Assert.Equal(expectedVersion, deserialized.Version);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplateVersion
        {
            ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
            {
                {
                    "foo",
                    new Templates::TemplateTemplateDefinition()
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
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Definition = new Templates::TemplateTemplateDefinition()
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplateVersion
        {
            ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
            {
                {
                    "foo",
                    new Templates::TemplateTemplateDefinition()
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
            Definition = new Templates::TemplateTemplateDefinition()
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
            SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.Channels);
        Assert.False(model.RawData.ContainsKey("channels"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
        Assert.Null(model.Version);
        Assert.False(model.RawData.ContainsKey("version"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplateVersion
        {
            ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
            {
                {
                    "foo",
                    new Templates::TemplateTemplateDefinition()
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
            Definition = new Templates::TemplateTemplateDefinition()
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
            SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateVersion
        {
            ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
            {
                {
                    "foo",
                    new Templates::TemplateTemplateDefinition()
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
            Definition = new Templates::TemplateTemplateDefinition()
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
            SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            Channels = null,
            Status = null,
            Version = null,
        };

        Assert.Null(model.Channels);
        Assert.False(model.RawData.ContainsKey("channels"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
        Assert.Null(model.Version);
        Assert.False(model.RawData.ContainsKey("version"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplateVersion
        {
            ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
            {
                {
                    "foo",
                    new Templates::TemplateTemplateDefinition()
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
            Definition = new Templates::TemplateTemplateDefinition()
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
            SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            Channels = null,
            Status = null,
            Version = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplateVersion
        {
            Channels =
            [
                new()
                {
                    Channel = "channel",
                    Live = true,
                    Reason = "reason",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Status = "status",
            Version = 0,
        };

        Assert.Null(model.ChannelDefinitions);
        Assert.False(model.RawData.ContainsKey("channel_definitions"));
        Assert.Null(model.Definition);
        Assert.False(model.RawData.ContainsKey("definition"));
        Assert.Null(model.SubmittedAt);
        Assert.False(model.RawData.ContainsKey("submitted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplateVersion
        {
            Channels =
            [
                new()
                {
                    Channel = "channel",
                    Live = true,
                    Reason = "reason",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Status = "status",
            Version = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Templates::TemplateVersion
        {
            Channels =
            [
                new()
                {
                    Channel = "channel",
                    Live = true,
                    Reason = "reason",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Status = "status",
            Version = 0,

            ChannelDefinitions = null,
            Definition = null,
            SubmittedAt = null,
        };

        Assert.Null(model.ChannelDefinitions);
        Assert.True(model.RawData.ContainsKey("channel_definitions"));
        Assert.Null(model.Definition);
        Assert.True(model.RawData.ContainsKey("definition"));
        Assert.Null(model.SubmittedAt);
        Assert.True(model.RawData.ContainsKey("submitted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplateVersion
        {
            Channels =
            [
                new()
                {
                    Channel = "channel",
                    Live = true,
                    Reason = "reason",
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Status = "status",
            Version = 0,

            ChannelDefinitions = null,
            Definition = null,
            SubmittedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplateVersion
        {
            ChannelDefinitions = new Dictionary<string, Templates::ChannelDefinition>()
            {
                {
                    "foo",
                    new Templates::TemplateTemplateDefinition()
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
                    Status = "status",
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            Definition = new Templates::TemplateTemplateDefinition()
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
        };

        Templates::TemplateVersion copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ChannelDefinitionTest : TestBase
{
    [Fact]
    public void TemplateValidationWorks()
    {
        Templates::ChannelDefinition value = new Templates::TemplateTemplateDefinition()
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
    public void StlDocumentValidationWorks()
    {
        Templates::ChannelDefinition value = new Templates::StlDocument()
        {
            Body = "x",
            StlVersion = Templates::StlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::Method.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery = Templates::Delivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::Type.Reply,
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
                    Open = Templates::Open.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::Size.Full,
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
                        Type = Templates::CardButtonType.Reply,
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
                        Open = Templates::CardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size = Templates::CardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight = Templates::MediaHeight.Short,
                    Orientation = Templates::Orientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::MediaType.Image,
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
                                Type = Templates::CarouselCardButtonType.Reply,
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
                                Open = Templates::CarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size = Templates::CarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type = Templates::CarouselCardMediaType.Image,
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
                                Type = Templates::CarouselCardButtonType.Reply,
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
                                Open = Templates::CarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size = Templates::CarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type = Templates::CarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::Width.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::Format.Plain,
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
                    Type = Templates::StlDocumentMediaType.Image,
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
                Category = Templates::Category.Marketing,
                Name = "name",
                Variables = new Dictionary<string, Templates::VariablesItem>()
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
    public void TemplateSerializationRoundtripWorks()
    {
        Templates::ChannelDefinition value = new Templates::TemplateTemplateDefinition()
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
        var deserialized = JsonSerializer.Deserialize<Templates::ChannelDefinition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StlDocumentSerializationRoundtripWorks()
    {
        Templates::ChannelDefinition value = new Templates::StlDocument()
        {
            Body = "x",
            StlVersion = Templates::StlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::Method.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery = Templates::Delivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::Type.Reply,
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
                    Open = Templates::Open.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::Size.Full,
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
                        Type = Templates::CardButtonType.Reply,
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
                        Open = Templates::CardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size = Templates::CardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight = Templates::MediaHeight.Short,
                    Orientation = Templates::Orientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::MediaType.Image,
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
                                Type = Templates::CarouselCardButtonType.Reply,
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
                                Open = Templates::CarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size = Templates::CarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type = Templates::CarouselCardMediaType.Image,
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
                                Type = Templates::CarouselCardButtonType.Reply,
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
                                Open = Templates::CarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size = Templates::CarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type = Templates::CarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::Width.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::Format.Plain,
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
                    Type = Templates::StlDocumentMediaType.Image,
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
                Category = Templates::Category.Marketing,
                Name = "name",
                Variables = new Dictionary<string, Templates::VariablesItem>()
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
        var deserialized = JsonSerializer.Deserialize<Templates::ChannelDefinition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateVersionDefinitionTest : TestBase
{
    [Fact]
    public void TemplateValidationWorks()
    {
        Templates::TemplateVersionDefinition value = new Templates::TemplateTemplateDefinition()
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
    public void StlDocumentValidationWorks()
    {
        Templates::TemplateVersionDefinition value = new Templates::StlDocument()
        {
            Body = "x",
            StlVersion = Templates::StlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::Method.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery = Templates::Delivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::Type.Reply,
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
                    Open = Templates::Open.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::Size.Full,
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
                        Type = Templates::CardButtonType.Reply,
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
                        Open = Templates::CardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size = Templates::CardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight = Templates::MediaHeight.Short,
                    Orientation = Templates::Orientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::MediaType.Image,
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
                                Type = Templates::CarouselCardButtonType.Reply,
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
                                Open = Templates::CarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size = Templates::CarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type = Templates::CarouselCardMediaType.Image,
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
                                Type = Templates::CarouselCardButtonType.Reply,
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
                                Open = Templates::CarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size = Templates::CarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type = Templates::CarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::Width.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::Format.Plain,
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
                    Type = Templates::StlDocumentMediaType.Image,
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
                Category = Templates::Category.Marketing,
                Name = "name",
                Variables = new Dictionary<string, Templates::VariablesItem>()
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
    public void TemplateSerializationRoundtripWorks()
    {
        Templates::TemplateVersionDefinition value = new Templates::TemplateTemplateDefinition()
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
        var deserialized = JsonSerializer.Deserialize<Templates::TemplateVersionDefinition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StlDocumentSerializationRoundtripWorks()
    {
        Templates::TemplateVersionDefinition value = new Templates::StlDocument()
        {
            Body = "x",
            StlVersion = Templates::StlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::Method.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery = Templates::Delivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::Type.Reply,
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
                    Open = Templates::Open.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::Size.Full,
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
                        Type = Templates::CardButtonType.Reply,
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
                        Open = Templates::CardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size = Templates::CardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight = Templates::MediaHeight.Short,
                    Orientation = Templates::Orientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::MediaType.Image,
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
                                Type = Templates::CarouselCardButtonType.Reply,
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
                                Open = Templates::CarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size = Templates::CarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type = Templates::CarouselCardMediaType.Image,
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
                                Type = Templates::CarouselCardButtonType.Reply,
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
                                Open = Templates::CarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size = Templates::CarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type = Templates::CarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::Width.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::Format.Plain,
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
                    Type = Templates::StlDocumentMediaType.Image,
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
                Category = Templates::Category.Marketing,
                Name = "name",
                Variables = new Dictionary<string, Templates::VariablesItem>()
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
        var deserialized = JsonSerializer.Deserialize<Templates::TemplateVersionDefinition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
