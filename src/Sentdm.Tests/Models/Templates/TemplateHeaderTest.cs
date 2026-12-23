using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateHeaderTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateHeader
        {
            ExampleUrl = "https://example.com",Location = new TemplateHeaderLocation(

            )
            {
                Address = "x",
                Latitude = "x",
                Longitude = "x",
                Name = "x",
            },StaticResource = true,Template = "template",Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };

        string expectedExampleUrl = "https://example.com";
        Location expectedLocation = new TemplateHeaderLocation()
        {
            Address = "x",
            Latitude = "x",
            Longitude = "x",
            Name = "x",
        };
        bool expectedStaticResource = true;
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

        Assert.Equal(expectedExampleUrl, model.ExampleUrl);
        Assert.Equal(expectedLocation, model.Location);
        Assert.Equal(expectedStaticResource, model.StaticResource);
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
        var model = new TemplateHeader
        {
            ExampleUrl = "https://example.com",Location = new TemplateHeaderLocation(

            )
            {
                Address = "x",
                Latitude = "x",
                Longitude = "x",
                Name = "x",
            },StaticResource = true,Template = "template",Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateHeader>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateHeader
        {
            ExampleUrl = "https://example.com",Location = new TemplateHeaderLocation(

            )
            {
                Address = "x",
                Latitude = "x",
                Longitude = "x",
                Name = "x",
            },StaticResource = true,Template = "template",Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateHeader>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedExampleUrl = "https://example.com";
        Location expectedLocation = new TemplateHeaderLocation()
        {
            Address = "x",
            Latitude = "x",
            Longitude = "x",
            Name = "x",
        };
        bool expectedStaticResource = true;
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

        Assert.Equal(expectedExampleUrl, deserialized.ExampleUrl);
        Assert.Equal(expectedLocation, deserialized.Location);
        Assert.Equal(expectedStaticResource, deserialized.StaticResource);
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
        var model = new TemplateHeader
        {
            ExampleUrl = "https://example.com",Location = new TemplateHeaderLocation(

            )
            {
                Address = "x",
                Latitude = "x",
                Longitude = "x",
                Name = "x",
            },StaticResource = true,Template = "template",Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateHeader
        {
            ExampleUrl = "https://example.com",Location = new TemplateHeaderLocation(

            )
            {
                Address = "x",
                Latitude = "x",
                Longitude = "x",
                Name = "x",
            },Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };

        Assert.Null(model.StaticResource);
        Assert.False(model.RawData.ContainsKey("static_resource"));Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateHeader
        {
            ExampleUrl = "https://example.com",Location = new TemplateHeaderLocation(

            )
            {
                Address = "x",
                Latitude = "x",
                Longitude = "x",
                Name = "x",
            },Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TemplateHeader
        {
            ExampleUrl = "https://example.com",Location = new TemplateHeaderLocation(

            )
            {
                Address = "x",
                Latitude = "x",
                Longitude = "x",
                Name = "x",
            },Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],

            // Null should be interpreted as omitted for these properties
            StaticResource = null,Template = null,
        };

        Assert.Null(model.StaticResource);
        Assert.False(model.RawData.ContainsKey("static_resource"));Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateHeader
        {
            ExampleUrl = "https://example.com",Location = new TemplateHeaderLocation(

            )
            {
                Address = "x",
                Latitude = "x",
                Longitude = "x",
                Name = "x",
            },Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],

            // Null should be interpreted as omitted for these properties
            StaticResource = null,Template = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateHeader
        {
            StaticResource = true,Template = "template",
        };

        Assert.Null(model.ExampleUrl);
        Assert.False(model.RawData.ContainsKey("example_url"));Assert.Null(model.Location);
        Assert.False(model.RawData.ContainsKey("location"));Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateHeader
        {
            StaticResource = true,Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplateHeader
        {
            StaticResource = true,Template = "template",

            ExampleUrl = null,Location = null,Type = null,Variables = null,
        };

        Assert.Null(model.ExampleUrl);
        Assert.True(model.RawData.ContainsKey("example_url"));Assert.Null(model.Location);
        Assert.True(model.RawData.ContainsKey("location"));Assert.Null(model.Type);
        Assert.True(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.True(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateHeader
        {
            StaticResource = true,Template = "template",

            ExampleUrl = null,Location = null,Type = null,Variables = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateHeader
        {
            ExampleUrl = "https://example.com",Location = new TemplateHeaderLocation(

            )
            {
                Address = "x",
                Latitude = "x",
                Longitude = "x",
                Name = "x",
            },StaticResource = true,Template = "template",Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };

        TemplateHeader copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class LocationTest : TestBase
{
    [Fact]
    public void TemplateHeaderValidationWorks()
    {
        Location value = new TemplateHeaderLocation()
        {
            Address = "x",
            Latitude = "x",
            Longitude = "x",
            Name = "x",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Location value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void TemplateHeaderSerializationRoundtripWorks()
    {
        Location value = new TemplateHeaderLocation()
        {
            Address = "x",
            Latitude = "x",
            Longitude = "x",
            Name = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Location>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Location value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Location>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}