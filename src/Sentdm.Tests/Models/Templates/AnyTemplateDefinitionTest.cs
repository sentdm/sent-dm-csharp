using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Templates = Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class AnyTemplateDefinitionTest : TestBase
{
    [Fact]
    public void TemplateDefinitionValidationWorks()
    {
        Templates::AnyTemplateDefinition value = new Templates::TemplateDefinition()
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
        Templates::AnyTemplateDefinition value = new Templates::StlDocument()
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
    public void TemplateDefinitionSerializationRoundtripWorks()
    {
        Templates::AnyTemplateDefinition value = new Templates::TemplateDefinition()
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
        var deserialized = JsonSerializer.Deserialize<Templates::AnyTemplateDefinition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StlDocumentSerializationRoundtripWorks()
    {
        Templates::AnyTemplateDefinition value = new Templates::StlDocument()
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
        var deserialized = JsonSerializer.Deserialize<Templates::AnyTemplateDefinition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
