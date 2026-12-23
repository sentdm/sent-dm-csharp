using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.SenderProfiles;

namespace Sentdm.Tests.Models.SenderProfiles;

public class SenderProfileSenderProfileChannelsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SenderProfileSenderProfileChannels
        {
            Rcs = JsonSerializer.Deserialize<JsonElement>("{}"),Sms = new SenderProfileSms(

            )
            {
                Country = "xx",
                NumberType = NumberType.TenDlc,
                AreaCodes =
                [
                    "string"
                ],
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        Quantity = 1,
                    },
                ],
                SenderValue = "sender_value",
            },Whatsapp = new SenderProfileWhatsapp()
            {
                WabaID = "P",
                PhoneNumberID = "x",
            },
        };

        Rcs expectedRcs = JsonSerializer.Deserialize<JsonElement>("{}");
        Sms expectedSms = new SenderProfileSms()
        {
            Country = "xx",
            NumberType = NumberType.TenDlc,
            AreaCodes =
            [
                "string"
            ],
            Numbers =
            [
                new()
                {
                    AreaCode = "area_code",
                    Quantity = 1,
                },
            ],
            SenderValue = "sender_value",
        };
        Whatsapp expectedWhatsapp = new SenderProfileWhatsapp()
        {
            WabaID = "P",
            PhoneNumberID = "x",
        };

        Assert.Equal(expectedRcs, model.Rcs);
        Assert.Equal(expectedSms, model.Sms);
        Assert.Equal(expectedWhatsapp, model.Whatsapp);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SenderProfileSenderProfileChannels
        {
            Rcs = JsonSerializer.Deserialize<JsonElement>("{}"),Sms = new SenderProfileSms(

            )
            {
                Country = "xx",
                NumberType = NumberType.TenDlc,
                AreaCodes =
                [
                    "string"
                ],
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        Quantity = 1,
                    },
                ],
                SenderValue = "sender_value",
            },Whatsapp = new SenderProfileWhatsapp()
            {
                WabaID = "P",
                PhoneNumberID = "x",
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SenderProfileSenderProfileChannels>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SenderProfileSenderProfileChannels
        {
            Rcs = JsonSerializer.Deserialize<JsonElement>("{}"),Sms = new SenderProfileSms(

            )
            {
                Country = "xx",
                NumberType = NumberType.TenDlc,
                AreaCodes =
                [
                    "string"
                ],
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        Quantity = 1,
                    },
                ],
                SenderValue = "sender_value",
            },Whatsapp = new SenderProfileWhatsapp()
            {
                WabaID = "P",
                PhoneNumberID = "x",
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SenderProfileSenderProfileChannels>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        Rcs expectedRcs = JsonSerializer.Deserialize<JsonElement>("{}");
        Sms expectedSms = new SenderProfileSms()
        {
            Country = "xx",
            NumberType = NumberType.TenDlc,
            AreaCodes =
            [
                "string"
            ],
            Numbers =
            [
                new()
                {
                    AreaCode = "area_code",
                    Quantity = 1,
                },
            ],
            SenderValue = "sender_value",
        };
        Whatsapp expectedWhatsapp = new SenderProfileWhatsapp()
        {
            WabaID = "P",
            PhoneNumberID = "x",
        };

        Assert.Equal(expectedRcs, deserialized.Rcs);
        Assert.Equal(expectedSms, deserialized.Sms);
        Assert.Equal(expectedWhatsapp, deserialized.Whatsapp);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SenderProfileSenderProfileChannels
        {
            Rcs = JsonSerializer.Deserialize<JsonElement>("{}"),Sms = new SenderProfileSms(

            )
            {
                Country = "xx",
                NumberType = NumberType.TenDlc,
                AreaCodes =
                [
                    "string"
                ],
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        Quantity = 1,
                    },
                ],
                SenderValue = "sender_value",
            },Whatsapp = new SenderProfileWhatsapp()
            {
                WabaID = "P",
                PhoneNumberID = "x",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SenderProfileSenderProfileChannels
        {

        };

        Assert.Null(model.Rcs);
        Assert.False(model.RawData.ContainsKey("rcs"));Assert.Null(model.Sms);
        Assert.False(model.RawData.ContainsKey("sms"));Assert.Null(model.Whatsapp);
        Assert.False(model.RawData.ContainsKey("whatsapp"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SenderProfileSenderProfileChannels
        {

        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SenderProfileSenderProfileChannels
        {


            Rcs = null,Sms = null,Whatsapp = null,
        };

        Assert.Null(model.Rcs);
        Assert.True(model.RawData.ContainsKey("rcs"));Assert.Null(model.Sms);
        Assert.True(model.RawData.ContainsKey("sms"));Assert.Null(model.Whatsapp);
        Assert.True(model.RawData.ContainsKey("whatsapp"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SenderProfileSenderProfileChannels
        {


            Rcs = null,Sms = null,Whatsapp = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SenderProfileSenderProfileChannels
        {
            Rcs = JsonSerializer.Deserialize<JsonElement>("{}"),Sms = new SenderProfileSms(

            )
            {
                Country = "xx",
                NumberType = NumberType.TenDlc,
                AreaCodes =
                [
                    "string"
                ],
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        Quantity = 1,
                    },
                ],
                SenderValue = "sender_value",
            },Whatsapp = new SenderProfileWhatsapp()
            {
                WabaID = "P",
                PhoneNumberID = "x",
            },
        };

        SenderProfileSenderProfileChannels copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RcsTest : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        Rcs value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks1()
    {
        Rcs value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks2()
    {
        Rcs value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Rcs value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Rcs>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks1()
    {
        Rcs value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Rcs>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks2()
    {
        Rcs value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Rcs>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SmsTest : TestBase
{
    [Fact]
    public void SenderProfileValidationWorks()
    {
        Sms value = new SenderProfileSms()
        {
            Country = "xx",
            NumberType = NumberType.TenDlc,
            AreaCodes =
            [
                "string"
            ],
            Numbers =
            [
                new()
                {
                    AreaCode = "area_code",
                    Quantity = 1,
                },
            ],
            SenderValue = "sender_value",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Sms value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void SenderProfileSerializationRoundtripWorks()
    {
        Sms value = new SenderProfileSms()
        {
            Country = "xx",
            NumberType = NumberType.TenDlc,
            AreaCodes =
            [
                "string"
            ],
            Numbers =
            [
                new()
                {
                    AreaCode = "area_code",
                    Quantity = 1,
                },
            ],
            SenderValue = "sender_value",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Sms>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Sms value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Sms>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class WhatsappTest : TestBase
{
    [Fact]
    public void SenderProfileValidationWorks()
    {
        Whatsapp value = new SenderProfileWhatsapp()
        {
            WabaID = "P",
            PhoneNumberID = "x",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Whatsapp value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void SenderProfileSerializationRoundtripWorks()
    {
        Whatsapp value = new SenderProfileWhatsapp()
        {
            WabaID = "P",
            PhoneNumberID = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Whatsapp>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Whatsapp value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Whatsapp>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}