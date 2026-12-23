using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Webhooks;

/// <summary>
/// The envelope Sent POSTs to a subscribed webhook endpoint. Every event shares
/// this shape and varies only in Payload.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<InboundMessageEvent, InboundMessageEventFromRaw>))]
public sealed record class InboundMessageEvent : JsonModel
{
    /// <summary>
    /// The specific event within the family, for example message.delivered, message.received
    /// or contact.opt_out. Absent on events that have no subtype, so treat it as optional.
    /// </summary>
    public string? Event {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "event"
            );
        }
        init { this._rawData.Set("event", value); }
    }

    /// <summary>
    /// The event family, for example message, templates or contact. Route on this
    /// first, then on event for the specific change.
    /// </summary>
    public string? Field {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "field"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("field", value);
        }
    }

    /// <summary>
    /// The event-specific body.
    /// </summary>
    public InboundMessageEventPayload? Payload {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<InboundMessageEventPayload>(
                "payload"
            );
        }
        init { this._rawData.Set("payload", value); }
    }

    /// <summary>
    /// Groups every delivery that came from one action, so a subscriber can batch
    /// without the feed having to send an aggregate event that averages several states.
    /// Omitted on families that do not set it.
    /// </summary>
    public string? RequestID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "request_id"
            );
        }
        init { this._rawData.Set("request_id", value); }
    }

    /// <summary>
    /// When Sent emitted the event, in UTC (yyyy-MM-ddTHH:mm:ssZ). This is the emission
    /// time, not the time the underlying change happened. Use the timestamp inside
    /// the payload for the latter.
    /// </summary>
    public string? Timestamp {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "timestamp"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("timestamp", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Event;
        _ = this.Field;
        this.Payload?.Validate();
        _ = this.RequestID;
        _ = this.Timestamp;
    }

    public InboundMessageEvent ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public InboundMessageEvent (InboundMessageEvent inboundMessageEvent) : base(
        inboundMessageEvent
    )
    {  }
    #pragma warning restore CS8618

    public InboundMessageEvent (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    InboundMessageEvent (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="InboundMessageEventFromRaw.FromRawUnchecked"/>
    public static InboundMessageEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class InboundMessageEventFromRaw : IFromRawJson<InboundMessageEvent>
{
    /// <inheritdoc/>
    public InboundMessageEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>InboundMessageEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The event-specific body.
/// </summary>
[JsonConverter(typeof(InboundMessageEventPayloadConverter))]
public record class InboundMessageEventPayload : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public InboundMessageEventPayload (
        WebhookInboundMessageEventPayload value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public InboundMessageEventPayload (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="WebhookInboundMessageEventPayload"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickInboundMessageEvent(out var value)) {
///     // `value` is of type `WebhookInboundMessageEventPayload`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickInboundMessageEvent(
        [NotNullWhen(true)] out WebhookInboundMessageEventPayload? value
    )
    {
        value =this.Value as WebhookInboundMessageEventPayload ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="JsonElement"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickJsonElement(out var value)) {
///     // `value` is of type `JsonElement`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickJsonElement([NotNullWhen(true)] out JsonElement? value)
    {
        value =this.Value as JsonElement? ;
        return value != null ;
    }

    /// <summary>
/// Calls the function parameter corresponding to the variant the instance was constructed with.
/// 
/// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
/// if you need your function parameters to return something.</para>
/// 
/// <exception cref="SentInvalidDataException">
/// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
/// that doesn't match any variant's expected shape).
/// </exception>
/// 
/// <example>
/// <code>
/// instance.Switch(
///     (WebhookInboundMessageEventPayload value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<WebhookInboundMessageEventPayload> inboundMessageEvent,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case WebhookInboundMessageEventPayload value:
                inboundMessageEvent(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of InboundMessageEventPayload");

        }
    }

    /// <summary>
/// Calls the function parameter corresponding to the variant the instance was constructed with and
/// returns its result.
/// 
/// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
/// if you don't need your function parameters to return a value.</para>
/// 
/// <exception cref="SentInvalidDataException">
/// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
/// that doesn't match any variant's expected shape).
/// </exception>
/// 
/// <example>
/// <code>
/// var result = instance.Match(
///     (WebhookInboundMessageEventPayload value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<WebhookInboundMessageEventPayload, T> inboundMessageEvent,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            WebhookInboundMessageEventPayload value=>inboundMessageEvent(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of InboundMessageEventPayload")
        } ;
    }

    public static implicit operator InboundMessageEventPayload (
        WebhookInboundMessageEventPayload value
    )=> new(value) ;

    public static implicit operator InboundMessageEventPayload (
        JsonElement value
    )=> new(value) ;

    /// <summary>
/// Validates that the instance was constructed with a known variant and that this variant is valid
/// (based on its own <c>Validate</c> method).
/// 
/// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
/// 
/// <exception cref="SentInvalidDataException">
/// Thrown when the instance does not pass validation.
/// </exception>
/// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new SentInvalidDataException("Data did not match any variant of InboundMessageEventPayload");
        }
        this.Switch((inboundMessageEvent) => inboundMessageEvent.Validate(),
        (_) => {});
    }

    public virtual bool Equals(InboundMessageEventPayload? other)
    =>other != null &&
    this.VariantIndex() == other.VariantIndex() &&
    JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    { return 0; }

    public override string ToString()
    =>JsonSerializer.Serialize(FriendlyJsonPrinter.PrintValue(this.Json), ModelBase.ToStringSerializerOptions);

    int VariantIndex()
    {
        return this.Value switch
        { WebhookInboundMessageEventPayload _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class InboundMessageEventPayloadConverter : JsonConverter<InboundMessageEventPayload?>
{
    public override InboundMessageEventPayload? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(
            ref reader,
            options
        );
        try
        {
            var deserialized = JsonSerializer.Deserialize<WebhookInboundMessageEventPayload>(element, options);
            if (deserialized != null) {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        InboundMessageEventPayload? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}