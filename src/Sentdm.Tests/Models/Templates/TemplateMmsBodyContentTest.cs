using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateMmsBodyContentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateMmsBodyContent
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
            ],Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",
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
        List<TemplateMediaItem> expectedMedia =
        [
            new()
            {
                MediaType = "mediaType",
                Url = "https://example.com",
            },
        ];
        string expectedSubject = "subject";

        Assert.Equal(expectedTemplate, model.Template);
        Assert.Equal(expectedType, model.Type);
        Assert.NotNull(model.Variables);
        Assert.Equal(expectedVariables.Count, model.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.Equal(expectedVariables[i], model.Variables[i]);
        }
        Assert.NotNull(model.Media);
        Assert.Equal(expectedMedia.Count, model.Media.Count);
        for (int i = 0; i < expectedMedia.Count; i++)
        {
            Assert.Equal(expectedMedia[i], model.Media[i]);
        }
        Assert.Equal(expectedSubject, model.Subject);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateMmsBodyContent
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
            ],Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateMmsBodyContent>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateMmsBodyContent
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
            ],Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateMmsBodyContent>(element, ModelBase.SerializerOptions);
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
        List<TemplateMediaItem> expectedMedia =
        [
            new()
            {
                MediaType = "mediaType",
                Url = "https://example.com",
            },
        ];
        string expectedSubject = "subject";

        Assert.Equal(expectedTemplate, deserialized.Template);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.NotNull(deserialized.Variables);
        Assert.Equal(expectedVariables.Count, deserialized.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.Equal(expectedVariables[i], deserialized.Variables[i]);
        }
        Assert.NotNull(deserialized.Media);
        Assert.Equal(expectedMedia.Count, deserialized.Media.Count);
        for (int i = 0; i < expectedMedia.Count; i++)
        {
            Assert.Equal(expectedMedia[i], deserialized.Media[i]);
        }
        Assert.Equal(expectedSubject, deserialized.Subject);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateMmsBodyContent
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
            ],Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateMmsBodyContent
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
            ],Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateMmsBodyContent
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
            ],Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TemplateMmsBodyContent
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
            ],Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateMmsBodyContent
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
            ],Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateMmsBodyContent
        {
            Template = "template",
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));Assert.Null(model.Media);
        Assert.False(model.RawData.ContainsKey("media"));Assert.Null(model.Subject);
        Assert.False(model.RawData.ContainsKey("subject"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateMmsBodyContent
        {
            Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplateMmsBodyContent
        {
            Template = "template",

            Type = null,Variables = null,Media = null,Subject = null,
        };

        Assert.Null(model.Type);
        Assert.True(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.True(model.RawData.ContainsKey("variables"));Assert.Null(model.Media);
        Assert.True(model.RawData.ContainsKey("media"));Assert.Null(model.Subject);
        Assert.True(model.RawData.ContainsKey("subject"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateMmsBodyContent
        {
            Template = "template",

            Type = null,Variables = null,Media = null,Subject = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateMmsBodyContent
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
            ],Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",
        };

        TemplateMmsBodyContent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateMmsBodyContentIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1
        {
            Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",Template = "template",
        };

        List<TemplateMediaItem> expectedMedia =
        [
            new()
            {
                MediaType = "mediaType",
                Url = "https://example.com",
            },
        ];
        string expectedSubject = "subject";
        string expectedTemplate = "template";

        Assert.NotNull(model.Media);
        Assert.Equal(expectedMedia.Count, model.Media.Count);
        for (int i = 0; i < expectedMedia.Count; i++)
        {
            Assert.Equal(expectedMedia[i], model.Media[i]);
        }
        Assert.Equal(expectedSubject, model.Subject);
        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1
        {
            Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",Template = "template",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateMmsBodyContentIntersectionMember1>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1
        {
            Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",Template = "template",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateMmsBodyContentIntersectionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        List<TemplateMediaItem> expectedMedia =
        [
            new()
            {
                MediaType = "mediaType",
                Url = "https://example.com",
            },
        ];
        string expectedSubject = "subject";
        string expectedTemplate = "template";

        Assert.NotNull(deserialized.Media);
        Assert.Equal(expectedMedia.Count, deserialized.Media.Count);
        for (int i = 0; i < expectedMedia.Count; i++)
        {
            Assert.Equal(expectedMedia[i], deserialized.Media[i]);
        }
        Assert.Equal(expectedSubject, deserialized.Subject);
        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1
        {
            Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1
        {
            Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1
        {
            Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1
        {
            Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1
        {
            Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1
        {
            Template = "template",
        };

        Assert.Null(model.Media);
        Assert.False(model.RawData.ContainsKey("media"));Assert.Null(model.Subject);
        Assert.False(model.RawData.ContainsKey("subject"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1
        {
            Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1
        {
            Template = "template",

            Media = null,Subject = null,
        };

        Assert.Null(model.Media);
        Assert.True(model.RawData.ContainsKey("media"));Assert.Null(model.Subject);
        Assert.True(model.RawData.ContainsKey("subject"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1
        {
            Template = "template",

            Media = null,Subject = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1
        {
            Media =
            [
                new()
                {
                    MediaType = "mediaType",
                    Url = "https://example.com",
                },
            ],Subject = "subject",Template = "template",
        };

        TemplateMmsBodyContentIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}