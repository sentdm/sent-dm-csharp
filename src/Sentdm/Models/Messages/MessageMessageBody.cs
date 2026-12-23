using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Messages;

/// <summary>
/// Structured message body format for database storage. Preserves channel-specific
/// components (header, header media, body, footer, buttons, MMS subject and media).
///              Persisted as the messageBody jsonb column on Messages. Every write
/// path goes through MessageUtils.MessageBodyJsonOptions, which writes nulls, so
/// the envelope shape is stable regardless of channel or status. Anything that rebuilds
/// this object field by field — the four IMessageBodyStrategy implementations and
/// MessageUtils.BuildSegmentBody — has to carry every member, or that member is silently
/// dropped on whichever path forgot it.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MessageMessageBody, MessageMessageBodyFromRaw>))]
public sealed record class MessageMessageBody : JsonModel
{
    public IReadOnlyList<MessageButton>? Buttons {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<MessageButton>>(
                "buttons"
            );
        }
        init {
            this._rawData.Set<ImmutableArray<MessageButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// How many RCS rich cards the message sent in its card message: one is a standalone
    /// card, more is a carousel. Null on every other message, and on a card message
    /// recorded before it was kept (RcsBillingUnits then counts CardMedia). CardMedia
    /// cannot say it, as a card needs no image.
    /// </summary>
    public int? CardCount {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
                "cardCount"
            );
        }
        init { this._rawData.Set("cardCount", value); }
    }

    /// <summary>
    /// The images and videos of the RCS rich cards a message sent, in card order;
    /// null on every other message. The cards' titles and descriptions are lines
    /// of Content and their suggestions are in Buttons, so history and the inbox
    /// show them as they show any message.              Not Media: a replay resends
    /// that as the request's attachments (MessageReplayCommandBuilder), which would
    /// turn a card's picture into an MMS attachment or a WhatsApp header on the
    /// next attempt.
    /// </summary>
    public IReadOnlyList<MessageMedia>? CardMedia {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<MessageMedia>>(
                "cardMedia"
            );
        }
        init {
            this._rawData.Set<ImmutableArray<MessageMedia>?>(
                "cardMedia",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public string? Content {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "content"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("content", value);
        }
    }

    /// <summary>
    /// WhatsApp only: what a contact submitted in a Flow, on the inbound message
    /// that carried it; null on every other message. Written once, when the inbound
    /// message is stored, so the outbound rebuilds never meet it.
    /// </summary>
    public FlowResponse? FlowResponse {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FlowResponse>(
                "flowResponse"
            );
        }
        init { this._rawData.Set("flowResponse", value); }
    }

    public string? Footer {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "footer"
            );
        }
        init { this._rawData.Set("footer", value); }
    }

    public string? Header {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "header"
            );
        }
        init { this._rawData.Set("header", value); }
    }

    /// <summary>
    /// The asset delivered on a media header, when the template has one.
    ///       Deliberately a separate field rather than part of Header: that is rendered
    /// *text* which RcsChannelOrchestrator prepends as a line of the body, so putting
    /// a URL there would leak a raw link into RCS and SMS transcripts. Keeping the
    /// asset out of the text means display surfaces can show the image while every
    /// text path stays clean.
    /// </summary>
    public HeaderMedia? HeaderMedia {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<HeaderMedia>(
                "headerMedia"
            );
        }
        init { this._rawData.Set("headerMedia", value); }
    }

    /// <summary>
    /// Media recorded with the message, including MMS attachments, RCS files and
    /// template media, and captured inbound attachments.              Persisted
    /// rather than derived because a resend and a curfew release rebuild the send
    /// from the stored row — MessageReplayCommandBuilder reads templateId and templateVariables
    /// and nothing else — so media that lives only on the original request would
    /// silently turn a replayed MMS into a text message.
    /// </summary>
    public IReadOnlyList<MessageMedia>? Media {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<MessageMedia>>(
                "media"
            );
        }
        init {
            this._rawData.Set<ImmutableArray<MessageMedia>?>(
                "media",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// MMS subject line. Null on every other channel.
    /// </summary>
    public string? Subject {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "subject"
            );
        }
        init { this._rawData.Set("subject", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Buttons ?? [])
        {
            item.Validate();
        }
        _ = this.CardCount;
        foreach (var item in this.CardMedia ?? [])
        {
            item.Validate();
        }
        _ = this.Content;
        this.FlowResponse?.Validate();
        _ = this.Footer;
        _ = this.Header;
        this.HeaderMedia?.Validate();
        foreach (var item in this.Media ?? [])
        {
            item.Validate();
        }
        _ = this.Subject;
    }

    public MessageMessageBody ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public MessageMessageBody (MessageMessageBody messageMessageBody) : base(
        messageMessageBody
    )
    {  }
    #pragma warning restore CS8618

    public MessageMessageBody (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    MessageMessageBody (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="MessageMessageBodyFromRaw.FromRawUnchecked"/>
    public static MessageMessageBody FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class MessageMessageBodyFromRaw : IFromRawJson<MessageMessageBody>
{
    /// <inheritdoc/>
    public MessageMessageBody FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>MessageMessageBody.FromRawUnchecked(rawData);
}

/// <summary>
/// WhatsApp only: what a contact submitted in a Flow, on the inbound message that
/// carried it; null on every other message. Written once, when the inbound message
/// is stored, so the outbound rebuilds never meet it.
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
        SentDmServicesCommonEntitiesMessageFlowResponse value,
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
/// type <see cref="SentDmServicesCommonEntitiesMessageFlowResponse"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSentDmServicesCommonEntitiesMessage(out var value)) {
///     // `value` is of type `SentDmServicesCommonEntitiesMessageFlowResponse`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSentDmServicesCommonEntitiesMessage(
        [NotNullWhen(true)] out SentDmServicesCommonEntitiesMessageFlowResponse? value
    )
    {
        value =this.Value as SentDmServicesCommonEntitiesMessageFlowResponse ;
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
///     (SentDmServicesCommonEntitiesMessageFlowResponse value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<SentDmServicesCommonEntitiesMessageFlowResponse> sentDmServicesCommonEntitiesMessage,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case SentDmServicesCommonEntitiesMessageFlowResponse value:
                sentDmServicesCommonEntitiesMessage(value);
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
///     (SentDmServicesCommonEntitiesMessageFlowResponse value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<SentDmServicesCommonEntitiesMessageFlowResponse, T> sentDmServicesCommonEntitiesMessage,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            SentDmServicesCommonEntitiesMessageFlowResponse value=>sentDmServicesCommonEntitiesMessage(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of FlowResponse")
        } ;
    }

    public static implicit operator FlowResponse (
        SentDmServicesCommonEntitiesMessageFlowResponse value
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
        this.Switch((sentDmServicesCommonEntitiesMessage) => sentDmServicesCommonEntitiesMessage.Validate(),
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
            SentDmServicesCommonEntitiesMessageFlowResponse _=>0,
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
            var deserialized = JsonSerializer.Deserialize<SentDmServicesCommonEntitiesMessageFlowResponse>(element, options);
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
/// The answers to a WhatsApp Flow, with the message the contact answered. The answers
/// are kept as WhatsApp returned them, keyed by the Flow's own field names, which
/// only the customer who built the Flow knows the meaning of.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<SentDmServicesCommonEntitiesMessageFlowResponse, SentDmServicesCommonEntitiesMessageFlowResponseFromRaw>))]
public sealed record class SentDmServicesCommonEntitiesMessageFlowResponse : JsonModel
{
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

    /// <summary>
    /// The Flow the message's button opened, as the message recorded it.
    /// </summary>
    public string? FlowID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "flowId"
            );
        }
        init { this._rawData.Set("flowId", value); }
    }

    /// <summary>
    /// The message whose Flow was submitted; null when the reply names none this
    /// customer sent.
    /// </summary>
    public string? InReplyTo {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "inReplyTo"
            );
        }
        init { this._rawData.Set("inReplyTo", value); }
    }

    /// <summary>
    /// The template that message was sent from.
    /// </summary>
    public string? TemplateID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "templateId"
            );
        }
        init { this._rawData.Set("templateId", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Answers;
        _ = this.FlowID;
        _ = this.InReplyTo;
        _ = this.TemplateID;
    }

    public SentDmServicesCommonEntitiesMessageFlowResponse ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SentDmServicesCommonEntitiesMessageFlowResponse (
        SentDmServicesCommonEntitiesMessageFlowResponse sentDmServicesCommonEntitiesMessageFlowResponse
    ) : base(sentDmServicesCommonEntitiesMessageFlowResponse)
    {  }
    #pragma warning restore CS8618

    public SentDmServicesCommonEntitiesMessageFlowResponse (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    SentDmServicesCommonEntitiesMessageFlowResponse (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="SentDmServicesCommonEntitiesMessageFlowResponseFromRaw.FromRawUnchecked"/>
    public static SentDmServicesCommonEntitiesMessageFlowResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class SentDmServicesCommonEntitiesMessageFlowResponseFromRaw : IFromRawJson<SentDmServicesCommonEntitiesMessageFlowResponse>
{
    /// <inheritdoc/>
    public SentDmServicesCommonEntitiesMessageFlowResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>SentDmServicesCommonEntitiesMessageFlowResponse.FromRawUnchecked(rawData);
}/// <summary>
/// The asset delivered on a media header, when the template has one.
///   Deliberately a separate field rather than part of Header: that is rendered
/// *text* which RcsChannelOrchestrator prepends as a line of the body, so putting
/// a URL there would leak a raw link into RCS and SMS transcripts. Keeping the asset
/// out of the text means display surfaces can show the image while every text path
/// stays clean.
/// </summary>
[JsonConverter(typeof(HeaderMediaConverter))]
public record class HeaderMedia : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public HeaderMedia (MessageHeaderMedia value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public HeaderMedia (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="MessageHeaderMedia"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickMessage(out var value)) {
///     // `value` is of type `MessageHeaderMedia`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickMessage(
        [NotNullWhen(true)] out MessageHeaderMedia? value
    )
    {
        value =this.Value as MessageHeaderMedia ;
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
///     (MessageHeaderMedia value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<MessageHeaderMedia> message, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case MessageHeaderMedia value:
                message(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of HeaderMedia");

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
///     (MessageHeaderMedia value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<MessageHeaderMedia, T> message, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            MessageHeaderMedia value=>message(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of HeaderMedia")
        } ;
    }

    public static implicit operator HeaderMedia (
        MessageHeaderMedia value
    )=> new(value) ;

    public static implicit operator HeaderMedia (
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
            throw new SentInvalidDataException("Data did not match any variant of HeaderMedia");
        }
        this.Switch((message) => message.Validate(), (_) => {});
    }

    public virtual bool Equals(HeaderMedia? other)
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
        { MessageHeaderMedia _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class HeaderMediaConverter : JsonConverter<HeaderMedia?>
{
    public override HeaderMedia? Read(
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
            var deserialized = JsonSerializer.Deserialize<MessageHeaderMedia>(element, options);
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
        Utf8JsonWriter writer, HeaderMedia? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}