using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateBodyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateBody
        {
            Mms = new MmsTemplate(
                "P"
            ),MultiChannel = new TemplatesTemplateBodyContent()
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
            },Rcs = new RcsTemplatesTemplateBodyContent()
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
            },Sms = new SmsTemplatesTemplateBodyContent()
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
            },Whatsapp = new WhatsappTemplatesTemplateBodyContent()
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

        Mms expectedMms = new MmsTemplate("P");
        MultiChannel expectedMultiChannel = new TemplatesTemplateBodyContent()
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
        };
        Rcs expectedRcs = new RcsTemplatesTemplateBodyContent()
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
        };
        Sms expectedSms = new SmsTemplatesTemplateBodyContent()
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
        };
        Whatsapp expectedWhatsapp = new WhatsappTemplatesTemplateBodyContent()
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
        };

        Assert.Equal(expectedMms, model.Mms);
        Assert.Equal(expectedMultiChannel, model.MultiChannel);
        Assert.Equal(expectedRcs, model.Rcs);
        Assert.Equal(expectedSms, model.Sms);
        Assert.Equal(expectedWhatsapp, model.Whatsapp);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateBody
        {
            Mms = new MmsTemplate(
                "P"
            ),MultiChannel = new TemplatesTemplateBodyContent()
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
            },Rcs = new RcsTemplatesTemplateBodyContent()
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
            },Sms = new SmsTemplatesTemplateBodyContent()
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
            },Whatsapp = new WhatsappTemplatesTemplateBodyContent()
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateBody>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateBody
        {
            Mms = new MmsTemplate(
                "P"
            ),MultiChannel = new TemplatesTemplateBodyContent()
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
            },Rcs = new RcsTemplatesTemplateBodyContent()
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
            },Sms = new SmsTemplatesTemplateBodyContent()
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
            },Whatsapp = new WhatsappTemplatesTemplateBodyContent()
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateBody>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        Mms expectedMms = new MmsTemplate("P");
        MultiChannel expectedMultiChannel = new TemplatesTemplateBodyContent()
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
        };
        Rcs expectedRcs = new RcsTemplatesTemplateBodyContent()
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
        };
        Sms expectedSms = new SmsTemplatesTemplateBodyContent()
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
        };
        Whatsapp expectedWhatsapp = new WhatsappTemplatesTemplateBodyContent()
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
        };

        Assert.Equal(expectedMms, deserialized.Mms);
        Assert.Equal(expectedMultiChannel, deserialized.MultiChannel);
        Assert.Equal(expectedRcs, deserialized.Rcs);
        Assert.Equal(expectedSms, deserialized.Sms);
        Assert.Equal(expectedWhatsapp, deserialized.Whatsapp);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateBody
        {
            Mms = new MmsTemplate(
                "P"
            ),MultiChannel = new TemplatesTemplateBodyContent()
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
            },Rcs = new RcsTemplatesTemplateBodyContent()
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
            },Sms = new SmsTemplatesTemplateBodyContent()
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
            },Whatsapp = new WhatsappTemplatesTemplateBodyContent()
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

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateBody
        {

        };

        Assert.Null(model.Mms);
        Assert.False(model.RawData.ContainsKey("mms"));Assert.Null(model.MultiChannel);
        Assert.False(model.RawData.ContainsKey("multiChannel"));Assert.Null(model.Rcs);
        Assert.False(model.RawData.ContainsKey("rcs"));Assert.Null(model.Sms);
        Assert.False(model.RawData.ContainsKey("sms"));Assert.Null(model.Whatsapp);
        Assert.False(model.RawData.ContainsKey("whatsapp"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateBody
        {

        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplateBody
        {


            Mms = null,MultiChannel = null,Rcs = null,Sms = null,Whatsapp = null,
        };

        Assert.Null(model.Mms);
        Assert.True(model.RawData.ContainsKey("mms"));Assert.Null(model.MultiChannel);
        Assert.True(model.RawData.ContainsKey("multiChannel"));Assert.Null(model.Rcs);
        Assert.True(model.RawData.ContainsKey("rcs"));Assert.Null(model.Sms);
        Assert.True(model.RawData.ContainsKey("sms"));Assert.Null(model.Whatsapp);
        Assert.True(model.RawData.ContainsKey("whatsapp"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateBody
        {


            Mms = null,MultiChannel = null,Rcs = null,Sms = null,Whatsapp = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateBody
        {
            Mms = new MmsTemplate(
                "P"
            ),MultiChannel = new TemplatesTemplateBodyContent()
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
            },Rcs = new RcsTemplatesTemplateBodyContent()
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
            },Sms = new SmsTemplatesTemplateBodyContent()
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
            },Whatsapp = new WhatsappTemplatesTemplateBodyContent()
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

        TemplateBody copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MmsTest : TestBase
{
    [Fact]
    public void MmsTemplateValidationWorks()
    {
        Mms value = new MmsTemplate("P");
        value.Validate();
    }

    [Fact]
    public void MediaValidationWorks()
    {
        Mms value = new Media(

            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ]
        );
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Mms value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void MmsTemplateSerializationRoundtripWorks()
    {
        Mms value = new MmsTemplate("P");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Mms>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MediaSerializationRoundtripWorks()
    {
        Mms value = new Media(

            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Mms>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Mms value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Mms>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class MmsTemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MmsTemplate
        {
            Template = "P",
        };

        string expectedTemplate = "P";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MmsTemplate
        {
            Template = "P",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MmsTemplate>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MmsTemplate
        {
            Template = "P",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MmsTemplate>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "P";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MmsTemplate
        {
            Template = "P",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MmsTemplate
        {
            Template = "P",
        };

        MmsTemplate copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MediaTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Media
        {
            MediaValue =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
        };

        List<JsonElement> expectedMediaValue =
        [
            JsonSerializer.Deserialize<JsonElement>("{}")
        ];

        Assert.Equal(expectedMediaValue.Count, model.MediaValue.Count);
        for (int i = 0; i < expectedMediaValue.Count; i++)
        {
            Assert.True(JsonElement.DeepEquals(expectedMediaValue[i], model.MediaValue[i]));
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Media
        {
            MediaValue =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Media>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Media
        {
            MediaValue =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Media>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        List<JsonElement> expectedMediaValue =
        [
            JsonSerializer.Deserialize<JsonElement>("{}")
        ];

        Assert.Equal(expectedMediaValue.Count, deserialized.MediaValue.Count);
        for (int i = 0; i < expectedMediaValue.Count; i++)
        {
            Assert.True(JsonElement.DeepEquals(expectedMediaValue[i], deserialized.MediaValue[i]));
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Media
        {
            MediaValue =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Media
        {
            MediaValue =
            [
                JsonSerializer.Deserialize<JsonElement>("{}")
            ],
        };

        Media copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MultiChannelTest : TestBase
{
    [Fact]
    public void TemplatesTemplateBodyContentValidationWorks()
    {
        MultiChannel value = new TemplatesTemplateBodyContent()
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
        };
        value.Validate();
    }

    [Fact]
    public void MultiChannelTemplateValidationWorks()
    {
        MultiChannel value = new MultiChannelTemplate("x");
        value.Validate();
    }

    [Fact]
    public void TemplatesTemplateBodyContentSerializationRoundtripWorks()
    {
        MultiChannel value = new TemplatesTemplateBodyContent()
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
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MultiChannel>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MultiChannelTemplateSerializationRoundtripWorks()
    {
        MultiChannel value = new MultiChannelTemplate("x");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MultiChannel>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TemplatesTemplateBodyContentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new TemplateVariableUnionMember0()
            {
                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                Type = TemplateVariableUnionMember0Type.Variable,
                ID = 0,
                Name = "x",
            },
        ];

        Assert.Equal(expectedTemplate, model.Template);
        Assert.Equal(expectedType, model.Type);
        Assert.NotNull(model.Variables);
        Assert.Equal(expectedVariables.Count, model.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.Equal(expectedVariables[i], model.Variables[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplatesTemplateBodyContent>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplatesTemplateBodyContent>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new TemplateVariableUnionMember0()
            {
                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                Type = TemplateVariableUnionMember0Type.Variable,
                ID = 0,
                Name = "x",
            },
        ];

        Assert.Equal(expectedTemplate, deserialized.Template);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.NotNull(deserialized.Variables);
        Assert.Equal(expectedVariables.Count, deserialized.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.Equal(expectedVariables[i], deserialized.Variables[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplatesTemplateBodyContent
        {
            Type = "type",Variables =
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

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplatesTemplateBodyContent
        {
            Type = "type",Variables =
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

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TemplatesTemplateBodyContent
        {
            Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplatesTemplateBodyContent
        {
            Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplatesTemplateBodyContent
        {
            Template = "template",
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplatesTemplateBodyContent
        {
            Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplatesTemplateBodyContent
        {
            Template = "template",

            Type = null,Variables = null,
        };

        Assert.Null(model.Type);
        Assert.True(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.True(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplatesTemplateBodyContent
        {
            Template = "template",

            Type = null,Variables = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        TemplatesTemplateBodyContent copied = new(model);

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
            Template = "x",
        };

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new IntersectionMember1
        {
            Template = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new IntersectionMember1
        {
            Template = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new IntersectionMember1
        {
            Template = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new IntersectionMember1
        {
            Template = "x",
        };

        IntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MultiChannelTemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MultiChannelTemplate
        {
            Template = "x",
        };

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MultiChannelTemplate
        {
            Template = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MultiChannelTemplate>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MultiChannelTemplate
        {
            Template = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MultiChannelTemplate>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MultiChannelTemplate
        {
            Template = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MultiChannelTemplate
        {
            Template = "x",
        };

        MultiChannelTemplate copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RcsTest : TestBase
{
    [Fact]
    public void TemplatesTemplateBodyContentValidationWorks()
    {
        Rcs value = new RcsTemplatesTemplateBodyContent()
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
        };
        value.Validate();
    }

    [Fact]
    public void RcsTemplateValidationWorks()
    {
        Rcs value = new RcsTemplate("x");
        value.Validate();
    }

    [Fact]
    public void TemplatesTemplateBodyContentSerializationRoundtripWorks()
    {
        Rcs value = new RcsTemplatesTemplateBodyContent()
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
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Rcs>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RcsTemplateSerializationRoundtripWorks()
    {
        Rcs value = new RcsTemplate("x");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Rcs>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class RcsTemplatesTemplateBodyContentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new RcsTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new TemplateVariableUnionMember0()
            {
                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                Type = TemplateVariableUnionMember0Type.Variable,
                ID = 0,
                Name = "x",
            },
        ];

        Assert.Equal(expectedTemplate, model.Template);
        Assert.Equal(expectedType, model.Type);
        Assert.NotNull(model.Variables);
        Assert.Equal(expectedVariables.Count, model.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.Equal(expectedVariables[i], model.Variables[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new RcsTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RcsTemplatesTemplateBodyContent>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new RcsTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RcsTemplatesTemplateBodyContent>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new TemplateVariableUnionMember0()
            {
                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                Type = TemplateVariableUnionMember0Type.Variable,
                ID = 0,
                Name = "x",
            },
        ];

        Assert.Equal(expectedTemplate, deserialized.Template);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.NotNull(deserialized.Variables);
        Assert.Equal(expectedVariables.Count, deserialized.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.Equal(expectedVariables[i], deserialized.Variables[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new RcsTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new RcsTemplatesTemplateBodyContent
        {
            Type = "type",Variables =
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

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new RcsTemplatesTemplateBodyContent
        {
            Type = "type",Variables =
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

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new RcsTemplatesTemplateBodyContent
        {
            Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new RcsTemplatesTemplateBodyContent
        {
            Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new RcsTemplatesTemplateBodyContent
        {
            Template = "template",
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new RcsTemplatesTemplateBodyContent
        {
            Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new RcsTemplatesTemplateBodyContent
        {
            Template = "template",

            Type = null,Variables = null,
        };

        Assert.Null(model.Type);
        Assert.True(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.True(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new RcsTemplatesTemplateBodyContent
        {
            Template = "template",

            Type = null,Variables = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new RcsTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        RcsTemplatesTemplateBodyContent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RcsTemplatesTemplateBodyContentIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new RcsTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new RcsTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RcsTemplatesTemplateBodyContentIntersectionMember1>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new RcsTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RcsTemplatesTemplateBodyContentIntersectionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new RcsTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new RcsTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        RcsTemplatesTemplateBodyContentIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RcsTemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new RcsTemplate
        {
            Template = "x",
        };

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new RcsTemplate
        {
            Template = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RcsTemplate>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new RcsTemplate
        {
            Template = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RcsTemplate>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new RcsTemplate
        {
            Template = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new RcsTemplate
        {
            Template = "x",
        };

        RcsTemplate copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SmsTest : TestBase
{
    [Fact]
    public void TemplatesTemplateBodyContentValidationWorks()
    {
        Sms value = new SmsTemplatesTemplateBodyContent()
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
        };
        value.Validate();
    }

    [Fact]
    public void SmsTemplateValidationWorks()
    {
        Sms value = new SmsTemplate("x");
        value.Validate();
    }

    [Fact]
    public void TemplatesTemplateBodyContentSerializationRoundtripWorks()
    {
        Sms value = new SmsTemplatesTemplateBodyContent()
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
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Sms>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SmsTemplateSerializationRoundtripWorks()
    {
        Sms value = new SmsTemplate("x");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Sms>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SmsTemplatesTemplateBodyContentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SmsTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new TemplateVariableUnionMember0()
            {
                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                Type = TemplateVariableUnionMember0Type.Variable,
                ID = 0,
                Name = "x",
            },
        ];

        Assert.Equal(expectedTemplate, model.Template);
        Assert.Equal(expectedType, model.Type);
        Assert.NotNull(model.Variables);
        Assert.Equal(expectedVariables.Count, model.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.Equal(expectedVariables[i], model.Variables[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SmsTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SmsTemplatesTemplateBodyContent>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SmsTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SmsTemplatesTemplateBodyContent>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new TemplateVariableUnionMember0()
            {
                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                Type = TemplateVariableUnionMember0Type.Variable,
                ID = 0,
                Name = "x",
            },
        ];

        Assert.Equal(expectedTemplate, deserialized.Template);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.NotNull(deserialized.Variables);
        Assert.Equal(expectedVariables.Count, deserialized.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.Equal(expectedVariables[i], deserialized.Variables[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SmsTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SmsTemplatesTemplateBodyContent
        {
            Type = "type",Variables =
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

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new SmsTemplatesTemplateBodyContent
        {
            Type = "type",Variables =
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

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new SmsTemplatesTemplateBodyContent
        {
            Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SmsTemplatesTemplateBodyContent
        {
            Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SmsTemplatesTemplateBodyContent
        {
            Template = "template",
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SmsTemplatesTemplateBodyContent
        {
            Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SmsTemplatesTemplateBodyContent
        {
            Template = "template",

            Type = null,Variables = null,
        };

        Assert.Null(model.Type);
        Assert.True(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.True(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SmsTemplatesTemplateBodyContent
        {
            Template = "template",

            Type = null,Variables = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SmsTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        SmsTemplatesTemplateBodyContent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SmsTemplatesTemplateBodyContentIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SmsTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SmsTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SmsTemplatesTemplateBodyContentIntersectionMember1>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SmsTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SmsTemplatesTemplateBodyContentIntersectionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SmsTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SmsTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        SmsTemplatesTemplateBodyContentIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SmsTemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SmsTemplate
        {
            Template = "x",
        };

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SmsTemplate
        {
            Template = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SmsTemplate>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SmsTemplate
        {
            Template = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SmsTemplate>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SmsTemplate
        {
            Template = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SmsTemplate
        {
            Template = "x",
        };

        SmsTemplate copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class WhatsappTest : TestBase
{
    [Fact]
    public void TemplatesTemplateBodyContentValidationWorks()
    {
        Whatsapp value = new WhatsappTemplatesTemplateBodyContent()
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
        };
        value.Validate();
    }

    [Fact]
    public void WhatsappTemplateValidationWorks()
    {
        Whatsapp value = new WhatsappTemplate("x");
        value.Validate();
    }

    [Fact]
    public void TemplatesTemplateBodyContentSerializationRoundtripWorks()
    {
        Whatsapp value = new WhatsappTemplatesTemplateBodyContent()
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
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Whatsapp>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WhatsappTemplateSerializationRoundtripWorks()
    {
        Whatsapp value = new WhatsappTemplate("x");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Whatsapp>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class WhatsappTemplatesTemplateBodyContentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new TemplateVariableUnionMember0()
            {
                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                Type = TemplateVariableUnionMember0Type.Variable,
                ID = 0,
                Name = "x",
            },
        ];

        Assert.Equal(expectedTemplate, model.Template);
        Assert.Equal(expectedType, model.Type);
        Assert.NotNull(model.Variables);
        Assert.Equal(expectedVariables.Count, model.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.Equal(expectedVariables[i], model.Variables[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WhatsappTemplatesTemplateBodyContent>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WhatsappTemplatesTemplateBodyContent>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "template";
        string expectedType = "type";
        List<TemplateVariable> expectedVariables =
        [
            new TemplateVariableUnionMember0()
            {
                Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                Type = TemplateVariableUnionMember0Type.Variable,
                ID = 0,
                Name = "x",
            },
        ];

        Assert.Equal(expectedTemplate, deserialized.Template);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.NotNull(deserialized.Variables);
        Assert.Equal(expectedVariables.Count, deserialized.Variables.Count);
        for (int i = 0; i < expectedVariables.Count; i++)
        {
            Assert.Equal(expectedVariables[i], deserialized.Variables[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContent
        {
            Type = "type",Variables =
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

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContent
        {
            Type = "type",Variables =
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

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContent
        {
            Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContent
        {
            Type = "type",Variables =
            [
                new TemplateVariableUnionMember0()
                {
                    Props = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Type = TemplateVariableUnionMember0Type.Variable,
                    ID = 0,
                    Name = "x",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Template = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContent
        {
            Template = "template",
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.False(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContent
        {
            Template = "template",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContent
        {
            Template = "template",

            Type = null,Variables = null,
        };

        Assert.Null(model.Type);
        Assert.True(model.RawData.ContainsKey("type"));Assert.Null(model.Variables);
        Assert.True(model.RawData.ContainsKey("variables"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContent
        {
            Template = "template",

            Type = null,Variables = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContent
        {
            Template = "template",Type = "type",Variables =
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

        WhatsappTemplatesTemplateBodyContent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class WhatsappTemplatesTemplateBodyContentIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WhatsappTemplatesTemplateBodyContentIntersectionMember1>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WhatsappTemplatesTemplateBodyContentIntersectionMember1>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new WhatsappTemplatesTemplateBodyContentIntersectionMember1
        {
            Template = "x",
        };

        WhatsappTemplatesTemplateBodyContentIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class WhatsappTemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new WhatsappTemplate
        {
            Template = "x",
        };

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, model.Template);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new WhatsappTemplate
        {
            Template = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WhatsappTemplate>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new WhatsappTemplate
        {
            Template = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WhatsappTemplate>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTemplate = "x";

        Assert.Equal(expectedTemplate, deserialized.Template);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new WhatsappTemplate
        {
            Template = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new WhatsappTemplate
        {
            Template = "x",
        };

        WhatsappTemplate copied = new(model);

        Assert.Equal(model, copied);
    }
}