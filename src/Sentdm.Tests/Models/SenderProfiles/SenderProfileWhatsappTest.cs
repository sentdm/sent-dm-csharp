using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.SenderProfiles;

namespace Sentdm.Tests.Models.SenderProfiles;

public class SenderProfileWhatsappTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SenderProfileWhatsapp
        {
            WabaID = "P",PhoneNumberID = "x",
        };

        string expectedWabaID = "P";
        string expectedPhoneNumberID = "x";

        Assert.Equal(expectedWabaID, model.WabaID);
        Assert.Equal(expectedPhoneNumberID, model.PhoneNumberID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SenderProfileWhatsapp
        {
            WabaID = "P",PhoneNumberID = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SenderProfileWhatsapp>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SenderProfileWhatsapp
        {
            WabaID = "P",PhoneNumberID = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SenderProfileWhatsapp>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedWabaID = "P";
        string expectedPhoneNumberID = "x";

        Assert.Equal(expectedWabaID, deserialized.WabaID);
        Assert.Equal(expectedPhoneNumberID, deserialized.PhoneNumberID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SenderProfileWhatsapp
        {
            WabaID = "P",PhoneNumberID = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SenderProfileWhatsapp
        {
            WabaID = "P",
        };

        Assert.Null(model.PhoneNumberID);
        Assert.False(model.RawData.ContainsKey("phone_number_id"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SenderProfileWhatsapp
        {
            WabaID = "P",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SenderProfileWhatsapp
        {
            WabaID = "P",

            PhoneNumberID = null,
        };

        Assert.Null(model.PhoneNumberID);
        Assert.True(model.RawData.ContainsKey("phone_number_id"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SenderProfileWhatsapp
        {
            WabaID = "P",

            PhoneNumberID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SenderProfileWhatsapp
        {
            WabaID = "P",PhoneNumberID = "x",
        };

        SenderProfileWhatsapp copied = new(model);

        Assert.Equal(model, copied);
    }
}