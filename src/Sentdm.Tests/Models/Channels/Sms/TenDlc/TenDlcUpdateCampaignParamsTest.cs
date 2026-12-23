using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Channels.Sms.TenDlc;

namespace Sentdm.Tests.Models.Channels.Sms.TenDlc;

public class TenDlcUpdateCampaignParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new TenDlcUpdateCampaignParams
        {
            CampaignID = "3f2a6c1e-8b4d-4e2a-9c7f-1d5b0a9e4c21",
            Body = new()
            {
                Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                HelpKeywords = "help_keywords",
                HelpMessage =
                    "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.",
                MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                OptInKeywords = "opt_in_keywords",
                OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                OptOutKeywords = "opt_out_keywords",
                OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                PrivacyPolicyLink = "privacy_policy_link",
                Sandbox = false,
                TermsAndConditionsLink = "terms_and_conditions_link",
                UseCases =
                [
                    new()
                    {
                        SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                        UseCase = UseCase.Marketing,
                    },
                ],
                Volume = "volume",
            },
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string expectedCampaignID = "3f2a6c1e-8b4d-4e2a-9c7f-1d5b0a9e4c21";
        TenDlcUpdateCampaignParamsBody expectedBody = new()
        {
            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            HelpKeywords = "help_keywords",
            HelpMessage = "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.",
            MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            OptInKeywords = "opt_in_keywords",
            OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
            OptOutKeywords = "opt_out_keywords",
            OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
            PrivacyPolicyLink = "privacy_policy_link",
            Sandbox = false,
            TermsAndConditionsLink = "terms_and_conditions_link",
            UseCases =
            [
                new()
                {
                    SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    UseCase = UseCase.Marketing,
                },
            ],
            Volume = "volume",
        };
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedCampaignID, parameters.CampaignID);
        Assert.Equal(expectedBody, parameters.Body);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new TenDlcUpdateCampaignParams
        {
            CampaignID = "3f2a6c1e-8b4d-4e2a-9c7f-1d5b0a9e4c21",
            Body = new()
            {
                Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                HelpKeywords = "help_keywords",
                HelpMessage =
                    "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.",
                MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                OptInKeywords = "opt_in_keywords",
                OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                OptOutKeywords = "opt_out_keywords",
                OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                PrivacyPolicyLink = "privacy_policy_link",
                Sandbox = false,
                TermsAndConditionsLink = "terms_and_conditions_link",
                UseCases =
                [
                    new()
                    {
                        SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                        UseCase = UseCase.Marketing,
                    },
                ],
                Volume = "volume",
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
        var parameters = new TenDlcUpdateCampaignParams
        {
            CampaignID = "3f2a6c1e-8b4d-4e2a-9c7f-1d5b0a9e4c21",
            Body = new()
            {
                Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                HelpKeywords = "help_keywords",
                HelpMessage =
                    "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.",
                MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                OptInKeywords = "opt_in_keywords",
                OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                OptOutKeywords = "opt_out_keywords",
                OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                PrivacyPolicyLink = "privacy_policy_link",
                Sandbox = false,
                TermsAndConditionsLink = "terms_and_conditions_link",
                UseCases =
                [
                    new()
                    {
                        SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                        UseCase = UseCase.Marketing,
                    },
                ],
                Volume = "volume",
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
        TenDlcUpdateCampaignParams parameters = new()
        {
            CampaignID = "3f2a6c1e-8b4d-4e2a-9c7f-1d5b0a9e4c21",
            Body = new()
            {
                Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                HelpKeywords = "help_keywords",
                HelpMessage =
                    "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.",
                MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                OptInKeywords = "opt_in_keywords",
                OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                OptOutKeywords = "opt_out_keywords",
                OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                PrivacyPolicyLink = "privacy_policy_link",
                Sandbox = false,
                TermsAndConditionsLink = "terms_and_conditions_link",
                UseCases =
                [
                    new()
                    {
                        SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                        UseCase = UseCase.Marketing,
                    },
                ],
                Volume = "volume",
            },
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.sent.dm/v3/channels/sms/US/TEN_DLC/campaigns/3f2a6c1e-8b4d-4e2a-9c7f-1d5b0a9e4c21"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        TenDlcUpdateCampaignParams parameters = new()
        {
            CampaignID = "3f2a6c1e-8b4d-4e2a-9c7f-1d5b0a9e4c21",
            Body = new()
            {
                Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                HelpKeywords = "help_keywords",
                HelpMessage =
                    "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.",
                MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                OptInKeywords = "opt_in_keywords",
                OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                OptOutKeywords = "opt_out_keywords",
                OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                PrivacyPolicyLink = "privacy_policy_link",
                Sandbox = false,
                TermsAndConditionsLink = "terms_and_conditions_link",
                UseCases =
                [
                    new()
                    {
                        SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                        UseCase = UseCase.Marketing,
                    },
                ],
                Volume = "volume",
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
        var parameters = new TenDlcUpdateCampaignParams
        {
            CampaignID = "3f2a6c1e-8b4d-4e2a-9c7f-1d5b0a9e4c21",
            Body = new()
            {
                Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                HelpKeywords = "help_keywords",
                HelpMessage =
                    "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.",
                MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                OptInKeywords = "opt_in_keywords",
                OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
                OptOutKeywords = "opt_out_keywords",
                OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
                PrivacyPolicyLink = "privacy_policy_link",
                Sandbox = false,
                TermsAndConditionsLink = "terms_and_conditions_link",
                UseCases =
                [
                    new()
                    {
                        SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                        UseCase = UseCase.Marketing,
                    },
                ],
                Volume = "volume",
            },
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        TenDlcUpdateCampaignParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class TenDlcUpdateCampaignParamsBodyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBody
        {
            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            HelpKeywords = "help_keywords",
            HelpMessage = "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.",
            MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            OptInKeywords = "opt_in_keywords",
            OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
            OptOutKeywords = "opt_out_keywords",
            OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
            PrivacyPolicyLink = "privacy_policy_link",
            Sandbox = false,
            TermsAndConditionsLink = "terms_and_conditions_link",
            UseCases =
            [
                new()
                {
                    SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    UseCase = UseCase.Marketing,
                },
            ],
            Volume = "volume",
        };

        string expectedDescription = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx";
        string expectedHelpKeywords = "help_keywords";
        string expectedHelpMessage =
            "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.";
        string expectedMessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx";
        string expectedOptInKeywords = "opt_in_keywords";
        string expectedOptInMessage = "xxxxxxxxxxxxxxxxxxxx";
        string expectedOptOutKeywords = "opt_out_keywords";
        string expectedOptOutMessage = "xxxxxxxxxxxxxxxxxxxx";
        string expectedPrivacyPolicyLink = "privacy_policy_link";
        bool expectedSandbox = false;
        string expectedTermsAndConditionsLink = "terms_and_conditions_link";
        List<TenDlcCampaignUseCase> expectedUseCases =
        [
            new()
            {
                SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                UseCase = UseCase.Marketing,
            },
        ];
        string expectedVolume = "volume";

        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedHelpKeywords, model.HelpKeywords);
        Assert.Equal(expectedHelpMessage, model.HelpMessage);
        Assert.Equal(expectedMessageFlow, model.MessageFlow);
        Assert.Equal(expectedOptInKeywords, model.OptInKeywords);
        Assert.Equal(expectedOptInMessage, model.OptInMessage);
        Assert.Equal(expectedOptOutKeywords, model.OptOutKeywords);
        Assert.Equal(expectedOptOutMessage, model.OptOutMessage);
        Assert.Equal(expectedPrivacyPolicyLink, model.PrivacyPolicyLink);
        Assert.Equal(expectedSandbox, model.Sandbox);
        Assert.Equal(expectedTermsAndConditionsLink, model.TermsAndConditionsLink);
        Assert.NotNull(model.UseCases);
        Assert.Equal(expectedUseCases.Count, model.UseCases.Count);
        for (int i = 0; i < expectedUseCases.Count; i++)
        {
            Assert.Equal(expectedUseCases[i], model.UseCases[i]);
        }
        Assert.Equal(expectedVolume, model.Volume);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBody
        {
            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            HelpKeywords = "help_keywords",
            HelpMessage = "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.",
            MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            OptInKeywords = "opt_in_keywords",
            OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
            OptOutKeywords = "opt_out_keywords",
            OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
            PrivacyPolicyLink = "privacy_policy_link",
            Sandbox = false,
            TermsAndConditionsLink = "terms_and_conditions_link",
            UseCases =
            [
                new()
                {
                    SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    UseCase = UseCase.Marketing,
                },
            ],
            Volume = "volume",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TenDlcUpdateCampaignParamsBody>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBody
        {
            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            HelpKeywords = "help_keywords",
            HelpMessage = "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.",
            MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            OptInKeywords = "opt_in_keywords",
            OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
            OptOutKeywords = "opt_out_keywords",
            OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
            PrivacyPolicyLink = "privacy_policy_link",
            Sandbox = false,
            TermsAndConditionsLink = "terms_and_conditions_link",
            UseCases =
            [
                new()
                {
                    SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    UseCase = UseCase.Marketing,
                },
            ],
            Volume = "volume",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TenDlcUpdateCampaignParamsBody>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedDescription = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx";
        string expectedHelpKeywords = "help_keywords";
        string expectedHelpMessage =
            "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.";
        string expectedMessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx";
        string expectedOptInKeywords = "opt_in_keywords";
        string expectedOptInMessage = "xxxxxxxxxxxxxxxxxxxx";
        string expectedOptOutKeywords = "opt_out_keywords";
        string expectedOptOutMessage = "xxxxxxxxxxxxxxxxxxxx";
        string expectedPrivacyPolicyLink = "privacy_policy_link";
        bool expectedSandbox = false;
        string expectedTermsAndConditionsLink = "terms_and_conditions_link";
        List<TenDlcCampaignUseCase> expectedUseCases =
        [
            new()
            {
                SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                UseCase = UseCase.Marketing,
            },
        ];
        string expectedVolume = "volume";

        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedHelpKeywords, deserialized.HelpKeywords);
        Assert.Equal(expectedHelpMessage, deserialized.HelpMessage);
        Assert.Equal(expectedMessageFlow, deserialized.MessageFlow);
        Assert.Equal(expectedOptInKeywords, deserialized.OptInKeywords);
        Assert.Equal(expectedOptInMessage, deserialized.OptInMessage);
        Assert.Equal(expectedOptOutKeywords, deserialized.OptOutKeywords);
        Assert.Equal(expectedOptOutMessage, deserialized.OptOutMessage);
        Assert.Equal(expectedPrivacyPolicyLink, deserialized.PrivacyPolicyLink);
        Assert.Equal(expectedSandbox, deserialized.Sandbox);
        Assert.Equal(expectedTermsAndConditionsLink, deserialized.TermsAndConditionsLink);
        Assert.NotNull(deserialized.UseCases);
        Assert.Equal(expectedUseCases.Count, deserialized.UseCases.Count);
        for (int i = 0; i < expectedUseCases.Count; i++)
        {
            Assert.Equal(expectedUseCases[i], deserialized.UseCases[i]);
        }
        Assert.Equal(expectedVolume, deserialized.Volume);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBody
        {
            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            HelpKeywords = "help_keywords",
            HelpMessage = "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.",
            MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            OptInKeywords = "opt_in_keywords",
            OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
            OptOutKeywords = "opt_out_keywords",
            OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
            PrivacyPolicyLink = "privacy_policy_link",
            Sandbox = false,
            TermsAndConditionsLink = "terms_and_conditions_link",
            UseCases =
            [
                new()
                {
                    SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    UseCase = UseCase.Marketing,
                },
            ],
            Volume = "volume",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBody { };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.HelpKeywords);
        Assert.False(model.RawData.ContainsKey("help_keywords"));
        Assert.Null(model.HelpMessage);
        Assert.False(model.RawData.ContainsKey("help_message"));
        Assert.Null(model.MessageFlow);
        Assert.False(model.RawData.ContainsKey("message_flow"));
        Assert.Null(model.OptInKeywords);
        Assert.False(model.RawData.ContainsKey("opt_in_keywords"));
        Assert.Null(model.OptInMessage);
        Assert.False(model.RawData.ContainsKey("opt_in_message"));
        Assert.Null(model.OptOutKeywords);
        Assert.False(model.RawData.ContainsKey("opt_out_keywords"));
        Assert.Null(model.OptOutMessage);
        Assert.False(model.RawData.ContainsKey("opt_out_message"));
        Assert.Null(model.PrivacyPolicyLink);
        Assert.False(model.RawData.ContainsKey("privacy_policy_link"));
        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
        Assert.Null(model.TermsAndConditionsLink);
        Assert.False(model.RawData.ContainsKey("terms_and_conditions_link"));
        Assert.Null(model.UseCases);
        Assert.False(model.RawData.ContainsKey("use_cases"));
        Assert.Null(model.Volume);
        Assert.False(model.RawData.ContainsKey("volume"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBody { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBody
        {
            // Null should be interpreted as omitted for these properties
            Description = null,
            HelpKeywords = null,
            HelpMessage = null,
            MessageFlow = null,
            OptInKeywords = null,
            OptInMessage = null,
            OptOutKeywords = null,
            OptOutMessage = null,
            PrivacyPolicyLink = null,
            Sandbox = null,
            TermsAndConditionsLink = null,
            UseCases = null,
            Volume = null,
        };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.HelpKeywords);
        Assert.False(model.RawData.ContainsKey("help_keywords"));
        Assert.Null(model.HelpMessage);
        Assert.False(model.RawData.ContainsKey("help_message"));
        Assert.Null(model.MessageFlow);
        Assert.False(model.RawData.ContainsKey("message_flow"));
        Assert.Null(model.OptInKeywords);
        Assert.False(model.RawData.ContainsKey("opt_in_keywords"));
        Assert.Null(model.OptInMessage);
        Assert.False(model.RawData.ContainsKey("opt_in_message"));
        Assert.Null(model.OptOutKeywords);
        Assert.False(model.RawData.ContainsKey("opt_out_keywords"));
        Assert.Null(model.OptOutMessage);
        Assert.False(model.RawData.ContainsKey("opt_out_message"));
        Assert.Null(model.PrivacyPolicyLink);
        Assert.False(model.RawData.ContainsKey("privacy_policy_link"));
        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
        Assert.Null(model.TermsAndConditionsLink);
        Assert.False(model.RawData.ContainsKey("terms_and_conditions_link"));
        Assert.Null(model.UseCases);
        Assert.False(model.RawData.ContainsKey("use_cases"));
        Assert.Null(model.Volume);
        Assert.False(model.RawData.ContainsKey("volume"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBody
        {
            // Null should be interpreted as omitted for these properties
            Description = null,
            HelpKeywords = null,
            HelpMessage = null,
            MessageFlow = null,
            OptInKeywords = null,
            OptInMessage = null,
            OptOutKeywords = null,
            OptOutMessage = null,
            PrivacyPolicyLink = null,
            Sandbox = null,
            TermsAndConditionsLink = null,
            UseCases = null,
            Volume = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBody
        {
            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            HelpKeywords = "help_keywords",
            HelpMessage = "Example Clinic: for help call +1 212 555 0100. Reply STOP to opt out.",
            MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            OptInKeywords = "opt_in_keywords",
            OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
            OptOutKeywords = "opt_out_keywords",
            OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
            PrivacyPolicyLink = "privacy_policy_link",
            Sandbox = false,
            TermsAndConditionsLink = "terms_and_conditions_link",
            UseCases =
            [
                new()
                {
                    SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    UseCase = UseCase.Marketing,
                },
            ],
            Volume = "volume",
        };

        TenDlcUpdateCampaignParamsBody copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TenDlcUpdateCampaignParamsBodyIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBodyIntersectionMember1
        {
            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            HelpKeywords = "help_keywords",
            HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
            MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            OptInKeywords = "opt_in_keywords",
            OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
            OptOutKeywords = "opt_out_keywords",
            OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
            PrivacyPolicyLink = "privacy_policy_link",
            Sandbox = false,
            TermsAndConditionsLink = "terms_and_conditions_link",
            UseCases =
            [
                new()
                {
                    SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    UseCase = UseCase.Marketing,
                },
            ],
            Volume = "volume",
        };

        string expectedDescription = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx";
        string expectedHelpKeywords = "help_keywords";
        string expectedHelpMessage = "xxxxxxxxxxxxxxxxxxxx";
        string expectedMessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx";
        string expectedOptInKeywords = "opt_in_keywords";
        string expectedOptInMessage = "xxxxxxxxxxxxxxxxxxxx";
        string expectedOptOutKeywords = "opt_out_keywords";
        string expectedOptOutMessage = "xxxxxxxxxxxxxxxxxxxx";
        string expectedPrivacyPolicyLink = "privacy_policy_link";
        bool expectedSandbox = false;
        string expectedTermsAndConditionsLink = "terms_and_conditions_link";
        List<TenDlcCampaignUseCase> expectedUseCases =
        [
            new()
            {
                SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                UseCase = UseCase.Marketing,
            },
        ];
        string expectedVolume = "volume";

        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedHelpKeywords, model.HelpKeywords);
        Assert.Equal(expectedHelpMessage, model.HelpMessage);
        Assert.Equal(expectedMessageFlow, model.MessageFlow);
        Assert.Equal(expectedOptInKeywords, model.OptInKeywords);
        Assert.Equal(expectedOptInMessage, model.OptInMessage);
        Assert.Equal(expectedOptOutKeywords, model.OptOutKeywords);
        Assert.Equal(expectedOptOutMessage, model.OptOutMessage);
        Assert.Equal(expectedPrivacyPolicyLink, model.PrivacyPolicyLink);
        Assert.Equal(expectedSandbox, model.Sandbox);
        Assert.Equal(expectedTermsAndConditionsLink, model.TermsAndConditionsLink);
        Assert.NotNull(model.UseCases);
        Assert.Equal(expectedUseCases.Count, model.UseCases.Count);
        for (int i = 0; i < expectedUseCases.Count; i++)
        {
            Assert.Equal(expectedUseCases[i], model.UseCases[i]);
        }
        Assert.Equal(expectedVolume, model.Volume);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBodyIntersectionMember1
        {
            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            HelpKeywords = "help_keywords",
            HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
            MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            OptInKeywords = "opt_in_keywords",
            OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
            OptOutKeywords = "opt_out_keywords",
            OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
            PrivacyPolicyLink = "privacy_policy_link",
            Sandbox = false,
            TermsAndConditionsLink = "terms_and_conditions_link",
            UseCases =
            [
                new()
                {
                    SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    UseCase = UseCase.Marketing,
                },
            ],
            Volume = "volume",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TenDlcUpdateCampaignParamsBodyIntersectionMember1>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBodyIntersectionMember1
        {
            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            HelpKeywords = "help_keywords",
            HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
            MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            OptInKeywords = "opt_in_keywords",
            OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
            OptOutKeywords = "opt_out_keywords",
            OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
            PrivacyPolicyLink = "privacy_policy_link",
            Sandbox = false,
            TermsAndConditionsLink = "terms_and_conditions_link",
            UseCases =
            [
                new()
                {
                    SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    UseCase = UseCase.Marketing,
                },
            ],
            Volume = "volume",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TenDlcUpdateCampaignParamsBodyIntersectionMember1>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedDescription = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx";
        string expectedHelpKeywords = "help_keywords";
        string expectedHelpMessage = "xxxxxxxxxxxxxxxxxxxx";
        string expectedMessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx";
        string expectedOptInKeywords = "opt_in_keywords";
        string expectedOptInMessage = "xxxxxxxxxxxxxxxxxxxx";
        string expectedOptOutKeywords = "opt_out_keywords";
        string expectedOptOutMessage = "xxxxxxxxxxxxxxxxxxxx";
        string expectedPrivacyPolicyLink = "privacy_policy_link";
        bool expectedSandbox = false;
        string expectedTermsAndConditionsLink = "terms_and_conditions_link";
        List<TenDlcCampaignUseCase> expectedUseCases =
        [
            new()
            {
                SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                UseCase = UseCase.Marketing,
            },
        ];
        string expectedVolume = "volume";

        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedHelpKeywords, deserialized.HelpKeywords);
        Assert.Equal(expectedHelpMessage, deserialized.HelpMessage);
        Assert.Equal(expectedMessageFlow, deserialized.MessageFlow);
        Assert.Equal(expectedOptInKeywords, deserialized.OptInKeywords);
        Assert.Equal(expectedOptInMessage, deserialized.OptInMessage);
        Assert.Equal(expectedOptOutKeywords, deserialized.OptOutKeywords);
        Assert.Equal(expectedOptOutMessage, deserialized.OptOutMessage);
        Assert.Equal(expectedPrivacyPolicyLink, deserialized.PrivacyPolicyLink);
        Assert.Equal(expectedSandbox, deserialized.Sandbox);
        Assert.Equal(expectedTermsAndConditionsLink, deserialized.TermsAndConditionsLink);
        Assert.NotNull(deserialized.UseCases);
        Assert.Equal(expectedUseCases.Count, deserialized.UseCases.Count);
        for (int i = 0; i < expectedUseCases.Count; i++)
        {
            Assert.Equal(expectedUseCases[i], deserialized.UseCases[i]);
        }
        Assert.Equal(expectedVolume, deserialized.Volume);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBodyIntersectionMember1
        {
            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            HelpKeywords = "help_keywords",
            HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
            MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            OptInKeywords = "opt_in_keywords",
            OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
            OptOutKeywords = "opt_out_keywords",
            OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
            PrivacyPolicyLink = "privacy_policy_link",
            Sandbox = false,
            TermsAndConditionsLink = "terms_and_conditions_link",
            UseCases =
            [
                new()
                {
                    SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    UseCase = UseCase.Marketing,
                },
            ],
            Volume = "volume",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBodyIntersectionMember1 { };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.HelpKeywords);
        Assert.False(model.RawData.ContainsKey("help_keywords"));
        Assert.Null(model.HelpMessage);
        Assert.False(model.RawData.ContainsKey("help_message"));
        Assert.Null(model.MessageFlow);
        Assert.False(model.RawData.ContainsKey("message_flow"));
        Assert.Null(model.OptInKeywords);
        Assert.False(model.RawData.ContainsKey("opt_in_keywords"));
        Assert.Null(model.OptInMessage);
        Assert.False(model.RawData.ContainsKey("opt_in_message"));
        Assert.Null(model.OptOutKeywords);
        Assert.False(model.RawData.ContainsKey("opt_out_keywords"));
        Assert.Null(model.OptOutMessage);
        Assert.False(model.RawData.ContainsKey("opt_out_message"));
        Assert.Null(model.PrivacyPolicyLink);
        Assert.False(model.RawData.ContainsKey("privacy_policy_link"));
        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
        Assert.Null(model.TermsAndConditionsLink);
        Assert.False(model.RawData.ContainsKey("terms_and_conditions_link"));
        Assert.Null(model.UseCases);
        Assert.False(model.RawData.ContainsKey("use_cases"));
        Assert.Null(model.Volume);
        Assert.False(model.RawData.ContainsKey("volume"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBodyIntersectionMember1 { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBodyIntersectionMember1
        {
            // Null should be interpreted as omitted for these properties
            Description = null,
            HelpKeywords = null,
            HelpMessage = null,
            MessageFlow = null,
            OptInKeywords = null,
            OptInMessage = null,
            OptOutKeywords = null,
            OptOutMessage = null,
            PrivacyPolicyLink = null,
            Sandbox = null,
            TermsAndConditionsLink = null,
            UseCases = null,
            Volume = null,
        };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.HelpKeywords);
        Assert.False(model.RawData.ContainsKey("help_keywords"));
        Assert.Null(model.HelpMessage);
        Assert.False(model.RawData.ContainsKey("help_message"));
        Assert.Null(model.MessageFlow);
        Assert.False(model.RawData.ContainsKey("message_flow"));
        Assert.Null(model.OptInKeywords);
        Assert.False(model.RawData.ContainsKey("opt_in_keywords"));
        Assert.Null(model.OptInMessage);
        Assert.False(model.RawData.ContainsKey("opt_in_message"));
        Assert.Null(model.OptOutKeywords);
        Assert.False(model.RawData.ContainsKey("opt_out_keywords"));
        Assert.Null(model.OptOutMessage);
        Assert.False(model.RawData.ContainsKey("opt_out_message"));
        Assert.Null(model.PrivacyPolicyLink);
        Assert.False(model.RawData.ContainsKey("privacy_policy_link"));
        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
        Assert.Null(model.TermsAndConditionsLink);
        Assert.False(model.RawData.ContainsKey("terms_and_conditions_link"));
        Assert.Null(model.UseCases);
        Assert.False(model.RawData.ContainsKey("use_cases"));
        Assert.Null(model.Volume);
        Assert.False(model.RawData.ContainsKey("volume"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBodyIntersectionMember1
        {
            // Null should be interpreted as omitted for these properties
            Description = null,
            HelpKeywords = null,
            HelpMessage = null,
            MessageFlow = null,
            OptInKeywords = null,
            OptInMessage = null,
            OptOutKeywords = null,
            OptOutMessage = null,
            PrivacyPolicyLink = null,
            Sandbox = null,
            TermsAndConditionsLink = null,
            UseCases = null,
            Volume = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TenDlcUpdateCampaignParamsBodyIntersectionMember1
        {
            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            HelpKeywords = "help_keywords",
            HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
            MessageFlow = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            OptInKeywords = "opt_in_keywords",
            OptInMessage = "xxxxxxxxxxxxxxxxxxxx",
            OptOutKeywords = "opt_out_keywords",
            OptOutMessage = "xxxxxxxxxxxxxxxxxxxx",
            PrivacyPolicyLink = "privacy_policy_link",
            Sandbox = false,
            TermsAndConditionsLink = "terms_and_conditions_link",
            UseCases =
            [
                new()
                {
                    SampleMessages = [JsonSerializer.Deserialize<JsonElement>("{}")],
                    UseCase = UseCase.Marketing,
                },
            ],
            Volume = "volume",
        };

        TenDlcUpdateCampaignParamsBodyIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}
