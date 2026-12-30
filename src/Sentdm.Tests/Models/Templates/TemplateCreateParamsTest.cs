using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new TemplateCreateParams
        {
            AutoCreateForSp = false,
            AutoReplyAction = null,
            AutoReplyChannel = null,
            AutoReplyKeywords = ["string"],
            AutoReplyNumberType = null,
            AutoReplySender = null,
            Category = "MARKETING",
            ChannelDefinitions = new Dictionary<string, JsonElement?>()
            {
                { "foo", JsonSerializer.Deserialize<JsonElement>("{}") },
            },
            CreationSource = null,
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
                        Template =
                            "Hello {{0:variable}}! Welcome to {{1:variable}}. We are glad to have you on board.",
                        Type = "text",
                        Variables =
                        [
                            new()
                            {
                                Name = "name",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "John",
                                    Url = "x",
                                    VariableType = "text",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "variable",
                                ID = 0,
                            },
                            new()
                            {
                                Name = "company",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "SentDM",
                                    Url = "x",
                                    VariableType = "text",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "variable",
                                ID = 1,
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
                DefinitionVersion = "1.0",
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
            Language = "en_US",
            Name = "Welcome Message",
            Sandbox = false,
            SubmitForReview = false,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        bool expectedAutoCreateForSp = false;
        List<string> expectedAutoReplyKeywords = ["string"];
        string expectedCategory = "MARKETING";
        Dictionary<string, JsonElement?> expectedChannelDefinitions = new()
        {
            { "foo", JsonSerializer.Deserialize<JsonElement>("{}") },
        };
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
                    Template =
                        "Hello {{0:variable}}! Welcome to {{1:variable}}. We are glad to have you on board.",
                    Type = "text",
                    Variables =
                    [
                        new()
                        {
                            Name = "name",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "John",
                                Url = "x",
                                VariableType = "text",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "variable",
                            ID = 0,
                        },
                        new()
                        {
                            Name = "company",
                            Props = new()
                            {
                                MediaType = "x",
                                Sample = "SentDM",
                                Url = "x",
                                VariableType = "text",
                                Alt = "alt",
                                Regex = "regex",
                                ShortUrl = "shortUrl",
                            },
                            Type = "variable",
                            ID = 1,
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
            DefinitionVersion = "1.0",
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
        string expectedLanguage = "en_US";
        string expectedName = "Welcome Message";
        bool expectedSandbox = false;
        bool expectedSubmitForReview = false;
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedAutoCreateForSp, parameters.AutoCreateForSp);
        Assert.Null(parameters.AutoReplyAction);
        Assert.Null(parameters.AutoReplyChannel);
        Assert.NotNull(parameters.AutoReplyKeywords);
        Assert.Equal(expectedAutoReplyKeywords.Count, parameters.AutoReplyKeywords.Count);
        for (int i = 0; i < expectedAutoReplyKeywords.Count; i++)
        {
            Assert.Equal(expectedAutoReplyKeywords[i], parameters.AutoReplyKeywords[i]);
        }
        Assert.Null(parameters.AutoReplyNumberType);
        Assert.Null(parameters.AutoReplySender);
        Assert.Equal(expectedCategory, parameters.Category);
        Assert.NotNull(parameters.ChannelDefinitions);
        Assert.Equal(expectedChannelDefinitions.Count, parameters.ChannelDefinitions.Count);
        foreach (var item in expectedChannelDefinitions)
        {
            Assert.True(parameters.ChannelDefinitions.TryGetValue(item.Key, out var value));

            Assert.True(
                (value == null && parameters.ChannelDefinitions[item.Key] == null)
                    || (
                        value != null
                        && parameters.ChannelDefinitions[item.Key] != null
                        && JsonElement.DeepEquals(
                            value!.Value,
                            parameters.ChannelDefinitions[item.Key]!.Value
                        )
                    )
            );
        }
        Assert.Null(parameters.CreationSource);
        Assert.Equal(expectedDefinition, parameters.Definition);
        Assert.Equal(expectedLanguage, parameters.Language);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedSandbox, parameters.Sandbox);
        Assert.Equal(expectedSubmitForReview, parameters.SubmitForReview);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new TemplateCreateParams
        {
            AutoReplyAction = null,
            AutoReplyChannel = null,
            AutoReplyKeywords = ["string"],
            AutoReplyNumberType = null,
            AutoReplySender = null,
            Category = "MARKETING",
            ChannelDefinitions = new Dictionary<string, JsonElement?>()
            {
                { "foo", JsonSerializer.Deserialize<JsonElement>("{}") },
            },
            CreationSource = null,
            Language = "en_US",
            Name = "Welcome Message",
        };

        Assert.Null(parameters.AutoCreateForSp);
        Assert.False(parameters.RawBodyData.ContainsKey("auto_create_for_sp"));
        Assert.Null(parameters.Definition);
        Assert.False(parameters.RawBodyData.ContainsKey("definition"));
        Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));
        Assert.Null(parameters.SubmitForReview);
        Assert.False(parameters.RawBodyData.ContainsKey("submit_for_review"));
        Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));
        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new TemplateCreateParams
        {
            AutoReplyAction = null,
            AutoReplyChannel = null,
            AutoReplyKeywords = ["string"],
            AutoReplyNumberType = null,
            AutoReplySender = null,
            Category = "MARKETING",
            ChannelDefinitions = new Dictionary<string, JsonElement?>()
            {
                { "foo", JsonSerializer.Deserialize<JsonElement>("{}") },
            },
            CreationSource = null,
            Language = "en_US",
            Name = "Welcome Message",

            // Null should be interpreted as omitted for these properties
            AutoCreateForSp = null,
            Definition = null,
            Sandbox = null,
            SubmitForReview = null,
            IdempotencyKey = null,
            XProfileID = null,
        };

        Assert.Null(parameters.AutoCreateForSp);
        Assert.False(parameters.RawBodyData.ContainsKey("auto_create_for_sp"));
        Assert.Null(parameters.Definition);
        Assert.False(parameters.RawBodyData.ContainsKey("definition"));
        Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));
        Assert.Null(parameters.SubmitForReview);
        Assert.False(parameters.RawBodyData.ContainsKey("submit_for_review"));
        Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));
        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new TemplateCreateParams
        {
            AutoCreateForSp = false,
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
                        Template =
                            "Hello {{0:variable}}! Welcome to {{1:variable}}. We are glad to have you on board.",
                        Type = "text",
                        Variables =
                        [
                            new()
                            {
                                Name = "name",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "John",
                                    Url = "x",
                                    VariableType = "text",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "variable",
                                ID = 0,
                            },
                            new()
                            {
                                Name = "company",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "SentDM",
                                    Url = "x",
                                    VariableType = "text",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "variable",
                                ID = 1,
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
                DefinitionVersion = "1.0",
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
            Sandbox = false,
            SubmitForReview = false,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.AutoReplyAction);
        Assert.False(parameters.RawBodyData.ContainsKey("auto_reply_action"));
        Assert.Null(parameters.AutoReplyChannel);
        Assert.False(parameters.RawBodyData.ContainsKey("auto_reply_channel"));
        Assert.Null(parameters.AutoReplyKeywords);
        Assert.False(parameters.RawBodyData.ContainsKey("auto_reply_keywords"));
        Assert.Null(parameters.AutoReplyNumberType);
        Assert.False(parameters.RawBodyData.ContainsKey("auto_reply_number_type"));
        Assert.Null(parameters.AutoReplySender);
        Assert.False(parameters.RawBodyData.ContainsKey("auto_reply_sender"));
        Assert.Null(parameters.Category);
        Assert.False(parameters.RawBodyData.ContainsKey("category"));
        Assert.Null(parameters.ChannelDefinitions);
        Assert.False(parameters.RawBodyData.ContainsKey("channel_definitions"));
        Assert.Null(parameters.CreationSource);
        Assert.False(parameters.RawBodyData.ContainsKey("creation_source"));
        Assert.Null(parameters.Language);
        Assert.False(parameters.RawBodyData.ContainsKey("language"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new TemplateCreateParams
        {
            AutoCreateForSp = false,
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
                        Template =
                            "Hello {{0:variable}}! Welcome to {{1:variable}}. We are glad to have you on board.",
                        Type = "text",
                        Variables =
                        [
                            new()
                            {
                                Name = "name",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "John",
                                    Url = "x",
                                    VariableType = "text",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "variable",
                                ID = 0,
                            },
                            new()
                            {
                                Name = "company",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "SentDM",
                                    Url = "x",
                                    VariableType = "text",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "variable",
                                ID = 1,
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
                DefinitionVersion = "1.0",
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
            Sandbox = false,
            SubmitForReview = false,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            AutoReplyAction = null,
            AutoReplyChannel = null,
            AutoReplyKeywords = null,
            AutoReplyNumberType = null,
            AutoReplySender = null,
            Category = null,
            ChannelDefinitions = null,
            CreationSource = null,
            Language = null,
            Name = null,
        };

        Assert.Null(parameters.AutoReplyAction);
        Assert.True(parameters.RawBodyData.ContainsKey("auto_reply_action"));
        Assert.Null(parameters.AutoReplyChannel);
        Assert.True(parameters.RawBodyData.ContainsKey("auto_reply_channel"));
        Assert.Null(parameters.AutoReplyKeywords);
        Assert.True(parameters.RawBodyData.ContainsKey("auto_reply_keywords"));
        Assert.Null(parameters.AutoReplyNumberType);
        Assert.True(parameters.RawBodyData.ContainsKey("auto_reply_number_type"));
        Assert.Null(parameters.AutoReplySender);
        Assert.True(parameters.RawBodyData.ContainsKey("auto_reply_sender"));
        Assert.Null(parameters.Category);
        Assert.True(parameters.RawBodyData.ContainsKey("category"));
        Assert.Null(parameters.ChannelDefinitions);
        Assert.True(parameters.RawBodyData.ContainsKey("channel_definitions"));
        Assert.Null(parameters.CreationSource);
        Assert.True(parameters.RawBodyData.ContainsKey("creation_source"));
        Assert.Null(parameters.Language);
        Assert.True(parameters.RawBodyData.ContainsKey("language"));
        Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));
    }

    [Fact]
    public void Url_Works()
    {
        TemplateCreateParams parameters = new();

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/templates"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        TemplateCreateParams parameters = new()
        {
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "My API Key" });

        Assert.Equal(["req_abc123_retry1"], requestMessage.Headers.GetValues("Idempotency-Key"));
        Assert.Equal(
            ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
            requestMessage.Headers.GetValues("x-profile-id")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new TemplateCreateParams
        {
            AutoCreateForSp = false,
            AutoReplyAction = null,
            AutoReplyChannel = null,
            AutoReplyKeywords = ["string"],
            AutoReplyNumberType = null,
            AutoReplySender = null,
            Category = "MARKETING",
            ChannelDefinitions = new Dictionary<string, JsonElement?>()
            {
                { "foo", JsonSerializer.Deserialize<JsonElement>("{}") },
            },
            CreationSource = null,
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
                        Template =
                            "Hello {{0:variable}}! Welcome to {{1:variable}}. We are glad to have you on board.",
                        Type = "text",
                        Variables =
                        [
                            new()
                            {
                                Name = "name",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "John",
                                    Url = "x",
                                    VariableType = "text",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "variable",
                                ID = 0,
                            },
                            new()
                            {
                                Name = "company",
                                Props = new()
                                {
                                    MediaType = "x",
                                    Sample = "SentDM",
                                    Url = "x",
                                    VariableType = "text",
                                    Alt = "alt",
                                    Regex = "regex",
                                    ShortUrl = "shortUrl",
                                },
                                Type = "variable",
                                ID = 1,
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
                DefinitionVersion = "1.0",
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
            Language = "en_US",
            Name = "Welcome Message",
            Sandbox = false,
            SubmitForReview = false,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        TemplateCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
