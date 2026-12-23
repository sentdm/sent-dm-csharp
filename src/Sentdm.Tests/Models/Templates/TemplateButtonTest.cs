using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateButtonTest : TestBase
{
    [Fact]
    public void UnionMember0ValidationWorks()
    {
        TemplateButton value = new UnionMember0()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = Type.QuickReply,
            ID = 0,
        };
        value.Validate();
    }

    [Fact]
    public void UnionMember1ValidationWorks()
    {
        TemplateButton value = new UnionMember1()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = UnionMember1Type.PhoneNumber,
            ID = 0,
        };
        value.Validate();
    }

    [Fact]
    public void UnionMember2ValidationWorks()
    {
        TemplateButton value = new UnionMember2()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = UnionMember2Type.CopyCode,
            ID = 0,
        };
        value.Validate();
    }

    [Fact]
    public void UnionMember3ValidationWorks()
    {
        TemplateButton value = new UnionMember3()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = UnionMember3Type.VoiceCall,
            ID = 0,
        };
        value.Validate();
    }

    [Fact]
    public void UnionMember4ValidationWorks()
    {
        TemplateButton value = new UnionMember4()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = UnionMember4Type.Otp,
            ID = 0,
        };
        value.Validate();
    }

    [Fact]
    public void UnionMember5ValidationWorks()
    {
        TemplateButton value = new UnionMember5()
        {
            Props = new UrlType(UrlTypeUrlType.Static),
            Type = UnionMember5Type.Url,
            ID = 0,
        };
        value.Validate();
    }

    [Fact]
    public void UnionMember0SerializationRoundtripWorks()
    {
        TemplateButton value = new UnionMember0()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = Type.QuickReply,
            ID = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateButton>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember1SerializationRoundtripWorks()
    {
        TemplateButton value = new UnionMember1()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = UnionMember1Type.PhoneNumber,
            ID = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateButton>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember2SerializationRoundtripWorks()
    {
        TemplateButton value = new UnionMember2()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = UnionMember2Type.CopyCode,
            ID = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateButton>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember3SerializationRoundtripWorks()
    {
        TemplateButton value = new UnionMember3()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = UnionMember3Type.VoiceCall,
            ID = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateButton>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember4SerializationRoundtripWorks()
    {
        TemplateButton value = new UnionMember4()
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = UnionMember4Type.Otp,
            ID = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateButton>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember5SerializationRoundtripWorks()
    {
        TemplateButton value = new UnionMember5()
        {
            Props = new UrlType(UrlTypeUrlType.Static),
            Type = UnionMember5Type.Url,
            ID = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateButton>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember0Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = Type.QuickReply,ID = 0,
        };

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, Type> expectedType = Type.QuickReply;
        int expectedID = 0;

        Assert.True(JsonElement.DeepEquals(expectedProps, model.Props));
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = Type.QuickReply,ID = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember0>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = Type.QuickReply,ID = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember0>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, Type> expectedType = Type.QuickReply;
        int expectedID = 0;

        Assert.True(JsonElement.DeepEquals(expectedProps, deserialized.Props));
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedID, deserialized.ID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = Type.QuickReply,ID = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = Type.QuickReply,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = Type.QuickReply,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new UnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = Type.QuickReply,

            // Null should be interpreted as omitted for these properties
            ID = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = Type.QuickReply,

            // Null should be interpreted as omitted for these properties
            ID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnionMember0
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = Type.QuickReply,ID = 0,
        };

        UnionMember0 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TypeTest : TestBase
{
    [Theory][InlineData(Type.QuickReply)]
    public void Validation_Works(Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(Type.QuickReply)]
    public void SerializationRoundtrip_Works(Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember1Type.PhoneNumber,ID = 0,
        };

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, UnionMember1Type> expectedType = UnionMember1Type.PhoneNumber;
        int expectedID = 0;

        Assert.True(JsonElement.DeepEquals(expectedProps, model.Props));
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember1Type.PhoneNumber,ID = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember1>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember1Type.PhoneNumber,ID = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, UnionMember1Type> expectedType = UnionMember1Type.PhoneNumber;
        int expectedID = 0;

        Assert.True(JsonElement.DeepEquals(expectedProps, deserialized.Props));
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedID, deserialized.ID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember1Type.PhoneNumber,ID = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember1Type.PhoneNumber,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember1Type.PhoneNumber,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new UnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember1Type.PhoneNumber,

            // Null should be interpreted as omitted for these properties
            ID = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember1Type.PhoneNumber,

            // Null should be interpreted as omitted for these properties
            ID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnionMember1
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember1Type.PhoneNumber,ID = 0,
        };

        UnionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UnionMember1TypeTest : TestBase
{
    [Theory][InlineData(UnionMember1Type.PhoneNumber)]
    public void Validation_Works(UnionMember1Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember1Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(UnionMember1Type.PhoneNumber)]
    public void SerializationRoundtrip_Works(UnionMember1Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember1Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember2Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember2Type.CopyCode,ID = 0,
        };

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, UnionMember2Type> expectedType = UnionMember2Type.CopyCode;
        int expectedID = 0;

        Assert.True(JsonElement.DeepEquals(expectedProps, model.Props));
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember2Type.CopyCode,ID = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember2>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember2Type.CopyCode,ID = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember2>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, UnionMember2Type> expectedType = UnionMember2Type.CopyCode;
        int expectedID = 0;

        Assert.True(JsonElement.DeepEquals(expectedProps, deserialized.Props));
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedID, deserialized.ID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember2Type.CopyCode,ID = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember2Type.CopyCode,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember2Type.CopyCode,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new UnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember2Type.CopyCode,

            // Null should be interpreted as omitted for these properties
            ID = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember2Type.CopyCode,

            // Null should be interpreted as omitted for these properties
            ID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnionMember2
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember2Type.CopyCode,ID = 0,
        };

        UnionMember2 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UnionMember2TypeTest : TestBase
{
    [Theory][InlineData(UnionMember2Type.CopyCode)]
    public void Validation_Works(UnionMember2Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember2Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember2Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(UnionMember2Type.CopyCode)]
    public void SerializationRoundtrip_Works(UnionMember2Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember2Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember2Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember2Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember2Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember3Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UnionMember3
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember3Type.VoiceCall,ID = 0,
        };

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, UnionMember3Type> expectedType = UnionMember3Type.VoiceCall;
        int expectedID = 0;

        Assert.True(JsonElement.DeepEquals(expectedProps, model.Props));
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnionMember3
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember3Type.VoiceCall,ID = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember3>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UnionMember3
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember3Type.VoiceCall,ID = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember3>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, UnionMember3Type> expectedType = UnionMember3Type.VoiceCall;
        int expectedID = 0;

        Assert.True(JsonElement.DeepEquals(expectedProps, deserialized.Props));
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedID, deserialized.ID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnionMember3
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember3Type.VoiceCall,ID = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember3
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember3Type.VoiceCall,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember3
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember3Type.VoiceCall,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new UnionMember3
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember3Type.VoiceCall,

            // Null should be interpreted as omitted for these properties
            ID = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember3
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember3Type.VoiceCall,

            // Null should be interpreted as omitted for these properties
            ID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnionMember3
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember3Type.VoiceCall,ID = 0,
        };

        UnionMember3 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UnionMember3TypeTest : TestBase
{
    [Theory][InlineData(UnionMember3Type.VoiceCall)]
    public void Validation_Works(UnionMember3Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember3Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember3Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(UnionMember3Type.VoiceCall)]
    public void SerializationRoundtrip_Works(UnionMember3Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember3Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember3Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember3Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember3Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember4Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UnionMember4
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember4Type.Otp,ID = 0,
        };

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, UnionMember4Type> expectedType = UnionMember4Type.Otp;
        int expectedID = 0;

        Assert.True(JsonElement.DeepEquals(expectedProps, model.Props));
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnionMember4
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember4Type.Otp,ID = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UnionMember4
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember4Type.Otp,ID = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        JsonElement expectedProps = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, UnionMember4Type> expectedType = UnionMember4Type.Otp;
        int expectedID = 0;

        Assert.True(JsonElement.DeepEquals(expectedProps, deserialized.Props));
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedID, deserialized.ID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnionMember4
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember4Type.Otp,ID = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember4
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember4Type.Otp,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember4
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember4Type.Otp,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new UnionMember4
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember4Type.Otp,

            // Null should be interpreted as omitted for these properties
            ID = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember4
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember4Type.Otp,

            // Null should be interpreted as omitted for these properties
            ID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnionMember4
        {
            Props = JsonSerializer.Deserialize<JsonElement>("{}"),Type = UnionMember4Type.Otp,ID = 0,
        };

        UnionMember4 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UnionMember4TypeTest : TestBase
{
    [Theory][InlineData(UnionMember4Type.Otp)]
    public void Validation_Works(UnionMember4Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember4Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember4Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(UnionMember4Type.Otp)]
    public void SerializationRoundtrip_Works(UnionMember4Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember4Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember4Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember4Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember4Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember5Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UnionMember5
        {
            Props = new UrlType(
                UrlTypeUrlType.Static
            ),Type = UnionMember5Type.Url,ID = 0,
        };

        Props expectedProps = new UrlType(UrlTypeUrlType.Static);
        ApiEnum<string, UnionMember5Type> expectedType = UnionMember5Type.Url;
        int expectedID = 0;

        Assert.Equal(expectedProps, model.Props);
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnionMember5
        {
            Props = new UrlType(
                UrlTypeUrlType.Static
            ),Type = UnionMember5Type.Url,ID = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember5>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UnionMember5
        {
            Props = new UrlType(
                UrlTypeUrlType.Static
            ),Type = UnionMember5Type.Url,ID = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember5>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        Props expectedProps = new UrlType(UrlTypeUrlType.Static);
        ApiEnum<string, UnionMember5Type> expectedType = UnionMember5Type.Url;
        int expectedID = 0;

        Assert.Equal(expectedProps, deserialized.Props);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedID, deserialized.ID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnionMember5
        {
            Props = new UrlType(
                UrlTypeUrlType.Static
            ),Type = UnionMember5Type.Url,ID = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember5
        {
            Props = new UrlType(
                UrlTypeUrlType.Static
            ),Type = UnionMember5Type.Url,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember5
        {
            Props = new UrlType(
                UrlTypeUrlType.Static
            ),Type = UnionMember5Type.Url,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new UnionMember5
        {
            Props = new UrlType(
                UrlTypeUrlType.Static
            ),Type = UnionMember5Type.Url,

            // Null should be interpreted as omitted for these properties
            ID = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember5
        {
            Props = new UrlType(
                UrlTypeUrlType.Static
            ),Type = UnionMember5Type.Url,

            // Null should be interpreted as omitted for these properties
            ID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnionMember5
        {
            Props = new UrlType(
                UrlTypeUrlType.Static
            ),Type = UnionMember5Type.Url,ID = 0,
        };

        UnionMember5 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PropsTest : TestBase
{
    [Fact]
    public void UrlTypeValidationWorks()
    {
        Props value = new UrlType(UrlTypeUrlType.Static);
        value.Validate();
    }

    [Fact]
    public void PropsUnionMember1ValidationWorks()
    {
        Props value = new PropsUnionMember1()
        {
            Variables =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
            Url = "{{J!Q0Ok0bzJb7}}",
            UrlType = PropsUnionMember1UrlType.Dynamic,
        };
        value.Validate();
    }

    [Fact]
    public void UrlTypeSerializationRoundtripWorks()
    {
        Props value = new UrlType(UrlTypeUrlType.Static);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Props>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PropsUnionMember1SerializationRoundtripWorks()
    {
        Props value = new PropsUnionMember1()
        {
            Variables =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
            Url = "{{J!Q0Ok0bzJb7}}",
            UrlType = PropsUnionMember1UrlType.Dynamic,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Props>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UrlTypeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UrlType
        {
            UrlTypeValue = UrlTypeUrlType.Static,
        };

        ApiEnum<string, UrlTypeUrlType> expectedUrlTypeValue = UrlTypeUrlType.Static;

        Assert.Equal(expectedUrlTypeValue, model.UrlTypeValue);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UrlType
        {
            UrlTypeValue = UrlTypeUrlType.Static,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UrlType>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UrlType
        {
            UrlTypeValue = UrlTypeUrlType.Static,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UrlType>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        ApiEnum<string, UrlTypeUrlType> expectedUrlTypeValue = UrlTypeUrlType.Static;

        Assert.Equal(expectedUrlTypeValue, deserialized.UrlTypeValue);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UrlType
        {
            UrlTypeValue = UrlTypeUrlType.Static,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UrlType
        {
            UrlTypeValue = UrlTypeUrlType.Static,
        };

        UrlType copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UrlTypeUrlTypeTest : TestBase
{
    [Theory][InlineData(UrlTypeUrlType.Static)]
    public void Validation_Works(UrlTypeUrlType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UrlTypeUrlType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UrlTypeUrlType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(UrlTypeUrlType.Static)]
    public void SerializationRoundtrip_Works(UrlTypeUrlType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UrlTypeUrlType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UrlTypeUrlType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UrlTypeUrlType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UrlTypeUrlType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PropsUnionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PropsUnionMember1
        {
            Variables =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],Url = "{{J!Q0Ok0bzJb7}}",UrlType = PropsUnionMember1UrlType.Dynamic,
        };

        List<JsonElement> expectedVariables =
        [
            JsonSerializer.Deserialize<JsonElement>("{}")
        ];
        string expectedUrl = "{{J!Q0Ok0bzJb7}}";
        ApiEnum<string, PropsUnionMember1UrlType> expectedUrlType = PropsUnionMember1UrlType.Dynamic;

        Assert.Equal(expectedVariables.Count, model.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.True(JsonElement.DeepEquals(expectedVariables[i], model.Variables[i]));
        }
        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedUrlType, model.UrlType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PropsUnionMember1
        {
            Variables =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],Url = "{{J!Q0Ok0bzJb7}}",UrlType = PropsUnionMember1UrlType.Dynamic,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PropsUnionMember1>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PropsUnionMember1
        {
            Variables =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],Url = "{{J!Q0Ok0bzJb7}}",UrlType = PropsUnionMember1UrlType.Dynamic,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PropsUnionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        List<JsonElement> expectedVariables =
        [
            JsonSerializer.Deserialize<JsonElement>("{}")
        ];
        string expectedUrl = "{{J!Q0Ok0bzJb7}}";
        ApiEnum<string, PropsUnionMember1UrlType> expectedUrlType = PropsUnionMember1UrlType.Dynamic;

        Assert.Equal(expectedVariables.Count, deserialized.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.True(JsonElement.DeepEquals(expectedVariables[i], deserialized.Variables[i]));
        }
        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedUrlType, deserialized.UrlType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PropsUnionMember1
        {
            Variables =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],Url = "{{J!Q0Ok0bzJb7}}",UrlType = PropsUnionMember1UrlType.Dynamic,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new PropsUnionMember1
        {
            Variables =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
        };

        Assert.Null(model.Url);
        Assert.False(model.RawData.ContainsKey("url"));Assert.Null(model.UrlType);
        Assert.False(model.RawData.ContainsKey("urlType"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new PropsUnionMember1
        {
            Variables =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new PropsUnionMember1
        {
            Variables =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],

            // Null should be interpreted as omitted for these properties
            Url = null,UrlType = null,
        };

        Assert.Null(model.Url);
        Assert.False(model.RawData.ContainsKey("url"));Assert.Null(model.UrlType);
        Assert.False(model.RawData.ContainsKey("urlType"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new PropsUnionMember1
        {
            Variables =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],

            // Null should be interpreted as omitted for these properties
            Url = null,UrlType = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PropsUnionMember1
        {
            Variables =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],Url = "{{J!Q0Ok0bzJb7}}",UrlType = PropsUnionMember1UrlType.Dynamic,
        };

        PropsUnionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PropsUnionMember1UrlTypeTest : TestBase
{
    [Theory][InlineData(PropsUnionMember1UrlType.Dynamic)]
    public void Validation_Works(PropsUnionMember1UrlType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PropsUnionMember1UrlType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PropsUnionMember1UrlType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(PropsUnionMember1UrlType.Dynamic)]
    public void SerializationRoundtrip_Works(PropsUnionMember1UrlType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PropsUnionMember1UrlType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PropsUnionMember1UrlType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PropsUnionMember1UrlType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PropsUnionMember1UrlType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember5TypeTest : TestBase
{
    [Theory][InlineData(UnionMember5Type.Url)]
    public void Validation_Works(UnionMember5Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember5Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember5Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(UnionMember5Type.Url)]
    public void SerializationRoundtrip_Works(UnionMember5Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember5Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember5Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember5Type>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember5Type>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}