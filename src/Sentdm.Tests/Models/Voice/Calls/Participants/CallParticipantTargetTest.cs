using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Voice.Calls.Participants;

namespace Sentdm.Tests.Models.Voice.Calls.Participants;

public class CallParticipantTargetTest : TestBase
{
    [Fact]
    public void UnionMember0ValidationWorks()
    {
        CallParticipantTarget value = new UnionMember0()
        {
            Kind = Kind.Number,
            ValueValue = "x",
        };
        value.Validate();
    }

    [Fact]
    public void UnionMember1ValidationWorks()
    {
        CallParticipantTarget value = new UnionMember1()
        {
            Kind = UnionMember1Kind.User,
            Value = "value",
        };
        value.Validate();
    }

    [Fact]
    public void UnionMember0SerializationRoundtripWorks()
    {
        CallParticipantTarget value = new UnionMember0()
        {
            Kind = Kind.Number,
            ValueValue = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CallParticipantTarget>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember1SerializationRoundtripWorks()
    {
        CallParticipantTarget value = new UnionMember1()
        {
            Kind = UnionMember1Kind.User,
            Value = "value",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CallParticipantTarget>(element, ModelBase.SerializerOptions);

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
            Kind = Kind.Number,ValueValue = "x",
        };

        ApiEnum<string, Kind> expectedKind = Kind.Number;
        string expectedValueValue = "x";

        Assert.Equal(expectedKind, model.Kind);
        Assert.Equal(expectedValueValue, model.ValueValue);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnionMember0
        {
            Kind = Kind.Number,ValueValue = "x",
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
            Kind = Kind.Number,ValueValue = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember0>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        ApiEnum<string, Kind> expectedKind = Kind.Number;
        string expectedValueValue = "x";

        Assert.Equal(expectedKind, deserialized.Kind);
        Assert.Equal(expectedValueValue, deserialized.ValueValue);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnionMember0
        {
            Kind = Kind.Number,ValueValue = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember0
        {

        };

        Assert.Null(model.Kind);
        Assert.False(model.RawData.ContainsKey("kind"));Assert.Null(model.ValueValue);
        Assert.False(model.RawData.ContainsKey("value"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember0
        {

        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new UnionMember0
        {


            // Null should be interpreted as omitted for these properties
            Kind = null,ValueValue = null,
        };

        Assert.Null(model.Kind);
        Assert.False(model.RawData.ContainsKey("kind"));Assert.Null(model.ValueValue);
        Assert.False(model.RawData.ContainsKey("value"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember0
        {


            // Null should be interpreted as omitted for these properties
            Kind = null,ValueValue = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnionMember0
        {
            Kind = Kind.Number,ValueValue = "x",
        };

        UnionMember0 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class KindTest : TestBase
{
    [Theory][InlineData(Kind.Number)]
    public void Validation_Works(Kind rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Kind> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Kind>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(Kind.Number)]
    public void SerializationRoundtrip_Works(Kind rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Kind> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Kind>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Kind>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Kind>>(json, ModelBase.SerializerOptions);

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
            Kind = UnionMember1Kind.User,Value = "value",
        };

        ApiEnum<string, UnionMember1Kind> expectedKind = UnionMember1Kind.User;
        string expectedValue = "value";

        Assert.Equal(expectedKind, model.Kind);
        Assert.Equal(expectedValue, model.Value);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnionMember1
        {
            Kind = UnionMember1Kind.User,Value = "value",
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
            Kind = UnionMember1Kind.User,Value = "value",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        ApiEnum<string, UnionMember1Kind> expectedKind = UnionMember1Kind.User;
        string expectedValue = "value";

        Assert.Equal(expectedKind, deserialized.Kind);
        Assert.Equal(expectedValue, deserialized.Value);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnionMember1
        {
            Kind = UnionMember1Kind.User,Value = "value",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember1
        {

        };

        Assert.Null(model.Kind);
        Assert.False(model.RawData.ContainsKey("kind"));Assert.Null(model.Value);
        Assert.False(model.RawData.ContainsKey("value"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember1
        {

        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new UnionMember1
        {


            // Null should be interpreted as omitted for these properties
            Kind = null,Value = null,
        };

        Assert.Null(model.Kind);
        Assert.False(model.RawData.ContainsKey("kind"));Assert.Null(model.Value);
        Assert.False(model.RawData.ContainsKey("value"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember1
        {


            // Null should be interpreted as omitted for these properties
            Kind = null,Value = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnionMember1
        {
            Kind = UnionMember1Kind.User,Value = "value",
        };

        UnionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UnionMember1KindTest : TestBase
{
    [Theory][InlineData(UnionMember1Kind.User)][InlineData(UnionMember1Kind.Number)]
    public void Validation_Works(UnionMember1Kind rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember1Kind> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1Kind>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(UnionMember1Kind.User)][InlineData(UnionMember1Kind.Number)]
    public void SerializationRoundtrip_Works(UnionMember1Kind rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember1Kind> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1Kind>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1Kind>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1Kind>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}