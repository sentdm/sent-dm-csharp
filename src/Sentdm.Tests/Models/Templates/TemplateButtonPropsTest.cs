using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateButtonPropsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateButtonProps
        {
            ActiveFor = 1,AutofillText = "autofillText",CountryCode = "x",OfferCode = "x",OtpType = "otpType",PackageName = "packageName",PhoneNumber = "x",QuickReplyType = QuickReplyType.Custom,SignatureHash = "signatureHash",Text = "text",Url = "https://",UrlType = TemplateButtonPropsUrlType.Static,Variables =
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

        int expectedActiveFor = 1;
        string expectedAutofillText = "autofillText";
        string expectedCountryCode = "x";
        string expectedOfferCode = "x";
        string expectedOtpType = "otpType";
        string expectedPackageName = "packageName";
        string expectedPhoneNumber = "x";
        ApiEnum<string, QuickReplyType> expectedQuickReplyType = QuickReplyType.Custom;
        string expectedSignatureHash = "signatureHash";
        string expectedText = "text";
        string expectedUrl = "https://";
        ApiEnum<string, TemplateButtonPropsUrlType> expectedUrlType = TemplateButtonPropsUrlType.Static;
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

        Assert.Equal(expectedActiveFor, model.ActiveFor);
        Assert.Equal(expectedAutofillText, model.AutofillText);
        Assert.Equal(expectedCountryCode, model.CountryCode);
        Assert.Equal(expectedOfferCode, model.OfferCode);
        Assert.Equal(expectedOtpType, model.OtpType);
        Assert.Equal(expectedPackageName, model.PackageName);
        Assert.Equal(expectedPhoneNumber, model.PhoneNumber);
        Assert.Equal(expectedQuickReplyType, model.QuickReplyType);
        Assert.Equal(expectedSignatureHash, model.SignatureHash);
        Assert.Equal(expectedText, model.Text);
        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedUrlType, model.UrlType);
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
        var model = new TemplateButtonProps
        {
            ActiveFor = 1,AutofillText = "autofillText",CountryCode = "x",OfferCode = "x",OtpType = "otpType",PackageName = "packageName",PhoneNumber = "x",QuickReplyType = QuickReplyType.Custom,SignatureHash = "signatureHash",Text = "text",Url = "https://",UrlType = TemplateButtonPropsUrlType.Static,Variables =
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
        var deserialized = JsonSerializer.Deserialize<TemplateButtonProps>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateButtonProps
        {
            ActiveFor = 1,AutofillText = "autofillText",CountryCode = "x",OfferCode = "x",OtpType = "otpType",PackageName = "packageName",PhoneNumber = "x",QuickReplyType = QuickReplyType.Custom,SignatureHash = "signatureHash",Text = "text",Url = "https://",UrlType = TemplateButtonPropsUrlType.Static,Variables =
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
        var deserialized = JsonSerializer.Deserialize<TemplateButtonProps>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        int expectedActiveFor = 1;
        string expectedAutofillText = "autofillText";
        string expectedCountryCode = "x";
        string expectedOfferCode = "x";
        string expectedOtpType = "otpType";
        string expectedPackageName = "packageName";
        string expectedPhoneNumber = "x";
        ApiEnum<string, QuickReplyType> expectedQuickReplyType = QuickReplyType.Custom;
        string expectedSignatureHash = "signatureHash";
        string expectedText = "text";
        string expectedUrl = "https://";
        ApiEnum<string, TemplateButtonPropsUrlType> expectedUrlType = TemplateButtonPropsUrlType.Static;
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

        Assert.Equal(expectedActiveFor, deserialized.ActiveFor);
        Assert.Equal(expectedAutofillText, deserialized.AutofillText);
        Assert.Equal(expectedCountryCode, deserialized.CountryCode);
        Assert.Equal(expectedOfferCode, deserialized.OfferCode);
        Assert.Equal(expectedOtpType, deserialized.OtpType);
        Assert.Equal(expectedPackageName, deserialized.PackageName);
        Assert.Equal(expectedPhoneNumber, deserialized.PhoneNumber);
        Assert.Equal(expectedQuickReplyType, deserialized.QuickReplyType);
        Assert.Equal(expectedSignatureHash, deserialized.SignatureHash);
        Assert.Equal(expectedText, deserialized.Text);
        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedUrlType, deserialized.UrlType);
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
        var model = new TemplateButtonProps
        {
            ActiveFor = 1,AutofillText = "autofillText",CountryCode = "x",OfferCode = "x",OtpType = "otpType",PackageName = "packageName",PhoneNumber = "x",QuickReplyType = QuickReplyType.Custom,SignatureHash = "signatureHash",Text = "text",Url = "https://",UrlType = TemplateButtonPropsUrlType.Static,Variables =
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
        var model = new TemplateButtonProps
        {
            AutofillText = "autofillText",OtpType = "otpType",PackageName = "packageName",SignatureHash = "signatureHash",
        };

        Assert.Null(model.ActiveFor);
        Assert.False(model.RawData.ContainsKey("activeFor"));Assert.Null(model.CountryCode);
        Assert.False(model.RawData.ContainsKey("countryCode"));Assert.Null(model.OfferCode);
        Assert.False(model.RawData.ContainsKey("offerCode"));Assert.Null(model.PhoneNumber);
        Assert.False(model.RawData.ContainsKey("phoneNumber"));Assert.Null(model.QuickReplyType);
        Assert.False(model.RawData.ContainsKey("quickReplyType"));Assert.Null(model.Text);
        Assert.False(model.RawData.ContainsKey("text"));Assert.Null(model.Url);
        Assert.False(model.RawData.ContainsKey("url"));Assert.Null(model.UrlType);
        Assert.False(model.RawData.ContainsKey("urlType"));Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateButtonProps
        {
            AutofillText = "autofillText",OtpType = "otpType",PackageName = "packageName",SignatureHash = "signatureHash",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TemplateButtonProps
        {
            AutofillText = "autofillText",OtpType = "otpType",PackageName = "packageName",SignatureHash = "signatureHash",

            // Null should be interpreted as omitted for these properties
            ActiveFor = null,CountryCode = null,OfferCode = null,PhoneNumber = null,QuickReplyType = null,Text = null,Url = null,UrlType = null,Variables = null,
        };

        Assert.Null(model.ActiveFor);
        Assert.False(model.RawData.ContainsKey("activeFor"));Assert.Null(model.CountryCode);
        Assert.False(model.RawData.ContainsKey("countryCode"));Assert.Null(model.OfferCode);
        Assert.False(model.RawData.ContainsKey("offerCode"));Assert.Null(model.PhoneNumber);
        Assert.False(model.RawData.ContainsKey("phoneNumber"));Assert.Null(model.QuickReplyType);
        Assert.False(model.RawData.ContainsKey("quickReplyType"));Assert.Null(model.Text);
        Assert.False(model.RawData.ContainsKey("text"));Assert.Null(model.Url);
        Assert.False(model.RawData.ContainsKey("url"));Assert.Null(model.UrlType);
        Assert.False(model.RawData.ContainsKey("urlType"));Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateButtonProps
        {
            AutofillText = "autofillText",OtpType = "otpType",PackageName = "packageName",SignatureHash = "signatureHash",

            // Null should be interpreted as omitted for these properties
            ActiveFor = null,CountryCode = null,OfferCode = null,PhoneNumber = null,QuickReplyType = null,Text = null,Url = null,UrlType = null,Variables = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateButtonProps
        {
            ActiveFor = 1,CountryCode = "x",OfferCode = "x",PhoneNumber = "x",QuickReplyType = QuickReplyType.Custom,Text = "text",Url = "https://",UrlType = TemplateButtonPropsUrlType.Static,Variables =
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

        Assert.Null(model.AutofillText);
        Assert.False(model.RawData.ContainsKey("autofillText"));Assert.Null(model.OtpType);
        Assert.False(model.RawData.ContainsKey("otpType"));Assert.Null(model.PackageName);
        Assert.False(model.RawData.ContainsKey("packageName"));Assert.Null(model.SignatureHash);
        Assert.False(model.RawData.ContainsKey("signatureHash"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateButtonProps
        {
            ActiveFor = 1,CountryCode = "x",OfferCode = "x",PhoneNumber = "x",QuickReplyType = QuickReplyType.Custom,Text = "text",Url = "https://",UrlType = TemplateButtonPropsUrlType.Static,Variables =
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
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplateButtonProps
        {
            ActiveFor = 1,CountryCode = "x",OfferCode = "x",PhoneNumber = "x",QuickReplyType = QuickReplyType.Custom,Text = "text",Url = "https://",UrlType = TemplateButtonPropsUrlType.Static,Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],

            AutofillText = null,OtpType = null,PackageName = null,SignatureHash = null,
        };

        Assert.Null(model.AutofillText);
        Assert.True(model.RawData.ContainsKey("autofillText"));Assert.Null(model.OtpType);
        Assert.True(model.RawData.ContainsKey("otpType"));Assert.Null(model.PackageName);
        Assert.True(model.RawData.ContainsKey("packageName"));Assert.Null(model.SignatureHash);
        Assert.True(model.RawData.ContainsKey("signatureHash"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateButtonProps
        {
            ActiveFor = 1,CountryCode = "x",OfferCode = "x",PhoneNumber = "x",QuickReplyType = QuickReplyType.Custom,Text = "text",Url = "https://",UrlType = TemplateButtonPropsUrlType.Static,Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],

            AutofillText = null,OtpType = null,PackageName = null,SignatureHash = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateButtonProps
        {
            ActiveFor = 1,AutofillText = "autofillText",CountryCode = "x",OfferCode = "x",OtpType = "otpType",PackageName = "packageName",PhoneNumber = "x",QuickReplyType = QuickReplyType.Custom,SignatureHash = "signatureHash",Text = "text",Url = "https://",UrlType = TemplateButtonPropsUrlType.Static,Variables =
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

        TemplateButtonProps copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class QuickReplyTypeTest : TestBase
{
    [Theory][InlineData(QuickReplyType.Custom)][InlineData(QuickReplyType.PreConfigured)]
    public void Validation_Works(QuickReplyType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, QuickReplyType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, QuickReplyType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(QuickReplyType.Custom)][InlineData(QuickReplyType.PreConfigured)]
    public void SerializationRoundtrip_Works(QuickReplyType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, QuickReplyType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, QuickReplyType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, QuickReplyType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, QuickReplyType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplateButtonPropsUrlTypeTest : TestBase
{
    [Theory][InlineData(TemplateButtonPropsUrlType.Static)][InlineData(TemplateButtonPropsUrlType.Dynamic)]
    public void Validation_Works(TemplateButtonPropsUrlType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TemplateButtonPropsUrlType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TemplateButtonPropsUrlType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(TemplateButtonPropsUrlType.Static)][InlineData(TemplateButtonPropsUrlType.Dynamic)]
    public void SerializationRoundtrip_Works(
        TemplateButtonPropsUrlType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TemplateButtonPropsUrlType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TemplateButtonPropsUrlType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TemplateButtonPropsUrlType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TemplateButtonPropsUrlType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}