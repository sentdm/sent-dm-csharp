using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateTemplateDefinitionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateTemplateDefinition
        {
            Body = new()
            {
                Mms = new MmsTemplate("P"),
                MultiChannel = new TemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Rcs = new RcsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Sms = new SmsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Whatsapp = new WhatsappTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },AuthenticationConfig = new AuthenticationConfig()
            {
                AddSecurityRecommendation = true,
                CodeExpirationMinutes = 0,
            },Buttons =
            [
                new UnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = Type.QuickReply,
                    ID = 0,
                },
            ],DefinitionVersion = "definitionVersion",Footer = new TemplateFooter(

            )
            {
                Template = "P",
                Type = "type",
                Variables =
                [
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },Header = new TemplateHeader()
            {
                ExampleUrl = "https://example.com",
                Location = new TemplateHeaderLocation()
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
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
        };

        TemplateBody expectedBody = new()
        {
            Mms = new MmsTemplate("P"),
            MultiChannel = new TemplatesTemplateBodyContent()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
            Rcs = new RcsTemplatesTemplateBodyContent()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
            Sms = new SmsTemplatesTemplateBodyContent()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
            Whatsapp = new WhatsappTemplatesTemplateBodyContent()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
        };
        TemplateTemplateDefinitionAuthenticationConfig expectedAuthenticationConfig = new AuthenticationConfig(

        )
        {
            AddSecurityRecommendation = true,
            CodeExpirationMinutes = 0,
        };
        List<TemplateButton> expectedButtons =
        [
            new UnionMember0()
            {
                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                Type = Type.QuickReply,
                ID = 0,
            },
        ];
        string expectedDefinitionVersion = "definitionVersion";
        Footer expectedFooter = new TemplateFooter()
        {
            Template = "P",
            Type = "type",
            Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };
        Header expectedHeader = new TemplateHeader()
        {
            ExampleUrl = "https://example.com",
            Location = new TemplateHeaderLocation()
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
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };

        Assert.Equal(expectedBody, model.Body);
        Assert.Equal(expectedAuthenticationConfig, model.AuthenticationConfig);
        Assert.NotNull(model.Buttons);
        Assert.Equal(expectedButtons.Count, model.Buttons.Count);
        for (int i = 0; i < expectedButtons.Count; i++)
        {
            Assert.Equal(expectedButtons[i], model.Buttons[i]);
        }
        Assert.Equal(expectedDefinitionVersion, model.DefinitionVersion);
        Assert.Equal(expectedFooter, model.Footer);
        Assert.Equal(expectedHeader, model.Header);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateTemplateDefinition
        {
            Body = new()
            {
                Mms = new MmsTemplate("P"),
                MultiChannel = new TemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Rcs = new RcsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Sms = new SmsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Whatsapp = new WhatsappTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },AuthenticationConfig = new AuthenticationConfig()
            {
                AddSecurityRecommendation = true,
                CodeExpirationMinutes = 0,
            },Buttons =
            [
                new UnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = Type.QuickReply,
                    ID = 0,
                },
            ],DefinitionVersion = "definitionVersion",Footer = new TemplateFooter(

            )
            {
                Template = "P",
                Type = "type",
                Variables =
                [
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },Header = new TemplateHeader()
            {
                ExampleUrl = "https://example.com",
                Location = new TemplateHeaderLocation()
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
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateTemplateDefinition>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateTemplateDefinition
        {
            Body = new()
            {
                Mms = new MmsTemplate("P"),
                MultiChannel = new TemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Rcs = new RcsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Sms = new SmsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Whatsapp = new WhatsappTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },AuthenticationConfig = new AuthenticationConfig()
            {
                AddSecurityRecommendation = true,
                CodeExpirationMinutes = 0,
            },Buttons =
            [
                new UnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = Type.QuickReply,
                    ID = 0,
                },
            ],DefinitionVersion = "definitionVersion",Footer = new TemplateFooter(

            )
            {
                Template = "P",
                Type = "type",
                Variables =
                [
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },Header = new TemplateHeader()
            {
                ExampleUrl = "https://example.com",
                Location = new TemplateHeaderLocation()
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
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateTemplateDefinition>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        TemplateBody expectedBody = new()
        {
            Mms = new MmsTemplate("P"),
            MultiChannel = new TemplatesTemplateBodyContent()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
            Rcs = new RcsTemplatesTemplateBodyContent()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
            Sms = new SmsTemplatesTemplateBodyContent()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
            Whatsapp = new WhatsappTemplatesTemplateBodyContent()
            {
                Template = "x",
                Type = "type",
                Variables =
                [
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
        };
        TemplateTemplateDefinitionAuthenticationConfig expectedAuthenticationConfig = new AuthenticationConfig(

        )
        {
            AddSecurityRecommendation = true,
            CodeExpirationMinutes = 0,
        };
        List<TemplateButton> expectedButtons =
        [
            new UnionMember0()
            {
                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                Type = Type.QuickReply,
                ID = 0,
            },
        ];
        string expectedDefinitionVersion = "definitionVersion";
        Footer expectedFooter = new TemplateFooter()
        {
            Template = "P",
            Type = "type",
            Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };
        Header expectedHeader = new TemplateHeader()
        {
            ExampleUrl = "https://example.com",
            Location = new TemplateHeaderLocation()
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
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };

        Assert.Equal(expectedBody, deserialized.Body);
        Assert.Equal(expectedAuthenticationConfig, deserialized.AuthenticationConfig);
        Assert.NotNull(deserialized.Buttons);
        Assert.Equal(expectedButtons.Count, deserialized.Buttons.Count);
        for (int i = 0; i < expectedButtons.Count; i++)
        {
            Assert.Equal(expectedButtons[i], deserialized.Buttons[i]);
        }
        Assert.Equal(expectedDefinitionVersion, deserialized.DefinitionVersion);
        Assert.Equal(expectedFooter, deserialized.Footer);
        Assert.Equal(expectedHeader, deserialized.Header);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateTemplateDefinition
        {
            Body = new()
            {
                Mms = new MmsTemplate("P"),
                MultiChannel = new TemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Rcs = new RcsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Sms = new SmsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Whatsapp = new WhatsappTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },AuthenticationConfig = new AuthenticationConfig()
            {
                AddSecurityRecommendation = true,
                CodeExpirationMinutes = 0,
            },Buttons =
            [
                new UnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = Type.QuickReply,
                    ID = 0,
                },
            ],DefinitionVersion = "definitionVersion",Footer = new TemplateFooter(

            )
            {
                Template = "P",
                Type = "type",
                Variables =
                [
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },Header = new TemplateHeader()
            {
                ExampleUrl = "https://example.com",
                Location = new TemplateHeaderLocation()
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
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateTemplateDefinition
        {
            Body = new()
            {
                Mms = new MmsTemplate("P"),
                MultiChannel = new TemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Rcs = new RcsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Sms = new SmsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Whatsapp = new WhatsappTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },
        };

        Assert.Null(model.AuthenticationConfig);
        Assert.False(model.RawData.ContainsKey("authenticationConfig"));Assert.Null(model.Buttons);
        Assert.False(model.RawData.ContainsKey("buttons"));Assert.Null(model.DefinitionVersion);
        Assert.False(model.RawData.ContainsKey("definitionVersion"));Assert.Null(model.Footer);
        Assert.False(model.RawData.ContainsKey("footer"));Assert.Null(model.Header);
        Assert.False(model.RawData.ContainsKey("header"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateTemplateDefinition
        {
            Body = new()
            {
                Mms = new MmsTemplate("P"),
                MultiChannel = new TemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Rcs = new RcsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Sms = new SmsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Whatsapp = new WhatsappTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplateTemplateDefinition
        {
            Body = new()
            {
                Mms = new MmsTemplate("P"),
                MultiChannel = new TemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Rcs = new RcsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Sms = new SmsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Whatsapp = new WhatsappTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },

            AuthenticationConfig = null,Buttons = null,DefinitionVersion = null,Footer = null,Header = null,
        };

        Assert.Null(model.AuthenticationConfig);
        Assert.True(model.RawData.ContainsKey("authenticationConfig"));Assert.Null(model.Buttons);
        Assert.True(model.RawData.ContainsKey("buttons"));Assert.Null(model.DefinitionVersion);
        Assert.True(model.RawData.ContainsKey("definitionVersion"));Assert.Null(model.Footer);
        Assert.True(model.RawData.ContainsKey("footer"));Assert.Null(model.Header);
        Assert.True(model.RawData.ContainsKey("header"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateTemplateDefinition
        {
            Body = new()
            {
                Mms = new MmsTemplate("P"),
                MultiChannel = new TemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Rcs = new RcsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Sms = new SmsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Whatsapp = new WhatsappTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },

            AuthenticationConfig = null,Buttons = null,DefinitionVersion = null,Footer = null,Header = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateTemplateDefinition
        {
            Body = new()
            {
                Mms = new MmsTemplate("P"),
                MultiChannel = new TemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Rcs = new RcsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Sms = new SmsTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
                Whatsapp = new WhatsappTemplatesTemplateBodyContent()
                {
                    Template = "x",
                    Type = "type",
                    Variables =
                    [
                        new TemplateVariableUnionMember0()
                        {
                            Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                            Type = TemplateVariableUnionMember0Type.Variable,
                            ID = 0,
                            Name = "x",
                        },
                    ],
                },
            },AuthenticationConfig = new AuthenticationConfig()
            {
                AddSecurityRecommendation = true,
                CodeExpirationMinutes = 0,
            },Buttons =
            [
                new UnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = Type.QuickReply,
                    ID = 0,
                },
            ],DefinitionVersion = "definitionVersion",Footer = new TemplateFooter(

            )
            {
                Template = "P",
                Type = "type",
                Variables =
                [
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },Header = new TemplateHeader()
            {
                ExampleUrl = "https://example.com",
                Location = new TemplateHeaderLocation()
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
                    new TemplateVariableUnionMember0()
                    {
                        Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Type = TemplateVariableUnionMember0Type.Variable,
                        ID = 0,
                        Name = "x",
                    },
                ],
            },
        };

        TemplateTemplateDefinition copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateTemplateDefinitionAuthenticationConfigTest : TestBase
{
    [Fact]
    public void AuthenticationConfigValidationWorks()
    {
        TemplateTemplateDefinitionAuthenticationConfig value = new AuthenticationConfig(

        )
        {
            AddSecurityRecommendation = true,
            CodeExpirationMinutes = 0,
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        TemplateTemplateDefinitionAuthenticationConfig value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void AuthenticationConfigSerializationRoundtripWorks()
    {
        TemplateTemplateDefinitionAuthenticationConfig value = new AuthenticationConfig(

        )
        {
            AddSecurityRecommendation = true,
            CodeExpirationMinutes = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateTemplateDefinitionAuthenticationConfig>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        TemplateTemplateDefinitionAuthenticationConfig value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateTemplateDefinitionAuthenticationConfig>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class FooterTest : TestBase
{
    [Fact]
    public void TemplateValidationWorks()
    {
        Footer value = new TemplateFooter()
        {
            Template = "P",
            Type = "type",
            Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Footer value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void TemplateSerializationRoundtripWorks()
    {
        Footer value = new TemplateFooter()
        {
            Template = "P",
            Type = "type",
            Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Footer>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Footer value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Footer>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class HeaderTest : TestBase
{
    [Fact]
    public void TemplateValidationWorks()
    {
        Header value = new TemplateHeader()
        {
            ExampleUrl = "https://example.com",
            Location = new TemplateHeaderLocation()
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
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Header value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void TemplateSerializationRoundtripWorks()
    {
        Header value = new TemplateHeader()
        {
            ExampleUrl = "https://example.com",
            Location = new TemplateHeaderLocation()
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
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Header>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Header value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Header>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}