using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Webhooks;

[JsonConverter(typeof(JsonModelConverter<WebhookDelivery, WebhookDeliveryFromRaw>))]
public sealed record class WebhookDelivery : JsonModel
{
    public string? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("id", value);
        }
    }

    public DateTimeOffset? CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("created_at");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("created_at", value);
        }
    }

    public int? DeliveryAttempts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("delivery_attempts");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("delivery_attempts", value);
        }
    }

    public string? DeliveryStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("delivery_status");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("delivery_status", value);
        }
    }

    public string? ErrorMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("error_message");
        }
        init { this._rawData.Set("error_message", value); }
    }

    /// <summary>
    /// The original event body, or null when the delivery provider no longer has
    /// it. One of the eight webhook envelopes:              message — an outbound
    /// message changed status. message with event: message.received — someone replied
    /// to you. templates — a template was approved, rejected, paused or similar.
    /// channel — one of your markets moved in provisioning or compliance. contact
    /// — a consent signal: opt-in, opt-out or help. link — a tracked short link
    /// was clicked or a hosted file downloaded, or one   expired or was revoked.
    /// call — a phone call changed state or a recording became available. agent
    /// — a Sent agent changed status, performed an activity, or awaits a   decision.
    ///              Read field and event to tell which, the same way your endpoint
    /// does. The two message envelopes are the reason that is two fields and not
    /// one: they share a field and differ by event.              Treat the list as
    /// open. New families are added over time, and a handler that rejects an envelope
    /// it does not recognise will break on the next addition rather than ignore it.
    /// </summary>
    public EventData? EventData
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<EventData>("event_data");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("event_data", value);
        }
    }

    public string? EventType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("event_type");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("event_type", value);
        }
    }

    public int? HttpStatusCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("http_status_code");
        }
        init { this._rawData.Set("http_status_code", value); }
    }

    public DateTimeOffset? ProcessingCompletedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("processing_completed_at");
        }
        init { this._rawData.Set("processing_completed_at", value); }
    }

    public DateTimeOffset? ProcessingStartedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("processing_started_at");
        }
        init { this._rawData.Set("processing_started_at", value); }
    }

    public string? ResponseBody
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("response_body");
        }
        init { this._rawData.Set("response_body", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.DeliveryAttempts;
        _ = this.DeliveryStatus;
        _ = this.ErrorMessage;
        this.EventData?.Validate();
        _ = this.EventType;
        _ = this.HttpStatusCode;
        _ = this.ProcessingCompletedAt;
        _ = this.ProcessingStartedAt;
        _ = this.ResponseBody;
    }

    public WebhookDelivery() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public WebhookDelivery(WebhookDelivery webhookDelivery)
        : base(webhookDelivery) { }
#pragma warning restore CS8618

    public WebhookDelivery(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    WebhookDelivery(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="WebhookDeliveryFromRaw.FromRawUnchecked"/>
    public static WebhookDelivery FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class WebhookDeliveryFromRaw : IFromRawJson<WebhookDelivery>
{
    /// <inheritdoc/>
    public WebhookDelivery FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        WebhookDelivery.FromRawUnchecked(rawData);
}

/// <summary>
/// The original event body, or null when the delivery provider no longer has it.
/// One of the eight webhook envelopes:              message — an outbound message
/// changed status. message with event: message.received — someone replied to you.
/// templates — a template was approved, rejected, paused or similar. channel — one
/// of your markets moved in provisioning or compliance. contact — a consent signal:
/// opt-in, opt-out or help. link — a tracked short link was clicked or a hosted file
/// downloaded, or one   expired or was revoked. call — a phone call changed state
/// or a recording became available. agent — a Sent agent changed status, performed
/// an activity, or awaits a   decision.              Read field and event to tell
/// which, the same way your endpoint does. The two message envelopes are the reason
/// that is two fields and not one: they share a field and differ by event.
///         Treat the list as open. New families are added over time, and a handler
/// that rejects an envelope it does not recognise will break on the next addition
/// rather than ignore it.
/// </summary>
[JsonConverter(typeof(EventDataConverter))]
public record class EventData : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? Event
    {
        get
        {
            return Match<string?>(
                messageEvent: (x) => x.Event,
                inboundMessageEvent: (x) => x.Event,
                templateEvent: (x) => x.Event,
                channelEvent: (x) => x.Event,
                contactEvent: (x) => x.Event,
                linkEvent: (x) => x.Event,
                callEvent: (x) => x.Event,
                agentEvent: (x) => x.Event
            );
        }
    }

    public string? Field
    {
        get
        {
            return Match<string?>(
                messageEvent: (x) => x.Field,
                inboundMessageEvent: (x) => x.Field,
                templateEvent: (x) => x.Field,
                channelEvent: (x) => x.Field,
                contactEvent: (x) => x.Field,
                linkEvent: (x) => x.Field,
                callEvent: (x) => x.Field,
                agentEvent: (x) => x.Field
            );
        }
    }

    public string? RequestID
    {
        get
        {
            return Match<string?>(
                messageEvent: (x) => x.RequestID,
                inboundMessageEvent: (x) => x.RequestID,
                templateEvent: (x) => x.RequestID,
                channelEvent: (x) => x.RequestID,
                contactEvent: (x) => x.RequestID,
                linkEvent: (x) => x.RequestID,
                callEvent: (x) => x.RequestID,
                agentEvent: (x) => x.RequestID
            );
        }
    }

    public string? Timestamp
    {
        get
        {
            return Match<string?>(
                messageEvent: (x) => x.Timestamp,
                inboundMessageEvent: (x) => x.Timestamp,
                templateEvent: (x) => x.Timestamp,
                channelEvent: (x) => x.Timestamp,
                contactEvent: (x) => x.Timestamp,
                linkEvent: (x) => x.Timestamp,
                callEvent: (x) => x.Timestamp,
                agentEvent: (x) => x.Timestamp
            );
        }
    }

    public EventData(MessageEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public EventData(InboundMessageEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public EventData(TemplateEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public EventData(ChannelEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public EventData(ContactEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public EventData(LinkEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public EventData(CallEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public EventData(AgentEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public EventData(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="MessageEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMessageEvent(out var value)) {
    ///     // `value` is of type `MessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMessageEvent([NotNullWhen(true)] out MessageEvent? value)
    {
        value = this.Value as MessageEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InboundMessageEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInboundMessageEvent(out var value)) {
    ///     // `value` is of type `InboundMessageEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInboundMessageEvent([NotNullWhen(true)] out InboundMessageEvent? value)
    {
        value = this.Value as InboundMessageEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TemplateEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTemplateEvent(out var value)) {
    ///     // `value` is of type `TemplateEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTemplateEvent([NotNullWhen(true)] out TemplateEvent? value)
    {
        value = this.Value as TemplateEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ChannelEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickChannelEvent(out var value)) {
    ///     // `value` is of type `ChannelEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickChannelEvent([NotNullWhen(true)] out ChannelEvent? value)
    {
        value = this.Value as ChannelEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ContactEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickContactEvent(out var value)) {
    ///     // `value` is of type `ContactEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickContactEvent([NotNullWhen(true)] out ContactEvent? value)
    {
        value = this.Value as ContactEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LinkEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLinkEvent(out var value)) {
    ///     // `value` is of type `LinkEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLinkEvent([NotNullWhen(true)] out LinkEvent? value)
    {
        value = this.Value as LinkEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CallEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCallEvent(out var value)) {
    ///     // `value` is of type `CallEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCallEvent([NotNullWhen(true)] out CallEvent? value)
    {
        value = this.Value as CallEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="AgentEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentEvent(out var value)) {
    ///     // `value` is of type `AgentEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentEvent([NotNullWhen(true)] out AgentEvent? value)
    {
        value = this.Value as AgentEvent;
        return value != null;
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
    ///     (MessageEvent value) =&gt; {...},
    ///     (InboundMessageEvent value) =&gt; {...},
    ///     (TemplateEvent value) =&gt; {...},
    ///     (ChannelEvent value) =&gt; {...},
    ///     (ContactEvent value) =&gt; {...},
    ///     (LinkEvent value) =&gt; {...},
    ///     (CallEvent value) =&gt; {...},
    ///     (AgentEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<MessageEvent> messageEvent,
        Action<InboundMessageEvent> inboundMessageEvent,
        Action<TemplateEvent> templateEvent,
        Action<ChannelEvent> channelEvent,
        Action<ContactEvent> contactEvent,
        Action<LinkEvent> linkEvent,
        Action<CallEvent> callEvent,
        Action<AgentEvent> agentEvent
    )
    {
        switch (this.Value)
        {
            case MessageEvent value:
                messageEvent(value);
                break;
            case InboundMessageEvent value:
                inboundMessageEvent(value);
                break;
            case TemplateEvent value:
                templateEvent(value);
                break;
            case ChannelEvent value:
                channelEvent(value);
                break;
            case ContactEvent value:
                contactEvent(value);
                break;
            case LinkEvent value:
                linkEvent(value);
                break;
            case CallEvent value:
                callEvent(value);
                break;
            case AgentEvent value:
                agentEvent(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of EventData");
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
    ///     (MessageEvent value) =&gt; {...},
    ///     (InboundMessageEvent value) =&gt; {...},
    ///     (TemplateEvent value) =&gt; {...},
    ///     (ChannelEvent value) =&gt; {...},
    ///     (ContactEvent value) =&gt; {...},
    ///     (LinkEvent value) =&gt; {...},
    ///     (CallEvent value) =&gt; {...},
    ///     (AgentEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<MessageEvent, T> messageEvent,
        Func<InboundMessageEvent, T> inboundMessageEvent,
        Func<TemplateEvent, T> templateEvent,
        Func<ChannelEvent, T> channelEvent,
        Func<ContactEvent, T> contactEvent,
        Func<LinkEvent, T> linkEvent,
        Func<CallEvent, T> callEvent,
        Func<AgentEvent, T> agentEvent
    )
    {
        return this.Value switch
        {
            MessageEvent value => messageEvent(value),
            InboundMessageEvent value => inboundMessageEvent(value),
            TemplateEvent value => templateEvent(value),
            ChannelEvent value => channelEvent(value),
            ContactEvent value => contactEvent(value),
            LinkEvent value => linkEvent(value),
            CallEvent value => callEvent(value),
            AgentEvent value => agentEvent(value),
            _ => throw new SentInvalidDataException("Data did not match any variant of EventData"),
        };
    }

    public static implicit operator EventData(MessageEvent value) => new(value);

    public static implicit operator EventData(InboundMessageEvent value) => new(value);

    public static implicit operator EventData(TemplateEvent value) => new(value);

    public static implicit operator EventData(ChannelEvent value) => new(value);

    public static implicit operator EventData(ContactEvent value) => new(value);

    public static implicit operator EventData(LinkEvent value) => new(value);

    public static implicit operator EventData(CallEvent value) => new(value);

    public static implicit operator EventData(AgentEvent value) => new(value);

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
            throw new SentInvalidDataException("Data did not match any variant of EventData");
        }
        this.Switch(
            (messageEvent) => messageEvent.Validate(),
            (inboundMessageEvent) => inboundMessageEvent.Validate(),
            (templateEvent) => templateEvent.Validate(),
            (channelEvent) => channelEvent.Validate(),
            (contactEvent) => contactEvent.Validate(),
            (linkEvent) => linkEvent.Validate(),
            (callEvent) => callEvent.Validate(),
            (agentEvent) => agentEvent.Validate()
        );
    }

    public virtual bool Equals(EventData? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            MessageEvent _ => 0,
            InboundMessageEvent _ => 1,
            TemplateEvent _ => 2,
            ChannelEvent _ => 3,
            ContactEvent _ => 4,
            LinkEvent _ => 5,
            CallEvent _ => 6,
            AgentEvent _ => 7,
            _ => -1,
        };
    }
}

sealed class EventDataConverter : JsonConverter<EventData>
{
    public override EventData? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<MessageEvent>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<InboundMessageEvent>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<TemplateEvent>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ChannelEvent>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ContactEvent>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<LinkEvent>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<CallEvent>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<AgentEvent>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        EventData value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}
