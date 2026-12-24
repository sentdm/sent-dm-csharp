using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Templates = Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new Templates::TemplateCreateParams
        {
            AutoCreateForSp = false,
            Category = "MARKETING",
            ChannelDefinitions = new Dictionary<string, JsonElement?>()
            {
                { "foo", JsonSerializer.Deserialize<JsonElement>("{}") },
            },
            CreationSource = null,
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
        string expectedCategory = "MARKETING";
        Dictionary<string, JsonElement?> expectedChannelDefinitions = new()
        {
            { "foo", JsonSerializer.Deserialize<JsonElement>("{}") },
        };
        Templates::Definition expectedDefinition = new Templates::TemplateDefinition()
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
        var parameters = new Templates::TemplateCreateParams
        {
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
        var parameters = new Templates::TemplateCreateParams
        {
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
        var parameters = new Templates::TemplateCreateParams
        {
            AutoCreateForSp = false,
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
        var parameters = new Templates::TemplateCreateParams
        {
            AutoCreateForSp = false,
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

            Category = null,
            ChannelDefinitions = null,
            CreationSource = null,
            Language = null,
            Name = null,
        };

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
        Templates::TemplateCreateParams parameters = new();

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/templates"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        Templates::TemplateCreateParams parameters = new()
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
        var parameters = new Templates::TemplateCreateParams
        {
            AutoCreateForSp = false,
            Category = "MARKETING",
            ChannelDefinitions = new Dictionary<string, JsonElement?>()
            {
                { "foo", JsonSerializer.Deserialize<JsonElement>("{}") },
            },
            CreationSource = null,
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

        Templates::TemplateCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class DefinitionTest : TestBase
{
    [Fact]
    public void TemplateValidationWorks()
    {
        Templates::Definition value = new Templates::TemplateDefinition()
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
        Templates::Definition value = new Templates::StlMessage()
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
                    Type = Templates::StlMessageMediaType.Image,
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
        Templates::Definition value = new Templates::TemplateDefinition()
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
        var deserialized = JsonSerializer.Deserialize<Templates::Definition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StlMessageSerializationRoundtripWorks()
    {
        Templates::Definition value = new Templates::StlMessage()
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
                    Type = Templates::StlMessageMediaType.Image,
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
        var deserialized = JsonSerializer.Deserialize<Templates::Definition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class StlMessageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::StlMessage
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
                    Type = Templates::StlMessageMediaType.Image,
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

        string expectedBody = "x";
        ApiEnum<string, Templates::StlVersion> expectedStlVersion = Templates::StlVersion.V1_0;
        Templates::Auth expectedAuth = new()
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
        };
        List<Templates::Button> expectedButtons =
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
        ];
        Templates::Card expectedCard = new()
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
        };
        Templates::Carousel expectedCarousel = new()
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
        };
        Templates::Contact expectedContact = new() { Name = "name", Phone = "phone" };
        string expectedFooter = "footer";
        ApiEnum<string, Templates::Format> expectedFormat = Templates::Format.Plain;
        string expectedHeader = "header";
        Templates::Link expectedLink = new("https://example.com");
        Templates::List expectedList = new(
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
        Templates::StlMessageLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        List<Templates::StlMessageMedia> expectedMedia =
        [
            new()
            {
                Type = Templates::StlMessageMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
        ];
        Templates::Offer expectedOffer = new()
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };
        string expectedSubject = "x";
        Templates::Template expectedTemplate = new()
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
        var model = new Templates::StlMessage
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
                    Type = Templates::StlMessageMediaType.Image,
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::StlMessage>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::StlMessage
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
                    Type = Templates::StlMessageMediaType.Image,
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::StlMessage>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBody = "x";
        ApiEnum<string, Templates::StlVersion> expectedStlVersion = Templates::StlVersion.V1_0;
        Templates::Auth expectedAuth = new()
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
        };
        List<Templates::Button> expectedButtons =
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
        ];
        Templates::Card expectedCard = new()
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
        };
        Templates::Carousel expectedCarousel = new()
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
        };
        Templates::Contact expectedContact = new() { Name = "name", Phone = "phone" };
        string expectedFooter = "footer";
        ApiEnum<string, Templates::Format> expectedFormat = Templates::Format.Plain;
        string expectedHeader = "header";
        Templates::Link expectedLink = new("https://example.com");
        Templates::List expectedList = new(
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
        Templates::StlMessageLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        List<Templates::StlMessageMedia> expectedMedia =
        [
            new()
            {
                Type = Templates::StlMessageMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
        ];
        Templates::Offer expectedOffer = new()
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };
        string expectedSubject = "x";
        Templates::Template expectedTemplate = new()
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
        var model = new Templates::StlMessage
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
                    Type = Templates::StlMessageMediaType.Image,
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

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::StlMessage
        {
            Body = "x",
            StlVersion = Templates::StlVersion.V1_0,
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
        var model = new Templates::StlMessage
        {
            Body = "x",
            StlVersion = Templates::StlVersion.V1_0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::StlMessage
        {
            Body = "x",
            StlVersion = Templates::StlVersion.V1_0,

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
        var model = new Templates::StlMessage
        {
            Body = "x",
            StlVersion = Templates::StlVersion.V1_0,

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
        var model = new Templates::StlMessage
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
                    Type = Templates::StlMessageMediaType.Image,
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

        Templates::StlMessage copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class StlVersionTest : TestBase
{
    [Theory]
    [InlineData(Templates::StlVersion.V1_0)]
    public void Validation_Works(Templates::StlVersion rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::StlVersion> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::StlVersion>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::StlVersion.V1_0)]
    public void SerializationRoundtrip_Works(Templates::StlVersion rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::StlVersion> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::StlVersion>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::StlVersion>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::StlVersion>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class AuthTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Auth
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
        };

        string expectedCode = "code";
        ApiEnum<string, Templates::Method> expectedMethod = Templates::Method.Otp;
        List<Templates::App> expectedApps =
        [
            new()
            {
                PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                SignatureHash = "+6fxAv1b/zE",
            },
        ];
        ApiEnum<string, Templates::Delivery> expectedDelivery = Templates::Delivery.CopyCode;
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
        var model = new Templates::Auth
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Auth>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Auth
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Auth>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCode = "code";
        ApiEnum<string, Templates::Method> expectedMethod = Templates::Method.Otp;
        List<Templates::App> expectedApps =
        [
            new()
            {
                PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                SignatureHash = "+6fxAv1b/zE",
            },
        ];
        ApiEnum<string, Templates::Delivery> expectedDelivery = Templates::Delivery.CopyCode;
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
        var model = new Templates::Auth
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::Auth { Code = "code", Method = Templates::Method.Otp };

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
        var model = new Templates::Auth { Code = "code", Method = Templates::Method.Otp };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::Auth
        {
            Code = "code",
            Method = Templates::Method.Otp,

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
        var model = new Templates::Auth
        {
            Code = "code",
            Method = Templates::Method.Otp,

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
        var model = new Templates::Auth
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
        };

        Templates::Auth copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MethodTest : TestBase
{
    [Theory]
    [InlineData(Templates::Method.Otp)]
    public void Validation_Works(Templates::Method rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Method> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Method>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::Method.Otp)]
    public void SerializationRoundtrip_Works(Templates::Method rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Method> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Method>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Method>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Method>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class AppTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::App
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
        var model = new Templates::App
        {
            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
            SignatureHash = "+6fxAv1b/zE",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::App>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::App
        {
            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
            SignatureHash = "+6fxAv1b/zE",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::App>(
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
        var model = new Templates::App
        {
            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
            SignatureHash = "+6fxAv1b/zE",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::App
        {
            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
            SignatureHash = "+6fxAv1b/zE",
        };

        Templates::App copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DeliveryTest : TestBase
{
    [Theory]
    [InlineData(Templates::Delivery.CopyCode)]
    [InlineData(Templates::Delivery.OneTap)]
    public void Validation_Works(Templates::Delivery rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Delivery> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Delivery>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::Delivery.CopyCode)]
    [InlineData(Templates::Delivery.OneTap)]
    public void SerializationRoundtrip_Works(Templates::Delivery rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Delivery> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Delivery>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Delivery>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Delivery>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ButtonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Button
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
        };

        string expectedLabel = "x";
        ApiEnum<string, Templates::Type> expectedType = Templates::Type.Reply;
        string expectedCode = "code";
        Templates::Event expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::Location expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        ApiEnum<string, Templates::Open> expectedOpen = Templates::Open.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<string, Templates::Size> expectedSize = Templates::Size.Full;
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
        var model = new Templates::Button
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Button>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Button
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Button>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedLabel = "x";
        ApiEnum<string, Templates::Type> expectedType = Templates::Type.Reply;
        string expectedCode = "code";
        Templates::Event expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::Location expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        ApiEnum<string, Templates::Open> expectedOpen = Templates::Open.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<string, Templates::Size> expectedSize = Templates::Size.Full;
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
        var model = new Templates::Button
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::Button { Label = "x", Type = Templates::Type.Reply };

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
        var model = new Templates::Button { Label = "x", Type = Templates::Type.Reply };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::Button
        {
            Label = "x",
            Type = Templates::Type.Reply,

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
        var model = new Templates::Button
        {
            Label = "x",
            Type = Templates::Type.Reply,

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
        var model = new Templates::Button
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
        };

        Templates::Button copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::Type.Reply)]
    [InlineData(Templates::Type.Url)]
    [InlineData(Templates::Type.Call)]
    [InlineData(Templates::Type.CopyCode)]
    [InlineData(Templates::Type.ShareLocation)]
    [InlineData(Templates::Type.ViewLocation)]
    [InlineData(Templates::Type.Calendar)]
    [InlineData(Templates::Type.Flow)]
    public void Validation_Works(Templates::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::Type.Reply)]
    [InlineData(Templates::Type.Url)]
    [InlineData(Templates::Type.Call)]
    [InlineData(Templates::Type.CopyCode)]
    [InlineData(Templates::Type.ShareLocation)]
    [InlineData(Templates::Type.ViewLocation)]
    [InlineData(Templates::Type.Calendar)]
    [InlineData(Templates::Type.Flow)]
    public void SerializationRoundtrip_Works(Templates::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class EventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Event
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
        var model = new Templates::Event
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Event>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Event
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Event>(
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
        var model = new Templates::Event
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
        var model = new Templates::Event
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
        var model = new Templates::Event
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
        var model = new Templates::Event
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
        var model = new Templates::Event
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
        var model = new Templates::Event
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        Templates::Event copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class LocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Location
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::Latitude expectedLatitude = -90;
        Templates::Longitude expectedLongitude = -180;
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
        var model = new Templates::Location
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Location>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Location
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Location>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Templates::Latitude expectedLatitude = -90;
        Templates::Longitude expectedLongitude = -180;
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
        var model = new Templates::Location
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
        var model = new Templates::Location { Latitude = -90, Longitude = -180 };

        Assert.Null(model.Address);
        Assert.False(model.RawData.ContainsKey("address"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::Location { Latitude = -90, Longitude = -180 };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::Location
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
        var model = new Templates::Location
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
        var model = new Templates::Location
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::Location copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class LatitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::Latitude value = -90;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::Latitude value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::Latitude value = -90;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Latitude>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::Latitude value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Latitude>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class LongitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::Longitude value = -180;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::Longitude value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::Longitude value = -180;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Longitude>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::Longitude value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Longitude>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class OpenTest : TestBase
{
    [Theory]
    [InlineData(Templates::Open.Browser)]
    [InlineData(Templates::Open.Webview)]
    public void Validation_Works(Templates::Open rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Open> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Open>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::Open.Browser)]
    [InlineData(Templates::Open.Webview)]
    public void SerializationRoundtrip_Works(Templates::Open rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Open> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Open>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Open>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Open>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class SizeTest : TestBase
{
    [Theory]
    [InlineData(Templates::Size.Full)]
    [InlineData(Templates::Size.Half)]
    [InlineData(Templates::Size.Tall)]
    public void Validation_Works(Templates::Size rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Size> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Size>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::Size.Full)]
    [InlineData(Templates::Size.Half)]
    [InlineData(Templates::Size.Tall)]
    public void SerializationRoundtrip_Works(Templates::Size rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Size> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Size>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Size>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Size>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CardTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Card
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
        };

        string expectedBody = "body";
        List<Templates::CardButton> expectedButtons =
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
        ];
        Templates::Layout expectedLayout = new()
        {
            MediaHeight = Templates::MediaHeight.Short,
            Orientation = Templates::Orientation.Vertical,
        };
        Templates::Media expectedMedia = new()
        {
            Type = Templates::MediaType.Image,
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
        var model = new Templates::Card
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Card>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Card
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Card>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBody = "body";
        List<Templates::CardButton> expectedButtons =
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
        ];
        Templates::Layout expectedLayout = new()
        {
            MediaHeight = Templates::MediaHeight.Short,
            Orientation = Templates::Orientation.Vertical,
        };
        Templates::Media expectedMedia = new()
        {
            Type = Templates::MediaType.Image,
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
        var model = new Templates::Card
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::Card { };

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
        var model = new Templates::Card { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::Card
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
        var model = new Templates::Card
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
        var model = new Templates::Card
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
        };

        Templates::Card copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardButtonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::CardButton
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
        };

        string expectedLabel = "x";
        ApiEnum<string, Templates::CardButtonType> expectedType = Templates::CardButtonType.Reply;
        string expectedCode = "code";
        Templates::CardButtonEvent expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::CardButtonLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        ApiEnum<string, Templates::CardButtonOpen> expectedOpen = Templates::CardButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<string, Templates::CardButtonSize> expectedSize = Templates::CardButtonSize.Full;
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
        var model = new Templates::CardButton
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CardButton>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::CardButton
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CardButton>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedLabel = "x";
        ApiEnum<string, Templates::CardButtonType> expectedType = Templates::CardButtonType.Reply;
        string expectedCode = "code";
        Templates::CardButtonEvent expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::CardButtonLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        ApiEnum<string, Templates::CardButtonOpen> expectedOpen = Templates::CardButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<string, Templates::CardButtonSize> expectedSize = Templates::CardButtonSize.Full;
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
        var model = new Templates::CardButton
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::CardButton
        {
            Label = "x",
            Type = Templates::CardButtonType.Reply,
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
        var model = new Templates::CardButton
        {
            Label = "x",
            Type = Templates::CardButtonType.Reply,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::CardButton
        {
            Label = "x",
            Type = Templates::CardButtonType.Reply,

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
        var model = new Templates::CardButton
        {
            Label = "x",
            Type = Templates::CardButtonType.Reply,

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
        var model = new Templates::CardButton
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
        };

        Templates::CardButton copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardButtonTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::CardButtonType.Reply)]
    [InlineData(Templates::CardButtonType.Url)]
    [InlineData(Templates::CardButtonType.Call)]
    [InlineData(Templates::CardButtonType.CopyCode)]
    [InlineData(Templates::CardButtonType.ShareLocation)]
    [InlineData(Templates::CardButtonType.ViewLocation)]
    [InlineData(Templates::CardButtonType.Calendar)]
    [InlineData(Templates::CardButtonType.Flow)]
    public void Validation_Works(Templates::CardButtonType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CardButtonType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CardButtonType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::CardButtonType.Reply)]
    [InlineData(Templates::CardButtonType.Url)]
    [InlineData(Templates::CardButtonType.Call)]
    [InlineData(Templates::CardButtonType.CopyCode)]
    [InlineData(Templates::CardButtonType.ShareLocation)]
    [InlineData(Templates::CardButtonType.ViewLocation)]
    [InlineData(Templates::CardButtonType.Calendar)]
    [InlineData(Templates::CardButtonType.Flow)]
    public void SerializationRoundtrip_Works(Templates::CardButtonType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CardButtonType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::CardButtonType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CardButtonType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::CardButtonType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CardButtonEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::CardButtonEvent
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
        var model = new Templates::CardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CardButtonEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::CardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CardButtonEvent>(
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
        var model = new Templates::CardButtonEvent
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
        var model = new Templates::CardButtonEvent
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
        var model = new Templates::CardButtonEvent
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
        var model = new Templates::CardButtonEvent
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
        var model = new Templates::CardButtonEvent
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
        var model = new Templates::CardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        Templates::CardButtonEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardButtonLocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::CardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::CardButtonLocationLatitude expectedLatitude = -90;
        Templates::CardButtonLocationLongitude expectedLongitude = -180;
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
        var model = new Templates::CardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CardButtonLocation>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::CardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CardButtonLocation>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Templates::CardButtonLocationLatitude expectedLatitude = -90;
        Templates::CardButtonLocationLongitude expectedLongitude = -180;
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
        var model = new Templates::CardButtonLocation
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
        var model = new Templates::CardButtonLocation { Latitude = -90, Longitude = -180 };

        Assert.Null(model.Address);
        Assert.False(model.RawData.ContainsKey("address"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::CardButtonLocation { Latitude = -90, Longitude = -180 };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::CardButtonLocation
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
        var model = new Templates::CardButtonLocation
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
        var model = new Templates::CardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::CardButtonLocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardButtonLocationLatitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::CardButtonLocationLatitude value = -90;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::CardButtonLocationLatitude value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::CardButtonLocationLatitude value = -90;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CardButtonLocationLatitude>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::CardButtonLocationLatitude value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CardButtonLocationLatitude>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CardButtonLocationLongitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::CardButtonLocationLongitude value = -180;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::CardButtonLocationLongitude value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::CardButtonLocationLongitude value = -180;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CardButtonLocationLongitude>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::CardButtonLocationLongitude value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CardButtonLocationLongitude>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CardButtonOpenTest : TestBase
{
    [Theory]
    [InlineData(Templates::CardButtonOpen.Browser)]
    [InlineData(Templates::CardButtonOpen.Webview)]
    public void Validation_Works(Templates::CardButtonOpen rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CardButtonOpen> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CardButtonOpen>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::CardButtonOpen.Browser)]
    [InlineData(Templates::CardButtonOpen.Webview)]
    public void SerializationRoundtrip_Works(Templates::CardButtonOpen rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CardButtonOpen> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::CardButtonOpen>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CardButtonOpen>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::CardButtonOpen>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CardButtonSizeTest : TestBase
{
    [Theory]
    [InlineData(Templates::CardButtonSize.Full)]
    [InlineData(Templates::CardButtonSize.Half)]
    [InlineData(Templates::CardButtonSize.Tall)]
    public void Validation_Works(Templates::CardButtonSize rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CardButtonSize> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CardButtonSize>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::CardButtonSize.Full)]
    [InlineData(Templates::CardButtonSize.Half)]
    [InlineData(Templates::CardButtonSize.Tall)]
    public void SerializationRoundtrip_Works(Templates::CardButtonSize rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CardButtonSize> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::CardButtonSize>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CardButtonSize>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::CardButtonSize>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class LayoutTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Layout
        {
            MediaHeight = Templates::MediaHeight.Short,
            Orientation = Templates::Orientation.Vertical,
        };

        ApiEnum<string, Templates::MediaHeight> expectedMediaHeight = Templates::MediaHeight.Short;
        ApiEnum<string, Templates::Orientation> expectedOrientation =
            Templates::Orientation.Vertical;

        Assert.Equal(expectedMediaHeight, model.MediaHeight);
        Assert.Equal(expectedOrientation, model.Orientation);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::Layout
        {
            MediaHeight = Templates::MediaHeight.Short,
            Orientation = Templates::Orientation.Vertical,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Layout>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Layout
        {
            MediaHeight = Templates::MediaHeight.Short,
            Orientation = Templates::Orientation.Vertical,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Layout>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Templates::MediaHeight> expectedMediaHeight = Templates::MediaHeight.Short;
        ApiEnum<string, Templates::Orientation> expectedOrientation =
            Templates::Orientation.Vertical;

        Assert.Equal(expectedMediaHeight, deserialized.MediaHeight);
        Assert.Equal(expectedOrientation, deserialized.Orientation);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::Layout
        {
            MediaHeight = Templates::MediaHeight.Short,
            Orientation = Templates::Orientation.Vertical,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::Layout { };

        Assert.Null(model.MediaHeight);
        Assert.False(model.RawData.ContainsKey("mediaHeight"));
        Assert.Null(model.Orientation);
        Assert.False(model.RawData.ContainsKey("orientation"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::Layout { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::Layout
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
        var model = new Templates::Layout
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
        var model = new Templates::Layout
        {
            MediaHeight = Templates::MediaHeight.Short,
            Orientation = Templates::Orientation.Vertical,
        };

        Templates::Layout copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MediaHeightTest : TestBase
{
    [Theory]
    [InlineData(Templates::MediaHeight.Short)]
    [InlineData(Templates::MediaHeight.Medium)]
    [InlineData(Templates::MediaHeight.Tall)]
    public void Validation_Works(Templates::MediaHeight rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::MediaHeight> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::MediaHeight>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::MediaHeight.Short)]
    [InlineData(Templates::MediaHeight.Medium)]
    [InlineData(Templates::MediaHeight.Tall)]
    public void SerializationRoundtrip_Works(Templates::MediaHeight rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::MediaHeight> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::MediaHeight>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::MediaHeight>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::MediaHeight>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class OrientationTest : TestBase
{
    [Theory]
    [InlineData(Templates::Orientation.Vertical)]
    [InlineData(Templates::Orientation.Horizontal)]
    public void Validation_Works(Templates::Orientation rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Orientation> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Orientation>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::Orientation.Vertical)]
    [InlineData(Templates::Orientation.Horizontal)]
    public void SerializationRoundtrip_Works(Templates::Orientation rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Orientation> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Orientation>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Orientation>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Orientation>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class MediaTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Media
        {
            Type = Templates::MediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        ApiEnum<string, Templates::MediaType> expectedType = Templates::MediaType.Image;
        Templates::Url expectedUrl = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedThumbnail, model.Thumbnail);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::Media
        {
            Type = Templates::MediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Media>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Media
        {
            Type = Templates::MediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Media>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Templates::MediaType> expectedType = Templates::MediaType.Image;
        Templates::Url expectedUrl = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedThumbnail, deserialized.Thumbnail);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::Media
        {
            Type = Templates::MediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::Media
        {
            Type = Templates::MediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(model.Thumbnail);
        Assert.False(model.RawData.ContainsKey("thumbnail"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::Media
        {
            Type = Templates::MediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::Media
        {
            Type = Templates::MediaType.Image,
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
        var model = new Templates::Media
        {
            Type = Templates::MediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),

            // Null should be interpreted as omitted for these properties
            Thumbnail = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::Media
        {
            Type = Templates::MediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        Templates::Media copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MediaTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::MediaType.Image)]
    [InlineData(Templates::MediaType.Video)]
    [InlineData(Templates::MediaType.Audio)]
    [InlineData(Templates::MediaType.Document)]
    [InlineData(Templates::MediaType.Animation)]
    [InlineData(Templates::MediaType.Sticker)]
    [InlineData(Templates::MediaType.Voice)]
    [InlineData(Templates::MediaType.VideoNote)]
    [InlineData(Templates::MediaType.LivePhoto)]
    public void Validation_Works(Templates::MediaType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::MediaType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::MediaType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::MediaType.Image)]
    [InlineData(Templates::MediaType.Video)]
    [InlineData(Templates::MediaType.Audio)]
    [InlineData(Templates::MediaType.Document)]
    [InlineData(Templates::MediaType.Animation)]
    [InlineData(Templates::MediaType.Sticker)]
    [InlineData(Templates::MediaType.Voice)]
    [InlineData(Templates::MediaType.VideoNote)]
    [InlineData(Templates::MediaType.LivePhoto)]
    public void SerializationRoundtrip_Works(Templates::MediaType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::MediaType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::MediaType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::MediaType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::MediaType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class UrlTest : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::Url value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::Url value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::Url value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Url>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::Url value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Url>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CarouselTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Carousel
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
        };

        List<Templates::CarouselCard> expectedCards =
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
        ];
        ApiEnum<string, Templates::Width> expectedWidth = Templates::Width.Small;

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
        var model = new Templates::Carousel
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Carousel>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Carousel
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Carousel>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Templates::CarouselCard> expectedCards =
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
        ];
        ApiEnum<string, Templates::Width> expectedWidth = Templates::Width.Small;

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
        var model = new Templates::Carousel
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::Carousel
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
        };

        Assert.Null(model.Width);
        Assert.False(model.RawData.ContainsKey("width"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::Carousel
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::Carousel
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

            // Null should be interpreted as omitted for these properties
            Width = null,
        };

        Assert.Null(model.Width);
        Assert.False(model.RawData.ContainsKey("width"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::Carousel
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

            // Null should be interpreted as omitted for these properties
            Width = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::Carousel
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
        };

        Templates::Carousel copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CarouselCardTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::CarouselCard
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
        };

        string expectedBody = "body";
        List<Templates::CarouselCardButton> expectedButtons =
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
        ];
        Templates::CarouselCardMedia expectedMedia = new()
        {
            Type = Templates::CarouselCardMediaType.Image,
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
        var model = new Templates::CarouselCard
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CarouselCard>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::CarouselCard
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CarouselCard>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBody = "body";
        List<Templates::CarouselCardButton> expectedButtons =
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
        ];
        Templates::CarouselCardMedia expectedMedia = new()
        {
            Type = Templates::CarouselCardMediaType.Image,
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
        var model = new Templates::CarouselCard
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::CarouselCard { };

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
        var model = new Templates::CarouselCard { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::CarouselCard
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
        var model = new Templates::CarouselCard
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
        var model = new Templates::CarouselCard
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
        };

        Templates::CarouselCard copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CarouselCardButtonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::CarouselCardButton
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
        };

        string expectedLabel = "x";
        ApiEnum<string, Templates::CarouselCardButtonType> expectedType =
            Templates::CarouselCardButtonType.Reply;
        string expectedCode = "code";
        Templates::CarouselCardButtonEvent expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::CarouselCardButtonLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        ApiEnum<string, Templates::CarouselCardButtonOpen> expectedOpen =
            Templates::CarouselCardButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<string, Templates::CarouselCardButtonSize> expectedSize =
            Templates::CarouselCardButtonSize.Full;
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
        var model = new Templates::CarouselCardButton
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CarouselCardButton>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::CarouselCardButton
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CarouselCardButton>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedLabel = "x";
        ApiEnum<string, Templates::CarouselCardButtonType> expectedType =
            Templates::CarouselCardButtonType.Reply;
        string expectedCode = "code";
        Templates::CarouselCardButtonEvent expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::CarouselCardButtonLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        ApiEnum<string, Templates::CarouselCardButtonOpen> expectedOpen =
            Templates::CarouselCardButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<string, Templates::CarouselCardButtonSize> expectedSize =
            Templates::CarouselCardButtonSize.Full;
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
        var model = new Templates::CarouselCardButton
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::CarouselCardButton
        {
            Label = "x",
            Type = Templates::CarouselCardButtonType.Reply,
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
        var model = new Templates::CarouselCardButton
        {
            Label = "x",
            Type = Templates::CarouselCardButtonType.Reply,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::CarouselCardButton
        {
            Label = "x",
            Type = Templates::CarouselCardButtonType.Reply,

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
        var model = new Templates::CarouselCardButton
        {
            Label = "x",
            Type = Templates::CarouselCardButtonType.Reply,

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
        var model = new Templates::CarouselCardButton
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
        };

        Templates::CarouselCardButton copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CarouselCardButtonTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::CarouselCardButtonType.Reply)]
    [InlineData(Templates::CarouselCardButtonType.Url)]
    [InlineData(Templates::CarouselCardButtonType.Call)]
    [InlineData(Templates::CarouselCardButtonType.CopyCode)]
    [InlineData(Templates::CarouselCardButtonType.ShareLocation)]
    [InlineData(Templates::CarouselCardButtonType.ViewLocation)]
    [InlineData(Templates::CarouselCardButtonType.Calendar)]
    [InlineData(Templates::CarouselCardButtonType.Flow)]
    public void Validation_Works(Templates::CarouselCardButtonType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CarouselCardButtonType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CarouselCardButtonType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::CarouselCardButtonType.Reply)]
    [InlineData(Templates::CarouselCardButtonType.Url)]
    [InlineData(Templates::CarouselCardButtonType.Call)]
    [InlineData(Templates::CarouselCardButtonType.CopyCode)]
    [InlineData(Templates::CarouselCardButtonType.ShareLocation)]
    [InlineData(Templates::CarouselCardButtonType.ViewLocation)]
    [InlineData(Templates::CarouselCardButtonType.Calendar)]
    [InlineData(Templates::CarouselCardButtonType.Flow)]
    public void SerializationRoundtrip_Works(Templates::CarouselCardButtonType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CarouselCardButtonType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::CarouselCardButtonType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CarouselCardButtonType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::CarouselCardButtonType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CarouselCardButtonEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::CarouselCardButtonEvent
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
        var model = new Templates::CarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CarouselCardButtonEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::CarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CarouselCardButtonEvent>(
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
        var model = new Templates::CarouselCardButtonEvent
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
        var model = new Templates::CarouselCardButtonEvent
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
        var model = new Templates::CarouselCardButtonEvent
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
        var model = new Templates::CarouselCardButtonEvent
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
        var model = new Templates::CarouselCardButtonEvent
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
        var model = new Templates::CarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        Templates::CarouselCardButtonEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CarouselCardButtonLocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::CarouselCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::CarouselCardButtonLocationLatitude expectedLatitude = -90;
        Templates::CarouselCardButtonLocationLongitude expectedLongitude = -180;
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
        var model = new Templates::CarouselCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CarouselCardButtonLocation>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::CarouselCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CarouselCardButtonLocation>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Templates::CarouselCardButtonLocationLatitude expectedLatitude = -90;
        Templates::CarouselCardButtonLocationLongitude expectedLongitude = -180;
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
        var model = new Templates::CarouselCardButtonLocation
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
        var model = new Templates::CarouselCardButtonLocation { Latitude = -90, Longitude = -180 };

        Assert.Null(model.Address);
        Assert.False(model.RawData.ContainsKey("address"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::CarouselCardButtonLocation { Latitude = -90, Longitude = -180 };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::CarouselCardButtonLocation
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
        var model = new Templates::CarouselCardButtonLocation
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
        var model = new Templates::CarouselCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::CarouselCardButtonLocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CarouselCardButtonLocationLatitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::CarouselCardButtonLocationLatitude value = -90;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::CarouselCardButtonLocationLatitude value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::CarouselCardButtonLocationLatitude value = -90;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::CarouselCardButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::CarouselCardButtonLocationLatitude value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::CarouselCardButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class CarouselCardButtonLocationLongitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::CarouselCardButtonLocationLongitude value = -180;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::CarouselCardButtonLocationLongitude value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::CarouselCardButtonLocationLongitude value = -180;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::CarouselCardButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::CarouselCardButtonLocationLongitude value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::CarouselCardButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class CarouselCardButtonOpenTest : TestBase
{
    [Theory]
    [InlineData(Templates::CarouselCardButtonOpen.Browser)]
    [InlineData(Templates::CarouselCardButtonOpen.Webview)]
    public void Validation_Works(Templates::CarouselCardButtonOpen rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CarouselCardButtonOpen> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CarouselCardButtonOpen>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::CarouselCardButtonOpen.Browser)]
    [InlineData(Templates::CarouselCardButtonOpen.Webview)]
    public void SerializationRoundtrip_Works(Templates::CarouselCardButtonOpen rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CarouselCardButtonOpen> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::CarouselCardButtonOpen>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CarouselCardButtonOpen>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::CarouselCardButtonOpen>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CarouselCardButtonSizeTest : TestBase
{
    [Theory]
    [InlineData(Templates::CarouselCardButtonSize.Full)]
    [InlineData(Templates::CarouselCardButtonSize.Half)]
    [InlineData(Templates::CarouselCardButtonSize.Tall)]
    public void Validation_Works(Templates::CarouselCardButtonSize rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CarouselCardButtonSize> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CarouselCardButtonSize>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::CarouselCardButtonSize.Full)]
    [InlineData(Templates::CarouselCardButtonSize.Half)]
    [InlineData(Templates::CarouselCardButtonSize.Tall)]
    public void SerializationRoundtrip_Works(Templates::CarouselCardButtonSize rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CarouselCardButtonSize> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::CarouselCardButtonSize>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CarouselCardButtonSize>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::CarouselCardButtonSize>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CarouselCardMediaTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::CarouselCardMedia
        {
            Type = Templates::CarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        ApiEnum<string, Templates::CarouselCardMediaType> expectedType =
            Templates::CarouselCardMediaType.Image;
        Templates::CarouselCardMediaUrl expectedUrl = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedThumbnail, model.Thumbnail);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::CarouselCardMedia
        {
            Type = Templates::CarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CarouselCardMedia>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::CarouselCardMedia
        {
            Type = Templates::CarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CarouselCardMedia>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Templates::CarouselCardMediaType> expectedType =
            Templates::CarouselCardMediaType.Image;
        Templates::CarouselCardMediaUrl expectedUrl = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedThumbnail, deserialized.Thumbnail);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::CarouselCardMedia
        {
            Type = Templates::CarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::CarouselCardMedia
        {
            Type = Templates::CarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(model.Thumbnail);
        Assert.False(model.RawData.ContainsKey("thumbnail"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::CarouselCardMedia
        {
            Type = Templates::CarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::CarouselCardMedia
        {
            Type = Templates::CarouselCardMediaType.Image,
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
        var model = new Templates::CarouselCardMedia
        {
            Type = Templates::CarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),

            // Null should be interpreted as omitted for these properties
            Thumbnail = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::CarouselCardMedia
        {
            Type = Templates::CarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        Templates::CarouselCardMedia copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CarouselCardMediaTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::CarouselCardMediaType.Image)]
    [InlineData(Templates::CarouselCardMediaType.Video)]
    [InlineData(Templates::CarouselCardMediaType.Audio)]
    [InlineData(Templates::CarouselCardMediaType.Document)]
    [InlineData(Templates::CarouselCardMediaType.Animation)]
    [InlineData(Templates::CarouselCardMediaType.Sticker)]
    [InlineData(Templates::CarouselCardMediaType.Voice)]
    [InlineData(Templates::CarouselCardMediaType.VideoNote)]
    [InlineData(Templates::CarouselCardMediaType.LivePhoto)]
    public void Validation_Works(Templates::CarouselCardMediaType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CarouselCardMediaType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CarouselCardMediaType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::CarouselCardMediaType.Image)]
    [InlineData(Templates::CarouselCardMediaType.Video)]
    [InlineData(Templates::CarouselCardMediaType.Audio)]
    [InlineData(Templates::CarouselCardMediaType.Document)]
    [InlineData(Templates::CarouselCardMediaType.Animation)]
    [InlineData(Templates::CarouselCardMediaType.Sticker)]
    [InlineData(Templates::CarouselCardMediaType.Voice)]
    [InlineData(Templates::CarouselCardMediaType.VideoNote)]
    [InlineData(Templates::CarouselCardMediaType.LivePhoto)]
    public void SerializationRoundtrip_Works(Templates::CarouselCardMediaType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::CarouselCardMediaType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::CarouselCardMediaType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::CarouselCardMediaType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::CarouselCardMediaType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CarouselCardMediaUrlTest : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::CarouselCardMediaUrl value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::CarouselCardMediaUrl value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::CarouselCardMediaUrl value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CarouselCardMediaUrl>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::CarouselCardMediaUrl value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::CarouselCardMediaUrl>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class WidthTest : TestBase
{
    [Theory]
    [InlineData(Templates::Width.Small)]
    [InlineData(Templates::Width.Medium)]
    public void Validation_Works(Templates::Width rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Width> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Width>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::Width.Small)]
    [InlineData(Templates::Width.Medium)]
    public void SerializationRoundtrip_Works(Templates::Width rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Width> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Width>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Width>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Width>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ContactTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Contact { Name = "name", Phone = "phone" };

        string expectedName = "name";
        string expectedPhone = "phone";

        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPhone, model.Phone);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::Contact { Name = "name", Phone = "phone" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Contact>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Contact { Name = "name", Phone = "phone" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Contact>(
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
        var model = new Templates::Contact { Name = "name", Phone = "phone" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::Contact { Name = "name" };

        Assert.Null(model.Phone);
        Assert.False(model.RawData.ContainsKey("phone"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::Contact { Name = "name" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::Contact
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
        var model = new Templates::Contact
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
        var model = new Templates::Contact { Name = "name", Phone = "phone" };

        Templates::Contact copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class FormatTest : TestBase
{
    [Theory]
    [InlineData(Templates::Format.Plain)]
    [InlineData(Templates::Format.Markdown)]
    public void Validation_Works(Templates::Format rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Format> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Format>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::Format.Plain)]
    [InlineData(Templates::Format.Markdown)]
    public void SerializationRoundtrip_Works(Templates::Format rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Format> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Format>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Format>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Format>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class LinkTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Link { Url = "https://example.com" };

        string expectedUrl = "https://example.com";

        Assert.Equal(expectedUrl, model.Url);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::Link { Url = "https://example.com" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Link>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Link { Url = "https://example.com" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Link>(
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
        var model = new Templates::Link { Url = "https://example.com" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::Link { Url = "https://example.com" };

        Templates::Link copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ListTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::List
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

        List<Templates::Section> expectedSections =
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
        var model = new Templates::List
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
        var deserialized = JsonSerializer.Deserialize<Templates::List>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::List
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
        var deserialized = JsonSerializer.Deserialize<Templates::List>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Templates::Section> expectedSections =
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
        var model = new Templates::List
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
        var model = new Templates::List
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

        Templates::List copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SectionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Section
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

        List<Templates::Item> expectedItems =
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
        var model = new Templates::Section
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
        var deserialized = JsonSerializer.Deserialize<Templates::Section>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Section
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
        var deserialized = JsonSerializer.Deserialize<Templates::Section>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Templates::Item> expectedItems =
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
        var model = new Templates::Section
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
        var model = new Templates::Section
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
        var model = new Templates::Section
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
        var model = new Templates::Section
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
        var model = new Templates::Section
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
        var model = new Templates::Section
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

        Templates::Section copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Item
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
        var model = new Templates::Item
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Item>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Item
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Item>(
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
        var model = new Templates::Item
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
        var model = new Templates::Item { ID = "id", Title = "title" };

        Assert.Null(model.Image);
        Assert.False(model.RawData.ContainsKey("image"));
        Assert.Null(model.Subtitle);
        Assert.False(model.RawData.ContainsKey("subtitle"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::Item { ID = "id", Title = "title" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::Item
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
        var model = new Templates::Item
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
        var model = new Templates::Item
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        Templates::Item copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class StlMessageLocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::StlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::StlMessageLocationLatitude expectedLatitude = -90;
        Templates::StlMessageLocationLongitude expectedLongitude = -180;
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
        var model = new Templates::StlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::StlMessageLocation>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::StlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::StlMessageLocation>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Templates::StlMessageLocationLatitude expectedLatitude = -90;
        Templates::StlMessageLocationLongitude expectedLongitude = -180;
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
        var model = new Templates::StlMessageLocation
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
        var model = new Templates::StlMessageLocation { Latitude = -90, Longitude = -180 };

        Assert.Null(model.Address);
        Assert.False(model.RawData.ContainsKey("address"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::StlMessageLocation { Latitude = -90, Longitude = -180 };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::StlMessageLocation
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
        var model = new Templates::StlMessageLocation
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
        var model = new Templates::StlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::StlMessageLocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class StlMessageLocationLatitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::StlMessageLocationLatitude value = -90;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::StlMessageLocationLatitude value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::StlMessageLocationLatitude value = -90;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::StlMessageLocationLatitude>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::StlMessageLocationLatitude value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::StlMessageLocationLatitude>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class StlMessageLocationLongitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::StlMessageLocationLongitude value = -180;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::StlMessageLocationLongitude value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::StlMessageLocationLongitude value = -180;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::StlMessageLocationLongitude>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::StlMessageLocationLongitude value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::StlMessageLocationLongitude>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class StlMessageMediaTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::StlMessageMedia
        {
            Type = Templates::StlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        ApiEnum<string, Templates::StlMessageMediaType> expectedType =
            Templates::StlMessageMediaType.Image;
        Templates::StlMessageMediaUrl expectedUrl = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedThumbnail, model.Thumbnail);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::StlMessageMedia
        {
            Type = Templates::StlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::StlMessageMedia>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::StlMessageMedia
        {
            Type = Templates::StlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::StlMessageMedia>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Templates::StlMessageMediaType> expectedType =
            Templates::StlMessageMediaType.Image;
        Templates::StlMessageMediaUrl expectedUrl = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedThumbnail, deserialized.Thumbnail);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::StlMessageMedia
        {
            Type = Templates::StlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::StlMessageMedia
        {
            Type = Templates::StlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(model.Thumbnail);
        Assert.False(model.RawData.ContainsKey("thumbnail"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::StlMessageMedia
        {
            Type = Templates::StlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::StlMessageMedia
        {
            Type = Templates::StlMessageMediaType.Image,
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
        var model = new Templates::StlMessageMedia
        {
            Type = Templates::StlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),

            // Null should be interpreted as omitted for these properties
            Thumbnail = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::StlMessageMedia
        {
            Type = Templates::StlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        Templates::StlMessageMedia copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class StlMessageMediaTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::StlMessageMediaType.Image)]
    [InlineData(Templates::StlMessageMediaType.Video)]
    [InlineData(Templates::StlMessageMediaType.Audio)]
    [InlineData(Templates::StlMessageMediaType.Document)]
    [InlineData(Templates::StlMessageMediaType.Animation)]
    [InlineData(Templates::StlMessageMediaType.Sticker)]
    [InlineData(Templates::StlMessageMediaType.Voice)]
    [InlineData(Templates::StlMessageMediaType.VideoNote)]
    [InlineData(Templates::StlMessageMediaType.LivePhoto)]
    public void Validation_Works(Templates::StlMessageMediaType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::StlMessageMediaType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::StlMessageMediaType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::StlMessageMediaType.Image)]
    [InlineData(Templates::StlMessageMediaType.Video)]
    [InlineData(Templates::StlMessageMediaType.Audio)]
    [InlineData(Templates::StlMessageMediaType.Document)]
    [InlineData(Templates::StlMessageMediaType.Animation)]
    [InlineData(Templates::StlMessageMediaType.Sticker)]
    [InlineData(Templates::StlMessageMediaType.Voice)]
    [InlineData(Templates::StlMessageMediaType.VideoNote)]
    [InlineData(Templates::StlMessageMediaType.LivePhoto)]
    public void SerializationRoundtrip_Works(Templates::StlMessageMediaType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::StlMessageMediaType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::StlMessageMediaType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::StlMessageMediaType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::StlMessageMediaType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class StlMessageMediaUrlTest : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::StlMessageMediaUrl value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::StlMessageMediaUrl value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::StlMessageMediaUrl value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::StlMessageMediaUrl>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::StlMessageMediaUrl value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::StlMessageMediaUrl>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class OfferTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Offer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        bool expectedCountdown = true;
        Templates::Expiry expectedExpiry = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedCountdown, model.Countdown);
        Assert.Equal(expectedExpiry, model.Expiry);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::Offer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Offer>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Offer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Offer>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedCountdown = true;
        Templates::Expiry expectedExpiry = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedCountdown, deserialized.Countdown);
        Assert.Equal(expectedExpiry, deserialized.Expiry);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::Offer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::Offer { };

        Assert.Null(model.Countdown);
        Assert.False(model.RawData.ContainsKey("countdown"));
        Assert.Null(model.Expiry);
        Assert.False(model.RawData.ContainsKey("expiry"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::Offer { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::Offer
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
        var model = new Templates::Offer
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
        var model = new Templates::Offer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Templates::Offer copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ExpiryTest : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::Expiry value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::Expiry value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::Expiry value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Expiry>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::Expiry value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Expiry>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::Template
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
        };

        ApiEnum<string, Templates::Category> expectedCategory = Templates::Category.Marketing;
        string expectedName = "name";
        Dictionary<string, Templates::VariablesItem> expectedVariables = new()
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
        var model = new Templates::Template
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Template>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::Template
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Template>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Templates::Category> expectedCategory = Templates::Category.Marketing;
        string expectedName = "name";
        Dictionary<string, Templates::VariablesItem> expectedVariables = new()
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
        var model = new Templates::Template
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::Template { };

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
        var model = new Templates::Template { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::Template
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
        var model = new Templates::Template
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
        var model = new Templates::Template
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
        };

        Templates::Template copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CategoryTest : TestBase
{
    [Theory]
    [InlineData(Templates::Category.Marketing)]
    [InlineData(Templates::Category.Utility)]
    [InlineData(Templates::Category.Authentication)]
    public void Validation_Works(Templates::Category rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Category> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Category>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::Category.Marketing)]
    [InlineData(Templates::Category.Utility)]
    [InlineData(Templates::Category.Authentication)]
    public void SerializationRoundtrip_Works(Templates::Category rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Category> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Category>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Category>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Category>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class VariablesItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::VariablesItem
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
        var model = new Templates::VariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::VariablesItem>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::VariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::VariablesItem>(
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
        var model = new Templates::VariablesItem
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
        var model = new Templates::VariablesItem { Example = "example" };

        Assert.Null(model.Default);
        Assert.False(model.RawData.ContainsKey("default"));
        Assert.Null(model.Pattern);
        Assert.False(model.RawData.ContainsKey("pattern"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::VariablesItem { Example = "example" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::VariablesItem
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
        var model = new Templates::VariablesItem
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
        var model = new Templates::VariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        Templates::VariablesItem copied = new(model);

        Assert.Equal(model, copied);
    }
}
