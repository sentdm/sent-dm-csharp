using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateFooterTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateFooter
        {
            Template = "P",Type = "type",Variables =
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

        string expectedTemplate = "P";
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
        var model = new TemplateFooter
        {
            Template = "P",Type = "type",Variables =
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
        var deserialized = JsonSerializer.Deserialize<TemplateFooter>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateFooter
        {
            Template = "P",Type = "type",Variables =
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
        var deserialized = JsonSerializer.Deserialize<TemplateFooter>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "P";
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
        var model = new TemplateFooter
        {
            Template = "P",Type = "type",Variables =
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
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateFooter
        {
            Template = "P",
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateFooter
        {
            Template = "P",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplateFooter
        {
            Template = "P",

            Type = null,Variables = null,
        };

        Assert.Null(model.Type);
        Assert.True(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.True(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateFooter
        {
            Template = "P",

            Type = null,Variables = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateFooter
        {
            Template = "P",Type = "type",Variables =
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

        TemplateFooter copied = new(model);

        Assert.Equal(model, copied);
    }
}