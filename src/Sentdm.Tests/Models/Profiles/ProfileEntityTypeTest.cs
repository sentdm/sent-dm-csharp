using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Profiles;

namespace Sentdm.Tests.Models.Profiles;

public class ProfileEntityTypeTest : TestBase
{
    [Theory][InlineData(ProfileEntityType.PrivateProfit)][InlineData(ProfileEntityType.PublicProfit)][InlineData(ProfileEntityType.NonProfit)][InlineData(ProfileEntityType.SoleProprietor)][InlineData(ProfileEntityType.Government)]
    public void Validation_Works(ProfileEntityType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ProfileEntityType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ProfileEntityType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(ProfileEntityType.PrivateProfit)][InlineData(ProfileEntityType.PublicProfit)][InlineData(ProfileEntityType.NonProfit)][InlineData(ProfileEntityType.SoleProprietor)][InlineData(ProfileEntityType.Government)]
    public void SerializationRoundtrip_Works(ProfileEntityType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ProfileEntityType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ProfileEntityType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ProfileEntityType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ProfileEntityType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}