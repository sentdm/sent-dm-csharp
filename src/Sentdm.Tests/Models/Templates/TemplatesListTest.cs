using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Templates = Sentdm.Models.Templates;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Templates;

public class TemplatesListTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Templates::TemplatesList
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
            },Templates =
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

        PaginationMeta expectedPagination = new()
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
        };
        List<Templates::Template> expectedTemplates =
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
            },
        ];

        Assert.Equal(expectedPagination, model.Pagination);
        Assert.NotNull(model.Templates);
        Assert.Equal(expectedTemplates.Count, model.Templates.Count);
        for (int i = 0; i < expectedTemplates.Count; i++)
        {
            Assert.Equal(expectedTemplates[i], model.Templates[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Templates::TemplatesList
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
            },Templates =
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::TemplatesList>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Templates::TemplatesList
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
            },Templates =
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Templates::TemplatesList>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        PaginationMeta expectedPagination = new()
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
        };
        List<Templates::Template> expectedTemplates =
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
            },
        ];

        Assert.Equal(expectedPagination, deserialized.Pagination);
        Assert.NotNull(deserialized.Templates);
        Assert.Equal(expectedTemplates.Count, deserialized.Templates.Count);
        for (int i = 0; i < expectedTemplates.Count; i++)
        {
            Assert.Equal(expectedTemplates[i], deserialized.Templates[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Templates::TemplatesList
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
            },Templates =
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

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Templates::TemplatesList
        {

        };

        Assert.Null(model.Pagination);
        Assert.False(model.RawData.ContainsKey("pagination"));Assert.Null(model.Templates);
        Assert.False(model.RawData.ContainsKey("templates"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Templates::TemplatesList
        {

        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Templates::TemplatesList
        {


            // Null should be interpreted as omitted for these properties
            Pagination = null,Templates = null,
        };

        Assert.Null(model.Pagination);
        Assert.False(model.RawData.ContainsKey("pagination"));Assert.Null(model.Templates);
        Assert.False(model.RawData.ContainsKey("templates"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Templates::TemplatesList
        {


            // Null should be interpreted as omitted for these properties
            Pagination = null,Templates = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Templates::TemplatesList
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
            },Templates =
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

        Templates::TemplatesList copied = new(model);

        Assert.Equal(model, copied);
    }
}