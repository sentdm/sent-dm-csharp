using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.SenderProfiles;

/// <summary>
/// The channels the profile sends on. Each is independently the profile's own or
/// absent — none can be inherited, so none carries a mode and presence is the whole
/// of the request.              A profile can send SMS in several markets, but create
/// takes one — the market it starts in. Further markets are added through POST /v3/channels/sms
/// with x-profile-id, and a read returns them all as a list. Create stays singular
/// permanently rather than being a list that accepts one entry: the constraint is
/// in the type, and there is no later widening to break the contract.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<SenderProfileSenderProfileChannels, SenderProfileSenderProfileChannelsFromRaw>))]
public sealed record class SenderProfileSenderProfileChannels : JsonModel
{
    public Rcs? Rcs {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Rcs>(
                "rcs"
            );
        }
        init { this._rawData.Set("rcs", value); }
    }

    /// <summary>
    /// The market this profile starts sending SMS in — one country and number_type,
    /// which is also what the compliance block is answering for. Omit for a profile
    /// with no SMS sender of its own.
    /// </summary>
    public Sms? Sms {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Sms>(
                "sms"
            );
        }
        init { this._rawData.Set("sms", value); }
    }

    /// <summary>
    /// The profile's own WhatsApp Business Account, named by the two identifiers
    /// the organization cannot answer for you.              No mode: a profile's
    /// WABA is its own or it has none. Sharing the organization's would mean sharing
    /// its inbox and its throughput, which makes the two indistinguishable to a recipient
    /// — so inheriting is not offered rather than refused.              Everything
    /// derivable is derived. Whenever this block is present, the solution the account
    /// arrived through, the client business portfolio that owns it, the access token
    /// and that token's expiry are all resolved from the organization by IPartnerSolutionService.ResolveAccountCredentialsAsync
    /// — the first two off the org's shared-account listing, the token minted against
    /// the org's own solution. They were previously asked for and are no longer
    /// accepted: solution_id and owner_business_id are Meta's answer about provenance,
    /// so taking them from the caller let a request assert a partnership Meta disagreed
    /// with, and the listing has to be consulted regardless because it is what proves
    /// the account is one this organization may reach.              No access token,
    /// and there never was one here: it is minted per client business portfolio and
    /// rotates roughly every sixty days, so a pasted value would be stale before
    /// it was useful. Asking a customer to mint a System User token in Meta Business
    /// Manager is skilled work in a console they were never meant to see, and it
    /// would say nothing about which solution the account came from or when it is revoked.
    /// </summary>
    public Whatsapp? Whatsapp {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Whatsapp>(
                "whatsapp"
            );
        }
        init { this._rawData.Set("whatsapp", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Rcs?.Validate();
        this.Sms?.Validate();
        this.Whatsapp?.Validate();
    }

    public SenderProfileSenderProfileChannels ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SenderProfileSenderProfileChannels (
        SenderProfileSenderProfileChannels senderProfileSenderProfileChannels
    ) : base(senderProfileSenderProfileChannels)
    {  }
    #pragma warning restore CS8618

    public SenderProfileSenderProfileChannels (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    SenderProfileSenderProfileChannels (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="SenderProfileSenderProfileChannelsFromRaw.FromRawUnchecked"/>
    public static SenderProfileSenderProfileChannels FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class SenderProfileSenderProfileChannelsFromRaw : IFromRawJson<SenderProfileSenderProfileChannels>
{
    /// <inheritdoc/>
    public SenderProfileSenderProfileChannels FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>SenderProfileSenderProfileChannels.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(RcsConverter))]
public record class Rcs : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Rcs (JsonElement element)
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
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="JsonElement"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickJsonElement1(out var value)) {
///     // `value` is of type `JsonElement`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickJsonElement1([NotNullWhen(true)] out JsonElement? value)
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
/// if (instance.TryPickJsonElement2(out var value)) {
///     // `value` is of type `JsonElement`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickJsonElement2([NotNullWhen(true)] out JsonElement? value)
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
///     (JsonElement value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<JsonElement> jsonElement,
        Action<JsonElement> jsonElement1,
        Action<JsonElement> jsonElement2
    )
    {
        switch (this.Value)
        {
            case JsonElement value:
                jsonElement(value);
                break;
            case JsonElement value:
                jsonElement1(value);
                break;
            case JsonElement value:
                jsonElement2(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Rcs");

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
///     (JsonElement value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<JsonElement, T> jsonElement,
        Func<JsonElement, T> jsonElement1,
        Func<JsonElement, T> jsonElement2
    )
    {
        return this.Value switch
        {
            JsonElement value=>jsonElement(value),
            JsonElement value=>jsonElement1(value),
            JsonElement value=>jsonElement2(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Rcs")
        } ;
    }

    public static implicit operator Rcs (JsonElement value)=> new(value) ;

    public static implicit operator Rcs (JsonElement value)=> new(value) ;

    public static implicit operator Rcs (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Rcs");
        }
    }

    public virtual bool Equals(Rcs? other)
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
        { JsonElement _=>0, JsonElement _=>1, JsonElement _=>2, _ =>-1 } ;
    }
}sealed class RcsConverter : JsonConverter<Rcs?>
{
    public override Rcs? Read(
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
        Utf8JsonWriter writer, Rcs? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// The market this profile starts sending SMS in — one country and number_type, which
/// is also what the compliance block is answering for. Omit for a profile with no
/// SMS sender of its own.
/// </summary>
[JsonConverter(typeof(SmsConverter))]
public record class Sms : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Sms (SenderProfileSms value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Sms (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="SenderProfileSms"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSenderProfile(out var value)) {
///     // `value` is of type `SenderProfileSms`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSenderProfile(
        [NotNullWhen(true)] out SenderProfileSms? value
    )
    {
        value =this.Value as SenderProfileSms ;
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
///     (SenderProfileSms value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<SenderProfileSms> senderProfile, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case SenderProfileSms value:
                senderProfile(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Sms");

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
///     (SenderProfileSms value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<SenderProfileSms, T> senderProfile, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            SenderProfileSms value=>senderProfile(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Sms")
        } ;
    }

    public static implicit operator Sms (SenderProfileSms value)=> new(value) ;

    public static implicit operator Sms (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Sms");
        }
        this.Switch((senderProfile) => senderProfile.Validate(), (_) => {});
    }

    public virtual bool Equals(Sms? other)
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
        { SenderProfileSms _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class SmsConverter : JsonConverter<Sms?>
{
    public override Sms? Read(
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
            var deserialized = JsonSerializer.Deserialize<SenderProfileSms>(element, options);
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
        Utf8JsonWriter writer, Sms? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// The profile's own WhatsApp Business Account, named by the two identifiers the
/// organization cannot answer for you.              No mode: a profile's WABA is
/// its own or it has none. Sharing the organization's would mean sharing its inbox
/// and its throughput, which makes the two indistinguishable to a recipient — so
/// inheriting is not offered rather than refused.              Everything derivable
/// is derived. Whenever this block is present, the solution the account arrived through,
/// the client business portfolio that owns it, the access token and that token's
/// expiry are all resolved from the organization by IPartnerSolutionService.ResolveAccountCredentialsAsync
/// — the first two off the org's shared-account listing, the token minted against
/// the org's own solution. They were previously asked for and are no longer accepted:
/// solution_id and owner_business_id are Meta's answer about provenance, so taking
/// them from the caller let a request assert a partnership Meta disagreed with,
/// and the listing has to be consulted regardless because it is what proves the
/// account is one this organization may reach.              No access token, and
/// there never was one here: it is minted per client business portfolio and rotates
/// roughly every sixty days, so a pasted value would be stale before it was useful.
/// Asking a customer to mint a System User token in Meta Business Manager is skilled
/// work in a console they were never meant to see, and it would say nothing about
/// which solution the account came from or when it is revoked.
/// </summary>
[JsonConverter(typeof(WhatsappConverter))]
public record class Whatsapp : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Whatsapp (SenderProfileWhatsapp value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Whatsapp (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="SenderProfileWhatsapp"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSenderProfile(out var value)) {
///     // `value` is of type `SenderProfileWhatsapp`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSenderProfile(
        [NotNullWhen(true)] out SenderProfileWhatsapp? value
    )
    {
        value =this.Value as SenderProfileWhatsapp ;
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
///     (SenderProfileWhatsapp value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<SenderProfileWhatsapp> senderProfile,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case SenderProfileWhatsapp value:
                senderProfile(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Whatsapp");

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
///     (SenderProfileWhatsapp value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<SenderProfileWhatsapp, T> senderProfile,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            SenderProfileWhatsapp value=>senderProfile(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Whatsapp")
        } ;
    }

    public static implicit operator Whatsapp (
        SenderProfileWhatsapp value
    )=> new(value) ;

    public static implicit operator Whatsapp (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Whatsapp");
        }
        this.Switch((senderProfile) => senderProfile.Validate(), (_) => {});
    }

    public virtual bool Equals(Whatsapp? other)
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
        { SenderProfileWhatsapp _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class WhatsappConverter : JsonConverter<Whatsapp?>
{
    public override Whatsapp? Read(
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
            var deserialized = JsonSerializer.Deserialize<SenderProfileWhatsapp>(element, options);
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
        Utf8JsonWriter writer, Whatsapp? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}