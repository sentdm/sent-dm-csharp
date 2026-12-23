using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateBodyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateBody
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
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                Media =
                [
                    new()
                    {
                        MediaType = "mediaType",
                        Url = "https://example.com",
                    },
                ],
                Subject = "subject",
            },MultiChannel = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Rcs = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Sms = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Whatsapp = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },
        };

        TemplateMmsBodyContent expectedMms = new()
        {
            Template = "template",
            Type = "type",
            Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
            Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],
            Subject = "subject",
        };
        MultiChannel expectedMultiChannel = new()
        {
            Template = "x",
            Type = "type",
            Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };
        Rcs expectedRcs = new()
        {
            Template = "x",
            Type = "type",
            Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };
        Sms expectedSms = new()
        {
            Template = "x",
            Type = "type",
            Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };
        Whatsapp expectedWhatsapp = new()
        {
            Template = "x",
            Type = "type",
            Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        Assert.Equal(expectedMms, model.Mms);
        Assert.Equal(expectedMultiChannel, model.MultiChannel);
        Assert.Equal(expectedRcs, model.Rcs);
        Assert.Equal(expectedSms, model.Sms);
        Assert.Equal(expectedWhatsapp, model.Whatsapp);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateBody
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
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                Media =
                [
                    new()
                    {
                        MediaType = "mediaType",
                        Url = "https://example.com",
                    },
                ],
                Subject = "subject",
            },MultiChannel = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Rcs = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Sms = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Whatsapp = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateBody>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateBody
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
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                Media =
                [
                    new()
                    {
                        MediaType = "mediaType",
                        Url = "https://example.com",
                    },
                ],
                Subject = "subject",
            },MultiChannel = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Rcs = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Sms = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Whatsapp = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateBody>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        TemplateMmsBodyContent expectedMms = new()
        {
            Template = "template",
            Type = "type",
            Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
            Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],
            Subject = "subject",
        };
        MultiChannel expectedMultiChannel = new()
        {
            Template = "x",
            Type = "type",
            Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };
        Rcs expectedRcs = new()
        {
            Template = "x",
            Type = "type",
            Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };
        Sms expectedSms = new()
        {
            Template = "x",
            Type = "type",
            Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };
        Whatsapp expectedWhatsapp = new()
        {
            Template = "x",
            Type = "type",
            Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        Assert.Equal(expectedMms, deserialized.Mms);
        Assert.Equal(expectedMultiChannel, deserialized.MultiChannel);
        Assert.Equal(expectedRcs, deserialized.Rcs);
        Assert.Equal(expectedSms, deserialized.Sms);
        Assert.Equal(expectedWhatsapp, deserialized.Whatsapp);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateBody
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
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                Media =
                [
                    new()
                    {
                        MediaType = "mediaType",
                        Url = "https://example.com",
                    },
                ],
                Subject = "subject",
            },MultiChannel = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Rcs = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Sms = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Whatsapp = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateBody
        {

        };

        Assert.Null(model.Mms);
        Assert.False(model.RawData.ContainsKey("mms"));Assert.Null(model.MultiChannel);
        Assert.False(model.RawData.ContainsKey("multiChannel"));Assert.Null(model.Rcs);
        Assert.False(model.RawData.ContainsKey("rcs"));Assert.Null(model.Sms);
        Assert.False(model.RawData.ContainsKey("sms"));Assert.Null(model.Whatsapp);
        Assert.False(model.RawData.ContainsKey("whatsapp"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateBody
        {

        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplateBody
        {


            Mms = null,MultiChannel = null,Rcs = null,Sms = null,Whatsapp = null,
        };

        Assert.Null(model.Mms);
        Assert.True(model.RawData.ContainsKey("mms"));Assert.Null(model.MultiChannel);
        Assert.True(model.RawData.ContainsKey("multiChannel"));Assert.Null(model.Rcs);
        Assert.True(model.RawData.ContainsKey("rcs"));Assert.Null(model.Sms);
        Assert.True(model.RawData.ContainsKey("sms"));Assert.Null(model.Whatsapp);
        Assert.True(model.RawData.ContainsKey("whatsapp"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateBody
        {


            Mms = null,MultiChannel = null,Rcs = null,Sms = null,Whatsapp = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateBody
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
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
                Media =
                [
                    new()
                    {
                        MediaType = "mediaType",
                        Url = "https://example.com",
                    },
                ],
                Subject = "subject",
            },MultiChannel = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Rcs = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Sms = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },Whatsapp = new()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new()
                    {
                        Name = "x",
                        Props = new()
                        {
                            Alt = "alt",
                            MediaType = "x",
                            Regex = "regex",
                            Sample = "x",
                            ShortUrl = "shortUrl",
                            Url = "x",
                            VariableType = "x",
                        },
                        Type = "x",
                        ID = 0,
                    },
                ],
            },
        };

        TemplateBody copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MultiChannelTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MultiChannel
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new()
            {
                Name = "x",
                Props = new()
                {
                    Alt = "alt",
                    MediaType = "x",
                    Regex = "regex",
                    Sample = "x",
                    ShortUrl = "shortUrl",
                    Url = "x",
                    VariableType = "x",
                },
                Type = "x",
                ID = 0,
            },
        ];

        Assert.Equal(expectedTemplate, model.Template);
        Assert.Equal(expectedType, model.Type);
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
        var model = new MultiChannel
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MultiChannel>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MultiChannel
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MultiChannel>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new()
            {
                Name = "x",
                Props = new()
                {
                    Alt = "alt",
                    MediaType = "x",
                    Regex = "regex",
                    Sample = "x",
                    ShortUrl = "shortUrl",
                    Url = "x",
                    VariableType = "x",
                },
                Type = "x",
                ID = 0,
            },
        ];

        Assert.Equal(expectedTemplate, deserialized.Template);
        Assert.Equal(expectedType, deserialized.Type);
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
        var model = new MultiChannel
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MultiChannel
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new MultiChannel
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new MultiChannel
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MultiChannel
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MultiChannel
        {
            Template = "template",
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new MultiChannel
        {
            Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new MultiChannel
        {
            Template = "template",

            Type = null,Variables = null,
        };

        Assert.Null(model.Type);
        Assert.True(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.True(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MultiChannel
        {
            Template = "template",

            Type = null,Variables = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MultiChannel
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        MultiChannel copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class IntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new IntersectionMember1
        {
            Template = "x",
        };

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new IntersectionMember1
        {
            Template = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new IntersectionMember1
        {
            Template = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new IntersectionMember1
        {
            Template = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new IntersectionMember1
        {
            Template = "x",
        };

        IntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RcsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Rcs
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new()
            {
                Name = "x",
                Props = new()
                {
                    Alt = "alt",
                    MediaType = "x",
                    Regex = "regex",
                    Sample = "x",
                    ShortUrl = "shortUrl",
                    Url = "x",
                    VariableType = "x",
                },
                Type = "x",
                ID = 0,
            },
        ];

        Assert.Equal(expectedTemplate, model.Template);
        Assert.Equal(expectedType, model.Type);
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
        var model = new Rcs
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Rcs>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Rcs
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Rcs>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new()
            {
                Name = "x",
                Props = new()
                {
                    Alt = "alt",
                    MediaType = "x",
                    Regex = "regex",
                    Sample = "x",
                    ShortUrl = "shortUrl",
                    Url = "x",
                    VariableType = "x",
                },
                Type = "x",
                ID = 0,
            },
        ];

        Assert.Equal(expectedTemplate, deserialized.Template);
        Assert.Equal(expectedType, deserialized.Type);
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
        var model = new Rcs
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Rcs
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Rcs
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Rcs
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Rcs
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Rcs
        {
            Template = "template",
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Rcs
        {
            Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Rcs
        {
            Template = "template",

            Type = null,Variables = null,
        };

        Assert.Null(model.Type);
        Assert.True(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.True(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Rcs
        {
            Template = "template",

            Type = null,Variables = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Rcs
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        Rcs copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RcsIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new RcsIntersectionMember1
        {
            Template = "x",
        };

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new RcsIntersectionMember1
        {
            Template = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RcsIntersectionMember1>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new RcsIntersectionMember1
        {
            Template = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RcsIntersectionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new RcsIntersectionMember1
        {
            Template = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new RcsIntersectionMember1
        {
            Template = "x",
        };

        RcsIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SmsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Sms
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new()
            {
                Name = "x",
                Props = new()
                {
                    Alt = "alt",
                    MediaType = "x",
                    Regex = "regex",
                    Sample = "x",
                    ShortUrl = "shortUrl",
                    Url = "x",
                    VariableType = "x",
                },
                Type = "x",
                ID = 0,
            },
        ];

        Assert.Equal(expectedTemplate, model.Template);
        Assert.Equal(expectedType, model.Type);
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
        var model = new Sms
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Sms>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Sms
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Sms>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new()
            {
                Name = "x",
                Props = new()
                {
                    Alt = "alt",
                    MediaType = "x",
                    Regex = "regex",
                    Sample = "x",
                    ShortUrl = "shortUrl",
                    Url = "x",
                    VariableType = "x",
                },
                Type = "x",
                ID = 0,
            },
        ];

        Assert.Equal(expectedTemplate, deserialized.Template);
        Assert.Equal(expectedType, deserialized.Type);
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
        var model = new Sms
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Sms
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Sms
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Sms
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Sms
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Sms
        {
            Template = "template",
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Sms
        {
            Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Sms
        {
            Template = "template",

            Type = null,Variables = null,
        };

        Assert.Null(model.Type);
        Assert.True(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.True(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Sms
        {
            Template = "template",

            Type = null,Variables = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Sms
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        Sms copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SmsIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SmsIntersectionMember1
        {
            Template = "x",
        };

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SmsIntersectionMember1
        {
            Template = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SmsIntersectionMember1>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SmsIntersectionMember1
        {
            Template = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SmsIntersectionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SmsIntersectionMember1
        {
            Template = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SmsIntersectionMember1
        {
            Template = "x",
        };

        SmsIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class WhatsappTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Whatsapp
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new()
            {
                Name = "x",
                Props = new()
                {
                    Alt = "alt",
                    MediaType = "x",
                    Regex = "regex",
                    Sample = "x",
                    ShortUrl = "shortUrl",
                    Url = "x",
                    VariableType = "x",
                },
                Type = "x",
                ID = 0,
            },
        ];

        Assert.Equal(expectedTemplate, model.Template);
        Assert.Equal(expectedType, model.Type);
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
        var model = new Whatsapp
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Whatsapp>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Whatsapp
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Whatsapp>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new()
            {
                Name = "x",
                Props = new()
                {
                    Alt = "alt",
                    MediaType = "x",
                    Regex = "regex",
                    Sample = "x",
                    ShortUrl = "shortUrl",
                    Url = "x",
                    VariableType = "x",
                },
                Type = "x",
                ID = 0,
            },
        ];

        Assert.Equal(expectedTemplate, deserialized.Template);
        Assert.Equal(expectedType, deserialized.Type);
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
        var model = new Whatsapp
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Whatsapp
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Whatsapp
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Whatsapp
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Whatsapp
        {
            Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Whatsapp
        {
            Template = "template",
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Whatsapp
        {
            Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Whatsapp
        {
            Template = "template",

            Type = null,Variables = null,
        };

        Assert.Null(model.Type);
        Assert.True(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.True(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Whatsapp
        {
            Template = "template",

            Type = null,Variables = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Whatsapp
        {
            Template = "template",Type = "type",Variables =
            [
                new()
                {
                    Name = "x",
                    Props = new()
                    {
                        Alt = "alt",
                        MediaType = "x",
                        Regex = "regex",
                        Sample = "x",
                        ShortUrl = "shortUrl",
                        Url = "x",
                        VariableType = "x",
                    },
                    Type = "x",
                    ID = 0,
                },
            ],
        };

        Whatsapp copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class WhatsappIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new WhatsappIntersectionMember1
        {
            Template = "x",
        };

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new WhatsappIntersectionMember1
        {
            Template = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WhatsappIntersectionMember1>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new WhatsappIntersectionMember1
        {
            Template = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WhatsappIntersectionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new WhatsappIntersectionMember1
        {
            Template = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new WhatsappIntersectionMember1
        {
            Template = "x",
        };

        WhatsappIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}