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
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
                },
            ],Subject = "subject",
        };

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new TemplateVariableUnionMember0()
            {
                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                Type = TemplateVariableUnionMember0Type.Variable,
                ID = 0,
                Name = "x",
            },
        ];
        List<TemplateMediaItem> expectedMedia =
        [
            new()
            {
                Url = "https://example.com",
                MediaType = MediaType.Image,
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
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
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
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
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
            new TemplateVariableUnionMember0()
            {
                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                Type = TemplateVariableUnionMember0Type.Variable,
                ID = 0,
                Name = "x",
            },
        ];
        List<TemplateMediaItem> expectedMedia =
        [
            new()
            {
                Url = "https://example.com",
                MediaType = MediaType.Image,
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
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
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
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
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
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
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
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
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
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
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
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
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
    public void TemplateMmsBodyContentIntersectionMember1TemplateValidationWorks(

    )
    {
        TemplateMmsBodyContentIntersectionMember1 value = new TemplateMmsBodyContentIntersectionMember1Template(
            "P"
        );
        value.Validate();
    }

    [Fact]
    public void TemplateMmsBodyContentIntersectionMember1MediaValidationWorks()
    {
        TemplateMmsBodyContentIntersectionMember1 value = new TemplateMmsBodyContentIntersectionMember1Media(

            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ]
        );
        value.Validate();
    }

    [Fact]
    public void TemplateMmsBodyContentIntersectionMember1TemplateSerializationRoundtripWorks(

    )
    {
        TemplateMmsBodyContentIntersectionMember1 value = new TemplateMmsBodyContentIntersectionMember1Template(
            "P"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateMmsBodyContentIntersectionMember1>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TemplateMmsBodyContentIntersectionMember1MediaSerializationRoundtripWorks(

    )
    {
        TemplateMmsBodyContentIntersectionMember1 value = new TemplateMmsBodyContentIntersectionMember1Media(

            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateMmsBodyContentIntersectionMember1>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateMmsBodyContentIntersectionMember1TemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1Template
        {
            Template = "P",
        };

        string expectedTemplate = "P";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1Template
        {
            Template = "P",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateMmsBodyContentIntersectionMember1Template>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1Template
        {
            Template = "P",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateMmsBodyContentIntersectionMember1Template>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "P";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1Template
        {
            Template = "P",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1Template
        {
            Template = "P",
        };

        TemplateMmsBodyContentIntersectionMember1Template copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateMmsBodyContentIntersectionMember1MediaTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1Media
        {
            Media =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
        };

        List<JsonElement> expectedMedia =
        [
            JsonSerializer.Deserialize<JsonElement>("{}")
        ];

        Assert.Equal(expectedMedia.Count, model.Media.Count);
        for (int i = 0; i < expectedMedia.Count; i++)
        {
            Assert.True(JsonElement.DeepEquals(expectedMedia[i], model.Media[i]));
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1Media
        {
            Media =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateMmsBodyContentIntersectionMember1Media>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1Media
        {
            Media =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateMmsBodyContentIntersectionMember1Media>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        List<JsonElement> expectedMedia =
        [
            JsonSerializer.Deserialize<JsonElement>("{}")
        ];

        Assert.Equal(expectedMedia.Count, deserialized.Media.Count);
        for (int i = 0; i < expectedMedia.Count; i++)
        {
            Assert.True(JsonElement.DeepEquals(expectedMedia[i], deserialized.Media[i]));
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1Media
        {
            Media =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateMmsBodyContentIntersectionMember1Media
        {
            Media =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
        };

        TemplateMmsBodyContentIntersectionMember1Media copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class IntersectionMember2Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new IntersectionMember2
        {
            Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
                },
            ],Subject = "subject",Template = "template",
        };

        List<TemplateMediaItem> expectedMedia =
        [
            new()
            {
                Url = "https://example.com",
                MediaType = MediaType.Image,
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
        var model = new IntersectionMember2
        {
            Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
                },
            ],Subject = "subject",Template = "template",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember2>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new IntersectionMember2
        {
            Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
                },
            ],Subject = "subject",Template = "template",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember2>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        List<TemplateMediaItem> expectedMedia =
        [
            new()
            {
                Url = "https://example.com",
                MediaType = MediaType.Image,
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
        var model = new IntersectionMember2
        {
            Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
                },
            ],Subject = "subject",Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new IntersectionMember2
        {
            Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
                },
            ],Subject = "subject",
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new IntersectionMember2
        {
            Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
                },
            ],Subject = "subject",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new IntersectionMember2
        {
            Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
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
        var model = new IntersectionMember2
        {
            Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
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
        var model = new IntersectionMember2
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
        var model = new IntersectionMember2
        {
            Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new IntersectionMember2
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
        var model = new IntersectionMember2
        {
            Template = "template",

            Media = null,Subject = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new IntersectionMember2
        {
            Media =
            [
                new()
                {
                    Url = "https://example.com",
                    MediaType = MediaType.Image,
                },
            ],Subject = "subject",Template = "template",
        };

        IntersectionMember2 copied = new(model);

        Assert.Equal(model, copied);
    }
}