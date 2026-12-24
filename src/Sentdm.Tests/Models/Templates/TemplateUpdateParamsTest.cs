using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Templates = Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new Templates::TemplateUpdateParams
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
            Category = "MARKETING",
            ChannelDefinitions = new Dictionary<string, JsonElement?>()
            {
                { "foo", JsonSerializer.Deserialize<JsonElement>("{}") },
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
            Language = null,
            Name = "Updated Welcome Message",
            Sandbox = false,
            SubmitForReview = false,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string expectedID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8";
        string expectedCategory = "MARKETING";
        Dictionary<string, JsonElement?> expectedChannelDefinitions = new()
        {
            { "foo", JsonSerializer.Deserialize<JsonElement>("{}") },
        };
        Templates::TemplateUpdateParamsDefinition expectedDefinition =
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
        string expectedName = "Updated Welcome Message";
        bool expectedSandbox = false;
        bool expectedSubmitForReview = false;
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedID, parameters.ID);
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
        Assert.Equal(expectedDefinition, parameters.Definition);
        Assert.Null(parameters.Language);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedSandbox, parameters.Sandbox);
        Assert.Equal(expectedSubmitForReview, parameters.SubmitForReview);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new Templates::TemplateUpdateParams
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
            Category = "MARKETING",
            ChannelDefinitions = new Dictionary<string, JsonElement?>()
            {
                { "foo", JsonSerializer.Deserialize<JsonElement>("{}") },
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
            Language = null,
            Name = "Updated Welcome Message",
        };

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
        var parameters = new Templates::TemplateUpdateParams
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
            Category = "MARKETING",
            ChannelDefinitions = new Dictionary<string, JsonElement?>()
            {
                { "foo", JsonSerializer.Deserialize<JsonElement>("{}") },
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
            Language = null,
            Name = "Updated Welcome Message",

            // Null should be interpreted as omitted for these properties
            Sandbox = null,
            SubmitForReview = null,
            IdempotencyKey = null,
            XProfileID = null,
        };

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
        var parameters = new Templates::TemplateUpdateParams
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
            Sandbox = false,
            SubmitForReview = false,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.Category);
        Assert.False(parameters.RawBodyData.ContainsKey("category"));
        Assert.Null(parameters.ChannelDefinitions);
        Assert.False(parameters.RawBodyData.ContainsKey("channel_definitions"));
        Assert.Null(parameters.Definition);
        Assert.False(parameters.RawBodyData.ContainsKey("definition"));
        Assert.Null(parameters.Language);
        Assert.False(parameters.RawBodyData.ContainsKey("language"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new Templates::TemplateUpdateParams
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
            Sandbox = false,
            SubmitForReview = false,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            Category = null,
            ChannelDefinitions = null,
            Definition = null,
            Language = null,
            Name = null,
        };

        Assert.Null(parameters.Category);
        Assert.True(parameters.RawBodyData.ContainsKey("category"));
        Assert.Null(parameters.ChannelDefinitions);
        Assert.True(parameters.RawBodyData.ContainsKey("channel_definitions"));
        Assert.Null(parameters.Definition);
        Assert.True(parameters.RawBodyData.ContainsKey("definition"));
        Assert.Null(parameters.Language);
        Assert.True(parameters.RawBodyData.ContainsKey("language"));
        Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));
    }

    [Fact]
    public void Url_Works()
    {
        Templates::TemplateUpdateParams parameters = new()
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.sent.dm/v3/templates/7ba7b820-9dad-11d1-80b4-00c04fd430c8"),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        Templates::TemplateUpdateParams parameters = new()
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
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
        var parameters = new Templates::TemplateUpdateParams
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
            Category = "MARKETING",
            ChannelDefinitions = new Dictionary<string, JsonElement?>()
            {
                { "foo", JsonSerializer.Deserialize<JsonElement>("{}") },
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
            Language = null,
            Name = "Updated Welcome Message",
            Sandbox = false,
            SubmitForReview = false,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Templates::TemplateUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class TemplateUpdateParamsDefinitionTest : TestBase
{
    [Fact]
    public void TemplateValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinition value = new Templates::TemplateDefinition()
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
        Templates::TemplateUpdateParamsDefinition value =
            new Templates::TemplateUpdateParamsDefinitionStlMessage()
            {
                Body = "x",
                StlVersion = Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0,
                Auth = new()
                {
                    Code = "code",
                    Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
                    Apps =
                    [
                        new()
                        {
                            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                            SignatureHash = "+6fxAv1b/zE",
                        },
                    ],
                    Delivery =
                        Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
                    ExpiryMinutes = 1,
                    Label = "label",
                    SecurityNote = true,
                },
                Buttons =
                [
                    new()
                    {
                        Label = "x",
                        Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Layout = new()
                    {
                        MediaHeight =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                        Orientation =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
                    },
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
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
                                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                    Payload = "payload",
                                    Phone = "phone",
                                    Size =
                                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                },
                            ],
                            Media = new()
                            {
                                Type =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                    Payload = "payload",
                                    Phone = "phone",
                                    Size =
                                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                },
                            ],
                            Media = new()
                            {
                                Type =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Thumbnail = "https://example.com",
                            },
                            Title = "title",
                        },
                    ],
                    Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
                },
                Contact = new() { Name = "name", Phone = "phone" },
                Footer = "footer",
                Format = Templates::TemplateUpdateParamsDefinitionStlMessageFormat.Plain,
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
                        Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
                    Name = "name",
                    Variables = new Dictionary<
                        string,
                        Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
    public void TemplateSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinition value = new Templates::TemplateDefinition()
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
        var deserialized = JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StlMessageSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinition value =
            new Templates::TemplateUpdateParamsDefinitionStlMessage()
            {
                Body = "x",
                StlVersion = Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0,
                Auth = new()
                {
                    Code = "code",
                    Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
                    Apps =
                    [
                        new()
                        {
                            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                            SignatureHash = "+6fxAv1b/zE",
                        },
                    ],
                    Delivery =
                        Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
                    ExpiryMinutes = 1,
                    Label = "label",
                    SecurityNote = true,
                },
                Buttons =
                [
                    new()
                    {
                        Label = "x",
                        Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Layout = new()
                    {
                        MediaHeight =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                        Orientation =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
                    },
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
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
                                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                    Payload = "payload",
                                    Phone = "phone",
                                    Size =
                                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                },
                            ],
                            Media = new()
                            {
                                Type =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                    Payload = "payload",
                                    Phone = "phone",
                                    Size =
                                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                },
                            ],
                            Media = new()
                            {
                                Type =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Thumbnail = "https://example.com",
                            },
                            Title = "title",
                        },
                    ],
                    Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
                },
                Contact = new() { Name = "name", Phone = "phone" },
                Footer = "footer",
                Format = Templates::TemplateUpdateParamsDefinitionStlMessageFormat.Plain,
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
                        Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
                    Name = "name",
                    Variables = new Dictionary<
                        string,
                        Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
        var deserialized = JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery = Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
                    Open = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                    Orientation =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::TemplateUpdateParamsDefinitionStlMessageFormat.Plain,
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
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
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
                    Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
                Name = "name",
                Variables = new Dictionary<
                    string,
                    Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
            Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion
        > expectedStlVersion = Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0;
        Templates::TemplateUpdateParamsDefinitionStlMessageAuth expectedAuth = new()
        {
            Code = "code",
            Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };
        List<Templates::TemplateUpdateParamsDefinitionStlMessageButton> expectedButtons =
        [
            new()
            {
                Label = "x",
                Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
                Open = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
                Payload = "payload",
                Phone = "phone",
                Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        ];
        Templates::TemplateUpdateParamsDefinitionStlMessageCard expectedCard = new()
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };
        Templates::TemplateUpdateParamsDefinitionStlMessageCarousel expectedCarousel = new()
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
        };
        Templates::TemplateUpdateParamsDefinitionStlMessageContact expectedContact = new()
        {
            Name = "name",
            Phone = "phone",
        };
        string expectedFooter = "footer";
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageFormat> expectedFormat =
            Templates::TemplateUpdateParamsDefinitionStlMessageFormat.Plain;
        string expectedHeader = "header";
        Templates::TemplateUpdateParamsDefinitionStlMessageLink expectedLink = new(
            "https://example.com"
        );
        Templates::TemplateUpdateParamsDefinitionStlMessageList expectedList = new(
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
        Templates::TemplateUpdateParamsDefinitionStlMessageLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        List<Templates::TemplateUpdateParamsDefinitionStlMessageMedia> expectedMedia =
        [
            new()
            {
                Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
        ];
        Templates::TemplateUpdateParamsDefinitionStlMessageOffer expectedOffer = new()
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };
        string expectedSubject = "x";
        Templates::TemplateUpdateParamsDefinitionStlMessageTemplate expectedTemplate = new()
        {
            Category =
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery = Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
                    Open = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                    Orientation =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::TemplateUpdateParamsDefinitionStlMessageFormat.Plain,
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
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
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
                    Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
                Name = "name",
                Variables = new Dictionary<
                    string,
                    Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessage>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery = Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
                    Open = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                    Orientation =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::TemplateUpdateParamsDefinitionStlMessageFormat.Plain,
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
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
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
                    Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
                Name = "name",
                Variables = new Dictionary<
                    string,
                    Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessage>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedBody = "x";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion
        > expectedStlVersion = Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0;
        Templates::TemplateUpdateParamsDefinitionStlMessageAuth expectedAuth = new()
        {
            Code = "code",
            Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };
        List<Templates::TemplateUpdateParamsDefinitionStlMessageButton> expectedButtons =
        [
            new()
            {
                Label = "x",
                Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
                Open = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
                Payload = "payload",
                Phone = "phone",
                Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        ];
        Templates::TemplateUpdateParamsDefinitionStlMessageCard expectedCard = new()
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };
        Templates::TemplateUpdateParamsDefinitionStlMessageCarousel expectedCarousel = new()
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
        };
        Templates::TemplateUpdateParamsDefinitionStlMessageContact expectedContact = new()
        {
            Name = "name",
            Phone = "phone",
        };
        string expectedFooter = "footer";
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageFormat> expectedFormat =
            Templates::TemplateUpdateParamsDefinitionStlMessageFormat.Plain;
        string expectedHeader = "header";
        Templates::TemplateUpdateParamsDefinitionStlMessageLink expectedLink = new(
            "https://example.com"
        );
        Templates::TemplateUpdateParamsDefinitionStlMessageList expectedList = new(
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
        Templates::TemplateUpdateParamsDefinitionStlMessageLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        List<Templates::TemplateUpdateParamsDefinitionStlMessageMedia> expectedMedia =
        [
            new()
            {
                Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
        ];
        Templates::TemplateUpdateParamsDefinitionStlMessageOffer expectedOffer = new()
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };
        string expectedSubject = "x";
        Templates::TemplateUpdateParamsDefinitionStlMessageTemplate expectedTemplate = new()
        {
            Category =
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery = Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
                    Open = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                    Orientation =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::TemplateUpdateParamsDefinitionStlMessageFormat.Plain,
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
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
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
                    Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
                Name = "name",
                Variables = new Dictionary<
                    string,
                    Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0,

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0,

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessage
        {
            Body = "x",
            StlVersion = Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0,
            Auth = new()
            {
                Code = "code",
                Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
                Apps =
                [
                    new()
                    {
                        PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                        SignatureHash = "+6fxAv1b/zE",
                    },
                ],
                Delivery = Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
                ExpiryMinutes = 1,
                Label = "label",
                SecurityNote = true,
            },
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
                    Open = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Layout = new()
                {
                    MediaHeight =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                    Orientation =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
                },
                Media = new()
                {
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                                Payload = "payload",
                                Phone = "phone",
                                Size =
                                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            },
                        ],
                        Media = new()
                        {
                            Type =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Thumbnail = "https://example.com",
                        },
                        Title = "title",
                    },
                ],
                Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
            },
            Contact = new() { Name = "name", Phone = "phone" },
            Footer = "footer",
            Format = Templates::TemplateUpdateParamsDefinitionStlMessageFormat.Plain,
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
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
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
                    Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
                Name = "name",
                Variables = new Dictionary<
                    string,
                    Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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

        Templates::TemplateUpdateParamsDefinitionStlMessage copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageStlVersionTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageStlVersion>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageAuthTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };

        string expectedCode = "code";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod
        > expectedMethod = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp;
        List<Templates::TemplateUpdateParamsDefinitionStlMessageAuthApp> expectedApps =
        [
            new()
            {
                PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                SignatureHash = "+6fxAv1b/zE",
            },
        ];
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery
        > expectedDelivery =
            Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode;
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageAuth>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageAuth>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedCode = "code";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod
        > expectedMethod = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp;
        List<Templates::TemplateUpdateParamsDefinitionStlMessageAuthApp> expectedApps =
        [
            new()
            {
                PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                SignatureHash = "+6fxAv1b/zE",
            },
        ];
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery
        > expectedDelivery =
            Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode;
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuth
        {
            Code = "code",
            Method = Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
            Apps =
            [
                new()
                {
                    PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
                    SignatureHash = "+6fxAv1b/zE",
                },
            ],
            Delivery = Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
            ExpiryMinutes = 1,
            Label = "label",
            SecurityNote = true,
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageAuth copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageAuthMethodTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageAuthMethod>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageAuthAppTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuthApp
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuthApp
        {
            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
            SignatureHash = "+6fxAv1b/zE",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageAuthApp>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuthApp
        {
            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
            SignatureHash = "+6fxAv1b/zE",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageAuthApp>(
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuthApp
        {
            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
            SignatureHash = "+6fxAv1b/zE",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageAuthApp
        {
            PackageName = "nx0.jbbU0.a_jv__aH0.O6L__4.Bj.D93_.w_.h8.a",
            SignatureHash = "+6fxAv1b/zE",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageAuthApp copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageAuthDeliveryTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.OneTap)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery.OneTap)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageAuthDelivery>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageButtonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
            Open = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string expectedLabel = "x";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageButtonType
        > expectedType = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply;
        string expectedCode = "code";
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen
        > expectedOpen = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize
        > expectedSize = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full;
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
            Open = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageButton>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
            Open = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageButton>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedLabel = "x";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageButtonType
        > expectedType = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply;
        string expectedCode = "code";
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation expectedLocation = new()
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen
        > expectedOpen = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize
        > expectedSize = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full;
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
            Open = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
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
            Open = Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageButton copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageButtonTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Url)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Call)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.CopyCode)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.ShareLocation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.ViewLocation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Calendar)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Flow)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Reply)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Url)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Call)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.CopyCode)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.ShareLocation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.ViewLocation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Calendar)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonType.Flow)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonType> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageButtonEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent>(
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageButtonEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageButtonLocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude expectedLatitude =
            -90;
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude expectedLongitude =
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude expectedLatitude =
            -90;
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude expectedLongitude =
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude value = -90;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude value = -90;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude value = -180;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude value = -180;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageButtonOpenTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Webview)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen.Webview)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonOpen>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageButtonSizeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Half)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Tall)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Full)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Half)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize.Tall)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageButtonSize>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        string expectedBody = "body";
        List<Templates::TemplateUpdateParamsDefinitionStlMessageCardButton> expectedButtons =
        [
            new()
            {
                Label = "x",
                Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                Open = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                Payload = "payload",
                Phone = "phone",
                Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        ];
        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout expectedLayout = new()
        {
            MediaHeight =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
        };
        Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia expectedMedia = new()
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCard>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCard>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedBody = "body";
        List<Templates::TemplateUpdateParamsDefinitionStlMessageCardButton> expectedButtons =
        [
            new()
            {
                Label = "x",
                Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                Open = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                Payload = "payload",
                Phone = "phone",
                Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        ];
        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout expectedLayout = new()
        {
            MediaHeight =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
        };
        Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia expectedMedia = new()
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCard { };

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCard { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCard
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCard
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Layout = new()
            {
                MediaHeight =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
                Orientation =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
            },
            Media = new()
            {
                Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageCard copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardButtonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
            Open = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string expectedLabel = "x";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType
        > expectedType = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply;
        string expectedCode = "code";
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation expectedLocation =
            new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen
        > expectedOpen = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize
        > expectedSize = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full;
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
            Open = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardButton>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
            Open = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardButton>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedLabel = "x";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType
        > expectedType = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply;
        string expectedCode = "code";
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent expectedEvent = new()
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };
        string expectedFlowID = "269125115713";
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation expectedLocation =
            new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen
        > expectedOpen = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize
        > expectedSize = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full;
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
            Open = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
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
            Open = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageCardButton copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardButtonTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Url)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Call)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.CopyCode)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.ShareLocation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.ViewLocation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Calendar)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Flow)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Url)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Call)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.CopyCode)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.ShareLocation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.ViewLocation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Calendar)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType.Flow)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardButtonEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent>(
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardButtonLocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude expectedLatitude =
            -90;
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude expectedLongitude =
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude expectedLatitude =
            -90;
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude expectedLongitude =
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude value = -90;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude value = -90;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude value = -180;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude value = -180;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardButtonOpenTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Webview)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Webview)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonOpen>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardButtonSizeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Half)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Tall)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Half)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Tall)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardButtonSize>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardLayoutTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout
        {
            MediaHeight =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
        };

        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight
        > expectedMediaHeight =
            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short;
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation
        > expectedOrientation =
            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical;

        Assert.Equal(expectedMediaHeight, model.MediaHeight);
        Assert.Equal(expectedOrientation, model.Orientation);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout
        {
            MediaHeight =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout
        {
            MediaHeight =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight
        > expectedMediaHeight =
            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short;
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation
        > expectedOrientation =
            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical;

        Assert.Equal(expectedMediaHeight, deserialized.MediaHeight);
        Assert.Equal(expectedOrientation, deserialized.Orientation);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout
        {
            MediaHeight =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout { };

        Assert.Null(model.MediaHeight);
        Assert.False(model.RawData.ContainsKey("mediaHeight"));
        Assert.Null(model.Orientation);
        Assert.False(model.RawData.ContainsKey("orientation"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout
        {
            MediaHeight =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
            Orientation =
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayout copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeightTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Medium)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Tall)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Medium)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Tall)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight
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
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientationTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical)]
    [InlineData(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Horizontal
    )]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical)]
    [InlineData(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Horizontal
    )]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation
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
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardMediaTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType
        > expectedType = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image;
        Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaUrl expectedUrl =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedThumbnail, model.Thumbnail);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType
        > expectedType = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image;
        Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaUrl expectedUrl =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedThumbnail, deserialized.Thumbnail);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(model.Thumbnail);
        Assert.False(model.RawData.ContainsKey("thumbnail"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),

            // Null should be interpreted as omitted for these properties
            Thumbnail = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageCardMedia copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardMediaTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Video)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Audio)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Document)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Animation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Sticker)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Voice)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.VideoNote)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.LivePhoto)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Video)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Audio)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Document)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Animation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Sticker)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.Voice)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.VideoNote)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType.LivePhoto)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCardMediaUrlTest : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaUrl value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaUrl value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaUrl value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaUrl>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaUrl value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCardMediaUrl>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarousel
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
        };

        List<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard> expectedCards =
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Media = new()
                {
                    Type =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Media = new()
                {
                    Type =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
                Title = "title",
            },
        ];
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth
        > expectedWidth = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small;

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarousel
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarousel>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarousel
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarousel>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard> expectedCards =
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Media = new()
                {
                    Type =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                        Payload = "payload",
                        Phone = "phone",
                        Size =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                ],
                Media = new()
                {
                    Type =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Thumbnail = "https://example.com",
                },
                Title = "title",
            },
        ];
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth
        > expectedWidth = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small;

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarousel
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarousel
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarousel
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarousel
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarousel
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarousel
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                            Payload = "payload",
                            Phone = "phone",
                            Size =
                                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        },
                    ],
                    Media = new()
                    {
                        Type =
                            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                        Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Thumbnail = "https://example.com",
                    },
                    Title = "title",
                },
            ],
            Width = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageCarousel copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselCardTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Media = new()
            {
                Type =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        string expectedBody = "body";
        List<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton> expectedButtons =
        [
            new()
            {
                Label = "x",
                Type =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                Payload = "payload",
                Phone = "phone",
                Size =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        ];
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia expectedMedia = new()
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Media = new()
            {
                Type =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Media = new()
            {
                Type =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedBody = "body";
        List<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton> expectedButtons =
        [
            new()
            {
                Label = "x",
                Type =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                Payload = "payload",
                Phone = "phone",
                Size =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        ];
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia expectedMedia = new()
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Media = new()
            {
                Type =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard { };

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard
        {
            Body = "body",
            Buttons =
            [
                new()
                {
                    Label = "x",
                    Type =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
                    Payload = "payload",
                    Phone = "phone",
                    Size =
                        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
                    Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            ],
            Media = new()
            {
                Type =
                    Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
                Url = JsonSerializer.Deserialize<JsonElement>("{}"),
                Thumbnail = "https://example.com",
            },
            Title = "title",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCard copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string expectedLabel = "x";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType
        > expectedType =
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply;
        string expectedCode = "code";
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent expectedEvent =
            new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            };
        string expectedFlowID = "269125115713";
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation expectedLocation =
            new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen
        > expectedOpen =
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize
        > expectedSize =
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full;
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedLabel = "x";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType
        > expectedType =
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply;
        string expectedCode = "code";
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent expectedEvent =
            new()
            {
                End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Title = "title",
                Body = "body",
            };
        string expectedFlowID = "269125115713";
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation expectedLocation =
            new()
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen
        > expectedOpen =
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser;
        string expectedPayload = "payload";
        string expectedPhone = "phone";
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize
        > expectedSize =
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full;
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton
        {
            Label = "x",
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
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
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
            Payload = "payload",
            Phone = "phone",
            Size = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButton copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Url)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Call)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.CopyCode)]
    [InlineData(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.ShareLocation
    )]
    [InlineData(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.ViewLocation
    )]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Calendar)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Flow)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Url)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Call)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.CopyCode)]
    [InlineData(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.ShareLocation
    )]
    [InlineData(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.ViewLocation
    )]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Calendar)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Flow)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType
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
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent>(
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent
        {
            End = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Start = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Title = "title",
            Body = "body",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };

        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude expectedLatitude =
            -90;
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude expectedLongitude =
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
            new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude expectedLatitude =
            -90;
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude expectedLongitude =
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
            new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation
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
            new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation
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
            new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation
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
            new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation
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
            new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation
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
            new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation
            {
                Latitude = -90,
                Longitude = -180,
                Address = "address",
                Name = "name",
            };

        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitudeTest
    : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude value =
            -90;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude value =
            -90;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitudeTest
    : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude value =
            -180;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude value =
            -180;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpenTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Webview)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Webview)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen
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
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSizeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Half)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Tall)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Half)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Tall)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize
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
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType
        > expectedType =
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image;
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl expectedUrl =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedThumbnail, model.Thumbnail);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType
        > expectedType =
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image;
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl expectedUrl =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedThumbnail, deserialized.Thumbnail);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(model.Thumbnail);
        Assert.False(model.RawData.ContainsKey("thumbnail"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),

            // Null should be interpreted as omitted for these properties
            Thumbnail = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Video)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Audio)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Document)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Animation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Sticker)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Voice)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.VideoNote)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.LivePhoto)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Video)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Audio)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Document)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Animation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Sticker)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Voice)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.VideoNote)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.LivePhoto)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType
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
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrlTest : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageCarouselWidthTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Medium)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Medium)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageCarouselWidth>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageContactTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageContact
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageContact
        {
            Name = "name",
            Phone = "phone",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageContact>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageContact
        {
            Name = "name",
            Phone = "phone",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageContact>(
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageContact
        {
            Name = "name",
            Phone = "phone",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageContact
        {
            Name = "name",
        };

        Assert.Null(model.Phone);
        Assert.False(model.RawData.ContainsKey("phone"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageContact
        {
            Name = "name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageContact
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageContact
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageContact
        {
            Name = "name",
            Phone = "phone",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageContact copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageFormatTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageFormat.Plain)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageFormat.Markdown)]
    public void Validation_Works(Templates::TemplateUpdateParamsDefinitionStlMessageFormat rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageFormat> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageFormat>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageFormat.Plain)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageFormat.Markdown)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageFormat rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageFormat> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageFormat>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageFormat>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageFormat>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageLinkTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLink
        {
            Url = "https://example.com",
        };

        string expectedUrl = "https://example.com";

        Assert.Equal(expectedUrl, model.Url);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLink
        {
            Url = "https://example.com",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageLink>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLink
        {
            Url = "https://example.com",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageLink>(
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLink
        {
            Url = "https://example.com",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLink
        {
            Url = "https://example.com",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageLink copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageListTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageList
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

        List<Templates::TemplateUpdateParamsDefinitionStlMessageListSection> expectedSections =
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageList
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
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageList>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageList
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
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageList>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<Templates::TemplateUpdateParamsDefinitionStlMessageListSection> expectedSections =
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageList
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageList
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

        Templates::TemplateUpdateParamsDefinitionStlMessageList copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageListSectionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSection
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

        List<Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem> expectedItems =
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSection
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
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageListSection>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSection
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
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageListSection>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem> expectedItems =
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSection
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSection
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSection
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSection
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSection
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSection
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

        Templates::TemplateUpdateParamsDefinitionStlMessageListSection copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageListSectionItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem>(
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem
        {
            ID = "id",
            Title = "title",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageListSectionItem copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageLocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageLocationLatitude expectedLatitude = -90;
        Templates::TemplateUpdateParamsDefinitionStlMessageLocationLongitude expectedLongitude =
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageLocation>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageLocation>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        Templates::TemplateUpdateParamsDefinitionStlMessageLocationLatitude expectedLatitude = -90;
        Templates::TemplateUpdateParamsDefinitionStlMessageLocationLongitude expectedLongitude =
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLocation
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLocation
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLocation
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLocation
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageLocation
        {
            Latitude = -90,
            Longitude = -180,
            Address = "address",
            Name = "name",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageLocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageLocationLatitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageLocationLatitude value = -90;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageLocationLatitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageLocationLatitude value = -90;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageLocationLatitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageLocationLatitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageLocationLongitudeTest : TestBase
{
    [Fact]
    public void DoubleValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageLocationLongitude value = -180;
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageLocationLongitude value =
            "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageLocationLongitude value = -180;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageLocationLongitude value =
            "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageLocationLongitude>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageMediaTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageMediaType> expectedType =
            Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image;
        Templates::TemplateUpdateParamsDefinitionStlMessageMediaUrl expectedUrl =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedThumbnail, model.Thumbnail);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageMedia>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageMedia>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageMediaType> expectedType =
            Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image;
        Templates::TemplateUpdateParamsDefinitionStlMessageMediaUrl expectedUrl =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedThumbnail = "https://example.com";

        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedThumbnail, deserialized.Thumbnail);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(model.Thumbnail);
        Assert.False(model.RawData.ContainsKey("thumbnail"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),

            // Null should be interpreted as omitted for these properties
            Thumbnail = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageMedia
        {
            Type = Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
            Url = JsonSerializer.Deserialize<JsonElement>("{}"),
            Thumbnail = "https://example.com",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageMedia copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageMediaTypeTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Video)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Audio)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Document)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Animation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Sticker)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Voice)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.VideoNote)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.LivePhoto)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageMediaType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageMediaType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageMediaType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Image)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Video)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Audio)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Document)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Animation)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Sticker)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.Voice)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.VideoNote)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageMediaType.LivePhoto)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageMediaType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageMediaType> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageMediaType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageMediaType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageMediaType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageMediaUrlTest : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageMediaUrl value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageMediaUrl value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageMediaUrl value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageMediaUrl>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageMediaUrl value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageMediaUrl>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageOfferTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageOffer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        bool expectedCountdown = true;
        Templates::TemplateUpdateParamsDefinitionStlMessageOfferExpiry expectedExpiry =
            JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedCountdown, model.Countdown);
        Assert.Equal(expectedExpiry, model.Expiry);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageOffer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageOffer>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageOffer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageOffer>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        bool expectedCountdown = true;
        Templates::TemplateUpdateParamsDefinitionStlMessageOfferExpiry expectedExpiry =
            JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedCountdown, deserialized.Countdown);
        Assert.Equal(expectedExpiry, deserialized.Expiry);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageOffer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageOffer { };

        Assert.Null(model.Countdown);
        Assert.False(model.RawData.ContainsKey("countdown"));
        Assert.Null(model.Expiry);
        Assert.False(model.RawData.ContainsKey("expiry"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageOffer { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageOffer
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageOffer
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageOffer
        {
            Countdown = true,
            Expiry = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageOffer copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageOfferExpiryTest : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageOfferExpiry value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void StringValidationWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageOfferExpiry value = "{{1690260571}}";
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageOfferExpiry value =
            JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageOfferExpiry>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Templates::TemplateUpdateParamsDefinitionStlMessageOfferExpiry value = "{{1690260571}}";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageOfferExpiry>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageTemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplate
        {
            Category =
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
            Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory
        > expectedCategory =
            Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing;
        string expectedName = "name";
        Dictionary<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplate
        {
            Category =
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageTemplate>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplate
        {
            Category =
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageTemplate>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory
        > expectedCategory =
            Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing;
        string expectedName = "name";
        Dictionary<
            string,
            Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplate
        {
            Category =
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplate { };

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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplate { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplate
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplate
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplate
        {
            Category =
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
            Name = "name",
            Variables = new Dictionary<
                string,
                Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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

        Templates::TemplateUpdateParamsDefinitionStlMessageTemplate copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageTemplateCategoryTest : TestBase
{
    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Utility)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Authentication)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Utility)]
    [InlineData(Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Authentication)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Templates::TemplateUpdateParamsDefinitionStlMessageTemplateCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem>(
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
        {
            Example = "example",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
        var model = new Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        Templates::TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}
