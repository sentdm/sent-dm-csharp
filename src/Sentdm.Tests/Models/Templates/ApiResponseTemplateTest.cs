using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Templates = Sentdm.Models.Templates;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Templates;

public class ApiResponseTemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::ApiResponseTemplate
        {
            Data = new Templates::Template()
            {
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                AutoReplyChannel = "auto_reply_channel",
                AutoReplyNumberType = "auto_reply_number_type",
                AutoReplySender = "auto_reply_sender",
                Category = "category",
                Channels =
                [
                    "string"
                ],
                ContentFormat = "content_format",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Definition = new Templates::TemplateTemplateDefinition()
                {
                    Body = new()
                    {
                        Mms = new Templates::MmsTemplate("P"),
                        MultiChannel = new Templates::TemplatesTemplateBodyContent(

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
                },
                IsPublished = true,
                Language = "language",
                Name = "name",
                Pending = new Templates::SentDmServicesEndpointsCustomerApIv3TemplatesResponsesTemplatePendingVersionResponse(

                )
                {
                    Reason = "reason",
                    Status = "status",
                    Version = 0,
                },
                Slug = "slug",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Variables =
                [
                    "string"
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        Templates::ApiResponseTemplateData expectedData = new Templates::Template(

        )
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            Channels =
            [
                "string"
            ],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Definition = new Templates::TemplateTemplateDefinition()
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
            },
            IsPublished = true,
            Language = "language",
            Name = "name",
            Pending = new Templates::SentDmServicesEndpointsCustomerApIv3TemplatesResponsesTemplatePendingVersionResponse(

            )
            {
                Reason = "reason",
                Status = "status",
                Version = 0,
            },
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables =
            [
                "string"
            ],
        };
        Templates::ApiResponseTemplateError expectedError = new ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        ApiMeta expectedMeta = new()
        {
            RequestID = "request_id",
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Version = "version",
        };
        bool expectedSuccess = true;

        Assert.Equal(expectedData, model.Data);
        Assert.Equal(expectedError, model.Error);
        Assert.Equal(expectedMeta, model.Meta);
        Assert.Equal(expectedSuccess, model.Success);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::ApiResponseTemplate
        {
            Data = new Templates::Template()
            {
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                AutoReplyChannel = "auto_reply_channel",
                AutoReplyNumberType = "auto_reply_number_type",
                AutoReplySender = "auto_reply_sender",
                Category = "category",
                Channels =
                [
                    "string"
                ],
                ContentFormat = "content_format",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Definition = new Templates::TemplateTemplateDefinition()
                {
                    Body = new()
                    {
                        Mms = new Templates::MmsTemplate("P"),
                        MultiChannel = new Templates::TemplatesTemplateBodyContent(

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
                },
                IsPublished = true,
                Language = "language",
                Name = "name",
                Pending = new Templates::SentDmServicesEndpointsCustomerApIv3TemplatesResponsesTemplatePendingVersionResponse(

                )
                {
                    Reason = "reason",
                    Status = "status",
                    Version = 0,
                },
                Slug = "slug",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Variables =
                [
                    "string"
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::ApiResponseTemplate>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::ApiResponseTemplate
        {
            Data = new Templates::Template()
            {
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                AutoReplyChannel = "auto_reply_channel",
                AutoReplyNumberType = "auto_reply_number_type",
                AutoReplySender = "auto_reply_sender",
                Category = "category",
                Channels =
                [
                    "string"
                ],
                ContentFormat = "content_format",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Definition = new Templates::TemplateTemplateDefinition()
                {
                    Body = new()
                    {
                        Mms = new Templates::MmsTemplate("P"),
                        MultiChannel = new Templates::TemplatesTemplateBodyContent(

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
                },
                IsPublished = true,
                Language = "language",
                Name = "name",
                Pending = new Templates::SentDmServicesEndpointsCustomerApIv3TemplatesResponsesTemplatePendingVersionResponse(

                )
                {
                    Reason = "reason",
                    Status = "status",
                    Version = 0,
                },
                Slug = "slug",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Variables =
                [
                    "string"
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::ApiResponseTemplate>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        Templates::ApiResponseTemplateData expectedData = new Templates::Template(

        )
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            Channels =
            [
                "string"
            ],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Definition = new Templates::TemplateTemplateDefinition()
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
            },
            IsPublished = true,
            Language = "language",
            Name = "name",
            Pending = new Templates::SentDmServicesEndpointsCustomerApIv3TemplatesResponsesTemplatePendingVersionResponse(

            )
            {
                Reason = "reason",
                Status = "status",
                Version = 0,
            },
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables =
            [
                "string"
            ],
        };
        Templates::ApiResponseTemplateError expectedError = new ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        ApiMeta expectedMeta = new()
        {
            RequestID = "request_id",
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Version = "version",
        };
        bool expectedSuccess = true;

        Assert.Equal(expectedData, deserialized.Data);
        Assert.Equal(expectedError, deserialized.Error);
        Assert.Equal(expectedMeta, deserialized.Meta);
        Assert.Equal(expectedSuccess, deserialized.Success);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::ApiResponseTemplate
        {
            Data = new Templates::Template()
            {
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                AutoReplyChannel = "auto_reply_channel",
                AutoReplyNumberType = "auto_reply_number_type",
                AutoReplySender = "auto_reply_sender",
                Category = "category",
                Channels =
                [
                    "string"
                ],
                ContentFormat = "content_format",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Definition = new Templates::TemplateTemplateDefinition()
                {
                    Body = new()
                    {
                        Mms = new Templates::MmsTemplate("P"),
                        MultiChannel = new Templates::TemplatesTemplateBodyContent(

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
                },
                IsPublished = true,
                Language = "language",
                Name = "name",
                Pending = new Templates::SentDmServicesEndpointsCustomerApIv3TemplatesResponsesTemplatePendingVersionResponse(

                )
                {
                    Reason = "reason",
                    Status = "status",
                    Version = 0,
                },
                Slug = "slug",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Variables =
                [
                    "string"
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::ApiResponseTemplate
        {
            Data = new Templates::Template()
            {
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                AutoReplyChannel = "auto_reply_channel",
                AutoReplyNumberType = "auto_reply_number_type",
                AutoReplySender = "auto_reply_sender",
                Category = "category",
                Channels =
                [
                    "string"
                ],
                ContentFormat = "content_format",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Definition = new Templates::TemplateTemplateDefinition()
                {
                    Body = new()
                    {
                        Mms = new Templates::MmsTemplate("P"),
                        MultiChannel = new Templates::TemplatesTemplateBodyContent(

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
                },
                IsPublished = true,
                Language = "language",
                Name = "name",
                Pending = new Templates::SentDmServicesEndpointsCustomerApIv3TemplatesResponsesTemplatePendingVersionResponse(

                )
                {
                    Reason = "reason",
                    Status = "status",
                    Version = 0,
                },
                Slug = "slug",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Variables =
                [
                    "string"
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        Assert.Null(model.Meta);
        Assert.False(model.RawData.ContainsKey("meta"));Assert.Null(model.Success);
        Assert.False(model.RawData.ContainsKey("success"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::ApiResponseTemplate
        {
            Data = new Templates::Template()
            {
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                AutoReplyChannel = "auto_reply_channel",
                AutoReplyNumberType = "auto_reply_number_type",
                AutoReplySender = "auto_reply_sender",
                Category = "category",
                Channels =
                [
                    "string"
                ],
                ContentFormat = "content_format",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Definition = new Templates::TemplateTemplateDefinition()
                {
                    Body = new()
                    {
                        Mms = new Templates::MmsTemplate("P"),
                        MultiChannel = new Templates::TemplatesTemplateBodyContent(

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
                },
                IsPublished = true,
                Language = "language",
                Name = "name",
                Pending = new Templates::SentDmServicesEndpointsCustomerApIv3TemplatesResponsesTemplatePendingVersionResponse(

                )
                {
                    Reason = "reason",
                    Status = "status",
                    Version = 0,
                },
                Slug = "slug",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Variables =
                [
                    "string"
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::ApiResponseTemplate
        {
            Data = new Templates::Template()
            {
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                AutoReplyChannel = "auto_reply_channel",
                AutoReplyNumberType = "auto_reply_number_type",
                AutoReplySender = "auto_reply_sender",
                Category = "category",
                Channels =
                [
                    "string"
                ],
                ContentFormat = "content_format",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Definition = new Templates::TemplateTemplateDefinition()
                {
                    Body = new()
                    {
                        Mms = new Templates::MmsTemplate("P"),
                        MultiChannel = new Templates::TemplatesTemplateBodyContent(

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
                },
                IsPublished = true,
                Language = "language",
                Name = "name",
                Pending = new Templates::SentDmServicesEndpointsCustomerApIv3TemplatesResponsesTemplatePendingVersionResponse(

                )
                {
                    Reason = "reason",
                    Status = "status",
                    Version = 0,
                },
                Slug = "slug",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Variables =
                [
                    "string"
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },

            // Null should be interpreted as omitted for these properties
            Meta = null,Success = null,
        };

        Assert.Null(model.Meta);
        Assert.False(model.RawData.ContainsKey("meta"));Assert.Null(model.Success);
        Assert.False(model.RawData.ContainsKey("success"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::ApiResponseTemplate
        {
            Data = new Templates::Template()
            {
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                AutoReplyChannel = "auto_reply_channel",
                AutoReplyNumberType = "auto_reply_number_type",
                AutoReplySender = "auto_reply_sender",
                Category = "category",
                Channels =
                [
                    "string"
                ],
                ContentFormat = "content_format",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Definition = new Templates::TemplateTemplateDefinition()
                {
                    Body = new()
                    {
                        Mms = new Templates::MmsTemplate("P"),
                        MultiChannel = new Templates::TemplatesTemplateBodyContent(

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
                },
                IsPublished = true,
                Language = "language",
                Name = "name",
                Pending = new Templates::SentDmServicesEndpointsCustomerApIv3TemplatesResponsesTemplatePendingVersionResponse(

                )
                {
                    Reason = "reason",
                    Status = "status",
                    Version = 0,
                },
                Slug = "slug",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Variables =
                [
                    "string"
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },

            // Null should be interpreted as omitted for these properties
            Meta = null,Success = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::ApiResponseTemplate
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        Assert.Null(model.Data);
        Assert.False(model.RawData.ContainsKey("data"));Assert.Null(model.Error);
        Assert.False(model.RawData.ContainsKey("error"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::ApiResponseTemplate
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Templates::ApiResponseTemplate
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,

            Data = null,Error = null,
        };

        Assert.Null(model.Data);
        Assert.True(model.RawData.ContainsKey("data"));Assert.Null(model.Error);
        Assert.True(model.RawData.ContainsKey("error"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::ApiResponseTemplate
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,

            Data = null,Error = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::ApiResponseTemplate
        {
            Data = new Templates::Template()
            {
                CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoReplyAction = "auto_reply_action",
                AutoReplyChannel = "auto_reply_channel",
                AutoReplyNumberType = "auto_reply_number_type",
                AutoReplySender = "auto_reply_sender",
                Category = "category",
                Channels =
                [
                    "string"
                ],
                ContentFormat = "content_format",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Definition = new Templates::TemplateTemplateDefinition()
                {
                    Body = new()
                    {
                        Mms = new Templates::MmsTemplate("P"),
                        MultiChannel = new Templates::TemplatesTemplateBodyContent(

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
                },
                IsPublished = true,
                Language = "language",
                Name = "name",
                Pending = new Templates::SentDmServicesEndpointsCustomerApIv3TemplatesResponsesTemplatePendingVersionResponse(

                )
                {
                    Reason = "reason",
                    Status = "status",
                    Version = 0,
                },
                Slug = "slug",
                Status = "status",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Variables =
                [
                    "string"
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        Templates::ApiResponseTemplate copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ApiResponseTemplateDataTest : TestBase
{
    [Fact]
    public void TemplateValidationWorks()
    {
        Templates::ApiResponseTemplateData value = new Templates::Template()
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            Channels =
            [
                "string"
            ],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Definition = new Templates::TemplateTemplateDefinition()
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
            },
            IsPublished = true,
            Language = "language",
            Name = "name",
            Pending = new Templates::SentDmServicesEndpointsCustomerApIv3TemplatesResponsesTemplatePendingVersionResponse(

            )
            {
                Reason = "reason",
                Status = "status",
                Version = 0,
            },
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables =
            [
                "string"
            ],
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::ApiResponseTemplateData value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void TemplateSerializationRoundtripWorks()
    {
        Templates::ApiResponseTemplateData value = new Templates::Template()
        {
            CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            AutoReplyAction = "auto_reply_action",
            AutoReplyChannel = "auto_reply_channel",
            AutoReplyNumberType = "auto_reply_number_type",
            AutoReplySender = "auto_reply_sender",
            Category = "category",
            Channels =
            [
                "string"
            ],
            ContentFormat = "content_format",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Definition = new Templates::TemplateTemplateDefinition()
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
            },
            IsPublished = true,
            Language = "language",
            Name = "name",
            Pending = new Templates::SentDmServicesEndpointsCustomerApIv3TemplatesResponsesTemplatePendingVersionResponse(

            )
            {
                Reason = "reason",
                Status = "status",
                Version = 0,
            },
            Slug = "slug",
            Status = "status",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Variables =
            [
                "string"
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::ApiResponseTemplateData>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::ApiResponseTemplateData value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::ApiResponseTemplateData>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ApiResponseTemplateErrorTest : TestBase
{
    [Fact]
    public void DetailValidationWorks()
    {
        Templates::ApiResponseTemplateError value = new ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::ApiResponseTemplateError value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void DetailSerializationRoundtripWorks()
    {
        Templates::ApiResponseTemplateError value = new ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::ApiResponseTemplateError>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::ApiResponseTemplateError value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::ApiResponseTemplateError>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}