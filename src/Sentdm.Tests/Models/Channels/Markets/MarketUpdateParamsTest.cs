using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Channels.Markets;
using Sentdm.Models.Channels.Sms;

namespace Sentdm.Tests.Models.Channels.Markets;

public class MarketUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new MarketUpdateParams
        {
            Channel = "sms",
            Country = "US",
            Type = "TEN_DLC",
            Body = new()
            {
                Compliance = new()
                {
                    Brand = new()
                    {
                        BusinessName = "xxx",
                        City = "city",
                        ContactEmail = "dev@stainless.com",
                        ContactName = "contact_name",
                        ContactPhone = "contact_phone",
                        Country = "country",
                        EinIssuingCountry = "ein_issuing_country",
                        EntityType = EntityType.PrivateProfit,
                        Inherit = true,
                        LegalName = "legal_name",
                        PostalCode = "postal_code",
                        State = "state",
                        Street = "street",
                        TaxID = "xx",
                        TaxIDType = "tax_id_type",
                        Website = "website",
                    },
                    Campaign = new()
                    {
                        Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                        HelpKeywords = "help_keywords",
                        HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                        Inherit = true,
                        MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                        OptInKeywords = "opt_in_keywords",
                        OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                        OptOutKeywords = "opt_out_keywords",
                        OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                        PrivacyPolicyLink = "privacy_policy_link",
                        TermsAndConditionsLink = "terms_and_conditions_link",
                        UseCases =
                        [
                            new()
                            {
                                SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                                UseCaseValue = UseCaseUseCase.Marketing,
                            },
                        ],
                        Volume = "volume",
                    },
                },
                Sandbox = false,
            },
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string expectedChannel = "sms";
        string expectedCountry = "US";
        string expectedType = "TEN_DLC";
        Body expectedBody = new()
        {
            Compliance = new()
            {
                Brand = new()
                {
                    BusinessName = "xxx",
                    City = "city",
                    ContactEmail = "dev@stainless.com",
                    ContactName = "contact_name",
                    ContactPhone = "contact_phone",
                    Country = "country",
                    EinIssuingCountry = "ein_issuing_country",
                    EntityType = EntityType.PrivateProfit,
                    Inherit = true,
                    LegalName = "legal_name",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                    TaxID = "xx",
                    TaxIDType = "tax_id_type",
                    Website = "website",
                },
                Campaign = new()
                {
                    Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    HelpKeywords = "help_keywords",
                    HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                    Inherit = true,
                    MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    OptInKeywords = "opt_in_keywords",
                    OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                    OptOutKeywords = "opt_out_keywords",
                    OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                    PrivacyPolicyLink = "privacy_policy_link",
                    TermsAndConditionsLink = "terms_and_conditions_link",
                    UseCases =
                    [
                        new()
                        {
                            SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },
            Sandbox = false,
        };
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedChannel, parameters.Channel);
        Assert.Equal(expectedCountry, parameters.Country);
        Assert.Equal(expectedType, parameters.Type);
        Assert.Equal(expectedBody, parameters.Body);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new MarketUpdateParams
        {
            Channel = "sms",
            Country = "US",
            Type = "TEN_DLC",
            Body = new()
            {
                Compliance = new()
                {
                    Brand = new()
                    {
                        BusinessName = "xxx",
                        City = "city",
                        ContactEmail = "dev@stainless.com",
                        ContactName = "contact_name",
                        ContactPhone = "contact_phone",
                        Country = "country",
                        EinIssuingCountry = "ein_issuing_country",
                        EntityType = EntityType.PrivateProfit,
                        Inherit = true,
                        LegalName = "legal_name",
                        PostalCode = "postal_code",
                        State = "state",
                        Street = "street",
                        TaxID = "xx",
                        TaxIDType = "tax_id_type",
                        Website = "website",
                    },
                    Campaign = new()
                    {
                        Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                        HelpKeywords = "help_keywords",
                        HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                        Inherit = true,
                        MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                        OptInKeywords = "opt_in_keywords",
                        OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                        OptOutKeywords = "opt_out_keywords",
                        OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                        PrivacyPolicyLink = "privacy_policy_link",
                        TermsAndConditionsLink = "terms_and_conditions_link",
                        UseCases =
                        [
                            new()
                            {
                                SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                                UseCaseValue = UseCaseUseCase.Marketing,
                            },
                        ],
                        Volume = "volume",
                    },
                },
                Sandbox = false,
            },
        };

        Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));
        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new MarketUpdateParams
        {
            Channel = "sms",
            Country = "US",
            Type = "TEN_DLC",
            Body = new()
            {
                Compliance = new()
                {
                    Brand = new()
                    {
                        BusinessName = "xxx",
                        City = "city",
                        ContactEmail = "dev@stainless.com",
                        ContactName = "contact_name",
                        ContactPhone = "contact_phone",
                        Country = "country",
                        EinIssuingCountry = "ein_issuing_country",
                        EntityType = EntityType.PrivateProfit,
                        Inherit = true,
                        LegalName = "legal_name",
                        PostalCode = "postal_code",
                        State = "state",
                        Street = "street",
                        TaxID = "xx",
                        TaxIDType = "tax_id_type",
                        Website = "website",
                    },
                    Campaign = new()
                    {
                        Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                        HelpKeywords = "help_keywords",
                        HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                        Inherit = true,
                        MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                        OptInKeywords = "opt_in_keywords",
                        OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                        OptOutKeywords = "opt_out_keywords",
                        OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                        PrivacyPolicyLink = "privacy_policy_link",
                        TermsAndConditionsLink = "terms_and_conditions_link",
                        UseCases =
                        [
                            new()
                            {
                                SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                                UseCaseValue = UseCaseUseCase.Marketing,
                            },
                        ],
                        Volume = "volume",
                    },
                },
                Sandbox = false,
            },

            // Null should be interpreted as omitted for these properties
            IdempotencyKey = null,
            XProfileID = null,
        };

        Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));
        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));
    }

    [Fact]
    public void Url_Works()
    {
        MarketUpdateParams parameters = new()
        {
            Channel = "sms",
            Country = "US",
            Type = "TEN_DLC",
            Body = new()
            {
                Compliance = new()
                {
                    Brand = new()
                    {
                        BusinessName = "xxx",
                        City = "city",
                        ContactEmail = "dev@stainless.com",
                        ContactName = "contact_name",
                        ContactPhone = "contact_phone",
                        Country = "country",
                        EinIssuingCountry = "ein_issuing_country",
                        EntityType = EntityType.PrivateProfit,
                        Inherit = true,
                        LegalName = "legal_name",
                        PostalCode = "postal_code",
                        State = "state",
                        Street = "street",
                        TaxID = "xx",
                        TaxIDType = "tax_id_type",
                        Website = "website",
                    },
                    Campaign = new()
                    {
                        Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                        HelpKeywords = "help_keywords",
                        HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                        Inherit = true,
                        MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                        OptInKeywords = "opt_in_keywords",
                        OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                        OptOutKeywords = "opt_out_keywords",
                        OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                        PrivacyPolicyLink = "privacy_policy_link",
                        TermsAndConditionsLink = "terms_and_conditions_link",
                        UseCases =
                        [
                            new()
                            {
                                SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                                UseCaseValue = UseCaseUseCase.Marketing,
                            },
                        ],
                        Volume = "volume",
                    },
                },
                Sandbox = false,
            },
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/channels/sms/US/TEN_DLC"), url)
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        MarketUpdateParams parameters = new()
        {
            Channel = "sms",
            Country = "US",
            Type = "TEN_DLC",
            Body = new()
            {
                Compliance = new()
                {
                    Brand = new()
                    {
                        BusinessName = "xxx",
                        City = "city",
                        ContactEmail = "dev@stainless.com",
                        ContactName = "contact_name",
                        ContactPhone = "contact_phone",
                        Country = "country",
                        EinIssuingCountry = "ein_issuing_country",
                        EntityType = EntityType.PrivateProfit,
                        Inherit = true,
                        LegalName = "legal_name",
                        PostalCode = "postal_code",
                        State = "state",
                        Street = "street",
                        TaxID = "xx",
                        TaxIDType = "tax_id_type",
                        Website = "website",
                    },
                    Campaign = new()
                    {
                        Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                        HelpKeywords = "help_keywords",
                        HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                        Inherit = true,
                        MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                        OptInKeywords = "opt_in_keywords",
                        OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                        OptOutKeywords = "opt_out_keywords",
                        OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                        PrivacyPolicyLink = "privacy_policy_link",
                        TermsAndConditionsLink = "terms_and_conditions_link",
                        UseCases =
                        [
                            new()
                            {
                                SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                                UseCaseValue = UseCaseUseCase.Marketing,
                            },
                        ],
                        Volume = "volume",
                    },
                },
                Sandbox = false,
            },
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "My API Key" });

        Assert.Equal(["req_abc123_retry1"], requestMessage.Headers.GetValues("Idempotency-Key"));
        Assert.Equal(
            ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
            requestMessage.Headers.GetValues("x-profile-id")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new MarketUpdateParams
        {
            Channel = "sms",
            Country = "US",
            Type = "TEN_DLC",
            Body = new()
            {
                Compliance = new()
                {
                    Brand = new()
                    {
                        BusinessName = "xxx",
                        City = "city",
                        ContactEmail = "dev@stainless.com",
                        ContactName = "contact_name",
                        ContactPhone = "contact_phone",
                        Country = "country",
                        EinIssuingCountry = "ein_issuing_country",
                        EntityType = EntityType.PrivateProfit,
                        Inherit = true,
                        LegalName = "legal_name",
                        PostalCode = "postal_code",
                        State = "state",
                        Street = "street",
                        TaxID = "xx",
                        TaxIDType = "tax_id_type",
                        Website = "website",
                    },
                    Campaign = new()
                    {
                        Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                        HelpKeywords = "help_keywords",
                        HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                        Inherit = true,
                        MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                        OptInKeywords = "opt_in_keywords",
                        OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                        OptOutKeywords = "opt_out_keywords",
                        OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                        PrivacyPolicyLink = "privacy_policy_link",
                        TermsAndConditionsLink = "terms_and_conditions_link",
                        UseCases =
                        [
                            new()
                            {
                                SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                                UseCaseValue = UseCaseUseCase.Marketing,
                            },
                        ],
                        Volume = "volume",
                    },
                },
                Sandbox = false,
            },
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        MarketUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class BodyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Body
        {
            Compliance = new()
            {
                Brand = new()
                {
                    BusinessName = "xxx",
                    City = "city",
                    ContactEmail = "dev@stainless.com",
                    ContactName = "contact_name",
                    ContactPhone = "contact_phone",
                    Country = "country",
                    EinIssuingCountry = "ein_issuing_country",
                    EntityType = EntityType.PrivateProfit,
                    Inherit = true,
                    LegalName = "legal_name",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                    TaxID = "xx",
                    TaxIDType = "tax_id_type",
                    Website = "website",
                },
                Campaign = new()
                {
                    Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    HelpKeywords = "help_keywords",
                    HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                    Inherit = true,
                    MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    OptInKeywords = "opt_in_keywords",
                    OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                    OptOutKeywords = "opt_out_keywords",
                    OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                    PrivacyPolicyLink = "privacy_policy_link",
                    TermsAndConditionsLink = "terms_and_conditions_link",
                    UseCases =
                    [
                        new()
                        {
                            SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },
            Sandbox = false,
        };

        MarketCompliance expectedCompliance = new()
        {
            Brand = new()
            {
                BusinessName = "xxx",
                City = "city",
                ContactEmail = "dev@stainless.com",
                ContactName = "contact_name",
                ContactPhone = "contact_phone",
                Country = "country",
                EinIssuingCountry = "ein_issuing_country",
                EntityType = EntityType.PrivateProfit,
                Inherit = true,
                LegalName = "legal_name",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
                TaxID = "xx",
                TaxIDType = "tax_id_type",
                Website = "website",
            },
            Campaign = new()
            {
                Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                HelpKeywords = "help_keywords",
                HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                Inherit = true,
                MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                OptInKeywords = "opt_in_keywords",
                OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                OptOutKeywords = "opt_out_keywords",
                OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                PrivacyPolicyLink = "privacy_policy_link",
                TermsAndConditionsLink = "terms_and_conditions_link",
                UseCases =
                [
                    new()
                    {
                        SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                        UseCaseValue = UseCaseUseCase.Marketing,
                    },
                ],
                Volume = "volume",
            },
        };
        bool expectedSandbox = false;

        Assert.Equal(expectedCompliance, model.Compliance);
        Assert.Equal(expectedSandbox, model.Sandbox);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Body
        {
            Compliance = new()
            {
                Brand = new()
                {
                    BusinessName = "xxx",
                    City = "city",
                    ContactEmail = "dev@stainless.com",
                    ContactName = "contact_name",
                    ContactPhone = "contact_phone",
                    Country = "country",
                    EinIssuingCountry = "ein_issuing_country",
                    EntityType = EntityType.PrivateProfit,
                    Inherit = true,
                    LegalName = "legal_name",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                    TaxID = "xx",
                    TaxIDType = "tax_id_type",
                    Website = "website",
                },
                Campaign = new()
                {
                    Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    HelpKeywords = "help_keywords",
                    HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                    Inherit = true,
                    MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    OptInKeywords = "opt_in_keywords",
                    OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                    OptOutKeywords = "opt_out_keywords",
                    OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                    PrivacyPolicyLink = "privacy_policy_link",
                    TermsAndConditionsLink = "terms_and_conditions_link",
                    UseCases =
                    [
                        new()
                        {
                            SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },
            Sandbox = false,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Body>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Body
        {
            Compliance = new()
            {
                Brand = new()
                {
                    BusinessName = "xxx",
                    City = "city",
                    ContactEmail = "dev@stainless.com",
                    ContactName = "contact_name",
                    ContactPhone = "contact_phone",
                    Country = "country",
                    EinIssuingCountry = "ein_issuing_country",
                    EntityType = EntityType.PrivateProfit,
                    Inherit = true,
                    LegalName = "legal_name",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                    TaxID = "xx",
                    TaxIDType = "tax_id_type",
                    Website = "website",
                },
                Campaign = new()
                {
                    Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    HelpKeywords = "help_keywords",
                    HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                    Inherit = true,
                    MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    OptInKeywords = "opt_in_keywords",
                    OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                    OptOutKeywords = "opt_out_keywords",
                    OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                    PrivacyPolicyLink = "privacy_policy_link",
                    TermsAndConditionsLink = "terms_and_conditions_link",
                    UseCases =
                    [
                        new()
                        {
                            SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },
            Sandbox = false,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Body>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        MarketCompliance expectedCompliance = new()
        {
            Brand = new()
            {
                BusinessName = "xxx",
                City = "city",
                ContactEmail = "dev@stainless.com",
                ContactName = "contact_name",
                ContactPhone = "contact_phone",
                Country = "country",
                EinIssuingCountry = "ein_issuing_country",
                EntityType = EntityType.PrivateProfit,
                Inherit = true,
                LegalName = "legal_name",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
                TaxID = "xx",
                TaxIDType = "tax_id_type",
                Website = "website",
            },
            Campaign = new()
            {
                Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                HelpKeywords = "help_keywords",
                HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                Inherit = true,
                MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                OptInKeywords = "opt_in_keywords",
                OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                OptOutKeywords = "opt_out_keywords",
                OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                PrivacyPolicyLink = "privacy_policy_link",
                TermsAndConditionsLink = "terms_and_conditions_link",
                UseCases =
                [
                    new()
                    {
                        SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                        UseCaseValue = UseCaseUseCase.Marketing,
                    },
                ],
                Volume = "volume",
            },
        };
        bool expectedSandbox = false;

        Assert.Equal(expectedCompliance, deserialized.Compliance);
        Assert.Equal(expectedSandbox, deserialized.Sandbox);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Body
        {
            Compliance = new()
            {
                Brand = new()
                {
                    BusinessName = "xxx",
                    City = "city",
                    ContactEmail = "dev@stainless.com",
                    ContactName = "contact_name",
                    ContactPhone = "contact_phone",
                    Country = "country",
                    EinIssuingCountry = "ein_issuing_country",
                    EntityType = EntityType.PrivateProfit,
                    Inherit = true,
                    LegalName = "legal_name",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                    TaxID = "xx",
                    TaxIDType = "tax_id_type",
                    Website = "website",
                },
                Campaign = new()
                {
                    Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    HelpKeywords = "help_keywords",
                    HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                    Inherit = true,
                    MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    OptInKeywords = "opt_in_keywords",
                    OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                    OptOutKeywords = "opt_out_keywords",
                    OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                    PrivacyPolicyLink = "privacy_policy_link",
                    TermsAndConditionsLink = "terms_and_conditions_link",
                    UseCases =
                    [
                        new()
                        {
                            SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },
            Sandbox = false,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Body { };

        Assert.Null(model.Compliance);
        Assert.False(model.RawData.ContainsKey("compliance"));
        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Body { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Body
        {
            // Null should be interpreted as omitted for these properties
            Compliance = null,
            Sandbox = null,
        };

        Assert.Null(model.Compliance);
        Assert.False(model.RawData.ContainsKey("compliance"));
        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Body
        {
            // Null should be interpreted as omitted for these properties
            Compliance = null,
            Sandbox = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Body
        {
            Compliance = new()
            {
                Brand = new()
                {
                    BusinessName = "xxx",
                    City = "city",
                    ContactEmail = "dev@stainless.com",
                    ContactName = "contact_name",
                    ContactPhone = "contact_phone",
                    Country = "country",
                    EinIssuingCountry = "ein_issuing_country",
                    EntityType = EntityType.PrivateProfit,
                    Inherit = true,
                    LegalName = "legal_name",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                    TaxID = "xx",
                    TaxIDType = "tax_id_type",
                    Website = "website",
                },
                Campaign = new()
                {
                    Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    HelpKeywords = "help_keywords",
                    HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                    Inherit = true,
                    MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    OptInKeywords = "opt_in_keywords",
                    OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                    OptOutKeywords = "opt_out_keywords",
                    OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                    PrivacyPolicyLink = "privacy_policy_link",
                    TermsAndConditionsLink = "terms_and_conditions_link",
                    UseCases =
                    [
                        new()
                        {
                            SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },
            Sandbox = false,
        };

        Body copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class IntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new IntersectionMember1
        {
            Compliance = new()
            {
                Brand = new()
                {
                    BusinessName = "xxx",
                    City = "city",
                    ContactEmail = "dev@stainless.com",
                    ContactName = "contact_name",
                    ContactPhone = "contact_phone",
                    Country = "country",
                    EinIssuingCountry = "ein_issuing_country",
                    EntityType = EntityType.PrivateProfit,
                    Inherit = true,
                    LegalName = "legal_name",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                    TaxID = "xx",
                    TaxIDType = "tax_id_type",
                    Website = "website",
                },
                Campaign = new()
                {
                    Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    HelpKeywords = "help_keywords",
                    HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                    Inherit = true,
                    MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    OptInKeywords = "opt_in_keywords",
                    OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                    OptOutKeywords = "opt_out_keywords",
                    OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                    PrivacyPolicyLink = "privacy_policy_link",
                    TermsAndConditionsLink = "terms_and_conditions_link",
                    UseCases =
                    [
                        new()
                        {
                            SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },
            Sandbox = false,
        };

        MarketCompliance expectedCompliance = new()
        {
            Brand = new()
            {
                BusinessName = "xxx",
                City = "city",
                ContactEmail = "dev@stainless.com",
                ContactName = "contact_name",
                ContactPhone = "contact_phone",
                Country = "country",
                EinIssuingCountry = "ein_issuing_country",
                EntityType = EntityType.PrivateProfit,
                Inherit = true,
                LegalName = "legal_name",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
                TaxID = "xx",
                TaxIDType = "tax_id_type",
                Website = "website",
            },
            Campaign = new()
            {
                Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                HelpKeywords = "help_keywords",
                HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                Inherit = true,
                MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                OptInKeywords = "opt_in_keywords",
                OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                OptOutKeywords = "opt_out_keywords",
                OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                PrivacyPolicyLink = "privacy_policy_link",
                TermsAndConditionsLink = "terms_and_conditions_link",
                UseCases =
                [
                    new()
                    {
                        SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                        UseCaseValue = UseCaseUseCase.Marketing,
                    },
                ],
                Volume = "volume",
            },
        };
        bool expectedSandbox = false;

        Assert.Equal(expectedCompliance, model.Compliance);
        Assert.Equal(expectedSandbox, model.Sandbox);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new IntersectionMember1
        {
            Compliance = new()
            {
                Brand = new()
                {
                    BusinessName = "xxx",
                    City = "city",
                    ContactEmail = "dev@stainless.com",
                    ContactName = "contact_name",
                    ContactPhone = "contact_phone",
                    Country = "country",
                    EinIssuingCountry = "ein_issuing_country",
                    EntityType = EntityType.PrivateProfit,
                    Inherit = true,
                    LegalName = "legal_name",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                    TaxID = "xx",
                    TaxIDType = "tax_id_type",
                    Website = "website",
                },
                Campaign = new()
                {
                    Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    HelpKeywords = "help_keywords",
                    HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                    Inherit = true,
                    MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    OptInKeywords = "opt_in_keywords",
                    OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                    OptOutKeywords = "opt_out_keywords",
                    OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                    PrivacyPolicyLink = "privacy_policy_link",
                    TermsAndConditionsLink = "terms_and_conditions_link",
                    UseCases =
                    [
                        new()
                        {
                            SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },
            Sandbox = false,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new IntersectionMember1
        {
            Compliance = new()
            {
                Brand = new()
                {
                    BusinessName = "xxx",
                    City = "city",
                    ContactEmail = "dev@stainless.com",
                    ContactName = "contact_name",
                    ContactPhone = "contact_phone",
                    Country = "country",
                    EinIssuingCountry = "ein_issuing_country",
                    EntityType = EntityType.PrivateProfit,
                    Inherit = true,
                    LegalName = "legal_name",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                    TaxID = "xx",
                    TaxIDType = "tax_id_type",
                    Website = "website",
                },
                Campaign = new()
                {
                    Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    HelpKeywords = "help_keywords",
                    HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                    Inherit = true,
                    MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    OptInKeywords = "opt_in_keywords",
                    OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                    OptOutKeywords = "opt_out_keywords",
                    OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                    PrivacyPolicyLink = "privacy_policy_link",
                    TermsAndConditionsLink = "terms_and_conditions_link",
                    UseCases =
                    [
                        new()
                        {
                            SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },
            Sandbox = false,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        MarketCompliance expectedCompliance = new()
        {
            Brand = new()
            {
                BusinessName = "xxx",
                City = "city",
                ContactEmail = "dev@stainless.com",
                ContactName = "contact_name",
                ContactPhone = "contact_phone",
                Country = "country",
                EinIssuingCountry = "ein_issuing_country",
                EntityType = EntityType.PrivateProfit,
                Inherit = true,
                LegalName = "legal_name",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
                TaxID = "xx",
                TaxIDType = "tax_id_type",
                Website = "website",
            },
            Campaign = new()
            {
                Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                HelpKeywords = "help_keywords",
                HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                Inherit = true,
                MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                OptInKeywords = "opt_in_keywords",
                OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                OptOutKeywords = "opt_out_keywords",
                OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                PrivacyPolicyLink = "privacy_policy_link",
                TermsAndConditionsLink = "terms_and_conditions_link",
                UseCases =
                [
                    new()
                    {
                        SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                        UseCaseValue = UseCaseUseCase.Marketing,
                    },
                ],
                Volume = "volume",
            },
        };
        bool expectedSandbox = false;

        Assert.Equal(expectedCompliance, deserialized.Compliance);
        Assert.Equal(expectedSandbox, deserialized.Sandbox);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new IntersectionMember1
        {
            Compliance = new()
            {
                Brand = new()
                {
                    BusinessName = "xxx",
                    City = "city",
                    ContactEmail = "dev@stainless.com",
                    ContactName = "contact_name",
                    ContactPhone = "contact_phone",
                    Country = "country",
                    EinIssuingCountry = "ein_issuing_country",
                    EntityType = EntityType.PrivateProfit,
                    Inherit = true,
                    LegalName = "legal_name",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                    TaxID = "xx",
                    TaxIDType = "tax_id_type",
                    Website = "website",
                },
                Campaign = new()
                {
                    Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    HelpKeywords = "help_keywords",
                    HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                    Inherit = true,
                    MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    OptInKeywords = "opt_in_keywords",
                    OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                    OptOutKeywords = "opt_out_keywords",
                    OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                    PrivacyPolicyLink = "privacy_policy_link",
                    TermsAndConditionsLink = "terms_and_conditions_link",
                    UseCases =
                    [
                        new()
                        {
                            SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },
            Sandbox = false,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new IntersectionMember1 { };

        Assert.Null(model.Compliance);
        Assert.False(model.RawData.ContainsKey("compliance"));
        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new IntersectionMember1 { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new IntersectionMember1
        {
            // Null should be interpreted as omitted for these properties
            Compliance = null,
            Sandbox = null,
        };

        Assert.Null(model.Compliance);
        Assert.False(model.RawData.ContainsKey("compliance"));
        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new IntersectionMember1
        {
            // Null should be interpreted as omitted for these properties
            Compliance = null,
            Sandbox = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new IntersectionMember1
        {
            Compliance = new()
            {
                Brand = new()
                {
                    BusinessName = "xxx",
                    City = "city",
                    ContactEmail = "dev@stainless.com",
                    ContactName = "contact_name",
                    ContactPhone = "contact_phone",
                    Country = "country",
                    EinIssuingCountry = "ein_issuing_country",
                    EntityType = EntityType.PrivateProfit,
                    Inherit = true,
                    LegalName = "legal_name",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                    TaxID = "xx",
                    TaxIDType = "tax_id_type",
                    Website = "website",
                },
                Campaign = new()
                {
                    Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    HelpKeywords = "help_keywords",
                    HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
                    Inherit = true,
                    MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    OptInKeywords = "opt_in_keywords",
                    OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                    OptOutKeywords = "opt_out_keywords",
                    OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                    PrivacyPolicyLink = "privacy_policy_link",
                    TermsAndConditionsLink = "terms_and_conditions_link",
                    UseCases =
                    [
                        new()
                        {
                            SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                            UseCaseValue = UseCaseUseCase.Marketing,
                        },
                    ],
                    Volume = "volume",
                },
            },
            Sandbox = false,
        };

        IntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}
