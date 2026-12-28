using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class StlTemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new StlTemplate
        {
            Category = Category.Marketing,
            Name = "name",
            Variables = new Dictionary<string, VariablesItem>()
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

        ApiEnum<string, Category> expectedCategory = Category.Marketing;
        string expectedName = "name";
        Dictionary<string, VariablesItem> expectedVariables = new()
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
        var model = new StlTemplate
        {
            Category = Category.Marketing,
            Name = "name",
            Variables = new Dictionary<string, VariablesItem>()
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
        var deserialized = JsonSerializer.Deserialize<StlTemplate>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new StlTemplate
        {
            Category = Category.Marketing,
            Name = "name",
            Variables = new Dictionary<string, VariablesItem>()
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
        var deserialized = JsonSerializer.Deserialize<StlTemplate>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Category> expectedCategory = Category.Marketing;
        string expectedName = "name";
        Dictionary<string, VariablesItem> expectedVariables = new()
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
        var model = new StlTemplate
        {
            Category = Category.Marketing,
            Name = "name",
            Variables = new Dictionary<string, VariablesItem>()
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
        var model = new StlTemplate { };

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
        var model = new StlTemplate { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new StlTemplate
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
        var model = new StlTemplate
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
        var model = new StlTemplate
        {
            Category = Category.Marketing,
            Name = "name",
            Variables = new Dictionary<string, VariablesItem>()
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

        StlTemplate copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CategoryTest : TestBase
{
    [Theory]
    [InlineData(Category.Marketing)]
    [InlineData(Category.Utility)]
    [InlineData(Category.Authentication)]
    public void Validation_Works(Category rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Category> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Category>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Category.Marketing)]
    [InlineData(Category.Utility)]
    [InlineData(Category.Authentication)]
    public void SerializationRoundtrip_Works(Category rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Category> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Category>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Category>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Category>>(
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
        var model = new VariablesItem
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
        var model = new VariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<VariablesItem>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new VariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<VariablesItem>(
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
        var model = new VariablesItem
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
        var model = new VariablesItem { Example = "example" };

        Assert.Null(model.Default);
        Assert.False(model.RawData.ContainsKey("default"));
        Assert.Null(model.Pattern);
        Assert.False(model.RawData.ContainsKey("pattern"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new VariablesItem { Example = "example" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new VariablesItem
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
        var model = new VariablesItem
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
        var model = new VariablesItem
        {
            Example = "example",
            Default = "default",
            Pattern = "x",
        };

        VariablesItem copied = new(model);

        Assert.Equal(model, copied);
    }
}
