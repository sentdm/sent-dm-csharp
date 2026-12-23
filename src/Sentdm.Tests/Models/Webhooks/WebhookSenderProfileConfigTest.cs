using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Webhooks;

public class WebhookSenderProfileConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new WebhookSenderProfileConfig
        {
            EventFilters = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },EventTypes =
            [
                WebhookSenderProfileConfigEventType.Agent
            ],
        };

        Dictionary<string, List<string>> expectedEventFilters = new()
        {
            { "foo",
            [
                "string"
            ] },
        };
        List<ApiEnum<string, WebhookSenderProfileConfigEventType>> expectedEventTypes =
        [
            WebhookSenderProfileConfigEventType.Agent
        ];

        Assert.NotNull(model.EventFilters);
        Assert.Equal(expectedEventFilters.Count, model.EventFilters.Count);
        foreach (var item in expectedEventFilters)
        {
            Assert.True(model.EventFilters.TryGetValue(item.Key, out var value));

            Assert.Equal(value.Count, model.EventFilters[item.Key].Count);
            for (int i = 0; i < value.Count; i++)
            {
                Assert.Equal(value[i], model.EventFilters[item.Key][i]);
            }
        }
        Assert.NotNull(model.EventTypes);
        Assert.Equal(expectedEventTypes.Count, model.EventTypes.Count);
        for (int i = 0; i < expectedEventTypes.Count; i++)
        {
            Assert.Equal(expectedEventTypes[i], model.EventTypes[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new WebhookSenderProfileConfig
        {
            EventFilters = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },EventTypes =
            [
                WebhookSenderProfileConfigEventType.Agent
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebhookSenderProfileConfig>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new WebhookSenderProfileConfig
        {
            EventFilters = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },EventTypes =
            [
                WebhookSenderProfileConfigEventType.Agent
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebhookSenderProfileConfig>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        Dictionary<string, List<string>> expectedEventFilters = new()
        {
            { "foo",
            [
                "string"
            ] },
        };
        List<ApiEnum<string, WebhookSenderProfileConfigEventType>> expectedEventTypes =
        [
            WebhookSenderProfileConfigEventType.Agent
        ];

        Assert.NotNull(deserialized.EventFilters);
        Assert.Equal(expectedEventFilters.Count, deserialized.EventFilters.Count);
        foreach (var item in expectedEventFilters)
        {
            Assert.True(deserialized.EventFilters.TryGetValue(item.Key, out var value));

            Assert.Equal(value.Count, deserialized.EventFilters[item.Key].Count);
            for (int i = 0; i < value.Count; i++)
            {
                Assert.Equal(value[i], deserialized.EventFilters[item.Key][i]);
            }
        }
        Assert.NotNull(deserialized.EventTypes);
        Assert.Equal(expectedEventTypes.Count, deserialized.EventTypes.Count);
        for (int i = 0; i < expectedEventTypes.Count; i++)
        {
            Assert.Equal(expectedEventTypes[i], deserialized.EventTypes[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new WebhookSenderProfileConfig
        {
            EventFilters = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },EventTypes =
            [
                WebhookSenderProfileConfigEventType.Agent
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new WebhookSenderProfileConfig
        {
            EventFilters = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
        };

        Assert.Null(model.EventTypes);
        Assert.False(model.RawData.ContainsKey("event_types"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new WebhookSenderProfileConfig
        {
            EventFilters = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new WebhookSenderProfileConfig
        {
            EventFilters = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },

            // Null should be interpreted as omitted for these properties
            EventTypes = null,
        };

        Assert.Null(model.EventTypes);
        Assert.False(model.RawData.ContainsKey("event_types"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new WebhookSenderProfileConfig
        {
            EventFilters = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },

            // Null should be interpreted as omitted for these properties
            EventTypes = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new WebhookSenderProfileConfig
        {
            EventTypes =
            [
                WebhookSenderProfileConfigEventType.Agent
            ],
        };

        Assert.Null(model.EventFilters);
        Assert.False(model.RawData.ContainsKey("event_filters"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new WebhookSenderProfileConfig
        {
            EventTypes =
            [
                WebhookSenderProfileConfigEventType.Agent
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new WebhookSenderProfileConfig
        {
            EventTypes =
            [
                WebhookSenderProfileConfigEventType.Agent
            ],

            EventFilters = null,
        };

        Assert.Null(model.EventFilters);
        Assert.True(model.RawData.ContainsKey("event_filters"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new WebhookSenderProfileConfig
        {
            EventTypes =
            [
                WebhookSenderProfileConfigEventType.Agent
            ],

            EventFilters = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new WebhookSenderProfileConfig
        {
            EventFilters = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },EventTypes =
            [
                WebhookSenderProfileConfigEventType.Agent
            ],
        };

        WebhookSenderProfileConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class WebhookSenderProfileConfigEventTypeTest : TestBase
{
    [Theory][InlineData(WebhookSenderProfileConfigEventType.Agent)][InlineData(WebhookSenderProfileConfigEventType.Call)][InlineData(WebhookSenderProfileConfigEventType.Channel)][InlineData(WebhookSenderProfileConfigEventType.Contact)][InlineData(WebhookSenderProfileConfigEventType.Link)][InlineData(WebhookSenderProfileConfigEventType.Message)][InlineData(WebhookSenderProfileConfigEventType.Templates)]
    public void Validation_Works(WebhookSenderProfileConfigEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, WebhookSenderProfileConfigEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, WebhookSenderProfileConfigEventType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(WebhookSenderProfileConfigEventType.Agent)][InlineData(WebhookSenderProfileConfigEventType.Call)][InlineData(WebhookSenderProfileConfigEventType.Channel)][InlineData(WebhookSenderProfileConfigEventType.Contact)][InlineData(WebhookSenderProfileConfigEventType.Link)][InlineData(WebhookSenderProfileConfigEventType.Message)][InlineData(WebhookSenderProfileConfigEventType.Templates)]
    public void SerializationRoundtrip_Works(
        WebhookSenderProfileConfigEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, WebhookSenderProfileConfigEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, WebhookSenderProfileConfigEventType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, WebhookSenderProfileConfigEventType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, WebhookSenderProfileConfigEventType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}