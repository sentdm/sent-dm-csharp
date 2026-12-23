using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Channels.Rcs;

namespace Sentdm.Tests.Models.Channels.Rcs;

public class RcsAddressTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new RcsAddress
        {
            City = "city",Country = "country",PostalCode = "postal_code",State = "state",Street = "street",
        };

        string expectedCity = "city";
        string expectedCountry = "country";
        string expectedPostalCode = "postal_code";
        string expectedState = "state";
        string expectedStreet = "street";

        Assert.Equal(expectedCity, model.City);
        Assert.Equal(expectedCountry, model.Country);
        Assert.Equal(expectedPostalCode, model.PostalCode);
        Assert.Equal(expectedState, model.State);
        Assert.Equal(expectedStreet, model.Street);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new RcsAddress
        {
            City = "city",Country = "country",PostalCode = "postal_code",State = "state",Street = "street",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RcsAddress>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new RcsAddress
        {
            City = "city",Country = "country",PostalCode = "postal_code",State = "state",Street = "street",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RcsAddress>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedCity = "city";
        string expectedCountry = "country";
        string expectedPostalCode = "postal_code";
        string expectedState = "state";
        string expectedStreet = "street";

        Assert.Equal(expectedCity, deserialized.City);
        Assert.Equal(expectedCountry, deserialized.Country);
        Assert.Equal(expectedPostalCode, deserialized.PostalCode);
        Assert.Equal(expectedState, deserialized.State);
        Assert.Equal(expectedStreet, deserialized.Street);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new RcsAddress
        {
            City = "city",Country = "country",PostalCode = "postal_code",State = "state",Street = "street",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new RcsAddress
        {
            City = "city",Country = "country",PostalCode = "postal_code",State = "state",Street = "street",
        };

        RcsAddress copied = new(model);

        Assert.Equal(model, copied);
    }
}