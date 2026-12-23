using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateVariableTest : TestBase
{
    [Fact]
    public void TemplateVariableUnionMember0ValidationWorks()
    {
        TemplateVariable value = new TemplateVariableUnionMember0()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = TemplateVariableUnionMember0Type.Variable,
            ID = 0,
            Name = "x",
        };
        value.Validate();
    }

    [Fact]
    public void TemplateVariableUnionMember1ValidationWorks()
    {
        TemplateVariable value = new TemplateVariableUnionMember1()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = TemplateVariableUnionMember1Type.Link,
            ID = 0,
            Name = "x",
        };
        value.Validate();
    }

    [Fact]
    public void TemplateVariableUnionMember2ValidationWorks()
    {
        TemplateVariable value = new TemplateVariableUnionMember2()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = TemplateVariableUnionMember2Type.Media,
            ID = 0,
            Name = "x",
        };
        value.Validate();
    }

    [Fact]
    public void TemplateVariableUnionMember0SerializationRoundtripWorks()
    {
        TemplateVariable value = new TemplateVariableUnionMember0()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = TemplateVariableUnionMember0Type.Variable,
            ID = 0,
            Name = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateVariable>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TemplateVariableUnionMember1SerializationRoundtripWorks()
    {
        TemplateVariable value = new TemplateVariableUnionMember1()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = TemplateVariableUnionMember1Type.Link,
            ID = 0,
            Name = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateVariable>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TemplateVariableUnionMember2SerializationRoundtripWorks()
    {
        TemplateVariable value = new TemplateVariableUnionMember2()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = TemplateVariableUnionMember2Type.Media,
            ID = 0,
            Name = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateVariable>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateVariableUnionMember0Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateVariableUnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember0Type.Variable,ID = 0,Name = "x",
        };

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, TemplateVariableUnionMember0Type> expectedType = TemplateVariableUnionMember0Type.Variable;
        int expectedID = 0;
        string expectedName = "x";

        Assert.True(JsonElement.DeepEquals(expectedProps, model.Props));
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateVariableUnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember0Type.Variable,ID = 0,Name = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateVariableUnionMember0>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateVariableUnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember0Type.Variable,ID = 0,Name = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateVariableUnionMember0>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, TemplateVariableUnionMember0Type> expectedType = TemplateVariableUnionMember0Type.Variable;
        int expectedID = 0;
        string expectedName = "x";

        Assert.True(JsonElement.DeepEquals(expectedProps, deserialized.Props));
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedName, deserialized.Name);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateVariableUnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember0Type.Variable,ID = 0,Name = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateVariableUnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember0Type.Variable,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateVariableUnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember0Type.Variable,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TemplateVariableUnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember0Type.Variable,

            // Null should be interpreted as omitted for these properties
            ID = null,Name = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateVariableUnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember0Type.Variable,

            // Null should be interpreted as omitted for these properties
            ID = null,Name = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateVariableUnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember0Type.Variable,ID = 0,Name = "x",
        };

        TemplateVariableUnionMember0 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateVariableUnionMember0TypeTest : TestBase
{
    [Theory][InlineData(TemplateVariableUnionMember0Type.Variable)]
    public void Validation_Works(TemplateVariableUnionMember0Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TemplateVariableUnionMember0Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TemplateVariableUnionMember0Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(TemplateVariableUnionMember0Type.Variable)]
    public void SerializationRoundtrip_Works(
        TemplateVariableUnionMember0Type rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TemplateVariableUnionMember0Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TemplateVariableUnionMember0Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TemplateVariableUnionMember0Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TemplateVariableUnionMember0Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateVariableUnionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateVariableUnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember1Type.Link,ID = 0,Name = "x",
        };

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, TemplateVariableUnionMember1Type> expectedType = TemplateVariableUnionMember1Type.Link;
        int expectedID = 0;
        string expectedName = "x";

        Assert.True(JsonElement.DeepEquals(expectedProps, model.Props));
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateVariableUnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember1Type.Link,ID = 0,Name = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateVariableUnionMember1>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateVariableUnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember1Type.Link,ID = 0,Name = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateVariableUnionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, TemplateVariableUnionMember1Type> expectedType = TemplateVariableUnionMember1Type.Link;
        int expectedID = 0;
        string expectedName = "x";

        Assert.True(JsonElement.DeepEquals(expectedProps, deserialized.Props));
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedName, deserialized.Name);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateVariableUnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember1Type.Link,ID = 0,Name = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateVariableUnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember1Type.Link,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateVariableUnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember1Type.Link,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TemplateVariableUnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember1Type.Link,

            // Null should be interpreted as omitted for these properties
            ID = null,Name = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateVariableUnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember1Type.Link,

            // Null should be interpreted as omitted for these properties
            ID = null,Name = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateVariableUnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember1Type.Link,ID = 0,Name = "x",
        };

        TemplateVariableUnionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateVariableUnionMember1TypeTest : TestBase
{
    [Theory][InlineData(TemplateVariableUnionMember1Type.Link)]
    public void Validation_Works(TemplateVariableUnionMember1Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TemplateVariableUnionMember1Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TemplateVariableUnionMember1Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(TemplateVariableUnionMember1Type.Link)]
    public void SerializationRoundtrip_Works(
        TemplateVariableUnionMember1Type rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TemplateVariableUnionMember1Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TemplateVariableUnionMember1Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TemplateVariableUnionMember1Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TemplateVariableUnionMember1Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateVariableUnionMember2Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateVariableUnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember2Type.Media,ID = 0,Name = "x",
        };

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, TemplateVariableUnionMember2Type> expectedType = TemplateVariableUnionMember2Type.Media;
        int expectedID = 0;
        string expectedName = "x";

        Assert.True(JsonElement.DeepEquals(expectedProps, model.Props));
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateVariableUnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember2Type.Media,ID = 0,Name = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateVariableUnionMember2>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateVariableUnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember2Type.Media,ID = 0,Name = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateVariableUnionMember2>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, TemplateVariableUnionMember2Type> expectedType = TemplateVariableUnionMember2Type.Media;
        int expectedID = 0;
        string expectedName = "x";

        Assert.True(JsonElement.DeepEquals(expectedProps, deserialized.Props));
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedName, deserialized.Name);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateVariableUnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember2Type.Media,ID = 0,Name = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateVariableUnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember2Type.Media,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateVariableUnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember2Type.Media,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TemplateVariableUnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember2Type.Media,

            // Null should be interpreted as omitted for these properties
            ID = null,Name = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateVariableUnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember2Type.Media,

            // Null should be interpreted as omitted for these properties
            ID = null,Name = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateVariableUnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = TemplateVariableUnionMember2Type.Media,ID = 0,Name = "x",
        };

        TemplateVariableUnionMember2 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateVariableUnionMember2TypeTest : TestBase
{
    [Theory][InlineData(TemplateVariableUnionMember2Type.Media)]
    public void Validation_Works(TemplateVariableUnionMember2Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TemplateVariableUnionMember2Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TemplateVariableUnionMember2Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(TemplateVariableUnionMember2Type.Media)]
    public void SerializationRoundtrip_Works(
        TemplateVariableUnionMember2Type rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TemplateVariableUnionMember2Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TemplateVariableUnionMember2Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TemplateVariableUnionMember2Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TemplateVariableUnionMember2Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}