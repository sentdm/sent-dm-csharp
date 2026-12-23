using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Templates = Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new Templates::TemplateCreateParams
        {
            AutoCreateForSp = false,Category = Templates::Category.Marketing,CreationSource = null,Definition = new(

            )
            {
                Body = new()
                {
                    Mms = new Templates::MmsTemplate("P"),
                    MultiChannel = new Templates::TemplatesTemplateBodyContent()
                    {
                        Template = "Hello {{0:variable}}! Welcome to {{1:variable}}. We are glad to have you on board.",
                        Type = "text",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "variableType": "text",
                                      "sample": "John"
                                    }
                                    """
                                ),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "name",
                            },
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "variableType": "text",
                                      "sample": "SentDM"
                                    }
                                    """
                                ),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 1,
                                Name = "company",
                            },
                        ],
                    },
                    Rcs = new Templates::RcsTemplatesTemplateBodyContent()
                    {
                        Template = "x",
                        Type = "type",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "x",
                            },
                        ],
                    },
                    Sms = new Templates::SmsTemplatesTemplateBodyContent()
                    {
                        Template = "x",
                        Type = "type",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "x",
                            },
                        ],
                    },
                    Whatsapp = new Templates::WhatsappTemplatesTemplateBodyContent(

                    )
                    {
                        Template = "x",
                        Type = "type",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "x",
                            },
                        ],
                    },
                },
                AuthenticationConfig = new Templates::AuthenticationConfig()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new Templates::UnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = Templates::Type.QuickReply,
                        ID = 0,
                    },
                ],
                DefinitionVersion = "1.0",
                Footer = new Templates::TemplateFooter()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new Templates::TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Header = new Templates::TemplateHeader()
                {
                    ExampleUrl = "https://example.com",
                    Location = new Templates::TemplateHeaderLocation()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new Templates::TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },Language = "en_US",Name = "Welcome Message",Sandbox = false,SubmitForReview = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        bool expectedAutoCreateForSp = false;
        ApiEnum<string, Templates::Category> expectedCategory = Templates::Category.Marketing;
        Templates::TemplateTemplateDefinition expectedDefinition = new()
        {
            Body = new()
            {
                Mms = new Templates::MmsTemplate("P"),
                MultiChannel = new Templates::TemplatesTemplateBodyContent()
                {
                    Template = "Hello {{0:variable}}! Welcome to {{1:variable}}. We are glad to have you on board.",
                    Type = "text",
                    Variables =
                    [
                        new Templates::TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "variableType": "text",
                                  "sample": "John"
                                }
                                """
                            ),
                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "name",
                        },
                        new Templates::TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "variableType": "text",
                                  "sample": "SentDM"
                                }
                                """
                            ),
                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                            ID = 1,
                            Name = "company",
                        },
                    ],
                },
                Rcs = new Templates::RcsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new Templates::TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Sms = new Templates::SmsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new Templates::TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Whatsapp = new Templates::WhatsappTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new Templates::TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },
            AuthenticationConfig = new Templates::AuthenticationConfig()
            {
                AddSecurityRecommendation = true,
                CodeExpirationMinutes = 0,
            },
            Buttons =
            [
                new Templates::UnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = Templates::Type.QuickReply,
                    ID = 0,
                },
            ],
            DefinitionVersion = "1.0",
            Footer = new Templates::TemplateFooter()
            {
                Template = "P",
                Type = "type",
                Variables =
                [
                    new Templates::TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
            Header = new Templates::TemplateHeader()
            {
                ExampleUrl = "https://example.com",
                Location = new Templates::TemplateHeaderLocation()
                {
                    Address = "x",
                    Latitude = "x",
                    Longitude = "x",
                    Name = "x",
                },
                StaticResource = true,
                Template = "template",
                Type = "type",
                Variables =
                [
                    new Templates::TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
        };
        string expectedLanguage = "en_US";
        string expectedName = "Welcome Message";
        bool expectedSandbox = false;
        bool expectedSubmitForReview = false;
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedAutoCreateForSp, parameters.AutoCreateForSp);
        Assert.Equal(expectedCategory, parameters.Category);
        Assert.Null(parameters.CreationSource);
        Assert.Equal(expectedDefinition, parameters.Definition);
        Assert.Equal(expectedLanguage, parameters.Language);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedSandbox, parameters.Sandbox);
        Assert.Equal(expectedSubmitForReview, parameters.SubmitForReview);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new Templates::TemplateCreateParams
        {
            Category = Templates::Category.Marketing,CreationSource = null,Language = "en_US",Name = "Welcome Message",
        };

        Assert.Null(parameters.AutoCreateForSp);
        Assert.False(parameters.RawBodyData.ContainsKey("auto_create_for_sp"));Assert.Null(parameters.Definition);
        Assert.False(parameters.RawBodyData.ContainsKey("definition"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.SubmitForReview);
        Assert.False(parameters.RawBodyData.ContainsKey("submit_for_review"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new Templates::TemplateCreateParams
        {
            Category = Templates::Category.Marketing,CreationSource = null,Language = "en_US",Name = "Welcome Message",

            // Null should be interpreted as omitted for these properties
            AutoCreateForSp = null,Definition = null,Sandbox = null,SubmitForReview = null,IdempotencyKey = null,XProfileID = null,
        };

        Assert.Null(parameters.AutoCreateForSp);
        Assert.False(parameters.RawBodyData.ContainsKey("auto_create_for_sp"));Assert.Null(parameters.Definition);
        Assert.False(parameters.RawBodyData.ContainsKey("definition"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.SubmitForReview);
        Assert.False(parameters.RawBodyData.ContainsKey("submit_for_review"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new Templates::TemplateCreateParams
        {
            AutoCreateForSp = false,Definition = new()
            {
                Body = new()
                {
                    Mms = new Templates::MmsTemplate("P"),
                    MultiChannel = new Templates::TemplatesTemplateBodyContent()
                    {
                        Template = "Hello {{0:variable}}! Welcome to {{1:variable}}. We are glad to have you on board.",
                        Type = "text",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "variableType": "text",
                                      "sample": "John"
                                    }
                                    """
                                ),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "name",
                            },
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "variableType": "text",
                                      "sample": "SentDM"
                                    }
                                    """
                                ),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 1,
                                Name = "company",
                            },
                        ],
                    },
                    Rcs = new Templates::RcsTemplatesTemplateBodyContent()
                    {
                        Template = "x",
                        Type = "type",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "x",
                            },
                        ],
                    },
                    Sms = new Templates::SmsTemplatesTemplateBodyContent()
                    {
                        Template = "x",
                        Type = "type",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "x",
                            },
                        ],
                    },
                    Whatsapp = new Templates::WhatsappTemplatesTemplateBodyContent(

                    )
                    {
                        Template = "x",
                        Type = "type",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "x",
                            },
                        ],
                    },
                },
                AuthenticationConfig = new Templates::AuthenticationConfig()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new Templates::UnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = Templates::Type.QuickReply,
                        ID = 0,
                    },
                ],
                DefinitionVersion = "1.0",
                Footer = new Templates::TemplateFooter()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new Templates::TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Header = new Templates::TemplateHeader()
                {
                    ExampleUrl = "https://example.com",
                    Location = new Templates::TemplateHeaderLocation()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new Templates::TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },Sandbox = false,SubmitForReview = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.Category);
        Assert.False(parameters.RawBodyData.ContainsKey("category"));Assert.Null(parameters.CreationSource);
        Assert.False(parameters.RawBodyData.ContainsKey("creation_source"));Assert.Null(parameters.Language);
        Assert.False(parameters.RawBodyData.ContainsKey("language"));Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));

    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {


        var parameters = new Templates::TemplateCreateParams
        {
            AutoCreateForSp = false,Definition = new()
            {
                Body = new()
                {
                    Mms = new Templates::MmsTemplate("P"),
                    MultiChannel = new Templates::TemplatesTemplateBodyContent()
                    {
                        Template = "Hello {{0:variable}}! Welcome to {{1:variable}}. We are glad to have you on board.",
                        Type = "text",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "variableType": "text",
                                      "sample": "John"
                                    }
                                    """
                                ),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "name",
                            },
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "variableType": "text",
                                      "sample": "SentDM"
                                    }
                                    """
                                ),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 1,
                                Name = "company",
                            },
                        ],
                    },
                    Rcs = new Templates::RcsTemplatesTemplateBodyContent()
                    {
                        Template = "x",
                        Type = "type",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "x",
                            },
                        ],
                    },
                    Sms = new Templates::SmsTemplatesTemplateBodyContent()
                    {
                        Template = "x",
                        Type = "type",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "x",
                            },
                        ],
                    },
                    Whatsapp = new Templates::WhatsappTemplatesTemplateBodyContent(

                    )
                    {
                        Template = "x",
                        Type = "type",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "x",
                            },
                        ],
                    },
                },
                AuthenticationConfig = new Templates::AuthenticationConfig()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new Templates::UnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = Templates::Type.QuickReply,
                        ID = 0,
                    },
                ],
                DefinitionVersion = "1.0",
                Footer = new Templates::TemplateFooter()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new Templates::TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Header = new Templates::TemplateHeader()
                {
                    ExampleUrl = "https://example.com",
                    Location = new Templates::TemplateHeaderLocation()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new Templates::TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },Sandbox = false,SubmitForReview = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            Category = null,CreationSource = null,Language = null,Name = null,
        };

        Assert.Null(parameters.Category);
        Assert.True(parameters.RawBodyData.ContainsKey("category"));Assert.Null(parameters.CreationSource);
        Assert.True(parameters.RawBodyData.ContainsKey("creation_source"));Assert.Null(parameters.Language);
        Assert.True(parameters.RawBodyData.ContainsKey("language"));Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));

    }

    [Fact]
    public void Url_Works()
    {
        Templates::TemplateCreateParams parameters = new();

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/templates"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        Templates::TemplateCreateParams parameters = new()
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
        var parameters = new Templates::TemplateCreateParams
        {
            AutoCreateForSp = false,
            Category = Templates::Category.Marketing,
            CreationSource = null,
            Definition = new()
            {
                Body = new()
                {
                    Mms = new Templates::MmsTemplate("P"),
                    MultiChannel = new Templates::TemplatesTemplateBodyContent()
                    {
                        Template = "Hello {{0:variable}}! Welcome to {{1:variable}}. We are glad to have you on board.",
                        Type = "text",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "variableType": "text",
                                      "sample": "John"
                                    }
                                    """
                                ),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "name",
                            },
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>(
                                    """
                                    {
                                      "variableType": "text",
                                      "sample": "SentDM"
                                    }
                                    """
                                ),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 1,
                                Name = "company",
                            },
                        ],
                    },
                    Rcs = new Templates::RcsTemplatesTemplateBodyContent()
                    {
                        Template = "x",
                        Type = "type",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "x",
                            },
                        ],
                    },
                    Sms = new Templates::SmsTemplatesTemplateBodyContent()
                    {
                        Template = "x",
                        Type = "type",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "x",
                            },
                        ],
                    },
                    Whatsapp = new Templates::WhatsappTemplatesTemplateBodyContent(

                    )
                    {
                        Template = "x",
                        Type = "type",
                        Variables =
                        [
                            new Templates::TemplateVariableUnionMember0()
                            {
                                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                ID = 0,
                                Name = "x",
                            },
                        ],
                    },
                },
                AuthenticationConfig = new Templates::AuthenticationConfig()
                {
                    AddSecurityRecommendation = true,
                    CodeExpirationMinutes = 0,
                },
                Buttons =
                [
                    new Templates::UnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = Templates::Type.QuickReply,
                        ID = 0,
                    },
                ],
                DefinitionVersion = "1.0",
                Footer = new Templates::TemplateFooter()
                {
                    Template = "P",
                    Type = "type",
                    Variables =
                    [
                        new Templates::TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Header = new Templates::TemplateHeader()
                {
                    ExampleUrl = "https://example.com",
                    Location = new Templates::TemplateHeaderLocation()
                    {
                        Address = "x",
                        Latitude = "x",
                        Longitude = "x",
                        Name = "x",
                    },
                    StaticResource = true,
                    Template = "template",
                    Type = "type",
                    Variables =
                    [
                        new Templates::TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },
            Language = "en_US",
            Name = "Welcome Message",
            Sandbox = false,
            SubmitForReview = false,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Templates::TemplateCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class CategoryTest : TestBase
{
    [Theory][InlineData(Templates::Category.Marketing)][InlineData(Templates::Category.Utility)][InlineData(Templates::Category.Authentication)]
    public void Validation_Works(Templates::Category rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Category> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Category>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(Templates::Category.Marketing)][InlineData(Templates::Category.Utility)][InlineData(Templates::Category.Authentication)]
    public void SerializationRoundtrip_Works(Templates::Category rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::Category> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Category>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::Category>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::Category>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}