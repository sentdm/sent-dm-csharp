using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Templates = Sentdm.Models.Templates;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Templates;

public class ApiResponseOfTemplatesListTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::ApiResponseOfTemplatesList
        {
            Data = new Templates::TemplatesList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Templates =
                [
                    new()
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Rcs = new Templates::RcsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Sms = new Templates::SmsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                            },
                            AuthenticationConfig = new Templates::AuthenticationConfig(

                            )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                                Location = new Templates::TemplateHeaderLocation(

                                )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                    },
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

        Templates::Data expectedData = new Templates::TemplatesList()
        {
            Pagination = new()
            {
                Cursors = new PaginationCursors()
                {
                    After = "after",
                    Before = "before",
                },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
            Templates =
            [
                new()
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
                                    {
                                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                        ID = 0,
                                        Name = "x",
                                    },
                                ],
                            },
                            Rcs = new Templates::RcsTemplatesTemplateBodyContent(

                            )
                            {
                                Template = "x",
                                Type = "type",
                                Variables =
                                [
                                    new Templates::TemplateVariableUnionMember0(

                                    )
                                    {
                                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                        ID = 0,
                                        Name = "x",
                                    },
                                ],
                            },
                            Sms = new Templates::SmsTemplatesTemplateBodyContent(

                            )
                            {
                                Template = "x",
                                Type = "type",
                                Variables =
                                [
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
                                    {
                                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                        ID = 0,
                                        Name = "x",
                                    },
                                ],
                            },
                        },
                        AuthenticationConfig = new Templates::AuthenticationConfig(

                        )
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
                },
            ],
        };
        Templates::Error expectedError = new ErrorDetail()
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
        var model = new Templates::ApiResponseOfTemplatesList
        {
            Data = new Templates::TemplatesList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Templates =
                [
                    new()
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Rcs = new Templates::RcsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Sms = new Templates::SmsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                            },
                            AuthenticationConfig = new Templates::AuthenticationConfig(

                            )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                                Location = new Templates::TemplateHeaderLocation(

                                )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                    },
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
        var deserialized = JsonSerializer.Deserialize<Templates::ApiResponseOfTemplatesList>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::ApiResponseOfTemplatesList
        {
            Data = new Templates::TemplatesList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Templates =
                [
                    new()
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Rcs = new Templates::RcsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Sms = new Templates::SmsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                            },
                            AuthenticationConfig = new Templates::AuthenticationConfig(

                            )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                                Location = new Templates::TemplateHeaderLocation(

                                )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                    },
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
        var deserialized = JsonSerializer.Deserialize<Templates::ApiResponseOfTemplatesList>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        Templates::Data expectedData = new Templates::TemplatesList()
        {
            Pagination = new()
            {
                Cursors = new PaginationCursors()
                {
                    After = "after",
                    Before = "before",
                },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
            Templates =
            [
                new()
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
                                    {
                                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                        ID = 0,
                                        Name = "x",
                                    },
                                ],
                            },
                            Rcs = new Templates::RcsTemplatesTemplateBodyContent(

                            )
                            {
                                Template = "x",
                                Type = "type",
                                Variables =
                                [
                                    new Templates::TemplateVariableUnionMember0(

                                    )
                                    {
                                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                        ID = 0,
                                        Name = "x",
                                    },
                                ],
                            },
                            Sms = new Templates::SmsTemplatesTemplateBodyContent(

                            )
                            {
                                Template = "x",
                                Type = "type",
                                Variables =
                                [
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
                                    {
                                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                        ID = 0,
                                        Name = "x",
                                    },
                                ],
                            },
                        },
                        AuthenticationConfig = new Templates::AuthenticationConfig(

                        )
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
                },
            ],
        };
        Templates::Error expectedError = new ErrorDetail()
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
        var model = new Templates::ApiResponseOfTemplatesList
        {
            Data = new Templates::TemplatesList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Templates =
                [
                    new()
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Rcs = new Templates::RcsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Sms = new Templates::SmsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                            },
                            AuthenticationConfig = new Templates::AuthenticationConfig(

                            )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                                Location = new Templates::TemplateHeaderLocation(

                                )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                    },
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
        var model = new Templates::ApiResponseOfTemplatesList
        {
            Data = new Templates::TemplatesList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Templates =
                [
                    new()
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Rcs = new Templates::RcsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Sms = new Templates::SmsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                            },
                            AuthenticationConfig = new Templates::AuthenticationConfig(

                            )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                                Location = new Templates::TemplateHeaderLocation(

                                )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                    },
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
        var model = new Templates::ApiResponseOfTemplatesList
        {
            Data = new Templates::TemplatesList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Templates =
                [
                    new()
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Rcs = new Templates::RcsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Sms = new Templates::SmsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                            },
                            AuthenticationConfig = new Templates::AuthenticationConfig(

                            )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                                Location = new Templates::TemplateHeaderLocation(

                                )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                    },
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
        var model = new Templates::ApiResponseOfTemplatesList
        {
            Data = new Templates::TemplatesList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Templates =
                [
                    new()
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Rcs = new Templates::RcsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Sms = new Templates::SmsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                            },
                            AuthenticationConfig = new Templates::AuthenticationConfig(

                            )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                                Location = new Templates::TemplateHeaderLocation(

                                )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                    },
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
        var model = new Templates::ApiResponseOfTemplatesList
        {
            Data = new Templates::TemplatesList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Templates =
                [
                    new()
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Rcs = new Templates::RcsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Sms = new Templates::SmsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                            },
                            AuthenticationConfig = new Templates::AuthenticationConfig(

                            )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                                Location = new Templates::TemplateHeaderLocation(

                                )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                    },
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
        var model = new Templates::ApiResponseOfTemplatesList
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
        var model = new Templates::ApiResponseOfTemplatesList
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
        var model = new Templates::ApiResponseOfTemplatesList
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
        var model = new Templates::ApiResponseOfTemplatesList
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
        var model = new Templates::ApiResponseOfTemplatesList
        {
            Data = new Templates::TemplatesList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Templates =
                [
                    new()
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Rcs = new Templates::RcsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                                Sms = new Templates::SmsTemplatesTemplateBodyContent(

                                )
                                {
                                    Template = "x",
                                    Type = "type",
                                    Variables =
                                    [
                                        new Templates::TemplateVariableUnionMember0(

                                        )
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
                                        new Templates::TemplateVariableUnionMember0(

                                        )
                                        {
                                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                            Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                            ID = 0,
                                            Name = "x",
                                        },
                                    ],
                                },
                            },
                            AuthenticationConfig = new Templates::AuthenticationConfig(

                            )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                                Location = new Templates::TemplateHeaderLocation(

                                )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                    },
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

        Templates::ApiResponseOfTemplatesList copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DataTest : TestBase
{
    [Fact]
    public void TemplatesListValidationWorks()
    {
        Templates::Data value = new Templates::TemplatesList()
        {
            Pagination = new()
            {
                Cursors = new PaginationCursors()
                {
                    After = "after",
                    Before = "before",
                },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
            Templates =
            [
                new()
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
                                    {
                                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                        ID = 0,
                                        Name = "x",
                                    },
                                ],
                            },
                            Rcs = new Templates::RcsTemplatesTemplateBodyContent(

                            )
                            {
                                Template = "x",
                                Type = "type",
                                Variables =
                                [
                                    new Templates::TemplateVariableUnionMember0(

                                    )
                                    {
                                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                        ID = 0,
                                        Name = "x",
                                    },
                                ],
                            },
                            Sms = new Templates::SmsTemplatesTemplateBodyContent(

                            )
                            {
                                Template = "x",
                                Type = "type",
                                Variables =
                                [
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
                                    {
                                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                        ID = 0,
                                        Name = "x",
                                    },
                                ],
                            },
                        },
                        AuthenticationConfig = new Templates::AuthenticationConfig(

                        )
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
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Templates::Data value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void TemplatesListSerializationRoundtripWorks()
    {
        Templates::Data value = new Templates::TemplatesList()
        {
            Pagination = new()
            {
                Cursors = new PaginationCursors()
                {
                    After = "after",
                    Before = "before",
                },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
            Templates =
            [
                new()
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
                                    {
                                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                        ID = 0,
                                        Name = "x",
                                    },
                                ],
                            },
                            Rcs = new Templates::RcsTemplatesTemplateBodyContent(

                            )
                            {
                                Template = "x",
                                Type = "type",
                                Variables =
                                [
                                    new Templates::TemplateVariableUnionMember0(

                                    )
                                    {
                                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                        ID = 0,
                                        Name = "x",
                                    },
                                ],
                            },
                            Sms = new Templates::SmsTemplatesTemplateBodyContent(

                            )
                            {
                                Template = "x",
                                Type = "type",
                                Variables =
                                [
                                    new Templates::TemplateVariableUnionMember0(

                                    )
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
                                    new Templates::TemplateVariableUnionMember0(

                                    )
                                    {
                                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                                        Type = Templates::TemplateVariableUnionMember0Type.Variable,
                                        ID = 0,
                                        Name = "x",
                                    },
                                ],
                            },
                        },
                        AuthenticationConfig = new Templates::AuthenticationConfig(

                        )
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
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::Data value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ErrorTest : TestBase
{
    [Fact]
    public void DetailValidationWorks()
    {
        Templates::Error value = new ErrorDetail()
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
        Templates::Error value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void DetailSerializationRoundtripWorks()
    {
        Templates::Error value = new ErrorDetail()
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
        var deserialized = JsonSerializer.Deserialize<Templates::Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Templates::Error value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}