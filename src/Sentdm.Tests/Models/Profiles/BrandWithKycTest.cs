using System;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Profiles;

namespace Sentdm.Tests.Models.Profiles;

public class BrandWithKycTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BrandWithKyc
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Business = new BrandBusiness(

            )
            {
                City = "city",
                Country = "country",
                CountryOfRegistration = "country_of_registration",
                EntityType = "entity_type",
                LegalName = "legal_name",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
                TaxID = "tax_id",
                TaxIDType = "tax_id_type",
                Url = "url",
            },Compliance = new BrandCompliance()
            {
                BrandRelationship = BrandRelationship.BasicAccount,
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
                PhoneNumberPrefix = "phone_number_prefix",
                PrimaryUseCase = "primary_use_case",
                Vertical = Vertical.Professional,
            },Contact = new BrandContact()
            {
                BusinessName = "business_name",
                Email = "email",
                Name = "name",
                Phone = "phone",
                PhoneCountryCode = "phone_country_code",
                Role = "role",
            },CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),CspID = "csp_id",IdentityStatus = IdentityStatus.SelfDeclared,IsInherited = true,Status = Status.Active,SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),SubmittedToTcr = true,TcrBrandID = "tcr_brand_id",UniversalEin = "universal_ein",UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        Business expectedBusiness = new BrandBusiness()
        {
            City = "city",
            Country = "country",
            CountryOfRegistration = "country_of_registration",
            EntityType = "entity_type",
            LegalName = "legal_name",
            PostalCode = "postal_code",
            State = "state",
            Street = "street",
            TaxID = "tax_id",
            TaxIDType = "tax_id_type",
            Url = "url",
        };
        BrandWithKycCompliance expectedCompliance = new BrandCompliance()
        {
            BrandRelationship = BrandRelationship.BasicAccount,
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
            PhoneNumberPrefix = "phone_number_prefix",
            PrimaryUseCase = "primary_use_case",
            Vertical = Vertical.Professional,
        };
        Contact expectedContact = new BrandContact()
        {
            BusinessName = "business_name",
            Email = "email",
            Name = "name",
            Phone = "phone",
            PhoneCountryCode = "phone_country_code",
            Role = "role",
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCspID = "csp_id";
        ApiEnum<string, IdentityStatus> expectedIdentityStatus = IdentityStatus.SelfDeclared;
        bool expectedIsInherited = true;
        ApiEnum<string, Status> expectedStatus = Status.Active;
        DateTimeOffset expectedSubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        bool expectedSubmittedToTcr = true;
        string expectedTcrBrandID = "tcr_brand_id";
        string expectedUniversalEin = "universal_ein";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedBusiness, model.Business);
        Assert.Equal(expectedCompliance, model.Compliance);
        Assert.Equal(expectedContact, model.Contact);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCspID, model.CspID);
        Assert.Equal(expectedIdentityStatus, model.IdentityStatus);
        Assert.Equal(expectedIsInherited, model.IsInherited);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSubmittedAt, model.SubmittedAt);
        Assert.Equal(expectedSubmittedToTcr, model.SubmittedToTcr);
        Assert.Equal(expectedTcrBrandID, model.TcrBrandID);
        Assert.Equal(expectedUniversalEin, model.UniversalEin);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BrandWithKyc
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Business = new BrandBusiness(

            )
            {
                City = "city",
                Country = "country",
                CountryOfRegistration = "country_of_registration",
                EntityType = "entity_type",
                LegalName = "legal_name",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
                TaxID = "tax_id",
                TaxIDType = "tax_id_type",
                Url = "url",
            },Compliance = new BrandCompliance()
            {
                BrandRelationship = BrandRelationship.BasicAccount,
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
                PhoneNumberPrefix = "phone_number_prefix",
                PrimaryUseCase = "primary_use_case",
                Vertical = Vertical.Professional,
            },Contact = new BrandContact()
            {
                BusinessName = "business_name",
                Email = "email",
                Name = "name",
                Phone = "phone",
                PhoneCountryCode = "phone_country_code",
                Role = "role",
            },CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),CspID = "csp_id",IdentityStatus = IdentityStatus.SelfDeclared,IsInherited = true,Status = Status.Active,SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),SubmittedToTcr = true,TcrBrandID = "tcr_brand_id",UniversalEin = "universal_ein",UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BrandWithKyc>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BrandWithKyc
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Business = new BrandBusiness(

            )
            {
                City = "city",
                Country = "country",
                CountryOfRegistration = "country_of_registration",
                EntityType = "entity_type",
                LegalName = "legal_name",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
                TaxID = "tax_id",
                TaxIDType = "tax_id_type",
                Url = "url",
            },Compliance = new BrandCompliance()
            {
                BrandRelationship = BrandRelationship.BasicAccount,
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
                PhoneNumberPrefix = "phone_number_prefix",
                PrimaryUseCase = "primary_use_case",
                Vertical = Vertical.Professional,
            },Contact = new BrandContact()
            {
                BusinessName = "business_name",
                Email = "email",
                Name = "name",
                Phone = "phone",
                PhoneCountryCode = "phone_country_code",
                Role = "role",
            },CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),CspID = "csp_id",IdentityStatus = IdentityStatus.SelfDeclared,IsInherited = true,Status = Status.Active,SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),SubmittedToTcr = true,TcrBrandID = "tcr_brand_id",UniversalEin = "universal_ein",UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BrandWithKyc>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        Business expectedBusiness = new BrandBusiness()
        {
            City = "city",
            Country = "country",
            CountryOfRegistration = "country_of_registration",
            EntityType = "entity_type",
            LegalName = "legal_name",
            PostalCode = "postal_code",
            State = "state",
            Street = "street",
            TaxID = "tax_id",
            TaxIDType = "tax_id_type",
            Url = "url",
        };
        BrandWithKycCompliance expectedCompliance = new BrandCompliance()
        {
            BrandRelationship = BrandRelationship.BasicAccount,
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
            PhoneNumberPrefix = "phone_number_prefix",
            PrimaryUseCase = "primary_use_case",
            Vertical = Vertical.Professional,
        };
        Contact expectedContact = new BrandContact()
        {
            BusinessName = "business_name",
            Email = "email",
            Name = "name",
            Phone = "phone",
            PhoneCountryCode = "phone_country_code",
            Role = "role",
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCspID = "csp_id";
        ApiEnum<string, IdentityStatus> expectedIdentityStatus = IdentityStatus.SelfDeclared;
        bool expectedIsInherited = true;
        ApiEnum<string, Status> expectedStatus = Status.Active;
        DateTimeOffset expectedSubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        bool expectedSubmittedToTcr = true;
        string expectedTcrBrandID = "tcr_brand_id";
        string expectedUniversalEin = "universal_ein";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedBusiness, deserialized.Business);
        Assert.Equal(expectedCompliance, deserialized.Compliance);
        Assert.Equal(expectedContact, deserialized.Contact);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCspID, deserialized.CspID);
        Assert.Equal(expectedIdentityStatus, deserialized.IdentityStatus);
        Assert.Equal(expectedIsInherited, deserialized.IsInherited);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSubmittedAt, deserialized.SubmittedAt);
        Assert.Equal(expectedSubmittedToTcr, deserialized.SubmittedToTcr);
        Assert.Equal(expectedTcrBrandID, deserialized.TcrBrandID);
        Assert.Equal(expectedUniversalEin, deserialized.UniversalEin);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BrandWithKyc
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Business = new BrandBusiness(

            )
            {
                City = "city",
                Country = "country",
                CountryOfRegistration = "country_of_registration",
                EntityType = "entity_type",
                LegalName = "legal_name",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
                TaxID = "tax_id",
                TaxIDType = "tax_id_type",
                Url = "url",
            },Compliance = new BrandCompliance()
            {
                BrandRelationship = BrandRelationship.BasicAccount,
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
                PhoneNumberPrefix = "phone_number_prefix",
                PrimaryUseCase = "primary_use_case",
                Vertical = Vertical.Professional,
            },Contact = new BrandContact()
            {
                BusinessName = "business_name",
                Email = "email",
                Name = "name",
                Phone = "phone",
                PhoneCountryCode = "phone_country_code",
                Role = "role",
            },CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),CspID = "csp_id",IdentityStatus = IdentityStatus.SelfDeclared,IsInherited = true,Status = Status.Active,SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),SubmittedToTcr = true,TcrBrandID = "tcr_brand_id",UniversalEin = "universal_ein",UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BrandWithKyc
        {
            Business = new BrandBusiness()
            {
                City = "city",
                Country = "country",
                CountryOfRegistration = "country_of_registration",
                EntityType = "entity_type",
                LegalName = "legal_name",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
                TaxID = "tax_id",
                TaxIDType = "tax_id_type",
                Url = "url",
            },Compliance = new BrandCompliance()
            {
                BrandRelationship = BrandRelationship.BasicAccount,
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
                PhoneNumberPrefix = "phone_number_prefix",
                PrimaryUseCase = "primary_use_case",
                Vertical = Vertical.Professional,
            },Contact = new BrandContact()
            {
                BusinessName = "business_name",
                Email = "email",
                Name = "name",
                Phone = "phone",
                PhoneCountryCode = "phone_country_code",
                Role = "role",
            },CspID = "csp_id",IdentityStatus = IdentityStatus.SelfDeclared,Status = Status.Active,SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),TcrBrandID = "tcr_brand_id",UniversalEin = "universal_ein",UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));Assert.Null(model.CreatedAt);
        Assert.False(model.RawData.ContainsKey("created_at"));Assert.Null(model.IsInherited);
        Assert.False(model.RawData.ContainsKey("is_inherited"));Assert.Null(model.SubmittedToTcr);
        Assert.False(model.RawData.ContainsKey("submitted_to_tcr"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BrandWithKyc
        {
            Business = new BrandBusiness()
            {
                City = "city",
                Country = "country",
                CountryOfRegistration = "country_of_registration",
                EntityType = "entity_type",
                LegalName = "legal_name",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
                TaxID = "tax_id",
                TaxIDType = "tax_id_type",
                Url = "url",
            },Compliance = new BrandCompliance()
            {
                BrandRelationship = BrandRelationship.BasicAccount,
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
                PhoneNumberPrefix = "phone_number_prefix",
                PrimaryUseCase = "primary_use_case",
                Vertical = Vertical.Professional,
            },Contact = new BrandContact()
            {
                BusinessName = "business_name",
                Email = "email",
                Name = "name",
                Phone = "phone",
                PhoneCountryCode = "phone_country_code",
                Role = "role",
            },CspID = "csp_id",IdentityStatus = IdentityStatus.SelfDeclared,Status = Status.Active,SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),TcrBrandID = "tcr_brand_id",UniversalEin = "universal_ein",UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BrandWithKyc
        {
            Business = new BrandBusiness()
            {
                City = "city",
                Country = "country",
                CountryOfRegistration = "country_of_registration",
                EntityType = "entity_type",
                LegalName = "legal_name",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
                TaxID = "tax_id",
                TaxIDType = "tax_id_type",
                Url = "url",
            },Compliance = new BrandCompliance()
            {
                BrandRelationship = BrandRelationship.BasicAccount,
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
                PhoneNumberPrefix = "phone_number_prefix",
                PrimaryUseCase = "primary_use_case",
                Vertical = Vertical.Professional,
            },Contact = new BrandContact()
            {
                BusinessName = "business_name",
                Email = "email",
                Name = "name",
                Phone = "phone",
                PhoneCountryCode = "phone_country_code",
                Role = "role",
            },CspID = "csp_id",IdentityStatus = IdentityStatus.SelfDeclared,Status = Status.Active,SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),TcrBrandID = "tcr_brand_id",UniversalEin = "universal_ein",UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            ID = null,CreatedAt = null,IsInherited = null,SubmittedToTcr = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));Assert.Null(model.CreatedAt);
        Assert.False(model.RawData.ContainsKey("created_at"));Assert.Null(model.IsInherited);
        Assert.False(model.RawData.ContainsKey("is_inherited"));Assert.Null(model.SubmittedToTcr);
        Assert.False(model.RawData.ContainsKey("submitted_to_tcr"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BrandWithKyc
        {
            Business = new BrandBusiness()
            {
                City = "city",
                Country = "country",
                CountryOfRegistration = "country_of_registration",
                EntityType = "entity_type",
                LegalName = "legal_name",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
                TaxID = "tax_id",
                TaxIDType = "tax_id_type",
                Url = "url",
            },Compliance = new BrandCompliance()
            {
                BrandRelationship = BrandRelationship.BasicAccount,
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
                PhoneNumberPrefix = "phone_number_prefix",
                PrimaryUseCase = "primary_use_case",
                Vertical = Vertical.Professional,
            },Contact = new BrandContact()
            {
                BusinessName = "business_name",
                Email = "email",
                Name = "name",
                Phone = "phone",
                PhoneCountryCode = "phone_country_code",
                Role = "role",
            },CspID = "csp_id",IdentityStatus = IdentityStatus.SelfDeclared,Status = Status.Active,SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),TcrBrandID = "tcr_brand_id",UniversalEin = "universal_ein",UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            ID = null,CreatedAt = null,IsInherited = null,SubmittedToTcr = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BrandWithKyc
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),IsInherited = true,SubmittedToTcr = true,
        };

        Assert.Null(model.Business);
        Assert.False(model.RawData.ContainsKey("business"));Assert.Null(model.Compliance);
        Assert.False(model.RawData.ContainsKey("compliance"));Assert.Null(model.Contact);
        Assert.False(model.RawData.ContainsKey("contact"));Assert.Null(model.CspID);
        Assert.False(model.RawData.ContainsKey("csp_id"));Assert.Null(model.IdentityStatus);
        Assert.False(model.RawData.ContainsKey("identity_status"));Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));Assert.Null(model.SubmittedAt);
        Assert.False(model.RawData.ContainsKey("submitted_at"));Assert.Null(model.TcrBrandID);
        Assert.False(model.RawData.ContainsKey("tcr_brand_id"));Assert.Null(model.UniversalEin);
        Assert.False(model.RawData.ContainsKey("universal_ein"));Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BrandWithKyc
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),IsInherited = true,SubmittedToTcr = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BrandWithKyc
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),IsInherited = true,SubmittedToTcr = true,

            Business = null,Compliance = null,Contact = null,CspID = null,IdentityStatus = null,Status = null,SubmittedAt = null,TcrBrandID = null,UniversalEin = null,UpdatedAt = null,
        };

        Assert.Null(model.Business);
        Assert.True(model.RawData.ContainsKey("business"));Assert.Null(model.Compliance);
        Assert.True(model.RawData.ContainsKey("compliance"));Assert.Null(model.Contact);
        Assert.True(model.RawData.ContainsKey("contact"));Assert.Null(model.CspID);
        Assert.True(model.RawData.ContainsKey("csp_id"));Assert.Null(model.IdentityStatus);
        Assert.True(model.RawData.ContainsKey("identity_status"));Assert.Null(model.Status);
        Assert.True(model.RawData.ContainsKey("status"));Assert.Null(model.SubmittedAt);
        Assert.True(model.RawData.ContainsKey("submitted_at"));Assert.Null(model.TcrBrandID);
        Assert.True(model.RawData.ContainsKey("tcr_brand_id"));Assert.Null(model.UniversalEin);
        Assert.True(model.RawData.ContainsKey("universal_ein"));Assert.Null(model.UpdatedAt);
        Assert.True(model.RawData.ContainsKey("updated_at"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BrandWithKyc
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),IsInherited = true,SubmittedToTcr = true,

            Business = null,Compliance = null,Contact = null,CspID = null,IdentityStatus = null,Status = null,SubmittedAt = null,TcrBrandID = null,UniversalEin = null,UpdatedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BrandWithKyc
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",Business = new BrandBusiness(

            )
            {
                City = "city",
                Country = "country",
                CountryOfRegistration = "country_of_registration",
                EntityType = "entity_type",
                LegalName = "legal_name",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
                TaxID = "tax_id",
                TaxIDType = "tax_id_type",
                Url = "url",
            },Compliance = new BrandCompliance()
            {
                BrandRelationship = BrandRelationship.BasicAccount,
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
                PhoneNumberPrefix = "phone_number_prefix",
                PrimaryUseCase = "primary_use_case",
                Vertical = Vertical.Professional,
            },Contact = new BrandContact()
            {
                BusinessName = "business_name",
                Email = "email",
                Name = "name",
                Phone = "phone",
                PhoneCountryCode = "phone_country_code",
                Role = "role",
            },CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),CspID = "csp_id",IdentityStatus = IdentityStatus.SelfDeclared,IsInherited = true,Status = Status.Active,SubmittedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),SubmittedToTcr = true,TcrBrandID = "tcr_brand_id",UniversalEin = "universal_ein",UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        BrandWithKyc copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BusinessTest : TestBase
{
    [Fact]
    public void BrandValidationWorks()
    {
        Business value = new BrandBusiness()
        {
            City = "city",
            Country = "country",
            CountryOfRegistration = "country_of_registration",
            EntityType = "entity_type",
            LegalName = "legal_name",
            PostalCode = "postal_code",
            State = "state",
            Street = "street",
            TaxID = "tax_id",
            TaxIDType = "tax_id_type",
            Url = "url",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Business value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void BrandSerializationRoundtripWorks()
    {
        Business value = new BrandBusiness()
        {
            City = "city",
            Country = "country",
            CountryOfRegistration = "country_of_registration",
            EntityType = "entity_type",
            LegalName = "legal_name",
            PostalCode = "postal_code",
            State = "state",
            Street = "street",
            TaxID = "tax_id",
            TaxIDType = "tax_id_type",
            Url = "url",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Business>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Business value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Business>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class BrandWithKycComplianceTest : TestBase
{
    [Fact]
    public void BrandValidationWorks()
    {
        BrandWithKycCompliance value = new BrandCompliance()
        {
            BrandRelationship = BrandRelationship.BasicAccount,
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
            PhoneNumberPrefix = "phone_number_prefix",
            PrimaryUseCase = "primary_use_case",
            Vertical = Vertical.Professional,
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        BrandWithKycCompliance value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void BrandSerializationRoundtripWorks()
    {
        BrandWithKycCompliance value = new BrandCompliance()
        {
            BrandRelationship = BrandRelationship.BasicAccount,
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
            PhoneNumberPrefix = "phone_number_prefix",
            PrimaryUseCase = "primary_use_case",
            Vertical = Vertical.Professional,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BrandWithKycCompliance>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        BrandWithKycCompliance value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BrandWithKycCompliance>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ContactTest : TestBase
{
    [Fact]
    public void BrandValidationWorks()
    {
        Contact value = new BrandContact()
        {
            BusinessName = "business_name",
            Email = "email",
            Name = "name",
            Phone = "phone",
            PhoneCountryCode = "phone_country_code",
            Role = "role",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Contact value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void BrandSerializationRoundtripWorks()
    {
        Contact value = new BrandContact()
        {
            BusinessName = "business_name",
            Email = "email",
            Name = "name",
            Phone = "phone",
            PhoneCountryCode = "phone_country_code",
            Role = "role",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Contact>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Contact value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Contact>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class IdentityStatusTest : TestBase
{
    [Theory][InlineData(IdentityStatus.SelfDeclared)][InlineData(IdentityStatus.Unverified)][InlineData(IdentityStatus.Verified)][InlineData(IdentityStatus.VettedVerified)]
    public void Validation_Works(IdentityStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, IdentityStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, IdentityStatus>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(IdentityStatus.SelfDeclared)][InlineData(IdentityStatus.Unverified)][InlineData(IdentityStatus.Verified)][InlineData(IdentityStatus.VettedVerified)]
    public void SerializationRoundtrip_Works(IdentityStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, IdentityStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, IdentityStatus>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, IdentityStatus>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, IdentityStatus>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class StatusTest : TestBase
{
    [Theory][InlineData(Status.Active)][InlineData(Status.Inactive)][InlineData(Status.Suspended)]
    public void Validation_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(Status.Active)][InlineData(Status.Inactive)][InlineData(Status.Suspended)]
    public void SerializationRoundtrip_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}