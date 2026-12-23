using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.SenderProfiles;

namespace Sentdm.Tests.Models.SenderProfiles;

public class SenderProfileChannelsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SenderProfileChannels
        {
            Rcs = new()
            {
                Description = "P",
                AgentUseCase = "P",
                BannerUrl = "https://",
                BillingCategory = "billing_category",
                BrandColor = "#e1cb97",
                BrandEmail = "P",
                BrandName = "P",
                BrandPhoneNumber = "P",
                BriefCompanyDescription = "P",
                CompanyEin = "P",
                ContactNameAndTitle = "P",
                CustomerSupportEmail = "P",
                CustomerSupportPhoneNumber = "P",
                DisplayName = "P",
                EntityType = "P",
                HelpMessage = "P",
                HostingRegion = "hosting_region",
                LogoUrl = "https://",
                OfficialAddress = new()
                {
                    City = "city",
                    Country = "country",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                },
                OptInProcessDescription = "P",
                OptInScreenshotUrl = "opt_in_screenshot_url",
                PrivacyPolicyUrl = "https://",
                SampleMessages =
                [
                    "string"
                ],
                StartMessage = "P",
                StopMessage = "P",
                TermsAndConditionsUrl = "https://",
                WebsiteUrl = "https://",
            },Sms = new()
            {
                Country = "xx",
                AreaCodes =
                [
                    "string"
                ],
                NumberType = "number_type",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        Quantity = 1,
                    },
                ],
                SenderValue = "sender_value",
            },Whatsapp = new()
            {
                PhoneNumberID = "x",
                WabaID = "P",
            },
        };

        SenderProfileRcs expectedRcs = new()
        {
            Description = "P",
            AgentUseCase = "P",
            BannerUrl = "https://",
            BillingCategory = "billing_category",
            BrandColor = "#e1cb97",
            BrandEmail = "P",
            BrandName = "P",
            BrandPhoneNumber = "P",
            BriefCompanyDescription = "P",
            CompanyEin = "P",
            ContactNameAndTitle = "P",
            CustomerSupportEmail = "P",
            CustomerSupportPhoneNumber = "P",
            DisplayName = "P",
            EntityType = "P",
            HelpMessage = "P",
            HostingRegion = "hosting_region",
            LogoUrl = "https://",
            OfficialAddress = new()
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },
            OptInProcessDescription = "P",
            OptInScreenshotUrl = "opt_in_screenshot_url",
            PrivacyPolicyUrl = "https://",
            SampleMessages =
            [
                "string"
            ],
            StartMessage = "P",
            StopMessage = "P",
            TermsAndConditionsUrl = "https://",
            WebsiteUrl = "https://",
        };
        SenderProfileSms expectedSms = new()
        {
            Country = "xx",
            AreaCodes =
            [
                "string"
            ],
            NumberType = "number_type",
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
        SenderProfileWhatsapp expectedWhatsapp = new()
        {
            PhoneNumberID = "x",
            WabaID = "P",
        };

        Assert.Equal(expectedRcs, model.Rcs);
        Assert.Equal(expectedSms, model.Sms);
        Assert.Equal(expectedWhatsapp, model.Whatsapp);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SenderProfileChannels
        {
            Rcs = new()
            {
                Description = "P",
                AgentUseCase = "P",
                BannerUrl = "https://",
                BillingCategory = "billing_category",
                BrandColor = "#e1cb97",
                BrandEmail = "P",
                BrandName = "P",
                BrandPhoneNumber = "P",
                BriefCompanyDescription = "P",
                CompanyEin = "P",
                ContactNameAndTitle = "P",
                CustomerSupportEmail = "P",
                CustomerSupportPhoneNumber = "P",
                DisplayName = "P",
                EntityType = "P",
                HelpMessage = "P",
                HostingRegion = "hosting_region",
                LogoUrl = "https://",
                OfficialAddress = new()
                {
                    City = "city",
                    Country = "country",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                },
                OptInProcessDescription = "P",
                OptInScreenshotUrl = "opt_in_screenshot_url",
                PrivacyPolicyUrl = "https://",
                SampleMessages =
                [
                    "string"
                ],
                StartMessage = "P",
                StopMessage = "P",
                TermsAndConditionsUrl = "https://",
                WebsiteUrl = "https://",
            },Sms = new()
            {
                Country = "xx",
                AreaCodes =
                [
                    "string"
                ],
                NumberType = "number_type",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        Quantity = 1,
                    },
                ],
                SenderValue = "sender_value",
            },Whatsapp = new()
            {
                PhoneNumberID = "x",
                WabaID = "P",
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SenderProfileChannels>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SenderProfileChannels
        {
            Rcs = new()
            {
                Description = "P",
                AgentUseCase = "P",
                BannerUrl = "https://",
                BillingCategory = "billing_category",
                BrandColor = "#e1cb97",
                BrandEmail = "P",
                BrandName = "P",
                BrandPhoneNumber = "P",
                BriefCompanyDescription = "P",
                CompanyEin = "P",
                ContactNameAndTitle = "P",
                CustomerSupportEmail = "P",
                CustomerSupportPhoneNumber = "P",
                DisplayName = "P",
                EntityType = "P",
                HelpMessage = "P",
                HostingRegion = "hosting_region",
                LogoUrl = "https://",
                OfficialAddress = new()
                {
                    City = "city",
                    Country = "country",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                },
                OptInProcessDescription = "P",
                OptInScreenshotUrl = "opt_in_screenshot_url",
                PrivacyPolicyUrl = "https://",
                SampleMessages =
                [
                    "string"
                ],
                StartMessage = "P",
                StopMessage = "P",
                TermsAndConditionsUrl = "https://",
                WebsiteUrl = "https://",
            },Sms = new()
            {
                Country = "xx",
                AreaCodes =
                [
                    "string"
                ],
                NumberType = "number_type",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        Quantity = 1,
                    },
                ],
                SenderValue = "sender_value",
            },Whatsapp = new()
            {
                PhoneNumberID = "x",
                WabaID = "P",
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SenderProfileChannels>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        SenderProfileRcs expectedRcs = new()
        {
            Description = "P",
            AgentUseCase = "P",
            BannerUrl = "https://",
            BillingCategory = "billing_category",
            BrandColor = "#e1cb97",
            BrandEmail = "P",
            BrandName = "P",
            BrandPhoneNumber = "P",
            BriefCompanyDescription = "P",
            CompanyEin = "P",
            ContactNameAndTitle = "P",
            CustomerSupportEmail = "P",
            CustomerSupportPhoneNumber = "P",
            DisplayName = "P",
            EntityType = "P",
            HelpMessage = "P",
            HostingRegion = "hosting_region",
            LogoUrl = "https://",
            OfficialAddress = new()
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },
            OptInProcessDescription = "P",
            OptInScreenshotUrl = "opt_in_screenshot_url",
            PrivacyPolicyUrl = "https://",
            SampleMessages =
            [
                "string"
            ],
            StartMessage = "P",
            StopMessage = "P",
            TermsAndConditionsUrl = "https://",
            WebsiteUrl = "https://",
        };
        SenderProfileSms expectedSms = new()
        {
            Country = "xx",
            AreaCodes =
            [
                "string"
            ],
            NumberType = "number_type",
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
        SenderProfileWhatsapp expectedWhatsapp = new()
        {
            PhoneNumberID = "x",
            WabaID = "P",
        };

        Assert.Equal(expectedRcs, deserialized.Rcs);
        Assert.Equal(expectedSms, deserialized.Sms);
        Assert.Equal(expectedWhatsapp, deserialized.Whatsapp);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SenderProfileChannels
        {
            Rcs = new()
            {
                Description = "P",
                AgentUseCase = "P",
                BannerUrl = "https://",
                BillingCategory = "billing_category",
                BrandColor = "#e1cb97",
                BrandEmail = "P",
                BrandName = "P",
                BrandPhoneNumber = "P",
                BriefCompanyDescription = "P",
                CompanyEin = "P",
                ContactNameAndTitle = "P",
                CustomerSupportEmail = "P",
                CustomerSupportPhoneNumber = "P",
                DisplayName = "P",
                EntityType = "P",
                HelpMessage = "P",
                HostingRegion = "hosting_region",
                LogoUrl = "https://",
                OfficialAddress = new()
                {
                    City = "city",
                    Country = "country",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                },
                OptInProcessDescription = "P",
                OptInScreenshotUrl = "opt_in_screenshot_url",
                PrivacyPolicyUrl = "https://",
                SampleMessages =
                [
                    "string"
                ],
                StartMessage = "P",
                StopMessage = "P",
                TermsAndConditionsUrl = "https://",
                WebsiteUrl = "https://",
            },Sms = new()
            {
                Country = "xx",
                AreaCodes =
                [
                    "string"
                ],
                NumberType = "number_type",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        Quantity = 1,
                    },
                ],
                SenderValue = "sender_value",
            },Whatsapp = new()
            {
                PhoneNumberID = "x",
                WabaID = "P",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SenderProfileChannels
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
        var model = new SenderProfileChannels
        {

        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SenderProfileChannels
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
        var model = new SenderProfileChannels
        {


            Rcs = null,Sms = null,Whatsapp = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SenderProfileChannels
        {
            Rcs = new()
            {
                Description = "P",
                AgentUseCase = "P",
                BannerUrl = "https://",
                BillingCategory = "billing_category",
                BrandColor = "#e1cb97",
                BrandEmail = "P",
                BrandName = "P",
                BrandPhoneNumber = "P",
                BriefCompanyDescription = "P",
                CompanyEin = "P",
                ContactNameAndTitle = "P",
                CustomerSupportEmail = "P",
                CustomerSupportPhoneNumber = "P",
                DisplayName = "P",
                EntityType = "P",
                HelpMessage = "P",
                HostingRegion = "hosting_region",
                LogoUrl = "https://",
                OfficialAddress = new()
                {
                    City = "city",
                    Country = "country",
                    PostalCode = "postal_code",
                    State = "state",
                    Street = "street",
                },
                OptInProcessDescription = "P",
                OptInScreenshotUrl = "opt_in_screenshot_url",
                PrivacyPolicyUrl = "https://",
                SampleMessages =
                [
                    "string"
                ],
                StartMessage = "P",
                StopMessage = "P",
                TermsAndConditionsUrl = "https://",
                WebsiteUrl = "https://",
            },Sms = new()
            {
                Country = "xx",
                AreaCodes =
                [
                    "string"
                ],
                NumberType = "number_type",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        Quantity = 1,
                    },
                ],
                SenderValue = "sender_value",
            },Whatsapp = new()
            {
                PhoneNumberID = "x",
                WabaID = "P",
            },
        };

        SenderProfileChannels copied = new(model);

        Assert.Equal(model, copied);
    }
}