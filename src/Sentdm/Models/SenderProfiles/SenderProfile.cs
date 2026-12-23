using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Channels;
using Sentdm.Models.Channels.Sms;

namespace Sentdm.Models.SenderProfiles;

/// <summary>
/// A sender profile as the API reports it — the same document the create call accepts,
/// plus the read-only facts it cannot: each market's status and what it still owes.
///              No status at the profile, brand or campaign level. Brand and campaign
/// are identity, and identity has no lifecycle. What has one is the registration
/// of a sender in a market, and the approval of a channel — so status lives there,
/// where it says which specific thing is blocked rather than flattening several
/// answers into one.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<SenderProfile, SenderProfileFromRaw>))]
public sealed record class SenderProfile : JsonModel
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

    /// <summary>
    /// Why no agent was made from agent_template_id, when the profile was created
    /// and the agent could not be: the profile stands, and the agent can be made
    /// with POST /v3/agents and template_id.
    /// </summary>
    public string? AgentError {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "agent_error"
            );
        }
        init { this._rawData.Set("agent_error", value); }
    }

    /// <summary>
    /// The draft agent made from agent_template_id when the profile was created.
    /// Only on that answer, and left out when none was asked for.
    /// </summary>
    public string? AgentID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "agent_id"
            );
        }
        init { this._rawData.Set("agent_id", value); }
    }

    /// <summary>
    /// The API key for this profile.              Returned by create and by nothing
    /// else. It is shown once; a read that repeated it would turn every profile
    /// list into a credential dump and put the key into any log or cache that keeps
    /// a response body.              Omitted rather than null on a read. A key field
    /// that is always present and always empty suggests it could be populated, which
    /// is an invitation to populate it; absent says there is nothing to look for.
    /// Doing it with a serializer condition rather than a second response type keeps
    /// create and read on one shape, which is what stops them drifting.
    /// </summary>
    public string? ApiKey {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "api_key"
            );
        }
        init { this._rawData.Set("api_key", value); }
    }

    /// <summary>
    /// inherit: true for organization billing. False for both profile-only billing
    /// and profile billing with organization fallback.
    /// </summary>
    public SenderProfileBilling? Billing {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SenderProfileBilling>(
                "billing"
            );
        }
        init { this._rawData.Set("billing", value); }
    }

    /// <summary>
    /// The channels a profile sends on. SMS is a list because a profile can send
    /// in several markets; WhatsApp and RCS are single, because a profile has one
    /// business account and one agent.
    /// </summary>
    public SenderProfileChannels? Channels {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SenderProfileChannels>(
                "channels"
            );
        }
        init { this._rawData.Set("channels", value); }
    }

    /// <summary>
    /// Brand, campaign, and compliance documents lifted from all SMS markets to the
    /// profile root, so a caller finds everything in one place rather than walking
    /// channels.sms[n].compliance. Per-market compliance is always null in profile
    /// responses after the lift. Profile lists can include brands and campaigns
    /// but omit documents.
    /// </summary>
    public SenderProfileCompliance? Compliance {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SenderProfileCompliance>(
                "compliance"
            );
        }
        init { this._rawData.Set("compliance", value); }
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

    public string? Description {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "description"
            );
        }
        init { this._rawData.Set("description", value); }
    }

    public string? Name {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "name"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("name", value);
        }
    }

    /// <summary>
    /// Who is notified about this profile's events: ORGANIZATION, SENDER_PROFILE,
    /// or ORGANIZATION_AND_SENDER_PROFILE. Always present — a profile that never
    /// chose reports as ORGANIZATION, the value a create would send to get the default behaviour.
    /// </summary>
    public string? Notifications {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "notifications"
            );
        }
        init { this._rawData.Set("notifications", value); }
    }

    public string? OrganizationID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "organization_id"
            );
        }
        init { this._rawData.Set("organization_id", value); }
    }

    public string? ShortName {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "short_name"
            );
        }
        init { this._rawData.Set("short_name", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.AgentError;
        _ = this.AgentID;
        _ = this.ApiKey;
        this.Billing?.Validate();
        this.Channels?.Validate();
        this.Compliance?.Validate();
        _ = this.CreatedAt;
        _ = this.Description;
        _ = this.Name;
        _ = this.Notifications;
        _ = this.OrganizationID;
        _ = this.ShortName;
    }

    public SenderProfile ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SenderProfile (SenderProfile senderProfile) : base(senderProfile)
    {  }
    #pragma warning restore CS8618

    public SenderProfile (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    SenderProfile (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="SenderProfileFromRaw.FromRawUnchecked"/>
    public static SenderProfile FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class SenderProfileFromRaw : IFromRawJson<SenderProfile>
{
    /// <inheritdoc/>
    public SenderProfile FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>SenderProfile.FromRawUnchecked(rawData);
}

/// <summary>
/// inherit: true for organization billing. False for both profile-only billing and
/// profile billing with organization fallback.
/// </summary>
[JsonConverter(typeof(SenderProfileBillingConverter))]
public record class SenderProfileBilling : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public SenderProfileBilling (
        SenderProfileSenderProfileBilling value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public SenderProfileBilling (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="SenderProfileSenderProfileBilling"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSenderProfile(out var value)) {
///     // `value` is of type `SenderProfileSenderProfileBilling`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSenderProfile(
        [NotNullWhen(true)] out SenderProfileSenderProfileBilling? value
    )
    {
        value =this.Value as SenderProfileSenderProfileBilling ;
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
///     (SenderProfileSenderProfileBilling value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<SenderProfileSenderProfileBilling> senderProfile,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case SenderProfileSenderProfileBilling value:
                senderProfile(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of SenderProfileBilling");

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
///     (SenderProfileSenderProfileBilling value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<SenderProfileSenderProfileBilling, T> senderProfile,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            SenderProfileSenderProfileBilling value=>senderProfile(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of SenderProfileBilling")
        } ;
    }

    public static implicit operator SenderProfileBilling (
        SenderProfileSenderProfileBilling value
    )=> new(value) ;

    public static implicit operator SenderProfileBilling (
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
            throw new SentInvalidDataException("Data did not match any variant of SenderProfileBilling");
        }
        this.Switch((senderProfile) => senderProfile.Validate(), (_) => {});
    }

    public virtual bool Equals(SenderProfileBilling? other)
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
        { SenderProfileSenderProfileBilling _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class SenderProfileBillingConverter : JsonConverter<SenderProfileBilling?>
{
    public override SenderProfileBilling? Read(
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
            var deserialized = JsonSerializer.Deserialize<SenderProfileSenderProfileBilling>(element, options);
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
        SenderProfileBilling? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// The channels a profile sends on. SMS is a list because a profile can send in
/// several markets; WhatsApp and RCS are single, because a profile has one business
/// account and one agent.
/// </summary>
[JsonConverter(typeof(SenderProfileChannelsConverter))]
public record class SenderProfileChannels : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public SenderProfileChannels (
        ChannelsState value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public SenderProfileChannels (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="ChannelsState"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickState(out var value)) {
///     // `value` is of type `ChannelsState`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickState([NotNullWhen(true)] out ChannelsState? value)
    {
        value =this.Value as ChannelsState ;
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
///     (ChannelsState value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<ChannelsState> state, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case ChannelsState value:
                state(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of SenderProfileChannels");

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
///     (ChannelsState value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<ChannelsState, T> state, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            ChannelsState value=>state(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of SenderProfileChannels")
        } ;
    }

    public static implicit operator SenderProfileChannels (
        ChannelsState value
    )=> new(value) ;

    public static implicit operator SenderProfileChannels (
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
            throw new SentInvalidDataException("Data did not match any variant of SenderProfileChannels");
        }
        this.Switch((state) => state.Validate(), (_) => {});
    }

    public virtual bool Equals(SenderProfileChannels? other)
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
        { ChannelsState _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class SenderProfileChannelsConverter : JsonConverter<SenderProfileChannels?>
{
    public override SenderProfileChannels? Read(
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
            var deserialized = JsonSerializer.Deserialize<ChannelsState>(element, options);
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
        SenderProfileChannels? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// Brand, campaign, and compliance documents lifted from all SMS markets to the
/// profile root, so a caller finds everything in one place rather than walking channels.sms[n].compliance.
/// Per-market compliance is always null in profile responses after the lift. Profile
/// lists can include brands and campaigns but omit documents.
/// </summary>
[JsonConverter(typeof(SenderProfileComplianceConverter))]
public record class SenderProfileCompliance : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public SenderProfileCompliance (
        SuppliedCompliance value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public SenderProfileCompliance (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="SuppliedCompliance"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSupplied(out var value)) {
///     // `value` is of type `SuppliedCompliance`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSupplied(
        [NotNullWhen(true)] out SuppliedCompliance? value
    )
    {
        value =this.Value as SuppliedCompliance ;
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
///     (SuppliedCompliance value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<SuppliedCompliance> supplied, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case SuppliedCompliance value:
                supplied(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of SenderProfileCompliance");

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
///     (SuppliedCompliance value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<SuppliedCompliance, T> supplied, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            SuppliedCompliance value=>supplied(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of SenderProfileCompliance")
        } ;
    }

    public static implicit operator SenderProfileCompliance (
        SuppliedCompliance value
    )=> new(value) ;

    public static implicit operator SenderProfileCompliance (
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
            throw new SentInvalidDataException("Data did not match any variant of SenderProfileCompliance");
        }
        this.Switch((supplied) => supplied.Validate(), (_) => {});
    }

    public virtual bool Equals(SenderProfileCompliance? other)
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
        { SuppliedCompliance _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class SenderProfileComplianceConverter : JsonConverter<SenderProfileCompliance?>
{
    public override SenderProfileCompliance? Read(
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
            var deserialized = JsonSerializer.Deserialize<SuppliedCompliance>(element, options);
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
        SenderProfileCompliance? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}