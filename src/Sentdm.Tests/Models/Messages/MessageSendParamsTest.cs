using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Messages;
using Templates = Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Messages;

public class MessageSendParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new MessageSendParams
        {
            Body = new()
            {
                Sandbox = true,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Text = null,
                To = ["+14155551234", "+14155555678"],
            },
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Body expectedBody = new()
        {
            Sandbox = true,
            Template = new Templates::UnionMember0()
            {
                ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                Name = "name",
                Parameters = new Dictionary<string, string>()
                {
                    { "name", "John Doe" },
                    { "order_id", "12345" },
                },
                Slug = "slug",
            },
            AgentID = null,
            Channel = ["sms", "whatsapp"],
            Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
            {
                {
                    "foo",
                    [
                        new()
                        {
                            Country = "country",
                            From = ["S?oC\"5\"7pRt9"],
                            Strategy = "strategy",
                        },
                    ]
                },
            },
            MediaUrls = ["string"],
            ScheduledAt = null,
            Subject = null,
            Text = null,
            To = ["+14155551234", "+14155555678"],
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
        var parameters = new MessageSendParams
        {
            Body = new()
            {
                Sandbox = true,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Text = null,
                To = ["+14155551234", "+14155555678"],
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
        var parameters = new MessageSendParams
        {
            Body = new()
            {
                Sandbox = true,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Text = null,
                To = ["+14155551234", "+14155555678"],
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
        MessageSendParams parameters = new()
        {
            Body = new()
            {
                Sandbox = true,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Text = null,
                To = ["+14155551234", "+14155555678"],
            },
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/messages"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        MessageSendParams parameters = new()
        {
            Body = new()
            {
                Sandbox = true,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Text = null,
                To = ["+14155551234", "+14155555678"],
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
        var parameters = new MessageSendParams
        {
            Body = new()
            {
                Sandbox = true,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Text = null,
                To = ["+14155551234", "+14155555678"],
            },
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        MessageSendParams copied = new(parameters);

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
            Sandbox = true,
            AgentID = null,
            Channel = ["sms", "whatsapp"],
            Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
            {
                {
                    "foo",
                    [
                        new()
                        {
                            Country = "country",
                            From = ["S?oC\"5\"7pRt9"],
                            Strategy = "strategy",
                        },
                    ]
                },
            },
            MediaUrls = ["string"],
            ScheduledAt = null,
            Subject = null,
            Template = new Templates::UnionMember0()
            {
                ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                Name = "name",
                Parameters = new Dictionary<string, string>()
                {
                    { "name", "John Doe" },
                    { "order_id", "12345" },
                },
                Slug = "slug",
            },
            Text = null,
            To = ["+14155551234", "+14155555678"],
        };

        bool expectedSandbox = true;
        List<string> expectedChannel = ["sms", "whatsapp"];
        Dictionary<string, List<MessageChannelOptions>> expectedChannels = new()
        {
            {
                "foo",
                [
                    new()
                    {
                        Country = "country",
                        From = ["S?oC\"5\"7pRt9"],
                        Strategy = "strategy",
                    },
                ]
            },
        };
        List<string> expectedMediaUrls = ["string"];
        Templates::TemplateRef expectedTemplate = new Templates::UnionMember0()
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
            Name = "name",
            Parameters = new Dictionary<string, string>()
            {
                { "name", "John Doe" },
                { "order_id", "12345" },
            },
            Slug = "slug",
        };
        List<string> expectedTo = ["+14155551234", "+14155555678"];

        Assert.Equal(expectedSandbox, model.Sandbox);
        Assert.Null(model.AgentID);
        Assert.NotNull(model.Channel);
        Assert.Equal(expectedChannel.Count, model.Channel.Count);
        for (int i = 0; i < expectedChannel.Count; i++)
        {
            Assert.Equal(expectedChannel[i], model.Channel[i]);
        }
        Assert.NotNull(model.Channels);
        Assert.Equal(expectedChannels.Count, model.Channels.Count);
        foreach (var item in expectedChannels)
        {
            Assert.True(model.Channels.TryGetValue(item.Key, out var value));

            Assert.Equal(value.Count, model.Channels[item.Key].Count);
            for (int i = 0; i < value.Count; i++)
            {
                Assert.Equal(value[i], model.Channels[item.Key][i]);
            }
        }
        Assert.NotNull(model.MediaUrls);
        Assert.Equal(expectedMediaUrls.Count, model.MediaUrls.Count);
        for (int i = 0; i < expectedMediaUrls.Count; i++)
        {
            Assert.Equal(expectedMediaUrls[i], model.MediaUrls[i]);
        }
        Assert.Null(model.ScheduledAt);
        Assert.Null(model.Subject);
        Assert.Equal(expectedTemplate, model.Template);
        Assert.Null(model.Text);
        Assert.NotNull(model.To);
        Assert.Equal(expectedTo.Count, model.To.Count);
        for (int i = 0; i < expectedTo.Count; i++)
        {
            Assert.Equal(expectedTo[i], model.To[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Body
        {
            Sandbox = true,
            AgentID = null,
            Channel = ["sms", "whatsapp"],
            Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
            {
                {
                    "foo",
                    [
                        new()
                        {
                            Country = "country",
                            From = ["S?oC\"5\"7pRt9"],
                            Strategy = "strategy",
                        },
                    ]
                },
            },
            MediaUrls = ["string"],
            ScheduledAt = null,
            Subject = null,
            Template = new Templates::UnionMember0()
            {
                ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                Name = "name",
                Parameters = new Dictionary<string, string>()
                {
                    { "name", "John Doe" },
                    { "order_id", "12345" },
                },
                Slug = "slug",
            },
            Text = null,
            To = ["+14155551234", "+14155555678"],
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
            Sandbox = true,
            AgentID = null,
            Channel = ["sms", "whatsapp"],
            Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
            {
                {
                    "foo",
                    [
                        new()
                        {
                            Country = "country",
                            From = ["S?oC\"5\"7pRt9"],
                            Strategy = "strategy",
                        },
                    ]
                },
            },
            MediaUrls = ["string"],
            ScheduledAt = null,
            Subject = null,
            Template = new Templates::UnionMember0()
            {
                ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                Name = "name",
                Parameters = new Dictionary<string, string>()
                {
                    { "name", "John Doe" },
                    { "order_id", "12345" },
                },
                Slug = "slug",
            },
            Text = null,
            To = ["+14155551234", "+14155555678"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Body>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        bool expectedSandbox = true;
        List<string> expectedChannel = ["sms", "whatsapp"];
        Dictionary<string, List<MessageChannelOptions>> expectedChannels = new()
        {
            {
                "foo",
                [
                    new()
                    {
                        Country = "country",
                        From = ["S?oC\"5\"7pRt9"],
                        Strategy = "strategy",
                    },
                ]
            },
        };
        List<string> expectedMediaUrls = ["string"];
        Templates::TemplateRef expectedTemplate = new Templates::UnionMember0()
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
            Name = "name",
            Parameters = new Dictionary<string, string>()
            {
                { "name", "John Doe" },
                { "order_id", "12345" },
            },
            Slug = "slug",
        };
        List<string> expectedTo = ["+14155551234", "+14155555678"];

        Assert.Equal(expectedSandbox, deserialized.Sandbox);
        Assert.Null(deserialized.AgentID);
        Assert.NotNull(deserialized.Channel);
        Assert.Equal(expectedChannel.Count, deserialized.Channel.Count);
        for (int i = 0; i < expectedChannel.Count; i++)
        {
            Assert.Equal(expectedChannel[i], deserialized.Channel[i]);
        }
        Assert.NotNull(deserialized.Channels);
        Assert.Equal(expectedChannels.Count, deserialized.Channels.Count);
        foreach (var item in expectedChannels)
        {
            Assert.True(deserialized.Channels.TryGetValue(item.Key, out var value));

            Assert.Equal(value.Count, deserialized.Channels[item.Key].Count);
            for (int i = 0; i < value.Count; i++)
            {
                Assert.Equal(value[i], deserialized.Channels[item.Key][i]);
            }
        }
        Assert.NotNull(deserialized.MediaUrls);
        Assert.Equal(expectedMediaUrls.Count, deserialized.MediaUrls.Count);
        for (int i = 0; i < expectedMediaUrls.Count; i++)
        {
            Assert.Equal(expectedMediaUrls[i], deserialized.MediaUrls[i]);
        }
        Assert.Null(deserialized.ScheduledAt);
        Assert.Null(deserialized.Subject);
        Assert.Equal(expectedTemplate, deserialized.Template);
        Assert.Null(deserialized.Text);
        Assert.NotNull(deserialized.To);
        Assert.Equal(expectedTo.Count, deserialized.To.Count);
        for (int i = 0; i < expectedTo.Count; i++)
        {
            Assert.Equal(expectedTo[i], deserialized.To[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Body
        {
            Sandbox = true,
            AgentID = null,
            Channel = ["sms", "whatsapp"],
            Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
            {
                {
                    "foo",
                    [
                        new()
                        {
                            Country = "country",
                            From = ["S?oC\"5\"7pRt9"],
                            Strategy = "strategy",
                        },
                    ]
                },
            },
            MediaUrls = ["string"],
            ScheduledAt = null,
            Subject = null,
            Template = new Templates::UnionMember0()
            {
                ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                Name = "name",
                Parameters = new Dictionary<string, string>()
                {
                    { "name", "John Doe" },
                    { "order_id", "12345" },
                },
                Slug = "slug",
            },
            Text = null,
            To = ["+14155551234", "+14155555678"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Body
        {
            AgentID = null,
            Channel = ["sms", "whatsapp"],
            Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
            {
                {
                    "foo",
                    [
                        new()
                        {
                            Country = "country",
                            From = ["S?oC\"5\"7pRt9"],
                            Strategy = "strategy",
                        },
                    ]
                },
            },
            MediaUrls = ["string"],
            ScheduledAt = null,
            Subject = null,
            Text = null,
        };

        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));
        Assert.Null(model.To);
        Assert.False(model.RawData.ContainsKey("to"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Body
        {
            AgentID = null,
            Channel = ["sms", "whatsapp"],
            Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
            {
                {
                    "foo",
                    [
                        new()
                        {
                            Country = "country",
                            From = ["S?oC\"5\"7pRt9"],
                            Strategy = "strategy",
                        },
                    ]
                },
            },
            MediaUrls = ["string"],
            ScheduledAt = null,
            Subject = null,
            Text = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Body
        {
            AgentID = null,
            Channel = ["sms", "whatsapp"],
            Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
            {
                {
                    "foo",
                    [
                        new()
                        {
                            Country = "country",
                            From = ["S?oC\"5\"7pRt9"],
                            Strategy = "strategy",
                        },
                    ]
                },
            },
            MediaUrls = ["string"],
            ScheduledAt = null,
            Subject = null,
            Text = null,

            // Null should be interpreted as omitted for these properties
            Sandbox = null,
            Template = null,
            To = null,
        };

        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));
        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));
        Assert.Null(model.To);
        Assert.False(model.RawData.ContainsKey("to"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Body
        {
            AgentID = null,
            Channel = ["sms", "whatsapp"],
            Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
            {
                {
                    "foo",
                    [
                        new()
                        {
                            Country = "country",
                            From = ["S?oC\"5\"7pRt9"],
                            Strategy = "strategy",
                        },
                    ]
                },
            },
            MediaUrls = ["string"],
            ScheduledAt = null,
            Subject = null,
            Text = null,

            // Null should be interpreted as omitted for these properties
            Sandbox = null,
            Template = null,
            To = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Body
        {
            Sandbox = true,
            Template = new Templates::UnionMember0()
            {
                ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                Name = "name",
                Parameters = new Dictionary<string, string>()
                {
                    { "name", "John Doe" },
                    { "order_id", "12345" },
                },
                Slug = "slug",
            },
            To = ["+14155551234", "+14155555678"],
        };

        Assert.Null(model.AgentID);
        Assert.False(model.RawData.ContainsKey("agent_id"));
        Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Channels);
        Assert.False(model.RawData.ContainsKey("channels"));
        Assert.Null(model.MediaUrls);
        Assert.False(model.RawData.ContainsKey("media_urls"));
        Assert.Null(model.ScheduledAt);
        Assert.False(model.RawData.ContainsKey("scheduled_at"));
        Assert.Null(model.Subject);
        Assert.False(model.RawData.ContainsKey("subject"));
        Assert.Null(model.Text);
        Assert.False(model.RawData.ContainsKey("text"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Body
        {
            Sandbox = true,
            Template = new Templates::UnionMember0()
            {
                ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                Name = "name",
                Parameters = new Dictionary<string, string>()
                {
                    { "name", "John Doe" },
                    { "order_id", "12345" },
                },
                Slug = "slug",
            },
            To = ["+14155551234", "+14155555678"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Body
        {
            Sandbox = true,
            Template = new Templates::UnionMember0()
            {
                ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                Name = "name",
                Parameters = new Dictionary<string, string>()
                {
                    { "name", "John Doe" },
                    { "order_id", "12345" },
                },
                Slug = "slug",
            },
            To = ["+14155551234", "+14155555678"],

            AgentID = null,
            Channel = null,
            Channels = null,
            MediaUrls = null,
            ScheduledAt = null,
            Subject = null,
            Text = null,
        };

        Assert.Null(model.AgentID);
        Assert.True(model.RawData.ContainsKey("agent_id"));
        Assert.Null(model.Channel);
        Assert.True(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Channels);
        Assert.True(model.RawData.ContainsKey("channels"));
        Assert.Null(model.MediaUrls);
        Assert.True(model.RawData.ContainsKey("media_urls"));
        Assert.Null(model.ScheduledAt);
        Assert.True(model.RawData.ContainsKey("scheduled_at"));
        Assert.Null(model.Subject);
        Assert.True(model.RawData.ContainsKey("subject"));
        Assert.Null(model.Text);
        Assert.True(model.RawData.ContainsKey("text"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Body
        {
            Sandbox = true,
            Template = new Templates::UnionMember0()
            {
                ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                Name = "name",
                Parameters = new Dictionary<string, string>()
                {
                    { "name", "John Doe" },
                    { "order_id", "12345" },
                },
                Slug = "slug",
            },
            To = ["+14155551234", "+14155555678"],

            AgentID = null,
            Channel = null,
            Channels = null,
            MediaUrls = null,
            ScheduledAt = null,
            Subject = null,
            Text = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Body
        {
            Sandbox = true,
            AgentID = null,
            Channel = ["sms", "whatsapp"],
            Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
            {
                {
                    "foo",
                    [
                        new()
                        {
                            Country = "country",
                            From = ["S?oC\"5\"7pRt9"],
                            Strategy = "strategy",
                        },
                    ]
                },
            },
            MediaUrls = ["string"],
            ScheduledAt = null,
            Subject = null,
            Template = new Templates::UnionMember0()
            {
                ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                Name = "name",
                Parameters = new Dictionary<string, string>()
                {
                    { "name", "John Doe" },
                    { "order_id", "12345" },
                },
                Slug = "slug",
            },
            Text = null,
            To = ["+14155551234", "+14155555678"],
        };

        Body copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class IntersectionMember1Test : TestBase
{
    [Fact]
    public void TextValidationWorks()
    {
        IntersectionMember1 value = new Text("P");
        value.Validate();
    }

    [Fact]
    public void TemplateValidationWorks()
    {
        IntersectionMember1 value = new Template(
            new Templates::TemplateRef(
                new Templates::UnionMember0()
                {
                    ID = "P",
                    Name = "name",
                    Parameters = new Dictionary<string, string>() { { "foo", "string" } },
                    Slug = "slug",
                }
            )
        );
        value.Validate();
    }

    [Fact]
    public void TextSerializationRoundtripWorks()
    {
        IntersectionMember1 value = new Text("P");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TemplateSerializationRoundtripWorks()
    {
        IntersectionMember1 value = new Template(
            new Templates::TemplateRef(
                new Templates::UnionMember0()
                {
                    ID = "P",
                    Name = "name",
                    Parameters = new Dictionary<string, string>() { { "foo", "string" } },
                    Slug = "slug",
                }
            )
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class TextTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Text { TextValue = "P" };

        string expectedTextValue = "P";

        Assert.Equal(expectedTextValue, model.TextValue);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Text { TextValue = "P" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Text>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Text { TextValue = "P" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Text>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedTextValue = "P";

        Assert.Equal(expectedTextValue, deserialized.TextValue);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Text { TextValue = "P" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Text { TextValue = "P" };

        Text copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TemplateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Template
        {
            TemplateValue = new Templates::UnionMember0()
            {
                ID = "P",
                Name = "name",
                Parameters = new Dictionary<string, string>() { { "foo", "string" } },
                Slug = "slug",
            },
        };

        Templates::TemplateRef expectedTemplateValue = new Templates::UnionMember0()
        {
            ID = "P",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };

        Assert.Equal(expectedTemplateValue, model.TemplateValue);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Template
        {
            TemplateValue = new Templates::UnionMember0()
            {
                ID = "P",
                Name = "name",
                Parameters = new Dictionary<string, string>() { { "foo", "string" } },
                Slug = "slug",
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Template>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Template
        {
            TemplateValue = new Templates::UnionMember0()
            {
                ID = "P",
                Name = "name",
                Parameters = new Dictionary<string, string>() { { "foo", "string" } },
                Slug = "slug",
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Template>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Templates::TemplateRef expectedTemplateValue = new Templates::UnionMember0()
        {
            ID = "P",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };

        Assert.Equal(expectedTemplateValue, deserialized.TemplateValue);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Template
        {
            TemplateValue = new Templates::UnionMember0()
            {
                ID = "P",
                Name = "name",
                Parameters = new Dictionary<string, string>() { { "foo", "string" } },
                Slug = "slug",
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Template
        {
            TemplateValue = new Templates::UnionMember0()
            {
                ID = "P",
                Name = "name",
                Parameters = new Dictionary<string, string>() { { "foo", "string" } },
                Slug = "slug",
            },
        };

        Template copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestPropertiesTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
            {
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                Text = null,
                To = ["+14155551234", "+14155555678"],
            };

        List<string> expectedChannel = ["sms", "whatsapp"];
        Dictionary<string, List<MessageChannelOptions>> expectedChannels = new()
        {
            {
                "foo",
                [
                    new()
                    {
                        Country = "country",
                        From = ["S?oC\"5\"7pRt9"],
                        Strategy = "strategy",
                    },
                ]
            },
        };
        List<string> expectedMediaUrls = ["string"];
        Templates::TemplateRef expectedTemplate = new Templates::UnionMember0()
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
            Name = "name",
            Parameters = new Dictionary<string, string>()
            {
                { "name", "John Doe" },
                { "order_id", "12345" },
            },
            Slug = "slug",
        };
        List<string> expectedTo = ["+14155551234", "+14155555678"];

        Assert.Null(model.AgentID);
        Assert.NotNull(model.Channel);
        Assert.Equal(expectedChannel.Count, model.Channel.Count);
        for (int i = 0; i < expectedChannel.Count; i++)
        {
            Assert.Equal(expectedChannel[i], model.Channel[i]);
        }
        Assert.NotNull(model.Channels);
        Assert.Equal(expectedChannels.Count, model.Channels.Count);
        foreach (var item in expectedChannels)
        {
            Assert.True(model.Channels.TryGetValue(item.Key, out var value));

            Assert.Equal(value.Count, model.Channels[item.Key].Count);
            for (int i = 0; i < value.Count; i++)
            {
                Assert.Equal(value[i], model.Channels[item.Key][i]);
            }
        }
        Assert.NotNull(model.MediaUrls);
        Assert.Equal(expectedMediaUrls.Count, model.MediaUrls.Count);
        for (int i = 0; i < expectedMediaUrls.Count; i++)
        {
            Assert.Equal(expectedMediaUrls[i], model.MediaUrls[i]);
        }
        Assert.Null(model.ScheduledAt);
        Assert.Null(model.Subject);
        Assert.Equal(expectedTemplate, model.Template);
        Assert.Null(model.Text);
        Assert.NotNull(model.To);
        Assert.Equal(expectedTo.Count, model.To.Count);
        for (int i = 0; i < expectedTo.Count; i++)
        {
            Assert.Equal(expectedTo[i], model.To[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
            {
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                Text = null,
                To = ["+14155551234", "+14155555678"],
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
            {
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                Text = null,
                To = ["+14155551234", "+14155555678"],
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<string> expectedChannel = ["sms", "whatsapp"];
        Dictionary<string, List<MessageChannelOptions>> expectedChannels = new()
        {
            {
                "foo",
                [
                    new()
                    {
                        Country = "country",
                        From = ["S?oC\"5\"7pRt9"],
                        Strategy = "strategy",
                    },
                ]
            },
        };
        List<string> expectedMediaUrls = ["string"];
        Templates::TemplateRef expectedTemplate = new Templates::UnionMember0()
        {
            ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
            Name = "name",
            Parameters = new Dictionary<string, string>()
            {
                { "name", "John Doe" },
                { "order_id", "12345" },
            },
            Slug = "slug",
        };
        List<string> expectedTo = ["+14155551234", "+14155555678"];

        Assert.Null(deserialized.AgentID);
        Assert.NotNull(deserialized.Channel);
        Assert.Equal(expectedChannel.Count, deserialized.Channel.Count);
        for (int i = 0; i < expectedChannel.Count; i++)
        {
            Assert.Equal(expectedChannel[i], deserialized.Channel[i]);
        }
        Assert.NotNull(deserialized.Channels);
        Assert.Equal(expectedChannels.Count, deserialized.Channels.Count);
        foreach (var item in expectedChannels)
        {
            Assert.True(deserialized.Channels.TryGetValue(item.Key, out var value));

            Assert.Equal(value.Count, deserialized.Channels[item.Key].Count);
            for (int i = 0; i < value.Count; i++)
            {
                Assert.Equal(value[i], deserialized.Channels[item.Key][i]);
            }
        }
        Assert.NotNull(deserialized.MediaUrls);
        Assert.Equal(expectedMediaUrls.Count, deserialized.MediaUrls.Count);
        for (int i = 0; i < expectedMediaUrls.Count; i++)
        {
            Assert.Equal(expectedMediaUrls[i], deserialized.MediaUrls[i]);
        }
        Assert.Null(deserialized.ScheduledAt);
        Assert.Null(deserialized.Subject);
        Assert.Equal(expectedTemplate, deserialized.Template);
        Assert.Null(deserialized.Text);
        Assert.NotNull(deserialized.To);
        Assert.Equal(expectedTo.Count, deserialized.To.Count);
        for (int i = 0; i < expectedTo.Count; i++)
        {
            Assert.Equal(expectedTo[i], deserialized.To[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
            {
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                Text = null,
                To = ["+14155551234", "+14155555678"],
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
            {
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                Text = null,
            };

        Assert.Null(model.To);
        Assert.False(model.RawData.ContainsKey("to"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
            {
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                Text = null,
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
            {
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                Text = null,

                // Null should be interpreted as omitted for these properties
                To = null,
            };

        Assert.Null(model.To);
        Assert.False(model.RawData.ContainsKey("to"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
            {
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                Text = null,

                // Null should be interpreted as omitted for these properties
                To = null,
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
            {
                To = ["+14155551234", "+14155555678"],
            };

        Assert.Null(model.AgentID);
        Assert.False(model.RawData.ContainsKey("agent_id"));
        Assert.Null(model.Channel);
        Assert.False(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Channels);
        Assert.False(model.RawData.ContainsKey("channels"));
        Assert.Null(model.MediaUrls);
        Assert.False(model.RawData.ContainsKey("media_urls"));
        Assert.Null(model.ScheduledAt);
        Assert.False(model.RawData.ContainsKey("scheduled_at"));
        Assert.Null(model.Subject);
        Assert.False(model.RawData.ContainsKey("subject"));
        Assert.Null(model.Template);
        Assert.False(model.RawData.ContainsKey("template"));
        Assert.Null(model.Text);
        Assert.False(model.RawData.ContainsKey("text"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
            {
                To = ["+14155551234", "+14155555678"],
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
            {
                To = ["+14155551234", "+14155555678"],

                AgentID = null,
                Channel = null,
                Channels = null,
                MediaUrls = null,
                ScheduledAt = null,
                Subject = null,
                Template = null,
                Text = null,
            };

        Assert.Null(model.AgentID);
        Assert.True(model.RawData.ContainsKey("agent_id"));
        Assert.Null(model.Channel);
        Assert.True(model.RawData.ContainsKey("channel"));
        Assert.Null(model.Channels);
        Assert.True(model.RawData.ContainsKey("channels"));
        Assert.Null(model.MediaUrls);
        Assert.True(model.RawData.ContainsKey("media_urls"));
        Assert.Null(model.ScheduledAt);
        Assert.True(model.RawData.ContainsKey("scheduled_at"));
        Assert.Null(model.Subject);
        Assert.True(model.RawData.ContainsKey("subject"));
        Assert.Null(model.Template);
        Assert.True(model.RawData.ContainsKey("template"));
        Assert.Null(model.Text);
        Assert.True(model.RawData.ContainsKey("text"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
            {
                To = ["+14155551234", "+14155555678"],

                AgentID = null,
                Channel = null,
                Channels = null,
                MediaUrls = null,
                ScheduledAt = null,
                Subject = null,
                Template = null,
                Text = null,
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
            {
                AgentID = null,
                Channel = ["sms", "whatsapp"],
                Channels = new Dictionary<string, IReadOnlyList<MessageChannelOptions>>()
                {
                    {
                        "foo",
                        [
                            new()
                            {
                                Country = "country",
                                From = ["S?oC\"5\"7pRt9"],
                                Strategy = "strategy",
                            },
                        ]
                    },
                },
                MediaUrls = ["string"],
                ScheduledAt = null,
                Subject = null,
                Template = new Templates::UnionMember0()
                {
                    ID = "7ba7b820-9dad-11d1-80b4-00c04fd430c8",
                    Name = "name",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "name", "John Doe" },
                        { "order_id", "12345" },
                    },
                    Slug = "slug",
                },
                Text = null,
                To = ["+14155551234", "+14155555678"],
            };

        SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties copied =
            new(model);

        Assert.Equal(model, copied);
    }
}
