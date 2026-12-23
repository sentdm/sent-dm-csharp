using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Channels.Sms.TenDlc;

namespace Sentdm.Tests.Models.Channels.Sms.TenDlc;

public class TenDlcAddCampaignParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new TenDlcAddCampaignParams
        {
            Body = new()
            {
                Description = "Appointment reminders for patients who opted in when booking.",
                HelpKeywords = "HELP",
                HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
                MessageFlow = "Patients opt in on the booking form by checking a consent box.",
                OptInKeywords = "START",
                OptInMessage =
                    "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
                OptOutKeywords = "STOP",
                OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
                PrivacyPolicyLink = "https://example.com/privacy",
                TermsAndConditionsLink = "https://example.com/terms",
                UseCases =
                [
                    new()
                    {
                        SampleMessages =
                        [
                            JsonSerializer.SerializeToElement(
                                "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                            ),
                        ],
                        UseCase = UseCase.AccountNotification,
                    },
                ],
                Volume = "1000",
                Sandbox = false,
            },
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Body expectedBody = new()
        {
            Description = "Appointment reminders for patients who opted in when booking.",
            HelpKeywords = "HELP",
            HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
            MessageFlow = "Patients opt in on the booking form by checking a consent box.",
            OptInKeywords = "START",
            OptInMessage =
                "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
            OptOutKeywords = "STOP",
            OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
            PrivacyPolicyLink = "https://example.com/privacy",
            TermsAndConditionsLink = "https://example.com/terms",
            UseCases =
            [
                new()
                {
                    SampleMessages =
                    [
                        JsonSerializer.SerializeToElement(
                            "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                        ),
                    ],
                    UseCase = UseCase.AccountNotification,
                },
            ],
            Volume = "1000",
            Sandbox = false,
        };
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedBody, parameters.Body);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new TenDlcAddCampaignParams
        {
            Body = new()
            {
                Description = "Appointment reminders for patients who opted in when booking.",
                HelpKeywords = "HELP",
                HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
                MessageFlow = "Patients opt in on the booking form by checking a consent box.",
                OptInKeywords = "START",
                OptInMessage =
                    "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
                OptOutKeywords = "STOP",
                OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
                PrivacyPolicyLink = "https://example.com/privacy",
                TermsAndConditionsLink = "https://example.com/terms",
                UseCases =
                [
                    new()
                    {
                        SampleMessages =
                        [
                            JsonSerializer.SerializeToElement(
                                "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                            ),
                        ],
                        UseCase = UseCase.AccountNotification,
                    },
                ],
                Volume = "1000",
                Sandbox = false,
            },
            IdempotencyKey = "req_abc123_retry1",
        };

        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new TenDlcAddCampaignParams
        {
            Body = new()
            {
                Description = "Appointment reminders for patients who opted in when booking.",
                HelpKeywords = "HELP",
                HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
                MessageFlow = "Patients opt in on the booking form by checking a consent box.",
                OptInKeywords = "START",
                OptInMessage =
                    "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
                OptOutKeywords = "STOP",
                OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
                PrivacyPolicyLink = "https://example.com/privacy",
                TermsAndConditionsLink = "https://example.com/terms",
                UseCases =
                [
                    new()
                    {
                        SampleMessages =
                        [
                            JsonSerializer.SerializeToElement(
                                "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                            ),
                        ],
                        UseCase = UseCase.AccountNotification,
                    },
                ],
                Volume = "1000",
                Sandbox = false,
            },
            IdempotencyKey = "req_abc123_retry1",

            // Null should be interpreted as omitted for these properties
            XProfileID = null,
        };

        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));
    }

    [Fact]
    public void Url_Works()
    {
        TenDlcAddCampaignParams parameters = new()
        {
            Body = new()
            {
                Description = "Appointment reminders for patients who opted in when booking.",
                HelpKeywords = "HELP",
                HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
                MessageFlow = "Patients opt in on the booking form by checking a consent box.",
                OptInKeywords = "START",
                OptInMessage =
                    "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
                OptOutKeywords = "STOP",
                OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
                PrivacyPolicyLink = "https://example.com/privacy",
                TermsAndConditionsLink = "https://example.com/terms",
                UseCases =
                [
                    new()
                    {
                        SampleMessages =
                        [
                            JsonSerializer.SerializeToElement(
                                "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                            ),
                        ],
                        UseCase = UseCase.AccountNotification,
                    },
                ],
                Volume = "1000",
                Sandbox = false,
            },
            IdempotencyKey = "req_abc123_retry1",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.sent.dm/v3/channels/sms/US/TEN_DLC/campaigns"),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        TenDlcAddCampaignParams parameters = new()
        {
            Body = new()
            {
                Description = "Appointment reminders for patients who opted in when booking.",
                HelpKeywords = "HELP",
                HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
                MessageFlow = "Patients opt in on the booking form by checking a consent box.",
                OptInKeywords = "START",
                OptInMessage =
                    "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
                OptOutKeywords = "STOP",
                OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
                PrivacyPolicyLink = "https://example.com/privacy",
                TermsAndConditionsLink = "https://example.com/terms",
                UseCases =
                [
                    new()
                    {
                        SampleMessages =
                        [
                            JsonSerializer.SerializeToElement(
                                "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                            ),
                        ],
                        UseCase = UseCase.AccountNotification,
                    },
                ],
                Volume = "1000",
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
        var parameters = new TenDlcAddCampaignParams
        {
            Body = new()
            {
                Description = "Appointment reminders for patients who opted in when booking.",
                HelpKeywords = "HELP",
                HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
                MessageFlow = "Patients opt in on the booking form by checking a consent box.",
                OptInKeywords = "START",
                OptInMessage =
                    "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
                OptOutKeywords = "STOP",
                OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
                PrivacyPolicyLink = "https://example.com/privacy",
                TermsAndConditionsLink = "https://example.com/terms",
                UseCases =
                [
                    new()
                    {
                        SampleMessages =
                        [
                            JsonSerializer.SerializeToElement(
                                "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                            ),
                        ],
                        UseCase = UseCase.AccountNotification,
                    },
                ],
                Volume = "1000",
                Sandbox = false,
            },
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        TenDlcAddCampaignParams copied = new(parameters);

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
            Description = "Appointment reminders for patients who opted in when booking.",
            HelpKeywords = "HELP",
            HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
            MessageFlow = "Patients opt in on the booking form by checking a consent box.",
            OptInKeywords = "START",
            OptInMessage =
                "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
            OptOutKeywords = "STOP",
            OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
            PrivacyPolicyLink = "https://example.com/privacy",
            TermsAndConditionsLink = "https://example.com/terms",
            UseCases =
            [
                new()
                {
                    SampleMessages =
                    [
                        JsonSerializer.SerializeToElement(
                            "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                        ),
                    ],
                    UseCase = UseCase.AccountNotification,
                },
            ],
            Volume = "1000",
            Sandbox = false,
        };

        string expectedDescription =
            "Appointment reminders for patients who opted in when booking.";
        string expectedHelpKeywords = "HELP";
        string expectedHelpMessage =
            "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.";
        string expectedMessageFlow =
            "Patients opt in on the booking form by checking a consent box.";
        string expectedOptInKeywords = "START";
        string expectedOptInMessage =
            "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.";
        string expectedOptOutKeywords = "STOP";
        string expectedOptOutMessage = "Example Clinic: You have unsubscribed from reminders.";
        string expectedPrivacyPolicyLink = "https://example.com/privacy";
        string expectedTermsAndConditionsLink = "https://example.com/terms";
        List<TenDlcCampaignUseCase> expectedUseCases =
        [
            new()
            {
                SampleMessages =
                [
                    JsonSerializer.SerializeToElement(
                        "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                    ),
                ],
                UseCase = UseCase.AccountNotification,
            },
        ];
        string expectedVolume = "1000";
        bool expectedSandbox = false;

        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedHelpKeywords, model.HelpKeywords);
        Assert.Equal(expectedHelpMessage, model.HelpMessage);
        Assert.Equal(expectedMessageFlow, model.MessageFlow);
        Assert.Equal(expectedOptInKeywords, model.OptInKeywords);
        Assert.Equal(expectedOptInMessage, model.OptInMessage);
        Assert.Equal(expectedOptOutKeywords, model.OptOutKeywords);
        Assert.Equal(expectedOptOutMessage, model.OptOutMessage);
        Assert.Equal(expectedPrivacyPolicyLink, model.PrivacyPolicyLink);
        Assert.Equal(expectedTermsAndConditionsLink, model.TermsAndConditionsLink);
        Assert.Equal(expectedUseCases.Count, model.UseCases.Count);
        for (int i = 0; i < expectedUseCases.Count; i++)
        {
            Assert.Equal(expectedUseCases[i], model.UseCases[i]);
        }
        Assert.Equal(expectedVolume, model.Volume);
        Assert.Equal(expectedSandbox, model.Sandbox);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Body
        {
            Description = "Appointment reminders for patients who opted in when booking.",
            HelpKeywords = "HELP",
            HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
            MessageFlow = "Patients opt in on the booking form by checking a consent box.",
            OptInKeywords = "START",
            OptInMessage =
                "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
            OptOutKeywords = "STOP",
            OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
            PrivacyPolicyLink = "https://example.com/privacy",
            TermsAndConditionsLink = "https://example.com/terms",
            UseCases =
            [
                new()
                {
                    SampleMessages =
                    [
                        JsonSerializer.SerializeToElement(
                            "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                        ),
                    ],
                    UseCase = UseCase.AccountNotification,
                },
            ],
            Volume = "1000",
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
            Description = "Appointment reminders for patients who opted in when booking.",
            HelpKeywords = "HELP",
            HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
            MessageFlow = "Patients opt in on the booking form by checking a consent box.",
            OptInKeywords = "START",
            OptInMessage =
                "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
            OptOutKeywords = "STOP",
            OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
            PrivacyPolicyLink = "https://example.com/privacy",
            TermsAndConditionsLink = "https://example.com/terms",
            UseCases =
            [
                new()
                {
                    SampleMessages =
                    [
                        JsonSerializer.SerializeToElement(
                            "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                        ),
                    ],
                    UseCase = UseCase.AccountNotification,
                },
            ],
            Volume = "1000",
            Sandbox = false,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Body>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedDescription =
            "Appointment reminders for patients who opted in when booking.";
        string expectedHelpKeywords = "HELP";
        string expectedHelpMessage =
            "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.";
        string expectedMessageFlow =
            "Patients opt in on the booking form by checking a consent box.";
        string expectedOptInKeywords = "START";
        string expectedOptInMessage =
            "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.";
        string expectedOptOutKeywords = "STOP";
        string expectedOptOutMessage = "Example Clinic: You have unsubscribed from reminders.";
        string expectedPrivacyPolicyLink = "https://example.com/privacy";
        string expectedTermsAndConditionsLink = "https://example.com/terms";
        List<TenDlcCampaignUseCase> expectedUseCases =
        [
            new()
            {
                SampleMessages =
                [
                    JsonSerializer.SerializeToElement(
                        "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                    ),
                ],
                UseCase = UseCase.AccountNotification,
            },
        ];
        string expectedVolume = "1000";
        bool expectedSandbox = false;

        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedHelpKeywords, deserialized.HelpKeywords);
        Assert.Equal(expectedHelpMessage, deserialized.HelpMessage);
        Assert.Equal(expectedMessageFlow, deserialized.MessageFlow);
        Assert.Equal(expectedOptInKeywords, deserialized.OptInKeywords);
        Assert.Equal(expectedOptInMessage, deserialized.OptInMessage);
        Assert.Equal(expectedOptOutKeywords, deserialized.OptOutKeywords);
        Assert.Equal(expectedOptOutMessage, deserialized.OptOutMessage);
        Assert.Equal(expectedPrivacyPolicyLink, deserialized.PrivacyPolicyLink);
        Assert.Equal(expectedTermsAndConditionsLink, deserialized.TermsAndConditionsLink);
        Assert.Equal(expectedUseCases.Count, deserialized.UseCases.Count);
        for (int i = 0; i < expectedUseCases.Count; i++)
        {
            Assert.Equal(expectedUseCases[i], deserialized.UseCases[i]);
        }
        Assert.Equal(expectedVolume, deserialized.Volume);
        Assert.Equal(expectedSandbox, deserialized.Sandbox);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Body
        {
            Description = "Appointment reminders for patients who opted in when booking.",
            HelpKeywords = "HELP",
            HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
            MessageFlow = "Patients opt in on the booking form by checking a consent box.",
            OptInKeywords = "START",
            OptInMessage =
                "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
            OptOutKeywords = "STOP",
            OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
            PrivacyPolicyLink = "https://example.com/privacy",
            TermsAndConditionsLink = "https://example.com/terms",
            UseCases =
            [
                new()
                {
                    SampleMessages =
                    [
                        JsonSerializer.SerializeToElement(
                            "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                        ),
                    ],
                    UseCase = UseCase.AccountNotification,
                },
            ],
            Volume = "1000",
            Sandbox = false,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Body
        {
            Description = "Appointment reminders for patients who opted in when booking.",
            HelpKeywords = "HELP",
            HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
            MessageFlow = "Patients opt in on the booking form by checking a consent box.",
            OptInKeywords = "START",
            OptInMessage =
                "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
            OptOutKeywords = "STOP",
            OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
            PrivacyPolicyLink = "https://example.com/privacy",
            TermsAndConditionsLink = "https://example.com/terms",
            UseCases =
            [
                new()
                {
                    SampleMessages =
                    [
                        JsonSerializer.SerializeToElement(
                            "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                        ),
                    ],
                    UseCase = UseCase.AccountNotification,
                },
            ],
            Volume = "1000",
        };

        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Body
        {
            Description = "Appointment reminders for patients who opted in when booking.",
            HelpKeywords = "HELP",
            HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
            MessageFlow = "Patients opt in on the booking form by checking a consent box.",
            OptInKeywords = "START",
            OptInMessage =
                "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
            OptOutKeywords = "STOP",
            OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
            PrivacyPolicyLink = "https://example.com/privacy",
            TermsAndConditionsLink = "https://example.com/terms",
            UseCases =
            [
                new()
                {
                    SampleMessages =
                    [
                        JsonSerializer.SerializeToElement(
                            "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                        ),
                    ],
                    UseCase = UseCase.AccountNotification,
                },
            ],
            Volume = "1000",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Body
        {
            Description = "Appointment reminders for patients who opted in when booking.",
            HelpKeywords = "HELP",
            HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
            MessageFlow = "Patients opt in on the booking form by checking a consent box.",
            OptInKeywords = "START",
            OptInMessage =
                "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
            OptOutKeywords = "STOP",
            OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
            PrivacyPolicyLink = "https://example.com/privacy",
            TermsAndConditionsLink = "https://example.com/terms",
            UseCases =
            [
                new()
                {
                    SampleMessages =
                    [
                        JsonSerializer.SerializeToElement(
                            "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                        ),
                    ],
                    UseCase = UseCase.AccountNotification,
                },
            ],
            Volume = "1000",

            // Null should be interpreted as omitted for these properties
            Sandbox = null,
        };

        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Body
        {
            Description = "Appointment reminders for patients who opted in when booking.",
            HelpKeywords = "HELP",
            HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
            MessageFlow = "Patients opt in on the booking form by checking a consent box.",
            OptInKeywords = "START",
            OptInMessage =
                "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
            OptOutKeywords = "STOP",
            OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
            PrivacyPolicyLink = "https://example.com/privacy",
            TermsAndConditionsLink = "https://example.com/terms",
            UseCases =
            [
                new()
                {
                    SampleMessages =
                    [
                        JsonSerializer.SerializeToElement(
                            "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                        ),
                    ],
                    UseCase = UseCase.AccountNotification,
                },
            ],
            Volume = "1000",

            // Null should be interpreted as omitted for these properties
            Sandbox = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Body
        {
            Description = "Appointment reminders for patients who opted in when booking.",
            HelpKeywords = "HELP",
            HelpMessage = "Example Clinic: Call +12125550100 for help. Reply STOP to opt out.",
            MessageFlow = "Patients opt in on the booking form by checking a consent box.",
            OptInKeywords = "START",
            OptInMessage =
                "Example Clinic: You are subscribed to reminders. Reply STOP to opt out.",
            OptOutKeywords = "STOP",
            OptOutMessage = "Example Clinic: You have unsubscribed from reminders.",
            PrivacyPolicyLink = "https://example.com/privacy",
            TermsAndConditionsLink = "https://example.com/terms",
            UseCases =
            [
                new()
                {
                    SampleMessages =
                    [
                        JsonSerializer.SerializeToElement(
                            "Reminder: your appointment is tomorrow at 10:00. Reply STOP to opt out."
                        ),
                    ],
                    UseCase = UseCase.AccountNotification,
                },
            ],
            Volume = "1000",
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
            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            HelpKeywords = "help_keywords",
            HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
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
                    UseCase = UseCase.Marketing,
                },
            ],
            Volume = "volume",
            Sandbox = false,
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
        bool expectedSandbox = false;

        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedHelpKeywords, model.HelpKeywords);
        Assert.Equal(expectedHelpMessage, model.HelpMessage);
        Assert.Equal(expectedMessageFlow, model.MessageFlow);
        Assert.Equal(expectedOptInKeywords, model.OptInKeywords);
        Assert.Equal(expectedOptInMessage, model.OptInMessage);
        Assert.Equal(expectedOptOutKeywords, model.OptOutKeywords);
        Assert.Equal(expectedOptOutMessage, model.OptOutMessage);
        Assert.Equal(expectedPrivacyPolicyLink, model.PrivacyPolicyLink);
        Assert.Equal(expectedTermsAndConditionsLink, model.TermsAndConditionsLink);
        Assert.Equal(expectedUseCases.Count, model.UseCases.Count);
        for (int i = 0; i < expectedUseCases.Count; i++)
        {
            Assert.Equal(expectedUseCases[i], model.UseCases[i]);
        }
        Assert.Equal(expectedVolume, model.Volume);
        Assert.Equal(expectedSandbox, model.Sandbox);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new IntersectionMember1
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
            Description = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            HelpKeywords = "help_keywords",
            HelpMessage = "xxxxxxxxxxxxxxxxxxxx",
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
                    UseCase = UseCase.Marketing,
                },
            ],
            Volume = "volume",
            Sandbox = false,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(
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
        bool expectedSandbox = false;

        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedHelpKeywords, deserialized.HelpKeywords);
        Assert.Equal(expectedHelpMessage, deserialized.HelpMessage);
        Assert.Equal(expectedMessageFlow, deserialized.MessageFlow);
        Assert.Equal(expectedOptInKeywords, deserialized.OptInKeywords);
        Assert.Equal(expectedOptInMessage, deserialized.OptInMessage);
        Assert.Equal(expectedOptOutKeywords, deserialized.OptOutKeywords);
        Assert.Equal(expectedOptOutMessage, deserialized.OptOutMessage);
        Assert.Equal(expectedPrivacyPolicyLink, deserialized.PrivacyPolicyLink);
        Assert.Equal(expectedTermsAndConditionsLink, deserialized.TermsAndConditionsLink);
        Assert.Equal(expectedUseCases.Count, deserialized.UseCases.Count);
        for (int i = 0; i < expectedUseCases.Count; i++)
        {
            Assert.Equal(expectedUseCases[i], deserialized.UseCases[i]);
        }
        Assert.Equal(expectedVolume, deserialized.Volume);
        Assert.Equal(expectedSandbox, deserialized.Sandbox);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new IntersectionMember1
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
            Sandbox = false,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new IntersectionMember1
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

        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new IntersectionMember1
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
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new IntersectionMember1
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

            // Null should be interpreted as omitted for these properties
            Sandbox = null,
        };

        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new IntersectionMember1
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

            // Null should be interpreted as omitted for these properties
            Sandbox = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new IntersectionMember1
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
            Sandbox = false,
        };

        IntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}
