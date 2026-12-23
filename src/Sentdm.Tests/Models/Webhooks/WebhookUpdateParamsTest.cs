using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Webhooks;

public class WebhookUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new WebhookUpdateParams
        {
            ID = "d4f5a6b7-c8d9-4e0f-a1b2-c3d4e5f6a7b8",DisplayName = "Updated Order Notifications",EndpointUrl = "https://example.com/webhooks/orders-v2",EventFilters = new Dictionary<string, IReadOnlyList<string>>(

            )
            {
                { "message",
                [
                    "delivered", "failed"
                ] },
            },EventTypes =
            [
                WebhookUpdateParamsEventType.Contact,
                WebhookUpdateParamsEventType.Message,
                WebhookUpdateParamsEventType.Templates,
            ],IsInheritable = null,RetryCount = 5,Sandbox = false,SenderProfile = null,TimeoutSeconds = 60,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string expectedID = "d4f5a6b7-c8d9-4e0f-a1b2-c3d4e5f6a7b8";
        string expectedDisplayName = "Updated Order Notifications";
        string expectedEndpointUrl = "https://example.com/webhooks/orders-v2";
        Dictionary<string, List<string>> expectedEventFilters = new()
        {
            { "message",
            [
                "delivered", "failed"
            ] },
        };
        List<ApiEnum<string, WebhookUpdateParamsEventType>> expectedEventTypes =
        [
            WebhookUpdateParamsEventType.Contact,
            WebhookUpdateParamsEventType.Message,
            WebhookUpdateParamsEventType.Templates,
        ];
        int expectedRetryCount = 5;
        bool expectedSandbox = false;
        int expectedTimeoutSeconds = 60;
        string expectedIdempotencyKey = "req_abc123_retry1";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedDisplayName, parameters.DisplayName);
        Assert.Equal(expectedEndpointUrl, parameters.EndpointUrl);
        Assert.NotNull(parameters.EventFilters);
        Assert.Equal(expectedEventFilters.Count, parameters.EventFilters.Count);
        foreach (var item in expectedEventFilters)
        {
            Assert.True(parameters.EventFilters.TryGetValue(item.Key, out var value));

            Assert.Equal(value.Count, parameters.EventFilters[item.Key].Count);
            for (int i = 0; i < value.Count; i++)
            {
                Assert.Equal(value[i], parameters.EventFilters[item.Key][i]);
            }
        }
        Assert.NotNull(parameters.EventTypes);
        Assert.Equal(expectedEventTypes.Count, parameters.EventTypes.Count);
        for (int i = 0; i < expectedEventTypes.Count; i++)
        {
            Assert.Equal(expectedEventTypes[i], parameters.EventTypes[i]);
        }
        Assert.Null(parameters.IsInheritable);
        Assert.Equal(expectedRetryCount, parameters.RetryCount);
        Assert.Equal(expectedSandbox, parameters.Sandbox);
        Assert.Null(parameters.SenderProfile);
        Assert.Equal(expectedTimeoutSeconds, parameters.TimeoutSeconds);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new WebhookUpdateParams
        {
            ID = "d4f5a6b7-c8d9-4e0f-a1b2-c3d4e5f6a7b8",EventFilters = new Dictionary<string, IReadOnlyList<string>>(

            )
            {
                { "message",
                [
                    "delivered", "failed"
                ] },
            },IsInheritable = null,SenderProfile = null,
        };

        Assert.Null(parameters.DisplayName);
        Assert.False(parameters.RawBodyData.ContainsKey("display_name"));Assert.Null(parameters.EndpointUrl);
        Assert.False(parameters.RawBodyData.ContainsKey("endpoint_url"));Assert.Null(parameters.EventTypes);
        Assert.False(parameters.RawBodyData.ContainsKey("event_types"));Assert.Null(parameters.RetryCount);
        Assert.False(parameters.RawBodyData.ContainsKey("retry_count"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.TimeoutSeconds);
        Assert.False(parameters.RawBodyData.ContainsKey("timeout_seconds"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new WebhookUpdateParams
        {
            ID = "d4f5a6b7-c8d9-4e0f-a1b2-c3d4e5f6a7b8",EventFilters = new Dictionary<string, IReadOnlyList<string>>(

            )
            {
                { "message",
                [
                    "delivered", "failed"
                ] },
            },IsInheritable = null,SenderProfile = null,

            // Null should be interpreted as omitted for these properties
            DisplayName = null,EndpointUrl = null,EventTypes = null,RetryCount = null,Sandbox = null,TimeoutSeconds = null,IdempotencyKey = null,XProfileID = null,
        };

        Assert.Null(parameters.DisplayName);
        Assert.False(parameters.RawBodyData.ContainsKey("display_name"));Assert.Null(parameters.EndpointUrl);
        Assert.False(parameters.RawBodyData.ContainsKey("endpoint_url"));Assert.Null(parameters.EventTypes);
        Assert.False(parameters.RawBodyData.ContainsKey("event_types"));Assert.Null(parameters.RetryCount);
        Assert.False(parameters.RawBodyData.ContainsKey("retry_count"));Assert.Null(parameters.Sandbox);
        Assert.False(parameters.RawBodyData.ContainsKey("sandbox"));Assert.Null(parameters.TimeoutSeconds);
        Assert.False(parameters.RawBodyData.ContainsKey("timeout_seconds"));Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new WebhookUpdateParams
        {
            ID = "d4f5a6b7-c8d9-4e0f-a1b2-c3d4e5f6a7b8",DisplayName = "Updated Order Notifications",EndpointUrl = "https://example.com/webhooks/orders-v2",EventTypes =
            [
                WebhookUpdateParamsEventType.Contact,
                WebhookUpdateParamsEventType.Message,
                WebhookUpdateParamsEventType.Templates,
            ],RetryCount = 5,Sandbox = false,TimeoutSeconds = 60,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.EventFilters);
        Assert.False(parameters.RawBodyData.ContainsKey("event_filters"));Assert.Null(parameters.IsInheritable);
        Assert.False(parameters.RawBodyData.ContainsKey("is_inheritable"));Assert.Null(parameters.SenderProfile);
        Assert.False(parameters.RawBodyData.ContainsKey("sender_profile"));

    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {


        var parameters = new WebhookUpdateParams
        {
            ID = "d4f5a6b7-c8d9-4e0f-a1b2-c3d4e5f6a7b8",DisplayName = "Updated Order Notifications",EndpointUrl = "https://example.com/webhooks/orders-v2",EventTypes =
            [
                WebhookUpdateParamsEventType.Contact,
                WebhookUpdateParamsEventType.Message,
                WebhookUpdateParamsEventType.Templates,
            ],RetryCount = 5,Sandbox = false,TimeoutSeconds = 60,IdempotencyKey = "req_abc123_retry1",XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            EventFilters = null,IsInheritable = null,SenderProfile = null,
        };

        Assert.Null(parameters.EventFilters);
        Assert.True(parameters.RawBodyData.ContainsKey("event_filters"));Assert.Null(parameters.IsInheritable);
        Assert.True(parameters.RawBodyData.ContainsKey("is_inheritable"));Assert.Null(parameters.SenderProfile);
        Assert.True(parameters.RawBodyData.ContainsKey("sender_profile"));

    }

    [Fact]
    public void Url_Works()
    {
        WebhookUpdateParams parameters = new()
        {
            ID = "d4f5a6b7-c8d9-4e0f-a1b2-c3d4e5f6a7b8"
        };

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/webhooks/d4f5a6b7-c8d9-4e0f-a1b2-c3d4e5f6a7b8"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        WebhookUpdateParams parameters = new()
        {
            ID = "d4f5a6b7-c8d9-4e0f-a1b2-c3d4e5f6a7b8",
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
        var parameters = new WebhookUpdateParams
        {
            ID = "d4f5a6b7-c8d9-4e0f-a1b2-c3d4e5f6a7b8",
            DisplayName = "Updated Order Notifications",
            EndpointUrl = "https://example.com/webhooks/orders-v2",
            EventFilters = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "message",
                [
                    "delivered", "failed"
                ] },
            },
            EventTypes =
            [
                WebhookUpdateParamsEventType.Contact,
                WebhookUpdateParamsEventType.Message,
                WebhookUpdateParamsEventType.Templates,
            ],
            IsInheritable = null,
            RetryCount = 5,
            Sandbox = false,
            SenderProfile = null,
            TimeoutSeconds = 60,
            IdempotencyKey = "req_abc123_retry1",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        WebhookUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class WebhookUpdateParamsEventTypeTest : TestBase
{
    [Theory][InlineData(WebhookUpdateParamsEventType.Agent)][InlineData(WebhookUpdateParamsEventType.Call)][InlineData(WebhookUpdateParamsEventType.Channel)][InlineData(WebhookUpdateParamsEventType.Contact)][InlineData(WebhookUpdateParamsEventType.Link)][InlineData(WebhookUpdateParamsEventType.Message)][InlineData(WebhookUpdateParamsEventType.Templates)]
    public void Validation_Works(WebhookUpdateParamsEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, WebhookUpdateParamsEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, WebhookUpdateParamsEventType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(WebhookUpdateParamsEventType.Agent)][InlineData(WebhookUpdateParamsEventType.Call)][InlineData(WebhookUpdateParamsEventType.Channel)][InlineData(WebhookUpdateParamsEventType.Contact)][InlineData(WebhookUpdateParamsEventType.Link)][InlineData(WebhookUpdateParamsEventType.Message)][InlineData(WebhookUpdateParamsEventType.Templates)]
    public void SerializationRoundtrip_Works(
        WebhookUpdateParamsEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, WebhookUpdateParamsEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, WebhookUpdateParamsEventType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, WebhookUpdateParamsEventType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, WebhookUpdateParamsEventType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class WebhookUpdateParamsSenderProfileTest : TestBase
{
    [Fact]
    public void WebhookSenderProfileConfigValidationWorks()
    {
        WebhookUpdateParamsSenderProfile value = new WebhookSenderProfileConfig(

        )
        {
            EventFilters = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            EventTypes =
            [
                WebhookSenderProfileConfigEventType.Agent
            ],
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        WebhookUpdateParamsSenderProfile value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void WebhookSenderProfileConfigSerializationRoundtripWorks()
    {
        WebhookUpdateParamsSenderProfile value = new WebhookSenderProfileConfig(

        )
        {
            EventFilters = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            EventTypes =
            [
                WebhookSenderProfileConfigEventType.Agent
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebhookUpdateParamsSenderProfile>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        WebhookUpdateParamsSenderProfile value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebhookUpdateParamsSenderProfile>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}