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
/// Message response for v3 API — same shape as v2 with snake_case JSON conventions.
///              The shape of a message that was sent immediately: it never has a
/// scheduled_at key. A message that is or was held for a later instant is a ScheduledMessageResponse,
/// and the endpoint decides which of the two to answer with. From always returns
/// this type.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Message, MessageFromRaw>))]
public sealed record class Message : JsonModel
{
    public string? ID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "id"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("id", value);
        }
    }

    public double? ActiveContactPrice {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>(
                "active_contact_price"
            );
        }
        init { this._rawData.Set("active_contact_price", value); }
    }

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

    public string? ContactID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "contact_id"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("contact_id", value);
        }
    }

    public DateTimeOffset? CreatedAt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>(
                "created_at"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("created_at", value);
        }
    }

    public string? CustomerID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "customer_id"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("customer_id", value);
        }
    }

    public string? Direction {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "direction"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("direction", value);
        }
    }

    public IReadOnlyList<MessageStatusEvent>? Events {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<MessageStatusEvent>>(
                "events"
            );
        }
        init {
            this._rawData.Set<ImmutableArray<MessageStatusEvent>?>(
                "events",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Structured message body format for database storage. Preserves channel-specific
    /// components (header, header media, body, footer, buttons, MMS subject and media).
    ///              Persisted as the messageBody jsonb column on Messages. Every
    /// write path goes through MessageUtils.MessageBodyJsonOptions, which writes
    /// nulls, so the envelope shape is stable regardless of channel or status. Anything
    /// that rebuilds this object field by field — the four IMessageBodyStrategy
    /// implementations and MessageUtils.BuildSegmentBody — has to carry every member,
    /// or that member is silently dropped on whichever path forgot it.
    /// </summary>
    public MessageBody? MessageBody {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MessageBody>(
                "message_body"
            );
        }
        init { this._rawData.Set("message_body", value); }
    }

    /// <summary>
    /// When this message is another send of a message you sent earlier, the id of
    /// that original message; null for every other message. Always the first message,
    /// however many sends lie between them.
    /// </summary>
    public string? ParentMessageID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "parent_message_id"
            );
        }
        init { this._rawData.Set("parent_message_id", value); }
    }

    public string? Phone {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "phone"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("phone", value);
        }
    }

    public string? PhoneInternational {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "phone_international"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("phone_international", value);
        }
    }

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
    /// A human-readable sentence for reason_code, for example "Insufficient balance".
    /// Omitted whenever reason_code is.
    /// </summary>
    public string? Reason {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "reason"
            );
        }
        init { this._rawData.Set("reason", value); }
    }

    /// <summary>
    /// Why the message is at its current status, as a stable platform code such
    /// as DELIVERY_007, BUSINESS_003 or DELIVERY_003. Present when the current status
    /// is FAILED, FILTERED or BLOCKED and the lifecycle was loaded; omitted otherwise.
    /// Switch on this rather than on reason: the code is stable, the wording may
    /// be improved. It is the platform's classification of the outcome, never a
    /// carrier or vendor code.
    /// </summary>
    public string? ReasonCode {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "reason_code"
            );
        }
        init { this._rawData.Set("reason_code", value); }
    }

    public string? RegionCode {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "region_code"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("region_code", value);
        }
    }

    /// <summary>
    /// UTC release time when the message was scheduled. Omitted for immediate sends.
    /// </summary>
    public DateTimeOffset? ScheduledAt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>(
                "scheduled_at"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("scheduled_at", value);
        }
    }

    public string? Status {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "status"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("status", value);
        }
    }

    public string? TemplateCategory {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "template_category"
            );
        }
        init { this._rawData.Set("template_category", value); }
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

    public string? TemplateName {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "template_name"
            );
        }
        init { this._rawData.Set("template_name", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.ActiveContactPrice;
        _ = this.Channel;
        _ = this.ContactID;
        _ = this.CreatedAt;
        _ = this.CustomerID;
        _ = this.Direction;
        foreach (var item in this.Events ?? [])
        {
            item.Validate();
        }
        this.MessageBody?.Validate();
        _ = this.ParentMessageID;
        _ = this.Phone;
        _ = this.PhoneInternational;
        _ = this.Price;
        _ = this.Reason;
        _ = this.ReasonCode;
        _ = this.RegionCode;
        _ = this.ScheduledAt;
        _ = this.Status;
        _ = this.TemplateCategory;
        _ = this.TemplateID;
        _ = this.TemplateName;
    }

    public Message ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public Message (Message message) : base(message)
    {  }
    #pragma warning restore CS8618

    public Message (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    Message (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="MessageFromRaw.FromRawUnchecked"/>
    public static Message FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class MessageFromRaw : IFromRawJson<Message>
{
    /// <inheritdoc/>
    public Message FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>Message.FromRawUnchecked(rawData);
}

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
[JsonConverter(typeof(MessageBodyConverter))]
public record class MessageBody : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public MessageBody (MessageMessageBody value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageBody (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="MessageMessageBody"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickMessageBody(out var value)) {
///     // `value` is of type `MessageMessageBody`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickMessageBody(
        [NotNullWhen(true)] out MessageMessageBody? value
    )
    {
        value =this.Value as MessageMessageBody ;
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
///     (MessageMessageBody value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<MessageMessageBody> messageBody, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case MessageMessageBody value:
                messageBody(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of MessageBody");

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
///     (MessageMessageBody value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<MessageMessageBody, T> messageBody, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            MessageMessageBody value=>messageBody(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of MessageBody")
        } ;
    }

    public static implicit operator MessageBody (
        MessageMessageBody value
    )=> new(value) ;

    public static implicit operator MessageBody (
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
            throw new SentInvalidDataException("Data did not match any variant of MessageBody");
        }
        this.Switch((messageBody) => messageBody.Validate(), (_) => {});
    }

    public virtual bool Equals(MessageBody? other)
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
        { MessageMessageBody _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class MessageBodyConverter : JsonConverter<MessageBody?>
{
    public override MessageBody? Read(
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
            var deserialized = JsonSerializer.Deserialize<MessageMessageBody>(element, options);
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
        Utf8JsonWriter writer, MessageBody? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}