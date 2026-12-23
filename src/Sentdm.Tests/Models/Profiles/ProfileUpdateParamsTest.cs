using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Profiles;

namespace Sentdm.Tests.Models.Profiles;

public class ProfileUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new ProfileUpdateParams
        {
            ProfileID = "770e8400-e29b-41d4-a716-446655440002",AllowContactSharing = null,AllowNumberChangeDuringOnboarding = null,AllowTemplateSharing = null,BillingContact = null,BillingModel = ProfileUpdateParamsBillingModel.Organization,Brand = new BrandsBrandData(

            )
            {
                Compliance = new()
                {
                    BrandRelationship = TcrBrandRelationship.SmallAccount,
                    Vertical = TcrVertical.Professional,
                    DestinationCountries =
                    [
                        new()
                        {
                            ID = "US",
                            IsMain = false,
                        },
                    ],
                    IsTcrApplication = true,
                    Notes = "notes",
                    PhoneNumberPrefix = "+1",
                },
                Contact = new()
                {
                    Name = "John Smith",
                    BusinessName = "Acme Corp",
                    Email = "john@acmecorp.com",
                    Phone = "+12025551234",
                    PhoneCountryCode = "1",
                    Role = "CEO",
                },
                Business = new BrandBusinessInfo()
                {
                    City = "New York",
                    Country = "US",
                    CountryOfRegistration = "US",
                    EntityType = EntityType.PrivateProfit,
                    LegalName = "Acme Corporation LLC",
                    PostalCode = "10001",
                    State = "NY",
                    Street = "123 Main Street",
                    TaxID = "12-3456789",
                    TaxIDType = "us_ein",
                    Url = "https://acmecorp.com",
                },
            },Description = "Updated sales department sender profile",Icon = null,InheritContacts = null,InheritTcrBrand = null,InheritTcrCampaign = null,InheritTemplates = null,Name = "Sales Team - Updated",PaymentDetails = null,Sandbox = false,SendingPhoneNumber = null,SendingPhoneNumberProfileID = null,SendingWhatsappNumberProfileID = null,ShortName = "SALES",WhatsappPhoneNumber = null,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string expectedProfileID = "770e8400-e29b-41d4-a716-446655440002";
        ApiEnum<string, ProfileUpdateParamsBillingModel> expectedBillingModel = ProfileUpdateParamsBillingModel.Organization;
        ProfileUpdateParamsBrand expectedBrand = new BrandsBrandData()
        {
            Compliance = new()
            {
                BrandRelationship = TcrBrandRelationship.SmallAccount,
                Vertical = TcrVertical.Professional,
                DestinationCountries =
                [
                    new()
                    {
                        ID = "US",
                        IsMain = false,
                    },
                ],
                IsTcrApplication = true,
                Notes = "notes",
                PhoneNumberPrefix = "+1",
            },
            Contact = new()
            {
                Name = "John Smith",
                BusinessName = "Acme Corp",
                Email = "john@acmecorp.com",
                Phone = "+12025551234",
                PhoneCountryCode = "1",
                Role = "CEO",
            },
            Business = new BrandBusinessInfo()
            {
                City = "New York",
                Country = "US",
                CountryOfRegistration = "US",
                EntityType = EntityType.PrivateProfit,
                LegalName = "Acme Corporation LLC",
                PostalCode = "10001",
                State = "NY",
                Street = "123 Main Street",
                TaxID = "12-3456789",
                TaxIDType = "us_ein",
                Url = "https://acmecorp.com",
            },
        };
        string expectedDescription = "Updated sales department sender profile";
        string expectedName = "Sales Team - Updated";
        bool expectedSandbox = false;
        string expectedShortName = "SALES";
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedProfileID, parameters.ProfileID);
        Assert.Null(parameters.AllowContactSharing);
        Assert.Null(parameters.AllowNumberChangeDuringOnboarding);
        Assert.Null(parameters.AllowTemplateSharing);
        Assert.Null(parameters.BillingContact);
        Assert.Equal(expectedBillingModel, parameters.BillingModel);
        Assert.Equal(expectedBrand, parameters.Brand);
        Assert.Equal(expectedDescription, parameters.Description);
        Assert.Null(parameters.Icon);
        Assert.Null(parameters.InheritContacts);
        Assert.Null(parameters.InheritTcrBrand);
        Assert.Null(parameters.InheritTcrCampaign);
        Assert.Null(parameters.InheritTemplates);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Null(parameters.PaymentDetails);
        Assert.Equal(expectedSandbox, parameters.Sandbox);
        Assert.Null(parameters.SendingPhoneNumber);
        Assert.Null(parameters.SendingPhoneNumberProfileID);
        Assert.Null(parameters.SendingWhatsappNumberProfileID);
        Assert.Equal(expectedShortName, parameters.ShortName);
        Assert.Null(parameters.WhatsappPhoneNumber);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new ProfileUpdateParams
        {
            ProfileID = "770e8400-e29b-41d4-a716-446655440002",AllowContactSharing = null,AllowNumberChangeDuringOnboarding = null,AllowTemplateSharing = null,BillingContact = null,BillingModel = ProfileUpdateParamsBillingModel.Organization,Brand = new BrandsBrandData(

            )
            {
                Compliance = new()
                {
                    BrandRelationship = TcrBrandRelationship.SmallAccount,
                    Vertical = TcrVertical.Professional,
                    DestinationCountries =
                    [
                        new()
                        {
                            ID = "US",
                            IsMain = false,
                        },
                    ],
                    IsTcrApplication = true,
                    Notes = "notes",
                    PhoneNumberPrefix = "+1",
                },
                Contact = new()
                {
                    Name = "John Smith",
                    BusinessName = "Acme Corp",
                    Email = "john@acmecorp.com",
                    Phone = "+12025551234",
                    PhoneCountryCode = "1",
                    Role = "CEO",
                },
                Business = new BrandBusinessInfo()
                {
                    City = "New York",
                    Country = "US",
                    CountryOfRegistration = "US",
                    EntityType = EntityType.PrivateProfit,
                    LegalName = "Acme Corporation LLC",
                    PostalCode = "10001",
                    State = "NY",
                    Street = "123 Main Street",
                    TaxID = "12-3456789",
                    TaxIDType = "us_ein",
                    Url = "https://acmecorp.com",
                },
            },Description = "Updated sales department sender profile",Icon = null,InheritContacts = null,InheritTcrBrand = null,InheritTcrCampaign = null,InheritTemplates = null,Name = "Sales Team - Updated",PaymentDetails = null,SendingPhoneNumber = null,SendingPhoneNumberProfileID = null,SendingWhatsappNumberProfileID = null,ShortName = "SALES",WhatsappPhoneNumber = null,
        };

        Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new ProfileUpdateParams
        {
            ProfileID = "770e8400-e29b-41d4-a716-446655440002",AllowContactSharing = null,AllowNumberChangeDuringOnboarding = null,AllowTemplateSharing = null,BillingContact = null,BillingModel = ProfileUpdateParamsBillingModel.Organization,Brand = new BrandsBrandData(

            )
            {
                Compliance = new()
                {
                    BrandRelationship = TcrBrandRelationship.SmallAccount,
                    Vertical = TcrVertical.Professional,
                    DestinationCountries =
                    [
                        new()
                        {
                            ID = "US",
                            IsMain = false,
                        },
                    ],
                    IsTcrApplication = true,
                    Notes = "notes",
                    PhoneNumberPrefix = "+1",
                },
                Contact = new()
                {
                    Name = "John Smith",
                    BusinessName = "Acme Corp",
                    Email = "john@acmecorp.com",
                    Phone = "+12025551234",
                    PhoneCountryCode = "1",
                    Role = "CEO",
                },
                Business = new BrandBusinessInfo()
                {
                    City = "New York",
                    Country = "US",
                    CountryOfRegistration = "US",
                    EntityType = EntityType.PrivateProfit,
                    LegalName = "Acme Corporation LLC",
                    PostalCode = "10001",
                    State = "NY",
                    Street = "123 Main Street",
                    TaxID = "12-3456789",
                    TaxIDType = "us_ein",
                    Url = "https://acmecorp.com",
                },
            },Description = "Updated sales department sender profile",Icon = null,InheritContacts = null,InheritTcrBrand = null,InheritTcrCampaign = null,InheritTemplates = null,Name = "Sales Team - Updated",PaymentDetails = null,SendingPhoneNumber = null,SendingPhoneNumberProfileID = null,SendingWhatsappNumberProfileID = null,ShortName = "SALES",WhatsappPhoneNumber = null,

            // Null should be interpreted as omitted for these properties
            Sandbox = null,IdempotencyKey = null,XProfileID = null,
        };

        Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new ProfileUpdateParams
        {
            ProfileID = "770e8400-e29b-41d4-a716-446655440002",Sandbox = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.AllowContactSharing);
        Assert.False(parameters.RawBodyData.ContainsKey("allow_contact_sharing"));Assert.Null(parameters.AllowNumberChangeDuringOnboarding);
        Assert.False(parameters.RawBodyData.ContainsKey("allow_number_change_during_onboarding"));Assert.Null(parameters.AllowTemplateSharing);
        Assert.False(parameters.RawBodyData.ContainsKey("allow_template_sharing"));Assert.Null(parameters.BillingContact);
        Assert.False(parameters.RawBodyData.ContainsKey("billing_contact"));Assert.Null(parameters.BillingModel);
        Assert.False(parameters.RawBodyData.ContainsKey("billing_model"));Assert.Null(parameters.Brand);
        Assert.False(parameters.RawBodyData.ContainsKey("brand"));Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));Assert.Null(parameters.Icon);
        Assert.False(parameters.RawBodyData.ContainsKey("icon"));Assert.Null(parameters.InheritContacts);
        Assert.False(parameters.RawBodyData.ContainsKey("inherit_contacts"));Assert.Null(parameters.InheritTcrBrand);
        Assert.False(parameters.RawBodyData.ContainsKey("inherit_tcr_brand"));Assert.Null(parameters.InheritTcrCampaign);
        Assert.False(parameters.RawBodyData.ContainsKey("inherit_tcr_campaign"));Assert.Null(parameters.InheritTemplates);
        Assert.False(parameters.RawBodyData.ContainsKey("inherit_templates"));Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));Assert.Null(parameters.PaymentDetails);
        Assert.False(parameters.RawBodyData.ContainsKey("payment_details"));Assert.Null(parameters.SendingPhoneNumber);
        Assert.False(parameters.RawBodyData.ContainsKey("sending_phone_number"));Assert.Null(parameters.SendingPhoneNumberProfileID);
        Assert.False(parameters.RawBodyData.ContainsKey("sending_phone_number_profile_id"));Assert.Null(parameters.SendingWhatsappNumberProfileID);
        Assert.False(parameters.RawBodyData.ContainsKey("sending_whatsapp_number_profile_id"));Assert.Null(parameters.ShortName);
        Assert.False(parameters.RawBodyData.ContainsKey("short_name"));Assert.Null(parameters.WhatsappPhoneNumber);
        Assert.False(parameters.RawBodyData.ContainsKey("whatsapp_phone_number"));

    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {


        var parameters = new ProfileUpdateParams
        {
            ProfileID = "770e8400-e29b-41d4-a716-446655440002",Sandbox = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            AllowContactSharing = null,AllowNumberChangeDuringOnboarding = null,AllowTemplateSharing = null,BillingContact = null,BillingModel = null,Brand = null,Description = null,Icon = null,InheritContacts = null,InheritTcrBrand = null,InheritTcrCampaign = null,InheritTemplates = null,Name = null,PaymentDetails = null,SendingPhoneNumber = null,SendingPhoneNumberProfileID = null,SendingWhatsappNumberProfileID = null,ShortName = null,WhatsappPhoneNumber = null,
        };

        Assert.Null(parameters.AllowContactSharing);
        Assert.True(parameters.RawBodyData.ContainsKey("allow_contact_sharing"));Assert.Null(parameters.AllowNumberChangeDuringOnboarding);
        Assert.True(parameters.RawBodyData.ContainsKey("allow_number_change_during_onboarding"));Assert.Null(parameters.AllowTemplateSharing);
        Assert.True(parameters.RawBodyData.ContainsKey("allow_template_sharing"));Assert.Null(parameters.BillingContact);
        Assert.True(parameters.RawBodyData.ContainsKey("billing_contact"));Assert.Null(parameters.BillingModel);
        Assert.True(parameters.RawBodyData.ContainsKey("billing_model"));Assert.Null(parameters.Brand);
        Assert.True(parameters.RawBodyData.ContainsKey("brand"));Assert.Null(parameters.Description);
        Assert.True(parameters.RawBodyData.ContainsKey("description"));Assert.Null(parameters.Icon);
        Assert.True(parameters.RawBodyData.ContainsKey("icon"));Assert.Null(parameters.InheritContacts);
        Assert.True(parameters.RawBodyData.ContainsKey("inherit_contacts"));Assert.Null(parameters.InheritTcrBrand);
        Assert.True(parameters.RawBodyData.ContainsKey("inherit_tcr_brand"));Assert.Null(parameters.InheritTcrCampaign);
        Assert.True(parameters.RawBodyData.ContainsKey("inherit_tcr_campaign"));Assert.Null(parameters.InheritTemplates);
        Assert.True(parameters.RawBodyData.ContainsKey("inherit_templates"));Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));Assert.Null(parameters.PaymentDetails);
        Assert.True(parameters.RawBodyData.ContainsKey("payment_details"));Assert.Null(parameters.SendingPhoneNumber);
        Assert.True(parameters.RawBodyData.ContainsKey("sending_phone_number"));Assert.Null(parameters.SendingPhoneNumberProfileID);
        Assert.True(parameters.RawBodyData.ContainsKey("sending_phone_number_profile_id"));Assert.Null(parameters.SendingWhatsappNumberProfileID);
        Assert.True(parameters.RawBodyData.ContainsKey("sending_whatsapp_number_profile_id"));Assert.Null(parameters.ShortName);
        Assert.True(parameters.RawBodyData.ContainsKey("short_name"));Assert.Null(parameters.WhatsappPhoneNumber);
        Assert.True(parameters.RawBodyData.ContainsKey("whatsapp_phone_number"));

    }

    [Fact]
    public void Url_Works()
    {
        ProfileUpdateParams parameters = new()
        {
            ProfileID = "770e8400-e29b-41d4-a716-446655440002"
        };

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/profiles/770e8400-e29b-41d4-a716-446655440002"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        ProfileUpdateParams parameters = new()
        {
            ProfileID = "770e8400-e29b-41d4-a716-446655440002",
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        parameters.AddHeadersToRequest(
            requestMessage,
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.Equal(["req_abc123_retry1"], requestMessage.Headers.GetValues("Idempotency-Key"));Assert.Equal(["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"], requestMessage.Headers.GetValues("x-profile-id"));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new ProfileUpdateParams
        {
            ProfileID = "770e8400-e29b-41d4-a716-446655440002",
            AllowContactSharing = null,
            AllowNumberChangeDuringOnboarding = null,
            AllowTemplateSharing = null,
            BillingContact = null,
            BillingModel = ProfileUpdateParamsBillingModel.Organization,
            Brand = new BrandsBrandData()
            {
                Compliance = new()
                {
                    BrandRelationship = TcrBrandRelationship.SmallAccount,
                    Vertical = TcrVertical.Professional,
                    DestinationCountries =
                    [
                        new()
                        {
                            ID = "US",
                            IsMain = false,
                        },
                    ],
                    IsTcrApplication = true,
                    Notes = "notes",
                    PhoneNumberPrefix = "+1",
                },
                Contact = new()
                {
                    Name = "John Smith",
                    BusinessName = "Acme Corp",
                    Email = "john@acmecorp.com",
                    Phone = "+12025551234",
                    PhoneCountryCode = "1",
                    Role = "CEO",
                },
                Business = new BrandBusinessInfo()
                {
                    City = "New York",
                    Country = "US",
                    CountryOfRegistration = "US",
                    EntityType = EntityType.PrivateProfit,
                    LegalName = "Acme Corporation LLC",
                    PostalCode = "10001",
                    State = "NY",
                    Street = "123 Main Street",
                    TaxID = "12-3456789",
                    TaxIDType = "us_ein",
                    Url = "https://acmecorp.com",
                },
            },
            Description = "Updated sales department sender profile",
            Icon = null,
            InheritContacts = null,
            InheritTcrBrand = null,
            InheritTcrCampaign = null,
            InheritTemplates = null,
            Name = "Sales Team - Updated",
            PaymentDetails = null,
            Sandbox = false,
            SendingPhoneNumber = null,
            SendingPhoneNumberProfileID = null,
            SendingWhatsappNumberProfileID = null,
            ShortName = "SALES",
            WhatsappPhoneNumber = null,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        ProfileUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ProfileUpdateParamsBillingContactTest : TestBase
{
    [Fact]
    public void InfoValidationWorks()
    {
        ProfileUpdateParamsBillingContact value = new BillingContactInfo()
        {
            Email = "dev@stainless.com",
            Name = "x",
            Address = "address",
            Phone = "phone",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        ProfileUpdateParamsBillingContact value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void InfoSerializationRoundtripWorks()
    {
        ProfileUpdateParamsBillingContact value = new BillingContactInfo()
        {
            Email = "dev@stainless.com",
            Name = "x",
            Address = "address",
            Phone = "phone",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProfileUpdateParamsBillingContact>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        ProfileUpdateParamsBillingContact value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProfileUpdateParamsBillingContact>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ProfileUpdateParamsBillingModelTest : TestBase
{
    [Theory][InlineData(ProfileUpdateParamsBillingModel.Profile)][InlineData(ProfileUpdateParamsBillingModel.Organization)][InlineData(ProfileUpdateParamsBillingModel.ProfileAndOrganization)]
    public void Validation_Works(ProfileUpdateParamsBillingModel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ProfileUpdateParamsBillingModel> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ProfileUpdateParamsBillingModel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(ProfileUpdateParamsBillingModel.Profile)][InlineData(ProfileUpdateParamsBillingModel.Organization)][InlineData(ProfileUpdateParamsBillingModel.ProfileAndOrganization)]
    public void SerializationRoundtrip_Works(
        ProfileUpdateParamsBillingModel rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ProfileUpdateParamsBillingModel> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ProfileUpdateParamsBillingModel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ProfileUpdateParamsBillingModel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ProfileUpdateParamsBillingModel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ProfileUpdateParamsBrandTest : TestBase
{
    [Fact]
    public void BrandsBrandDataValidationWorks()
    {
        ProfileUpdateParamsBrand value = new BrandsBrandData()
        {
            Compliance = new()
            {
                BrandRelationship = TcrBrandRelationship.BasicAccount,
                Vertical = TcrVertical.Professional,
                DestinationCountries =
                [
                    new()
                    {
                        ID = "id",
                        IsMain = true,
                    },
                ],
                IsTcrApplication = true,
                Notes = "notes",
                PhoneNumberPrefix = "phoneNumberPrefix",
            },
            Contact = new()
            {
                Name = "x",
                BusinessName = "businessName",
                Email = "dev@stainless.com",
                Phone = "phone",
                PhoneCountryCode = "phoneCountryCode",
                Role = "role",
            },
            Business = new BrandBusinessInfo()
            {
                City = "city",
                Country = "country",
                CountryOfRegistration = "countryOfRegistration",
                EntityType = EntityType.PrivateProfit,
                LegalName = "legalName",
                PostalCode = "postalCode",
                State = "state",
                Street = "street",
                TaxID = "taxId",
                TaxIDType = "taxIdType",
                Url = "https://example.com",
            },
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        ProfileUpdateParamsBrand value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void BrandsBrandDataSerializationRoundtripWorks()
    {
        ProfileUpdateParamsBrand value = new BrandsBrandData()
        {
            Compliance = new()
            {
                BrandRelationship = TcrBrandRelationship.BasicAccount,
                Vertical = TcrVertical.Professional,
                DestinationCountries =
                [
                    new()
                    {
                        ID = "id",
                        IsMain = true,
                    },
                ],
                IsTcrApplication = true,
                Notes = "notes",
                PhoneNumberPrefix = "phoneNumberPrefix",
            },
            Contact = new()
            {
                Name = "x",
                BusinessName = "businessName",
                Email = "dev@stainless.com",
                Phone = "phone",
                PhoneCountryCode = "phoneCountryCode",
                Role = "role",
            },
            Business = new BrandBusinessInfo()
            {
                City = "city",
                Country = "country",
                CountryOfRegistration = "countryOfRegistration",
                EntityType = EntityType.PrivateProfit,
                LegalName = "legalName",
                PostalCode = "postalCode",
                State = "state",
                Street = "street",
                TaxID = "taxId",
                TaxIDType = "taxIdType",
                Url = "https://example.com",
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProfileUpdateParamsBrand>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        ProfileUpdateParamsBrand value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProfileUpdateParamsBrand>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ProfileUpdateParamsPaymentDetailsTest : TestBase
{
    [Fact]
    public void PaymentDetailsValidationWorks()
    {
        ProfileUpdateParamsPaymentDetails value = new ProfilePaymentDetails()
        {
            CardNumber = "3216699102256101",
            Cvc = "3216",
            Expiry = "11/66",
            ZipCode = "x",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        ProfileUpdateParamsPaymentDetails value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void PaymentDetailsSerializationRoundtripWorks()
    {
        ProfileUpdateParamsPaymentDetails value = new ProfilePaymentDetails()
        {
            CardNumber = "3216699102256101",
            Cvc = "3216",
            Expiry = "11/66",
            ZipCode = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProfileUpdateParamsPaymentDetails>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        ProfileUpdateParamsPaymentDetails value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProfileUpdateParamsPaymentDetails>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}