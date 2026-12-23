using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Webhooks;

/// <summary>
/// Request-only, accepted and ignored: the selection sender profile copies of a webhook
/// once received.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<WebhookSenderProfileConfig, WebhookSenderProfileConfigFromRaw>))]
public sealed record class WebhookSenderProfileConfig : JsonModel
{
    /// <summary>
    /// Keys must be recognized customer event parents. Values are subtype lists.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>>? EventFilters {
        get {
            this._rawData.Freeze();
            var value = this._rawData.GetNullableClass<FrozenDictionary<string, ImmutableArray<string>>>(
                "event_filters"
            );
            if (value == null) {
                return null;
            }

            return FrozenDictionary.ToFrozenDictionary(value, entry => entry.Key, ( entry )=>(IReadOnlyList<string>)entry.Value);
        }
        init {
            this._rawData.Set<FrozenDictionary<string, ImmutableArray<string>>?>(
                "event_filters",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value, entry => entry.Key, ( entry )=>ImmutableArray.ToImmutableArray(entry.Value))
            );
        }
    }

    public IReadOnlyList<ApiEnum<string, WebhookSenderProfileConfigEventType>>? EventTypes {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<ApiEnum<string, WebhookSenderProfileConfigEventType>>>(
                "event_types"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set<ImmutableArray<ApiEnum<string, WebhookSenderProfileConfigEventType>>?>(
                "event_types",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.EventFilters;
        foreach (var item in this.EventTypes ?? [])
        {
            item.Validate();
        }
    }

    public WebhookSenderProfileConfig ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public WebhookSenderProfileConfig (
        WebhookSenderProfileConfig webhookSenderProfileConfig
    ) : base(webhookSenderProfileConfig)
    {  }
    #pragma warning restore CS8618

    public WebhookSenderProfileConfig (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    WebhookSenderProfileConfig (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="WebhookSenderProfileConfigFromRaw.FromRawUnchecked"/>
    public static WebhookSenderProfileConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class WebhookSenderProfileConfigFromRaw : IFromRawJson<WebhookSenderProfileConfig>
{
    /// <inheritdoc/>
    public WebhookSenderProfileConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>WebhookSenderProfileConfig.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(WebhookSenderProfileConfigEventTypeConverter))]
public enum WebhookSenderProfileConfigEventType
{
    Agent, Call, Channel, Contact, Link, Message, Templates
}sealed class WebhookSenderProfileConfigEventTypeConverter : JsonConverter<WebhookSenderProfileConfigEventType>
{
    public override WebhookSenderProfileConfigEventType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "agent"=>WebhookSenderProfileConfigEventType.Agent,
            "call"=>WebhookSenderProfileConfigEventType.Call,
            "channel"=>WebhookSenderProfileConfigEventType.Channel,
            "contact"=>WebhookSenderProfileConfigEventType.Contact,
            "link"=>WebhookSenderProfileConfigEventType.Link,
            "message"=>WebhookSenderProfileConfigEventType.Message,
            "templates"=>WebhookSenderProfileConfigEventType.Templates,
            _ =>(WebhookSenderProfileConfigEventType)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        WebhookSenderProfileConfigEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            WebhookSenderProfileConfigEventType.Agent=>"agent",
            WebhookSenderProfileConfigEventType.Call=>"call",
            WebhookSenderProfileConfigEventType.Channel=>"channel",
            WebhookSenderProfileConfigEventType.Contact=>"contact",
            WebhookSenderProfileConfigEventType.Link=>"link",
            WebhookSenderProfileConfigEventType.Message=>"message",
            WebhookSenderProfileConfigEventType.Templates=>"templates",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}