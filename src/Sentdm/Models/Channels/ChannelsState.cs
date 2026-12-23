using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;
using Markets = Sentdm.Models.Channels.Markets;
using Sentdm.Models.Channels.Rcs;
using Sentdm.Models.Channels.Voice;
using Sentdm.Models.Channels.Whatsapp;

namespace Sentdm.Models.Channels;

/// <summary>
/// The channels a profile sends on. SMS is a list because a profile can send in
/// several markets; WhatsApp and RCS are single, because a profile has one business
/// account and one agent.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ChannelsState, ChannelsStateFromRaw>))]
public sealed record class ChannelsState : JsonModel
{
    /// <summary>
    /// Which customer these channels belong to — the key's own, or the profile named
    /// in x-profile-id.              Same reason the brand carries one: as the response
    /// to /v3/channels there is no other id in the document, and under x-profile-id
    /// this is the profile the call resolved to rather than the caller. Absent when
    /// nested inside a sender profile, whose own id already says whose they are.
    /// </summary>
    public string? CustomerID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "customer_id"
            );
        }
        init { this._rawData.Set("customer_id", value); }
    }

    /// <summary>
    /// One entry per MMS sender. Several senders can share a country. Empty when
    /// none.              Appears alongside sms rather than replacing an entry in
    /// it: the two are separate senders on the same number and a caller needs to
    /// see both — a market can be live for SMS while its MMS row is still provisioning,
    /// or MMS-incapable entirely because the market's sender-type SKU does not carry it.
    /// </summary>
    public IReadOnlyList<MmsMarket>? Mms {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<MmsMarket>>(
                "mms"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set<ImmutableArray<MmsMarket>?>(
                "mms",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// An RCS agent as its owner sees it: the order form back, plus where the submission
    /// stands.              Not RcsSenderResponse. That one is the admin projection
    /// and carries the pipeline we track about a customer's request — internalStatus,
    /// statusReason, isLaunched — and the S3 keys behind the assets. None of that
    /// is the customer's to read: an internal status is a note to ourselves, and
    /// an S3 key is a storage detail that would become a contract the moment it was
    /// published.              What is here is what the caller sent, in the names
    /// it sent them under, plus the three things only we can answer: the record's
    /// id, its status, and the number it sends from. So a read after a write shows
    /// the form as stored rather than as echoed.
    /// </summary>
    public ChannelsStateRcs? Rcs {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelsStateRcs>(
                "rcs"
            );
        }
        init { this._rawData.Set("rcs", value); }
    }

    public IReadOnlyList<Markets::ChannelMarket>? Sms {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Markets::ChannelMarket>>(
                "sms"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set<ImmutableArray<Markets::ChannelMarket>?>(
                "sms",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The numbers this profile carries phone calls on, one entry per number, or
    /// empty when none. Voice is per number like an SMS market is per country: each
    /// number is its own channel row, turned on and off on its own, and one of them
    /// is the line app-originated calls fall back to.
    /// </summary>
    public IReadOnlyList<VoiceNumber>? Voice {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<VoiceNumber>>(
                "voice"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set<ImmutableArray<VoiceNumber>?>(
                "voice",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Local WhatsApp status. An active row is ACTIVE. Otherwise, a missing account
    /// or             phone number ID means ACTION_NEEDED, and having both means PROVISIONING.
    /// </summary>
    public ChannelsStateWhatsapp? Whatsapp {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelsStateWhatsapp>(
                "whatsapp"
            );
        }
        init { this._rawData.Set("whatsapp", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CustomerID;
        foreach (var item in this.Mms ?? [])
        {
            item.Validate();
        }
        this.Rcs?.Validate();
        foreach (var item in this.Sms ?? [])
        {
            item.Validate();
        }
        foreach (var item in this.Voice ?? [])
        {
            item.Validate();
        }
        this.Whatsapp?.Validate();
    }

    public ChannelsState ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelsState (ChannelsState channelsState) : base(channelsState)
    {  }
    #pragma warning restore CS8618

    public ChannelsState (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelsState (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="ChannelsStateFromRaw.FromRawUnchecked"/>
    public static ChannelsState FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class ChannelsStateFromRaw : IFromRawJson<ChannelsState>
{
    /// <inheritdoc/>
    public ChannelsState FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>ChannelsState.FromRawUnchecked(rawData);
}

/// <summary>
/// An RCS agent as its owner sees it: the order form back, plus where the submission
/// stands.              Not RcsSenderResponse. That one is the admin projection and
/// carries the pipeline we track about a customer's request — internalStatus, statusReason,
/// isLaunched — and the S3 keys behind the assets. None of that is the customer's
/// to read: an internal status is a note to ourselves, and an S3 key is a storage
/// detail that would become a contract the moment it was published.
/// What is here is what the caller sent, in the names it sent them under, plus the
/// three things only we can answer: the record's id, its status, and the number
/// it sends from. So a read after a write shows the form as stored rather than as echoed.
/// </summary>
[JsonConverter(typeof(ChannelsStateRcsConverter))]
public record class ChannelsStateRcs : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public ChannelsStateRcs (RcsAgent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelsStateRcs (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="RcsAgent"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickAgent(out var value)) {
///     // `value` is of type `RcsAgent`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickAgent([NotNullWhen(true)] out RcsAgent? value)
    {
        value =this.Value as RcsAgent ;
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
///     (RcsAgent value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(Action<RcsAgent> agent, Action<JsonElement> jsonElement)
    {
        switch (this.Value)
        {
            case RcsAgent value:
                agent(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of ChannelsStateRcs");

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
///     (RcsAgent value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<RcsAgent, T> agent, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            RcsAgent value=>agent(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of ChannelsStateRcs")
        } ;
    }

    public static implicit operator ChannelsStateRcs (
        RcsAgent value
    )=> new(value) ;

    public static implicit operator ChannelsStateRcs (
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
            throw new SentInvalidDataException("Data did not match any variant of ChannelsStateRcs");
        }
        this.Switch((agent) => agent.Validate(), (_) => {});
    }

    public virtual bool Equals(ChannelsStateRcs? other)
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
        { RcsAgent _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class ChannelsStateRcsConverter : JsonConverter<ChannelsStateRcs?>
{
    public override ChannelsStateRcs? Read(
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
            var deserialized = JsonSerializer.Deserialize<RcsAgent>(element, options);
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
        ChannelsStateRcs? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// Local WhatsApp status. An active row is ACTIVE. Otherwise, a missing account
/// or             phone number ID means ACTION_NEEDED, and having both means PROVISIONING.
/// </summary>
[JsonConverter(typeof(ChannelsStateWhatsappConverter))]
public record class ChannelsStateWhatsapp : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public ChannelsStateWhatsapp (
        WhatsappChannel value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelsStateWhatsapp (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="WhatsappChannel"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickChannel(out var value)) {
///     // `value` is of type `WhatsappChannel`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickChannel([NotNullWhen(true)] out WhatsappChannel? value)
    {
        value =this.Value as WhatsappChannel ;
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
///     (WhatsappChannel value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<WhatsappChannel> channel, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case WhatsappChannel value:
                channel(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of ChannelsStateWhatsapp");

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
///     (WhatsappChannel value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<WhatsappChannel, T> channel, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            WhatsappChannel value=>channel(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of ChannelsStateWhatsapp")
        } ;
    }

    public static implicit operator ChannelsStateWhatsapp (
        WhatsappChannel value
    )=> new(value) ;

    public static implicit operator ChannelsStateWhatsapp (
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
            throw new SentInvalidDataException("Data did not match any variant of ChannelsStateWhatsapp");
        }
        this.Switch((channel) => channel.Validate(), (_) => {});
    }

    public virtual bool Equals(ChannelsStateWhatsapp? other)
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
        { WhatsappChannel _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class ChannelsStateWhatsappConverter : JsonConverter<ChannelsStateWhatsapp?>
{
    public override ChannelsStateWhatsapp? Read(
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
            var deserialized = JsonSerializer.Deserialize<WhatsappChannel>(element, options);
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
        ChannelsStateWhatsapp? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}