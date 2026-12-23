using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Profiles;

namespace Sentdm.Tests.Models.Profiles;

public class ProfileCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new ProfileCreateParams
        {
            AllowContactSharing = null,AllowTemplateSharing = null,BillingContact = new BillingContactInfo(

            )
            {
                Email = "billing@acmecorp.com",
                Name = "Acme Corp",
                Address = "123 Main Street, New York, NY 10001, US",
                Phone = "+12025551234",
            },BillingModel = BillingModel.Profile,Brand = new BrandsBrandData()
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
            },Description = "Sales department sender profile",Icon = "https://example.com/sales-icon.png",InheritContacts = null,InheritTcrBrand = false,InheritTcrCampaign = false,InheritTemplates = null,Name = "Sales Team",PaymentDetails = null,Sandbox = false,ShortName = "SALES",WhatsappBusinessAccount = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials(

            )
            {
                AccessToken = "EAAxxxxxxxxxxxxxxx",
                WabaID = "123456789012345",
                PhoneNumberID = "987654321098765",
            },IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        BillingContact expectedBillingContact = new BillingContactInfo()
        {
            Email = "billing@acmecorp.com",
            Name = "Acme Corp",
            Address = "123 Main Street, New York, NY 10001, US",
            Phone = "+12025551234",
        };
        ApiEnum<string, BillingModel> expectedBillingModel = BillingModel.Profile;
        Brand expectedBrand = new BrandsBrandData()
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
        string expectedDescription = "Sales department sender profile";
        string expectedIcon = "https://example.com/sales-icon.png";
        bool expectedInheritTcrBrand = false;
        bool expectedInheritTcrCampaign = false;
        string expectedName = "Sales Team";
        bool expectedSandbox = false;
        string expectedShortName = "SALES";
        WhatsappBusinessAccount expectedWhatsappBusinessAccount = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials(

        )
        {
            AccessToken = "EAAxxxxxxxxxxxxxxx",
            WabaID = "123456789012345",
            PhoneNumberID = "987654321098765",
        };
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Null(parameters.AllowContactSharing);
        Assert.Null(parameters.AllowTemplateSharing);
        Assert.Equal(expectedBillingContact, parameters.BillingContact);
        Assert.Equal(expectedBillingModel, parameters.BillingModel);
        Assert.Equal(expectedBrand, parameters.Brand);
        Assert.Equal(expectedDescription, parameters.Description);
        Assert.Equal(expectedIcon, parameters.Icon);
        Assert.Null(parameters.InheritContacts);
        Assert.Equal(expectedInheritTcrBrand, parameters.InheritTcrBrand);
        Assert.Equal(expectedInheritTcrCampaign, parameters.InheritTcrCampaign);
        Assert.Null(parameters.InheritTemplates);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Null(parameters.PaymentDetails);
        Assert.Equal(expectedSandbox, parameters.Sandbox);
        Assert.Equal(expectedShortName, parameters.ShortName);
        Assert.Equal(expectedWhatsappBusinessAccount, parameters.WhatsappBusinessAccount);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new ProfileCreateParams
        {
            AllowContactSharing = null,AllowTemplateSharing = null,BillingContact = new BillingContactInfo(

            )
            {
                Email = "billing@acmecorp.com",
                Name = "Acme Corp",
                Address = "123 Main Street, New York, NY 10001, US",
                Phone = "+12025551234",
            },BillingModel = BillingModel.Profile,Brand = new BrandsBrandData()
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
            },Description = "Sales department sender profile",Icon = "https://example.com/sales-icon.png",InheritContacts = null,InheritTcrBrand = false,InheritTcrCampaign = false,InheritTemplates = null,PaymentDetails = null,ShortName = "SALES",WhatsappBusinessAccount = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials(

            )
            {
                AccessToken = "EAAxxxxxxxxxxxxxxx",
                WabaID = "123456789012345",
                PhoneNumberID = "987654321098765",
            },
        };

        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new ProfileCreateParams
        {
            AllowContactSharing = null,AllowTemplateSharing = null,BillingContact = new BillingContactInfo(

            )
            {
                Email = "billing@acmecorp.com",
                Name = "Acme Corp",
                Address = "123 Main Street, New York, NY 10001, US",
                Phone = "+12025551234",
            },BillingModel = BillingModel.Profile,Brand = new BrandsBrandData()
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
            },Description = "Sales department sender profile",Icon = "https://example.com/sales-icon.png",InheritContacts = null,InheritTcrBrand = false,InheritTcrCampaign = false,InheritTemplates = null,PaymentDetails = null,ShortName = "SALES",WhatsappBusinessAccount = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials(

            )
            {
                AccessToken = "EAAxxxxxxxxxxxxxxx",
                WabaID = "123456789012345",
                PhoneNumberID = "987654321098765",
            },

            // Null should be interpreted as omitted for these properties
            Name = null,Sandbox = null,IdempotencyKey = null,XProfileID = null,
        };

        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new ProfileCreateParams
        {
            Name = "Sales Team",Sandbox = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.AllowContactSharing);
        Assert.False(parameters.RawBodyData.ContainsKey("allow_contact_sharing"));Assert.Null(parameters.AllowTemplateSharing);
        Assert.False(parameters.RawBodyData.ContainsKey("allow_template_sharing"));Assert.Null(parameters.BillingContact);
        Assert.False(parameters.RawBodyData.ContainsKey("billing_contact"));Assert.Null(parameters.BillingModel);
        Assert.False(parameters.RawBodyData.ContainsKey("billing_model"));Assert.Null(parameters.Brand);
        Assert.False(parameters.RawBodyData.ContainsKey("brand"));Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));Assert.Null(parameters.Icon);
        Assert.False(parameters.RawBodyData.ContainsKey("icon"));Assert.Null(parameters.InheritContacts);
        Assert.False(parameters.RawBodyData.ContainsKey("inherit_contacts"));Assert.Null(parameters.InheritTcrBrand);
        Assert.False(parameters.RawBodyData.ContainsKey("inherit_tcr_brand"));Assert.Null(parameters.InheritTcrCampaign);
        Assert.False(parameters.RawBodyData.ContainsKey("inherit_tcr_campaign"));Assert.Null(parameters.InheritTemplates);
        Assert.False(parameters.RawBodyData.ContainsKey("inherit_templates"));Assert.Null(parameters.PaymentDetails);
        Assert.False(parameters.RawBodyData.ContainsKey("payment_details"));Assert.Null(parameters.ShortName);
        Assert.False(parameters.RawBodyData.ContainsKey("short_name"));Assert.Null(parameters.WhatsappBusinessAccount);
        Assert.False(parameters.RawBodyData.ContainsKey("whatsapp_business_account"));

    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {


        var parameters = new ProfileCreateParams
        {
            Name = "Sales Team",Sandbox = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            AllowContactSharing = null,AllowTemplateSharing = null,BillingContact = null,BillingModel = null,Brand = null,Description = null,Icon = null,InheritContacts = null,InheritTcrBrand = null,InheritTcrCampaign = null,InheritTemplates = null,PaymentDetails = null,ShortName = null,WhatsappBusinessAccount = null,
        };

        Assert.Null(parameters.AllowContactSharing);
        Assert.True(parameters.RawBodyData.ContainsKey("allow_contact_sharing"));Assert.Null(parameters.AllowTemplateSharing);
        Assert.True(parameters.RawBodyData.ContainsKey("allow_template_sharing"));Assert.Null(parameters.BillingContact);
        Assert.True(parameters.RawBodyData.ContainsKey("billing_contact"));Assert.Null(parameters.BillingModel);
        Assert.True(parameters.RawBodyData.ContainsKey("billing_model"));Assert.Null(parameters.Brand);
        Assert.True(parameters.RawBodyData.ContainsKey("brand"));Assert.Null(parameters.Description);
        Assert.True(parameters.RawBodyData.ContainsKey("description"));Assert.Null(parameters.Icon);
        Assert.True(parameters.RawBodyData.ContainsKey("icon"));Assert.Null(parameters.InheritContacts);
        Assert.True(parameters.RawBodyData.ContainsKey("inherit_contacts"));Assert.Null(parameters.InheritTcrBrand);
        Assert.True(parameters.RawBodyData.ContainsKey("inherit_tcr_brand"));Assert.Null(parameters.InheritTcrCampaign);
        Assert.True(parameters.RawBodyData.ContainsKey("inherit_tcr_campaign"));Assert.Null(parameters.InheritTemplates);
        Assert.True(parameters.RawBodyData.ContainsKey("inherit_templates"));Assert.Null(parameters.PaymentDetails);
        Assert.True(parameters.RawBodyData.ContainsKey("payment_details"));Assert.Null(parameters.ShortName);
        Assert.True(parameters.RawBodyData.ContainsKey("short_name"));Assert.Null(parameters.WhatsappBusinessAccount);
        Assert.True(parameters.RawBodyData.ContainsKey("whatsapp_business_account"));

    }

    [Fact]
    public void Url_Works()
    {
        ProfileCreateParams parameters = new();

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/profiles"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        ProfileCreateParams parameters = new()
        {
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
        var parameters = new ProfileCreateParams
        {
            AllowContactSharing = null,
            AllowTemplateSharing = null,
            BillingContact = new BillingContactInfo()
            {
                Email = "billing@acmecorp.com",
                Name = "Acme Corp",
                Address = "123 Main Street, New York, NY 10001, US",
                Phone = "+12025551234",
            },
            BillingModel = BillingModel.Profile,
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
            Description = "Sales department sender profile",
            Icon = "https://example.com/sales-icon.png",
            InheritContacts = null,
            InheritTcrBrand = false,
            InheritTcrCampaign = false,
            InheritTemplates = null,
            Name = "Sales Team",
            PaymentDetails = null,
            Sandbox = false,
            ShortName = "SALES",
            WhatsappBusinessAccount = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials(

            )
            {
                AccessToken = "EAAxxxxxxxxxxxxxxx",
                WabaID = "123456789012345",
                PhoneNumberID = "987654321098765",
            },
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        ProfileCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class BillingContactTest : TestBase
{
    [Fact]
    public void InfoValidationWorks()
    {
        BillingContact value = new BillingContactInfo()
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
        BillingContact value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void InfoSerializationRoundtripWorks()
    {
        BillingContact value = new BillingContactInfo()
        {
            Email = "dev@stainless.com",
            Name = "x",
            Address = "address",
            Phone = "phone",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingContact>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        BillingContact value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingContact>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class BillingModelTest : TestBase
{
    [Theory][InlineData(BillingModel.Profile)][InlineData(BillingModel.Organization)][InlineData(BillingModel.ProfileAndOrganization)]
    public void Validation_Works(BillingModel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillingModel> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BillingModel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(BillingModel.Profile)][InlineData(BillingModel.Organization)][InlineData(BillingModel.ProfileAndOrganization)]
    public void SerializationRoundtrip_Works(BillingModel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillingModel> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BillingModel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BillingModel>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BillingModel>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class BrandTest : TestBase
{
    [Fact]
    public void BrandsBrandDataValidationWorks()
    {
        Brand value = new BrandsBrandData()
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
        Brand value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void BrandsBrandDataSerializationRoundtripWorks()
    {
        Brand value = new BrandsBrandData()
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
        var deserialized = JsonSerializer.Deserialize<Brand>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Brand value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Brand>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PaymentDetailsTest : TestBase
{
    [Fact]
    public void PaymentDetailsValidationWorks()
    {
        PaymentDetails value = new ProfilePaymentDetails()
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
        PaymentDetails value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void PaymentDetailsSerializationRoundtripWorks()
    {
        PaymentDetails value = new ProfilePaymentDetails()
        {
            CardNumber = "3216699102256101",
            Cvc = "3216",
            Expiry = "11/66",
            ZipCode = "x",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentDetails>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        PaymentDetails value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentDetails>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class WhatsappBusinessAccountTest : TestBase
{
    [Fact]
    public void SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentialsValidationWorks(

    )
    {
        WhatsappBusinessAccount value = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials(

        )
        {
            AccessToken = "x",
            WabaID = "x",
            PhoneNumberID = "phone_number_id",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        WhatsappBusinessAccount value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentialsSerializationRoundtripWorks(

    )
    {
        WhatsappBusinessAccount value = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials(

        )
        {
            AccessToken = "x",
            WabaID = "x",
            PhoneNumberID = "phone_number_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WhatsappBusinessAccount>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        WhatsappBusinessAccount value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WhatsappBusinessAccount>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentialsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials
        {
            AccessToken = "x",WabaID = "x",PhoneNumberID = "phone_number_id",
        };

        string expectedAccessToken = "x";
        string expectedWabaID = "x";
        string expectedPhoneNumberID = "phone_number_id";

        Assert.Equal(expectedAccessToken, model.AccessToken);
        Assert.Equal(expectedWabaID, model.WabaID);
        Assert.Equal(expectedPhoneNumberID, model.PhoneNumberID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials
        {
            AccessToken = "x",WabaID = "x",PhoneNumberID = "phone_number_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials
        {
            AccessToken = "x",WabaID = "x",PhoneNumberID = "phone_number_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedAccessToken = "x";
        string expectedWabaID = "x";
        string expectedPhoneNumberID = "phone_number_id";

        Assert.Equal(expectedAccessToken, deserialized.AccessToken);
        Assert.Equal(expectedWabaID, deserialized.WabaID);
        Assert.Equal(expectedPhoneNumberID, deserialized.PhoneNumberID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials
        {
            AccessToken = "x",WabaID = "x",PhoneNumberID = "phone_number_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials
        {
            AccessToken = "x",WabaID = "x",
        };

        Assert.Null(model.PhoneNumberID);
        Assert.False(model.RawData.ContainsKey("phone_number_id"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials
        {
            AccessToken = "x",WabaID = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials
        {
            AccessToken = "x",WabaID = "x",

            PhoneNumberID = null,
        };

        Assert.Null(model.PhoneNumberID);
        Assert.True(model.RawData.ContainsKey("phone_number_id"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials
        {
            AccessToken = "x",WabaID = "x",

            PhoneNumberID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials
        {
            AccessToken = "x",WabaID = "x",PhoneNumberID = "phone_number_id",
        };

        SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials copied = new(model);

        Assert.Equal(model, copied);
    }
}