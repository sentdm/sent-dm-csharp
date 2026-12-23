using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using ChannelsRcs = Sentdm.Models.Channels.Rcs;
using Sentdm.Models.SenderProfiles;

namespace Sentdm.Tests.Models.SenderProfiles;

public class SenderProfileRcsTest : TestBase
{
    [Fact]
    public void UnionMember0ValidationWorks()
    {
        SenderProfileRcs value = new UnionMember0()
        {
            AgentUseCase = AgentUseCase.Verification,
            BannerUrl = "https://",
            BillingCategory = BillingCategory.Conversational,
            BrandColor = "#e1cb97",
            BrandEmail = "P",
            BrandName = "P",
            BrandPhoneNumber = "P",
            BriefCompanyDescription = "P",
            CompanyEin = "P",
            ContactNameAndTitle = "P",
            CustomerSupportEmail = "P",
            CustomerSupportPhoneNumber = "P",
            Description = "P",
            DisplayName = "P",
            EntityType = "P",
            HelpMessage = "P",
            HostingRegion = HostingRegion.Us,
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
        value.Validate();
    }

    [Fact]
    public void UnionMember1ValidationWorks()
    {
        SenderProfileRcs value = new UnionMember1()
        {
            AgentUseCase = UnionMember1AgentUseCase.Verification,
            BannerUrl = "https://",
            BrandColor = "#e1cb97",
            BrandEmail = "P",
            BrandName = "P",
            BrandPhoneNumber = "P",
            BriefCompanyDescription = "P",
            CompanyEin = "P",
            ContactNameAndTitle = "P",
            CustomerSupportEmail = "P",
            CustomerSupportPhoneNumber = "P",
            Description = "P",
            DisplayName = "P",
            EntityType = "P",
            HelpMessage = "P",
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
            PrivacyPolicyUrl = "https://",
            SampleMessages =
            [
                "string"
            ],
            StartMessage = "P",
            StopMessage = "P",
            TermsAndConditionsUrl = "https://",
            WebsiteUrl = "https://",
            BillingCategory = UnionMember1BillingCategory.Conversational,
            HostingRegion = UnionMember1HostingRegion.Us,
            OptInScreenshotUrl = "opt_in_screenshot_url",
        };
        value.Validate();
    }

    [Fact]
    public void UnionMember0SerializationRoundtripWorks()
    {
        SenderProfileRcs value = new UnionMember0()
        {
            AgentUseCase = AgentUseCase.Verification,
            BannerUrl = "https://",
            BillingCategory = BillingCategory.Conversational,
            BrandColor = "#e1cb97",
            BrandEmail = "P",
            BrandName = "P",
            BrandPhoneNumber = "P",
            BriefCompanyDescription = "P",
            CompanyEin = "P",
            ContactNameAndTitle = "P",
            CustomerSupportEmail = "P",
            CustomerSupportPhoneNumber = "P",
            Description = "P",
            DisplayName = "P",
            EntityType = "P",
            HelpMessage = "P",
            HostingRegion = HostingRegion.Us,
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
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SenderProfileRcs>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember1SerializationRoundtripWorks()
    {
        SenderProfileRcs value = new UnionMember1()
        {
            AgentUseCase = UnionMember1AgentUseCase.Verification,
            BannerUrl = "https://",
            BrandColor = "#e1cb97",
            BrandEmail = "P",
            BrandName = "P",
            BrandPhoneNumber = "P",
            BriefCompanyDescription = "P",
            CompanyEin = "P",
            ContactNameAndTitle = "P",
            CustomerSupportEmail = "P",
            CustomerSupportPhoneNumber = "P",
            Description = "P",
            DisplayName = "P",
            EntityType = "P",
            HelpMessage = "P",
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
            PrivacyPolicyUrl = "https://",
            SampleMessages =
            [
                "string"
            ],
            StartMessage = "P",
            StopMessage = "P",
            TermsAndConditionsUrl = "https://",
            WebsiteUrl = "https://",
            BillingCategory = UnionMember1BillingCategory.Conversational,
            HostingRegion = UnionMember1HostingRegion.Us,
            OptInScreenshotUrl = "opt_in_screenshot_url",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SenderProfileRcs>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember0Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UnionMember0
        {
            AgentUseCase = AgentUseCase.Verification,BannerUrl = "https://",BillingCategory = BillingCategory.Conversational,BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",HostingRegion = HostingRegion.Us,LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",OptInScreenshotUrl = "opt_in_screenshot_url",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",
        };

        ApiEnum<string, AgentUseCase> expectedAgentUseCase = AgentUseCase.Verification;
        string expectedBannerUrl = "https://";
        ApiEnum<string, BillingCategory> expectedBillingCategory = BillingCategory.Conversational;
        string expectedBrandColor = "#e1cb97";
        string expectedBrandEmail = "P";
        string expectedBrandName = "P";
        string expectedBrandPhoneNumber = "P";
        string expectedBriefCompanyDescription = "P";
        string expectedCompanyEin = "P";
        string expectedContactNameAndTitle = "P";
        string expectedCustomerSupportEmail = "P";
        string expectedCustomerSupportPhoneNumber = "P";
        string expectedDescription = "P";
        string expectedDisplayName = "P";
        string expectedEntityType = "P";
        string expectedHelpMessage = "P";
        ApiEnum<string, HostingRegion> expectedHostingRegion = HostingRegion.Us;
        string expectedLogoUrl = "https://";
        ChannelsRcs::RcsAddress expectedOfficialAddress = new()
        {
            City = "city",
            Country = "country",
            PostalCode = "postal_code",
            State = "state",
            Street = "street",
        };
        string expectedOptInProcessDescription = "P";
        string expectedOptInScreenshotUrl = "opt_in_screenshot_url";
        string expectedPrivacyPolicyUrl = "https://";
        List<string> expectedSampleMessages =
        [
            "string"
        ];
        string expectedStartMessage = "P";
        string expectedStopMessage = "P";
        string expectedTermsAndConditionsUrl = "https://";
        string expectedWebsiteUrl = "https://";

        Assert.Equal(expectedAgentUseCase, model.AgentUseCase);
        Assert.Equal(expectedBannerUrl, model.BannerUrl);
        Assert.Equal(expectedBillingCategory, model.BillingCategory);
        Assert.Equal(expectedBrandColor, model.BrandColor);
        Assert.Equal(expectedBrandEmail, model.BrandEmail);
        Assert.Equal(expectedBrandName, model.BrandName);
        Assert.Equal(expectedBrandPhoneNumber, model.BrandPhoneNumber);
        Assert.Equal(expectedBriefCompanyDescription, model.BriefCompanyDescription);
        Assert.Equal(expectedCompanyEin, model.CompanyEin);
        Assert.Equal(expectedContactNameAndTitle, model.ContactNameAndTitle);
        Assert.Equal(expectedCustomerSupportEmail, model.CustomerSupportEmail);
        Assert.Equal(expectedCustomerSupportPhoneNumber, model.CustomerSupportPhoneNumber);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedDisplayName, model.DisplayName);
        Assert.Equal(expectedEntityType, model.EntityType);
        Assert.Equal(expectedHelpMessage, model.HelpMessage);
        Assert.Equal(expectedHostingRegion, model.HostingRegion);
        Assert.Equal(expectedLogoUrl, model.LogoUrl);
        Assert.Equal(expectedOfficialAddress, model.OfficialAddress);
        Assert.Equal(expectedOptInProcessDescription, model.OptInProcessDescription);
        Assert.Equal(expectedOptInScreenshotUrl, model.OptInScreenshotUrl);
        Assert.Equal(expectedPrivacyPolicyUrl, model.PrivacyPolicyUrl);
        Assert.NotNull(model.SampleMessages);
        Assert.Equal(expectedSampleMessages.Count, model.SampleMessages.Count);
        for (int i = 0; i < expectedSampleMessages.Count; i++)
        {
            Assert.Equal(expectedSampleMessages[i], model.SampleMessages[i]);
        }
        Assert.Equal(expectedStartMessage, model.StartMessage);
        Assert.Equal(expectedStopMessage, model.StopMessage);
        Assert.Equal(expectedTermsAndConditionsUrl, model.TermsAndConditionsUrl);
        Assert.Equal(expectedWebsiteUrl, model.WebsiteUrl);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnionMember0
        {
            AgentUseCase = AgentUseCase.Verification,BannerUrl = "https://",BillingCategory = BillingCategory.Conversational,BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",HostingRegion = HostingRegion.Us,LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",OptInScreenshotUrl = "opt_in_screenshot_url",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember0>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UnionMember0
        {
            AgentUseCase = AgentUseCase.Verification,BannerUrl = "https://",BillingCategory = BillingCategory.Conversational,BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",HostingRegion = HostingRegion.Us,LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",OptInScreenshotUrl = "opt_in_screenshot_url",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember0>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        ApiEnum<string, AgentUseCase> expectedAgentUseCase = AgentUseCase.Verification;
        string expectedBannerUrl = "https://";
        ApiEnum<string, BillingCategory> expectedBillingCategory = BillingCategory.Conversational;
        string expectedBrandColor = "#e1cb97";
        string expectedBrandEmail = "P";
        string expectedBrandName = "P";
        string expectedBrandPhoneNumber = "P";
        string expectedBriefCompanyDescription = "P";
        string expectedCompanyEin = "P";
        string expectedContactNameAndTitle = "P";
        string expectedCustomerSupportEmail = "P";
        string expectedCustomerSupportPhoneNumber = "P";
        string expectedDescription = "P";
        string expectedDisplayName = "P";
        string expectedEntityType = "P";
        string expectedHelpMessage = "P";
        ApiEnum<string, HostingRegion> expectedHostingRegion = HostingRegion.Us;
        string expectedLogoUrl = "https://";
        ChannelsRcs::RcsAddress expectedOfficialAddress = new()
        {
            City = "city",
            Country = "country",
            PostalCode = "postal_code",
            State = "state",
            Street = "street",
        };
        string expectedOptInProcessDescription = "P";
        string expectedOptInScreenshotUrl = "opt_in_screenshot_url";
        string expectedPrivacyPolicyUrl = "https://";
        List<string> expectedSampleMessages =
        [
            "string"
        ];
        string expectedStartMessage = "P";
        string expectedStopMessage = "P";
        string expectedTermsAndConditionsUrl = "https://";
        string expectedWebsiteUrl = "https://";

        Assert.Equal(expectedAgentUseCase, deserialized.AgentUseCase);
        Assert.Equal(expectedBannerUrl, deserialized.BannerUrl);
        Assert.Equal(expectedBillingCategory, deserialized.BillingCategory);
        Assert.Equal(expectedBrandColor, deserialized.BrandColor);
        Assert.Equal(expectedBrandEmail, deserialized.BrandEmail);
        Assert.Equal(expectedBrandName, deserialized.BrandName);
        Assert.Equal(expectedBrandPhoneNumber, deserialized.BrandPhoneNumber);
        Assert.Equal(expectedBriefCompanyDescription, deserialized.BriefCompanyDescription);
        Assert.Equal(expectedCompanyEin, deserialized.CompanyEin);
        Assert.Equal(expectedContactNameAndTitle, deserialized.ContactNameAndTitle);
        Assert.Equal(expectedCustomerSupportEmail, deserialized.CustomerSupportEmail);
        Assert.Equal(expectedCustomerSupportPhoneNumber, deserialized.CustomerSupportPhoneNumber);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedDisplayName, deserialized.DisplayName);
        Assert.Equal(expectedEntityType, deserialized.EntityType);
        Assert.Equal(expectedHelpMessage, deserialized.HelpMessage);
        Assert.Equal(expectedHostingRegion, deserialized.HostingRegion);
        Assert.Equal(expectedLogoUrl, deserialized.LogoUrl);
        Assert.Equal(expectedOfficialAddress, deserialized.OfficialAddress);
        Assert.Equal(expectedOptInProcessDescription, deserialized.OptInProcessDescription);
        Assert.Equal(expectedOptInScreenshotUrl, deserialized.OptInScreenshotUrl);
        Assert.Equal(expectedPrivacyPolicyUrl, deserialized.PrivacyPolicyUrl);
        Assert.NotNull(deserialized.SampleMessages);
        Assert.Equal(expectedSampleMessages.Count, deserialized.SampleMessages.Count);
        for (int i = 0; i < expectedSampleMessages.Count; i++)
        {
            Assert.Equal(expectedSampleMessages[i], deserialized.SampleMessages[i]);
        }
        Assert.Equal(expectedStartMessage, deserialized.StartMessage);
        Assert.Equal(expectedStopMessage, deserialized.StopMessage);
        Assert.Equal(expectedTermsAndConditionsUrl, deserialized.TermsAndConditionsUrl);
        Assert.Equal(expectedWebsiteUrl, deserialized.WebsiteUrl);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnionMember0
        {
            AgentUseCase = AgentUseCase.Verification,BannerUrl = "https://",BillingCategory = BillingCategory.Conversational,BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",HostingRegion = HostingRegion.Us,LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",OptInScreenshotUrl = "opt_in_screenshot_url",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember0
        {
            BillingCategory = BillingCategory.Conversational,HostingRegion = HostingRegion.Us,OptInScreenshotUrl = "opt_in_screenshot_url",
        };

        Assert.Null(model.AgentUseCase);
        Assert.False(model.RawData.ContainsKey("agent_use_case"));Assert.Null(model.BannerUrl);
        Assert.False(model.RawData.ContainsKey("banner_url"));Assert.Null(model.BrandColor);
        Assert.False(model.RawData.ContainsKey("brand_color"));Assert.Null(model.BrandEmail);
        Assert.False(model.RawData.ContainsKey("brand_email"));Assert.Null(model.BrandName);
        Assert.False(model.RawData.ContainsKey("brand_name"));Assert.Null(model.BrandPhoneNumber);
        Assert.False(model.RawData.ContainsKey("brand_phone_number"));Assert.Null(model.BriefCompanyDescription);
        Assert.False(model.RawData.ContainsKey("brief_company_description"));Assert.Null(model.CompanyEin);
        Assert.False(model.RawData.ContainsKey("company_ein"));Assert.Null(model.ContactNameAndTitle);
        Assert.False(model.RawData.ContainsKey("contact_name_and_title"));Assert.Null(model.CustomerSupportEmail);
        Assert.False(model.RawData.ContainsKey("customer_support_email"));Assert.Null(model.CustomerSupportPhoneNumber);
        Assert.False(model.RawData.ContainsKey("customer_support_phone_number"));Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));Assert.Null(model.DisplayName);
        Assert.False(model.RawData.ContainsKey("display_name"));Assert.Null(model.EntityType);
        Assert.False(model.RawData.ContainsKey("entity_type"));Assert.Null(model.HelpMessage);
        Assert.False(model.RawData.ContainsKey("help_message"));Assert.Null(model.LogoUrl);
        Assert.False(model.RawData.ContainsKey("logo_url"));Assert.Null(model.OfficialAddress);
        Assert.False(model.RawData.ContainsKey("official_address"));Assert.Null(model.OptInProcessDescription);
        Assert.False(model.RawData.ContainsKey("opt_in_process_description"));Assert.Null(model.PrivacyPolicyUrl);
        Assert.False(model.RawData.ContainsKey("privacy_policy_url"));Assert.Null(model.SampleMessages);
        Assert.False(model.RawData.ContainsKey("sample_messages"));Assert.Null(model.StartMessage);
        Assert.False(model.RawData.ContainsKey("start_message"));Assert.Null(model.StopMessage);
        Assert.False(model.RawData.ContainsKey("stop_message"));Assert.Null(model.TermsAndConditionsUrl);
        Assert.False(model.RawData.ContainsKey("terms_and_conditions_url"));Assert.Null(model.WebsiteUrl);
        Assert.False(model.RawData.ContainsKey("website_url"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember0
        {
            BillingCategory = BillingCategory.Conversational,HostingRegion = HostingRegion.Us,OptInScreenshotUrl = "opt_in_screenshot_url",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new UnionMember0
        {
            BillingCategory = BillingCategory.Conversational,HostingRegion = HostingRegion.Us,OptInScreenshotUrl = "opt_in_screenshot_url",

            // Null should be interpreted as omitted for these properties
            AgentUseCase = null,BannerUrl = null,BrandColor = null,BrandEmail = null,BrandName = null,BrandPhoneNumber = null,BriefCompanyDescription = null,CompanyEin = null,ContactNameAndTitle = null,CustomerSupportEmail = null,CustomerSupportPhoneNumber = null,Description = null,DisplayName = null,EntityType = null,HelpMessage = null,LogoUrl = null,OfficialAddress = null,OptInProcessDescription = null,PrivacyPolicyUrl = null,SampleMessages = null,StartMessage = null,StopMessage = null,TermsAndConditionsUrl = null,WebsiteUrl = null,
        };

        Assert.Null(model.AgentUseCase);
        Assert.False(model.RawData.ContainsKey("agent_use_case"));Assert.Null(model.BannerUrl);
        Assert.False(model.RawData.ContainsKey("banner_url"));Assert.Null(model.BrandColor);
        Assert.False(model.RawData.ContainsKey("brand_color"));Assert.Null(model.BrandEmail);
        Assert.False(model.RawData.ContainsKey("brand_email"));Assert.Null(model.BrandName);
        Assert.False(model.RawData.ContainsKey("brand_name"));Assert.Null(model.BrandPhoneNumber);
        Assert.False(model.RawData.ContainsKey("brand_phone_number"));Assert.Null(model.BriefCompanyDescription);
        Assert.False(model.RawData.ContainsKey("brief_company_description"));Assert.Null(model.CompanyEin);
        Assert.False(model.RawData.ContainsKey("company_ein"));Assert.Null(model.ContactNameAndTitle);
        Assert.False(model.RawData.ContainsKey("contact_name_and_title"));Assert.Null(model.CustomerSupportEmail);
        Assert.False(model.RawData.ContainsKey("customer_support_email"));Assert.Null(model.CustomerSupportPhoneNumber);
        Assert.False(model.RawData.ContainsKey("customer_support_phone_number"));Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));Assert.Null(model.DisplayName);
        Assert.False(model.RawData.ContainsKey("display_name"));Assert.Null(model.EntityType);
        Assert.False(model.RawData.ContainsKey("entity_type"));Assert.Null(model.HelpMessage);
        Assert.False(model.RawData.ContainsKey("help_message"));Assert.Null(model.LogoUrl);
        Assert.False(model.RawData.ContainsKey("logo_url"));Assert.Null(model.OfficialAddress);
        Assert.False(model.RawData.ContainsKey("official_address"));Assert.Null(model.OptInProcessDescription);
        Assert.False(model.RawData.ContainsKey("opt_in_process_description"));Assert.Null(model.PrivacyPolicyUrl);
        Assert.False(model.RawData.ContainsKey("privacy_policy_url"));Assert.Null(model.SampleMessages);
        Assert.False(model.RawData.ContainsKey("sample_messages"));Assert.Null(model.StartMessage);
        Assert.False(model.RawData.ContainsKey("start_message"));Assert.Null(model.StopMessage);
        Assert.False(model.RawData.ContainsKey("stop_message"));Assert.Null(model.TermsAndConditionsUrl);
        Assert.False(model.RawData.ContainsKey("terms_and_conditions_url"));Assert.Null(model.WebsiteUrl);
        Assert.False(model.RawData.ContainsKey("website_url"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember0
        {
            BillingCategory = BillingCategory.Conversational,HostingRegion = HostingRegion.Us,OptInScreenshotUrl = "opt_in_screenshot_url",

            // Null should be interpreted as omitted for these properties
            AgentUseCase = null,BannerUrl = null,BrandColor = null,BrandEmail = null,BrandName = null,BrandPhoneNumber = null,BriefCompanyDescription = null,CompanyEin = null,ContactNameAndTitle = null,CustomerSupportEmail = null,CustomerSupportPhoneNumber = null,Description = null,DisplayName = null,EntityType = null,HelpMessage = null,LogoUrl = null,OfficialAddress = null,OptInProcessDescription = null,PrivacyPolicyUrl = null,SampleMessages = null,StartMessage = null,StopMessage = null,TermsAndConditionsUrl = null,WebsiteUrl = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember0
        {
            AgentUseCase = AgentUseCase.Verification,BannerUrl = "https://",BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",
        };

        Assert.Null(model.BillingCategory);
        Assert.False(model.RawData.ContainsKey("billing_category"));Assert.Null(model.HostingRegion);
        Assert.False(model.RawData.ContainsKey("hosting_region"));Assert.Null(model.OptInScreenshotUrl);
        Assert.False(model.RawData.ContainsKey("opt_in_screenshot_url"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember0
        {
            AgentUseCase = AgentUseCase.Verification,BannerUrl = "https://",BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UnionMember0
        {
            AgentUseCase = AgentUseCase.Verification,BannerUrl = "https://",BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",

            BillingCategory = null,HostingRegion = null,OptInScreenshotUrl = null,
        };

        Assert.Null(model.BillingCategory);
        Assert.True(model.RawData.ContainsKey("billing_category"));Assert.Null(model.HostingRegion);
        Assert.True(model.RawData.ContainsKey("hosting_region"));Assert.Null(model.OptInScreenshotUrl);
        Assert.True(model.RawData.ContainsKey("opt_in_screenshot_url"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember0
        {
            AgentUseCase = AgentUseCase.Verification,BannerUrl = "https://",BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",

            BillingCategory = null,HostingRegion = null,OptInScreenshotUrl = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnionMember0
        {
            AgentUseCase = AgentUseCase.Verification,BannerUrl = "https://",BillingCategory = BillingCategory.Conversational,BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",HostingRegion = HostingRegion.Us,LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",OptInScreenshotUrl = "opt_in_screenshot_url",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",
        };

        UnionMember0 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AgentUseCaseTest : TestBase
{
    [Theory][InlineData(AgentUseCase.Verification)][InlineData(AgentUseCase.Notifications)][InlineData(AgentUseCase.Marketing)][InlineData(AgentUseCase.MultiUse)]
    public void Validation_Works(AgentUseCase rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AgentUseCase> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AgentUseCase>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(AgentUseCase.Verification)][InlineData(AgentUseCase.Notifications)][InlineData(AgentUseCase.Marketing)][InlineData(AgentUseCase.MultiUse)]
    public void SerializationRoundtrip_Works(AgentUseCase rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AgentUseCase> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AgentUseCase>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AgentUseCase>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AgentUseCase>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class BillingCategoryTest : TestBase
{
    [Theory][InlineData(BillingCategory.Conversational)][InlineData(BillingCategory.SingleMessage)][InlineData(BillingCategory.BasicMessage)]
    public void Validation_Works(BillingCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillingCategory> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BillingCategory>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(BillingCategory.Conversational)][InlineData(BillingCategory.SingleMessage)][InlineData(BillingCategory.BasicMessage)]
    public void SerializationRoundtrip_Works(BillingCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillingCategory> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BillingCategory>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BillingCategory>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BillingCategory>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class HostingRegionTest : TestBase
{
    [Theory][InlineData(HostingRegion.Us)][InlineData(HostingRegion.Eu)]
    public void Validation_Works(HostingRegion rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, HostingRegion> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, HostingRegion>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(HostingRegion.Us)][InlineData(HostingRegion.Eu)]
    public void SerializationRoundtrip_Works(HostingRegion rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, HostingRegion> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, HostingRegion>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, HostingRegion>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, HostingRegion>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UnionMember1
        {
            AgentUseCase = UnionMember1AgentUseCase.Verification,BannerUrl = "https://",BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",BillingCategory = UnionMember1BillingCategory.Conversational,HostingRegion = UnionMember1HostingRegion.Us,OptInScreenshotUrl = "opt_in_screenshot_url",
        };

        ApiEnum<string, UnionMember1AgentUseCase> expectedAgentUseCase = UnionMember1AgentUseCase.Verification;
        string expectedBannerUrl = "https://";
        string expectedBrandColor = "#e1cb97";
        string expectedBrandEmail = "P";
        string expectedBrandName = "P";
        string expectedBrandPhoneNumber = "P";
        string expectedBriefCompanyDescription = "P";
        string expectedCompanyEin = "P";
        string expectedContactNameAndTitle = "P";
        string expectedCustomerSupportEmail = "P";
        string expectedCustomerSupportPhoneNumber = "P";
        string expectedDescription = "P";
        string expectedDisplayName = "P";
        string expectedEntityType = "P";
        string expectedHelpMessage = "P";
        string expectedLogoUrl = "https://";
        ChannelsRcs::RcsAddress expectedOfficialAddress = new()
        {
            City = "city",
            Country = "country",
            PostalCode = "postal_code",
            State = "state",
            Street = "street",
        };
        string expectedOptInProcessDescription = "P";
        string expectedPrivacyPolicyUrl = "https://";
        List<string> expectedSampleMessages =
        [
            "string"
        ];
        string expectedStartMessage = "P";
        string expectedStopMessage = "P";
        string expectedTermsAndConditionsUrl = "https://";
        string expectedWebsiteUrl = "https://";
        ApiEnum<string, UnionMember1BillingCategory> expectedBillingCategory = UnionMember1BillingCategory.Conversational;
        ApiEnum<string, UnionMember1HostingRegion> expectedHostingRegion = UnionMember1HostingRegion.Us;
        string expectedOptInScreenshotUrl = "opt_in_screenshot_url";

        Assert.Equal(expectedAgentUseCase, model.AgentUseCase);
        Assert.Equal(expectedBannerUrl, model.BannerUrl);
        Assert.Equal(expectedBrandColor, model.BrandColor);
        Assert.Equal(expectedBrandEmail, model.BrandEmail);
        Assert.Equal(expectedBrandName, model.BrandName);
        Assert.Equal(expectedBrandPhoneNumber, model.BrandPhoneNumber);
        Assert.Equal(expectedBriefCompanyDescription, model.BriefCompanyDescription);
        Assert.Equal(expectedCompanyEin, model.CompanyEin);
        Assert.Equal(expectedContactNameAndTitle, model.ContactNameAndTitle);
        Assert.Equal(expectedCustomerSupportEmail, model.CustomerSupportEmail);
        Assert.Equal(expectedCustomerSupportPhoneNumber, model.CustomerSupportPhoneNumber);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedDisplayName, model.DisplayName);
        Assert.Equal(expectedEntityType, model.EntityType);
        Assert.Equal(expectedHelpMessage, model.HelpMessage);
        Assert.Equal(expectedLogoUrl, model.LogoUrl);
        Assert.Equal(expectedOfficialAddress, model.OfficialAddress);
        Assert.Equal(expectedOptInProcessDescription, model.OptInProcessDescription);
        Assert.Equal(expectedPrivacyPolicyUrl, model.PrivacyPolicyUrl);
        Assert.Equal(expectedSampleMessages.Count, model.SampleMessages.Count);
        for (int i = 0; i < expectedSampleMessages.Count; i++)
        {
            Assert.Equal(expectedSampleMessages[i], model.SampleMessages[i]);
        }
        Assert.Equal(expectedStartMessage, model.StartMessage);
        Assert.Equal(expectedStopMessage, model.StopMessage);
        Assert.Equal(expectedTermsAndConditionsUrl, model.TermsAndConditionsUrl);
        Assert.Equal(expectedWebsiteUrl, model.WebsiteUrl);
        Assert.Equal(expectedBillingCategory, model.BillingCategory);
        Assert.Equal(expectedHostingRegion, model.HostingRegion);
        Assert.Equal(expectedOptInScreenshotUrl, model.OptInScreenshotUrl);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnionMember1
        {
            AgentUseCase = UnionMember1AgentUseCase.Verification,BannerUrl = "https://",BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",BillingCategory = UnionMember1BillingCategory.Conversational,HostingRegion = UnionMember1HostingRegion.Us,OptInScreenshotUrl = "opt_in_screenshot_url",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember1>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UnionMember1
        {
            AgentUseCase = UnionMember1AgentUseCase.Verification,BannerUrl = "https://",BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",BillingCategory = UnionMember1BillingCategory.Conversational,HostingRegion = UnionMember1HostingRegion.Us,OptInScreenshotUrl = "opt_in_screenshot_url",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        ApiEnum<string, UnionMember1AgentUseCase> expectedAgentUseCase = UnionMember1AgentUseCase.Verification;
        string expectedBannerUrl = "https://";
        string expectedBrandColor = "#e1cb97";
        string expectedBrandEmail = "P";
        string expectedBrandName = "P";
        string expectedBrandPhoneNumber = "P";
        string expectedBriefCompanyDescription = "P";
        string expectedCompanyEin = "P";
        string expectedContactNameAndTitle = "P";
        string expectedCustomerSupportEmail = "P";
        string expectedCustomerSupportPhoneNumber = "P";
        string expectedDescription = "P";
        string expectedDisplayName = "P";
        string expectedEntityType = "P";
        string expectedHelpMessage = "P";
        string expectedLogoUrl = "https://";
        ChannelsRcs::RcsAddress expectedOfficialAddress = new()
        {
            City = "city",
            Country = "country",
            PostalCode = "postal_code",
            State = "state",
            Street = "street",
        };
        string expectedOptInProcessDescription = "P";
        string expectedPrivacyPolicyUrl = "https://";
        List<string> expectedSampleMessages =
        [
            "string"
        ];
        string expectedStartMessage = "P";
        string expectedStopMessage = "P";
        string expectedTermsAndConditionsUrl = "https://";
        string expectedWebsiteUrl = "https://";
        ApiEnum<string, UnionMember1BillingCategory> expectedBillingCategory = UnionMember1BillingCategory.Conversational;
        ApiEnum<string, UnionMember1HostingRegion> expectedHostingRegion = UnionMember1HostingRegion.Us;
        string expectedOptInScreenshotUrl = "opt_in_screenshot_url";

        Assert.Equal(expectedAgentUseCase, deserialized.AgentUseCase);
        Assert.Equal(expectedBannerUrl, deserialized.BannerUrl);
        Assert.Equal(expectedBrandColor, deserialized.BrandColor);
        Assert.Equal(expectedBrandEmail, deserialized.BrandEmail);
        Assert.Equal(expectedBrandName, deserialized.BrandName);
        Assert.Equal(expectedBrandPhoneNumber, deserialized.BrandPhoneNumber);
        Assert.Equal(expectedBriefCompanyDescription, deserialized.BriefCompanyDescription);
        Assert.Equal(expectedCompanyEin, deserialized.CompanyEin);
        Assert.Equal(expectedContactNameAndTitle, deserialized.ContactNameAndTitle);
        Assert.Equal(expectedCustomerSupportEmail, deserialized.CustomerSupportEmail);
        Assert.Equal(expectedCustomerSupportPhoneNumber, deserialized.CustomerSupportPhoneNumber);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedDisplayName, deserialized.DisplayName);
        Assert.Equal(expectedEntityType, deserialized.EntityType);
        Assert.Equal(expectedHelpMessage, deserialized.HelpMessage);
        Assert.Equal(expectedLogoUrl, deserialized.LogoUrl);
        Assert.Equal(expectedOfficialAddress, deserialized.OfficialAddress);
        Assert.Equal(expectedOptInProcessDescription, deserialized.OptInProcessDescription);
        Assert.Equal(expectedPrivacyPolicyUrl, deserialized.PrivacyPolicyUrl);
        Assert.Equal(expectedSampleMessages.Count, deserialized.SampleMessages.Count);
        for (int i = 0; i < expectedSampleMessages.Count; i++)
        {
            Assert.Equal(expectedSampleMessages[i], deserialized.SampleMessages[i]);
        }
        Assert.Equal(expectedStartMessage, deserialized.StartMessage);
        Assert.Equal(expectedStopMessage, deserialized.StopMessage);
        Assert.Equal(expectedTermsAndConditionsUrl, deserialized.TermsAndConditionsUrl);
        Assert.Equal(expectedWebsiteUrl, deserialized.WebsiteUrl);
        Assert.Equal(expectedBillingCategory, deserialized.BillingCategory);
        Assert.Equal(expectedHostingRegion, deserialized.HostingRegion);
        Assert.Equal(expectedOptInScreenshotUrl, deserialized.OptInScreenshotUrl);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnionMember1
        {
            AgentUseCase = UnionMember1AgentUseCase.Verification,BannerUrl = "https://",BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",BillingCategory = UnionMember1BillingCategory.Conversational,HostingRegion = UnionMember1HostingRegion.Us,OptInScreenshotUrl = "opt_in_screenshot_url",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember1
        {
            AgentUseCase = UnionMember1AgentUseCase.Verification,BannerUrl = "https://",BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",
        };

        Assert.Null(model.BillingCategory);
        Assert.False(model.RawData.ContainsKey("billing_category"));Assert.Null(model.HostingRegion);
        Assert.False(model.RawData.ContainsKey("hosting_region"));Assert.Null(model.OptInScreenshotUrl);
        Assert.False(model.RawData.ContainsKey("opt_in_screenshot_url"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember1
        {
            AgentUseCase = UnionMember1AgentUseCase.Verification,BannerUrl = "https://",BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UnionMember1
        {
            AgentUseCase = UnionMember1AgentUseCase.Verification,BannerUrl = "https://",BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",

            BillingCategory = null,HostingRegion = null,OptInScreenshotUrl = null,
        };

        Assert.Null(model.BillingCategory);
        Assert.True(model.RawData.ContainsKey("billing_category"));Assert.Null(model.HostingRegion);
        Assert.True(model.RawData.ContainsKey("hosting_region"));Assert.Null(model.OptInScreenshotUrl);
        Assert.True(model.RawData.ContainsKey("opt_in_screenshot_url"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember1
        {
            AgentUseCase = UnionMember1AgentUseCase.Verification,BannerUrl = "https://",BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",

            BillingCategory = null,HostingRegion = null,OptInScreenshotUrl = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnionMember1
        {
            AgentUseCase = UnionMember1AgentUseCase.Verification,BannerUrl = "https://",BrandColor = "#e1cb97",BrandEmail = "P",BrandName = "P",BrandPhoneNumber = "P",BriefCompanyDescription = "P",CompanyEin = "P",ContactNameAndTitle = "P",CustomerSupportEmail = "P",CustomerSupportPhoneNumber = "P",Description = "P",DisplayName = "P",EntityType = "P",HelpMessage = "P",LogoUrl = "https://",OfficialAddress = new(

            )
            {
                City = "city",
                Country = "country",
                PostalCode = "postal_code",
                State = "state",
                Street = "street",
            },OptInProcessDescription = "P",PrivacyPolicyUrl = "https://",SampleMessages =
            [
                "string"
            ],StartMessage = "P",StopMessage = "P",TermsAndConditionsUrl = "https://",WebsiteUrl = "https://",BillingCategory = UnionMember1BillingCategory.Conversational,HostingRegion = UnionMember1HostingRegion.Us,OptInScreenshotUrl = "opt_in_screenshot_url",
        };

        UnionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UnionMember1AgentUseCaseTest : TestBase
{
    [Theory][InlineData(UnionMember1AgentUseCase.Verification)][InlineData(UnionMember1AgentUseCase.Notifications)][InlineData(UnionMember1AgentUseCase.Marketing)][InlineData(UnionMember1AgentUseCase.MultiUse)]
    public void Validation_Works(UnionMember1AgentUseCase rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember1AgentUseCase> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1AgentUseCase>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(UnionMember1AgentUseCase.Verification)][InlineData(UnionMember1AgentUseCase.Notifications)][InlineData(UnionMember1AgentUseCase.Marketing)][InlineData(UnionMember1AgentUseCase.MultiUse)]
    public void SerializationRoundtrip_Works(UnionMember1AgentUseCase rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember1AgentUseCase> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1AgentUseCase>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1AgentUseCase>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1AgentUseCase>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember1BillingCategoryTest : TestBase
{
    [Theory][InlineData(UnionMember1BillingCategory.Conversational)][InlineData(UnionMember1BillingCategory.SingleMessage)][InlineData(UnionMember1BillingCategory.BasicMessage)]
    public void Validation_Works(UnionMember1BillingCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember1BillingCategory> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1BillingCategory>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(UnionMember1BillingCategory.Conversational)][InlineData(UnionMember1BillingCategory.SingleMessage)][InlineData(UnionMember1BillingCategory.BasicMessage)]
    public void SerializationRoundtrip_Works(
        UnionMember1BillingCategory rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember1BillingCategory> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1BillingCategory>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1BillingCategory>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1BillingCategory>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember1HostingRegionTest : TestBase
{
    [Theory][InlineData(UnionMember1HostingRegion.Us)][InlineData(UnionMember1HostingRegion.Eu)]
    public void Validation_Works(UnionMember1HostingRegion rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember1HostingRegion> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1HostingRegion>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(UnionMember1HostingRegion.Us)][InlineData(UnionMember1HostingRegion.Eu)]
    public void SerializationRoundtrip_Works(UnionMember1HostingRegion rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember1HostingRegion> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1HostingRegion>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1HostingRegion>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember1HostingRegion>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}