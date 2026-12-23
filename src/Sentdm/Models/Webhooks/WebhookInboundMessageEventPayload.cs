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
/// Body of a message.received event. Delivered when a contact messages one of your numbers.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<WebhookInboundMessageEventPayload, WebhookInboundMessageEventPayloadFromRaw>))]
public sealed record class WebhookInboundMessageEventPayload : JsonModel
{
    /// <summary>
    /// The contact's number in E.164 format, meaning the number the message came from.
    /// </summary>
    public required string InboundNumber {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "inbound_number"
            );
        }
        init { this._rawData.Set("inbound_number", value); }
    }

    /// <summary>
    /// When the message was received, in UTC (yyyy-MM-ddTHH:mm:ssZ).
    /// </summary>
    public required string ReceivedAt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "received_at"
            );
        }
        init { this._rawData.Set("received_at", value); }
    }

    /// <summary>
    /// The account the message belongs to.
    /// </summary>
    public string? AccountID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "account_id"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("account_id", value);
        }
    }

    /// <summary>
    /// The channel the message arrived on, for example sms or mms.
    /// </summary>
    public string? Channel {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "channel"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("channel", value);
        }
    }

    /// <summary>
    /// The currency of price: always USD. Sent with price and omitted without it.
    /// </summary>
    public string? Currency {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "currency"
            );
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// WhatsApp only: what the contact submitted in a Flow. Omitted on every other
    /// message, so their payloads keep the shape they have always had.
    /// </summary>
    public FlowResponse? FlowResponse {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FlowResponse>(
                "flow_response"
            );
        }
        init { this._rawData.Set("flow_response", value); }
    }

    /// <summary>
    /// Attachments the contact sent, present only on channels that carry them (mms
    /// today) and omitted otherwise. Some inbound MMS routes forward text only: their
    /// attachments are unavailable both here and on the stored message.
    ///      Each url points at the carrier's own copy of the file — sent.dm records
    /// where the attachment is, not the attachment itself. The link is unauthenticated
    /// and expires on the carrier's schedule, which differs between them: assume
    /// days, not months. Download what you need on receipt; re-reading the message
    /// through GET /v3/messages/{id} returns the same stored link, not a fresh one,
    /// so once it lapses the entry remains with whatever the carrier declared about
    /// the file but the file is no longer reachable.
    /// </summary>
    public IReadOnlyList<InboundMedia>? Media {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<InboundMedia>>(
                "media"
            );
        }
        init {
            this._rawData.Set<ImmutableArray<InboundMedia>?>(
                "media",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The inbound message.
    /// </summary>
    public string? MessageID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "message_id"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("message_id", value);
        }
    }

    /// <summary>
    /// Your number in E.164 format, meaning the number the message was addressed to.
    /// </summary>
    public string? OutboundNumber {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "outbound_number"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("outbound_number", value);
        }
    }

    /// <summary>
    /// What receiving this message was charged, in USD. Omitted when it cost nothing.
    /// </summary>
    public double? Price {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>(
                "price"
            );
        }
        init { this._rawData.Set("price", value); }
    }

    /// <summary>
    /// The ad the contact tapped to start the conversation, present only on whatsapp
    /// messages sent from a Click to WhatsApp ad and omitted entirely otherwise.
    ///              This is Meta's referral object passed through unchanged, with
    /// Meta's field names and nesting: source_url, source_id, source_type, headline,
    /// body, media_type, image_url (image ads), video_url and thumbnail_url (video
    /// ads), ctwa_clid and welcome_message.text. Which fields appear is Meta's decision:
    /// ctwa_clid in particular is not sent for ads shown in WhatsApp Status, so treat
    /// every field as optional.
    /// </summary>
    public Referral? Referral {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Referral>(
                "referral"
            );
        }
        init { this._rawData.Set("referral", value); }
    }

    /// <summary>
    /// The segments Price was charged for: always 1 for a received message. Omitted
    /// with             price.
    /// </summary>
    public int? Segments {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
                "segments"
            );
        }
        init { this._rawData.Set("segments", value); }
    }

    /// <summary>
    /// The Sent agent whose conversation this reply arrived in, when the contact
    /// is in one, as on the messages it sent. Absent otherwise.
    /// </summary>
    public string? SentAgentID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "sent_agent_id"
            );
        }
        init { this._rawData.Set("sent_agent_id", value); }
    }

    /// <summary>
    /// The conversation (agent × contact) the reply belongs to, when it belongs
    /// to one.
    /// </summary>
    public string? SentInstanceID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "sent_instance_id"
            );
        }
        init { this._rawData.Set("sent_instance_id", value); }
    }

    /// <summary>
    /// The message body. Sent as null when the inbound message carried no text, for
    /// example a media-only message. The field is always present, so read it and
    /// check for null rather than checking whether the key exists.
    /// </summary>
    public string? Text {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "text"
            );
        }
        init { this._rawData.Set("text", value); }
    }

    /// <summary>
    /// When the message was received, in UTC (yyyy-MM-ddTHH:mm:ssZ). Same value
    /// as ReceivedAt, kept for envelope consistency with outbound events.
    /// </summary>
    public string? UpdatedAt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "updated_at"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("updated_at", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.InboundNumber;
        _ = this.ReceivedAt;
        _ = this.AccountID;
        _ = this.Channel;
        _ = this.Currency;
        this.FlowResponse?.Validate();
        foreach (var item in this.Media ?? [])
        {
            item.Validate();
        }
        _ = this.MessageID;
        _ = this.OutboundNumber;
        _ = this.Price;
        this.Referral?.Validate();
        _ = this.Segments;
        _ = this.SentAgentID;
        _ = this.SentInstanceID;
        _ = this.Text;
        _ = this.UpdatedAt;
    }

    public WebhookInboundMessageEventPayload ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public WebhookInboundMessageEventPayload (
        WebhookInboundMessageEventPayload webhookInboundMessageEventPayload
    ) : base(webhookInboundMessageEventPayload)
    {  }
    #pragma warning restore CS8618

    public WebhookInboundMessageEventPayload (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    WebhookInboundMessageEventPayload (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="WebhookInboundMessageEventPayloadFromRaw.FromRawUnchecked"/>
    public static WebhookInboundMessageEventPayload FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class WebhookInboundMessageEventPayloadFromRaw : IFromRawJson<WebhookInboundMessageEventPayload>
{
    /// <inheritdoc/>
    public WebhookInboundMessageEventPayload FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>WebhookInboundMessageEventPayload.FromRawUnchecked(rawData);
}

/// <summary>
/// WhatsApp only: what the contact submitted in a Flow. Omitted on every other message,
/// so their payloads keep the shape they have always had.
/// </summary>
[JsonConverter(typeof(FlowResponseConverter))]
public record class FlowResponse : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public FlowResponse (
        SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public FlowResponse (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(out var value)) {
///     // `value` is of type `SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(
        [NotNullWhen(true)] out SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload? value
    )
    {
        value =this.Value as SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload ;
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
///     (SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload> sentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload value:
                sentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of FlowResponse");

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
///     (SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload, T> sentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload value=>sentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of FlowResponse")
        } ;
    }

    public static implicit operator FlowResponse (
        SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload value
    )=> new(value) ;

    public static implicit operator FlowResponse (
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
            throw new SentInvalidDataException("Data did not match any variant of FlowResponse");
        }
        this.Switch((sentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload) => sentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload.Validate(),
        (_) => {});
    }

    public virtual bool Equals(FlowResponse? other)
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
        {
            SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload _=>0,
            JsonElement _=>1,
            _ =>-1
        } ;
    }
}sealed class FlowResponseConverter : JsonConverter<FlowResponse?>
{
    public override FlowResponse? Read(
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
            var deserialized = JsonSerializer.Deserialize<SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload>(element, options);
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
        FlowResponse? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// The answers to a WhatsApp Flow and the message whose Flow was submitted.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload, SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayloadFromRaw>))]
public sealed record class SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload : JsonModel
{
    /// <summary>
    /// The answers as WhatsApp returns them, keyed by the Flow's own field names.
    /// </summary>
    public JsonElement? Answers {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>(
                "answers"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("answers", value);
        }
    }

    public string? FlowID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "flow_id"
            );
        }
        init { this._rawData.Set("flow_id", value); }
    }

    /// <summary>
    /// The Sent message whose Flow was submitted; null when the reply names none
    /// this account sent.
    /// </summary>
    public string? InReplyTo {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "in_reply_to"
            );
        }
        init { this._rawData.Set("in_reply_to", value); }
    }

    public string? TemplateID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "template_id"
            );
        }
        init { this._rawData.Set("template_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Answers;
        _ = this.FlowID;
        _ = this.InReplyTo;
        _ = this.TemplateID;
    }

    public SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload (

    )
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload (
        SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload sentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
    ) : base(
        sentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload
    )
    {  }
    #pragma warning restore CS8618

    public SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayloadFromRaw.FromRawUnchecked"/>
    public static SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayloadFromRaw : IFromRawJson<SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload>
{
    /// <inheritdoc/>
    public SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>SentDmServicesCommonServicesWebhooksContractsInboundFlowResponseWebhookPayload.FromRawUnchecked(rawData);
}/// <summary>
/// The ad the contact tapped to start the conversation, present only on whatsapp
/// messages sent from a Click to WhatsApp ad and omitted entirely otherwise.
///          This is Meta's referral object passed through unchanged, with Meta's
/// field names and nesting: source_url, source_id, source_type, headline, body,
/// media_type, image_url (image ads), video_url and thumbnail_url (video ads), ctwa_clid
/// and welcome_message.text. Which fields appear is Meta's decision: ctwa_clid in
/// particular is not sent for ads shown in WhatsApp Status, so treat every field
/// as optional.
/// </summary>
[JsonConverter(typeof(ReferralConverter))]
public record class Referral : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Referral (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="JsonElement"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSystemTextJsonJsonElement(out var value)) {
///     // `value` is of type `JsonElement`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSystemTextJsonJsonElement(
        [NotNullWhen(true)] out JsonElement? value
    )
    {
        value =this.Value as JsonElement? ;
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
///     (JsonElement value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<JsonElement> systemTextJsonJsonElement,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case JsonElement value:
                systemTextJsonJsonElement(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Referral");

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
///     (JsonElement value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<JsonElement, T> systemTextJsonJsonElement,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            JsonElement value=>systemTextJsonJsonElement(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Referral")
        } ;
    }

    public static implicit operator Referral (JsonElement value)=> new(value) ;

    public static implicit operator Referral (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Referral");
        }
    }

    public virtual bool Equals(Referral? other)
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
        { JsonElement _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class ReferralConverter : JsonConverter<Referral?>
{
    public override Referral? Read(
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
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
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
        Utf8JsonWriter writer, Referral? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}