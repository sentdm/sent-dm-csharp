using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Templates = Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new Templates::TemplateUpdateParams
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",Category = Templates::TemplateUpdateParamsCategory.Marketing,Definition = null,Language = null,Name = "Updated Welcome Message",Sandbox = false,SubmitForReview = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string expectedID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8";
        ApiEnum<string, Templates::TemplateUpdateParamsCategory> expectedCategory = Templates::TemplateUpdateParamsCategory.Marketing;
        string expectedName = "Updated Welcome Message";
        bool expectedSandbox = false;
        bool expectedSubmitForReview = false;
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedCategory, parameters.Category);
        Assert.Null(parameters.Definition);
        Assert.Null(parameters.Language);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedSandbox, parameters.Sandbox);
        Assert.Equal(expectedSubmitForReview, parameters.SubmitForReview);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new Templates::TemplateUpdateParams
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",Category = Templates::TemplateUpdateParamsCategory.Marketing,Definition = null,Language = null,Name = "Updated Welcome Message",
        };

        Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.SubmitForReview);
        Assert.False(parameters.RawBodyData.ContainsKey("submit_for_review"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new Templates::TemplateUpdateParams
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",Category = Templates::TemplateUpdateParamsCategory.Marketing,Definition = null,Language = null,Name = "Updated Welcome Message",

            // Null should be interpreted as omitted for these properties
            Sandbox = null,SubmitForReview = null,IdempotencyKey = null,XProfileID = null,
        };

        Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.SubmitForReview);
        Assert.False(parameters.RawBodyData.ContainsKey("submit_for_review"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new Templates::TemplateUpdateParams
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",Sandbox = false,SubmitForReview = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.Category);
        Assert.False(parameters.RawBodyData.ContainsKey("category"));Assert.Null(parameters.Definition);
        Assert.False(parameters.RawBodyData.ContainsKey("definition"));Assert.Null(parameters.Language);
        Assert.False(parameters.RawBodyData.ContainsKey("language"));Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));

    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {


        var parameters = new Templates::TemplateUpdateParams
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",Sandbox = false,SubmitForReview = false,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            Category = null,Definition = null,Language = null,Name = null,
        };

        Assert.Null(parameters.Category);
        Assert.True(parameters.RawBodyData.ContainsKey("category"));Assert.Null(parameters.Definition);
        Assert.True(parameters.RawBodyData.ContainsKey("definition"));Assert.Null(parameters.Language);
        Assert.True(parameters.RawBodyData.ContainsKey("language"));Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));

    }

    [Fact]
    public void Url_Works()
    {
        Templates::TemplateUpdateParams parameters = new()
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8"
        };

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/templates/7ba7b820-9dad-11d1-80b4-00c04fd430c8"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        Templates::TemplateUpdateParams parameters = new()
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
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
        var parameters = new Templates::TemplateUpdateParams
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
            Category = Templates::TemplateUpdateParamsCategory.Marketing,
            Definition = null,
            Language = null,
            Name = "Updated Welcome Message",
            Sandbox = false,
            SubmitForReview = false,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Templates::TemplateUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class TemplateUpdateParamsCategoryTest : TestBase
{
    [Theory][InlineData(Templates::TemplateUpdateParamsCategory.Marketing)][InlineData(Templates::TemplateUpdateParamsCategory.Utility)][InlineData(Templates::TemplateUpdateParamsCategory.Authentication)]
    public void Validation_Works(
        Templates::TemplateUpdateParamsCategory rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsCategory> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::TemplateUpdateParamsCategory>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(Templates::TemplateUpdateParamsCategory.Marketing)][InlineData(Templates::TemplateUpdateParamsCategory.Utility)][InlineData(Templates::TemplateUpdateParamsCategory.Authentication)]
    public void SerializationRoundtrip_Works(
        Templates::TemplateUpdateParamsCategory rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Templates::TemplateUpdateParamsCategory> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::TemplateUpdateParamsCategory>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Templates::TemplateUpdateParamsCategory>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Templates::TemplateUpdateParamsCategory>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class DefinitionTest : TestBase
{
    [Fact]
    public void TemplateValidationWorks()
    {
        Templates::Definition value = new Templates::TemplateTemplateDefinition(

        )
        {
            Body = new()
            {
                Mms = new Templates::MmsTemplate("P"),
                MultiChannel = new Templates::TemplatesTemplateBodyContent()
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
            DefinitionVersion = "definitionVersion",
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
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::Definition value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void TemplateSerializationRoundtripWorks()
    {
        Templates::Definition value = new Templates::TemplateTemplateDefinition(

        )
        {
            Body = new()
            {
                Mms = new Templates::MmsTemplate("P"),
                MultiChannel = new Templates::TemplatesTemplateBodyContent()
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
            DefinitionVersion = "definitionVersion",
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
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Definition>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::Definition value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Definition>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}