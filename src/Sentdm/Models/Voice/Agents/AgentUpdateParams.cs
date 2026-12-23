using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Voice.Agents;

/// <summary>
/// Changes the fields you name and answers with the agent as stored, the same shape
/// `GET` returns.
///
/// <para>A key left out is left alone. A key sent as `null` clears an optional field
/// (`websocket_url` makes the agent dial in, `greeting` and `fallback` go, `speech`,
/// `audio`, `tools`, `limits` and `transcripts` return to their defaults). A key
/// sent with a value replaces that field whole: send the whole `limits` object, not
/// one of its keys. Changing `session_type` drops `speech`, `audio` and `greeting`
/// unless the body sends them, since the other type cannot carry them. The result
/// is checked like a new agent, and a body that changes nothing is `400`.</para>
///
/// <para>With `sandbox: true` nothing is written: the request is validated against
/// the stored agent and the agent is reported with `200` as it would read after
/// the change.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class AgentUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();public IReadOnlyDictionary<string, JsonElement> RawBodyData {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? ID { get; init; }

    /// <summary>
    /// Audio sessions: { sample_rate }; null restores the default.
    /// </summary>
    public AgentUpdateParamsAudio? Audio {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<AgentUpdateParamsAudio>(
                "audio"
            );
        }
        init { this._rawBodyData.Set("audio", value); }
    }

    /// <summary>
    /// A new fallback party, or null for none.
    /// </summary>
    public AgentUpdateParamsFallback? Fallback {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<AgentUpdateParamsFallback>(
                "fallback"
            );
        }
        init { this._rawBodyData.Set("fallback", value); }
    }

    /// <summary>
    /// A new greeting, or null for none.
    /// </summary>
    public string? Greeting {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "greeting"
            );
        }
        init { this._rawBodyData.Set("greeting", value); }
    }

    /// <summary>
    /// The whole limits object; null restores the defaults.
    /// </summary>
    public AgentUpdateParamsLimits? Limits {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<AgentUpdateParamsLimits>(
                "limits"
            );
        }
        init { this._rawBodyData.Set("limits", value); }
    }

    /// <summary>
    /// A new name, 1 to 100 characters.
    /// </summary>
    public string? Name {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "name"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawBodyData.Set("name", value);
        }
    }

    /// <summary>
    /// Set to true to simulate this change. Validation can read live data. Rate limits
    /// and replay handling still apply.
    /// </summary>
    public bool? Sandbox {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>(
                "sandbox"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawBodyData.Set("sandbox", value);
        }
    }

    /// <summary>
    /// text or audio. Changing it drops the settings the other type cannot have (speech,
    /// audio, greeting) unless the body sends them.
    /// </summary>
    public ApiEnum<string, AgentUpdateParamsSessionType>? SessionType {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ApiEnum<string, AgentUpdateParamsSessionType>>(
                "session_type"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawBodyData.Set("session_type", value);
        }
    }

    /// <summary>
    /// Text sessions: { setting, voice, language }, replaced whole; null restores
    /// the defaults.
    /// </summary>
    public AgentUpdateParamsSpeech? Speech {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<AgentUpdateParamsSpeech>(
                "speech"
            );
        }
        init { this._rawBodyData.Set("speech", value); }
    }

    /// <summary>
    /// The whole list of tools; null restores the default.
    /// </summary>
    public IReadOnlyList<string>? Tools {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<string>>(
                "tools"
            );
        }
        init {
            this._rawBodyData.Set<ImmutableArray<string>?>(
                "tools",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The whole transcripts object; null restores the defaults.
    /// </summary>
    public AgentUpdateParamsTranscripts? Transcripts {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<AgentUpdateParamsTranscripts>(
                "transcripts"
            );
        }
        init { this._rawBodyData.Set("transcripts", value); }
    }

    /// <summary>
    /// The whole list of parties; null clears it.
    /// </summary>
    public IReadOnlyList<VoiceAgentPartySpec>? TransferTargets {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<VoiceAgentPartySpec>>(
                "transfer_targets"
            );
        }
        init {
            this._rawBodyData.Set<ImmutableArray<VoiceAgentPartySpec>?>(
                "transfer_targets",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// A new wss:// URL, or null for an agent that dials in.
    /// </summary>
    public string? WebsocketUrl {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "websocket_url"
            );
        }
        init { this._rawBodyData.Set("websocket_url", value); }
    }

    public string? IdempotencyKey {
        get {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>(
                "Idempotency-Key"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawHeaderData.Set("Idempotency-Key", value);
        }
    }

    public string? XProfileID {
        get {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>(
                "x-profile-id"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawHeaderData.Set("x-profile-id", value);
        }
    }

    public AgentUpdateParams ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public AgentUpdateParams (AgentUpdateParams agentUpdateParams) : base(
        agentUpdateParams
    )
    {
        this.ID = agentUpdateParams.ID;

        this._rawBodyData = new(agentUpdateParams._rawBodyData);
    }
    #pragma warning restore CS8618

    public AgentUpdateParams (
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    AgentUpdateParams (
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string id
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.ID = id;
    }
    #pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static AgentUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string id
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            id
        ) ;
    }

    public override string ToString()
    =>JsonSerializer.Serialize(FriendlyJsonPrinter.PrintValue(new Dictionary<string, JsonElement>(

    )
    {
        ["ID"] = JsonSerializer.SerializeToElement(this.ID),
        ["HeaderData"] = FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())),
        ["QueryData"] = FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())),
        ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
    }), ModelBase.ToStringSerializerOptions);

    public virtual bool Equals(AgentUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.ID?.Equals(other.ID) ?? other.ID == null)&&this._rawHeaderData.Equals(other._rawHeaderData)&&this._rawQueryData.Equals(other._rawQueryData)&&this._rawBodyData.Equals(
            other._rawBodyData
        ) ;
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + string.Format("/v3/voice/agents/{0}",
            this.ID)
        )
        {
            Query = this.QueryString(options)
        }.Uri ;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        ) ;
    }

    internal override void AddHeadersToRequest(
        HttpRequestMessage request, ClientOptions options
    )
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    { return 0; }
}

/// <summary>
/// Audio sessions: { sample_rate }; null restores the default.
/// </summary>
[JsonConverter(typeof(AgentUpdateParamsAudioConverter))]
public record class AgentUpdateParamsAudio : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public AgentUpdateParamsAudio (
        VoiceAgentAudioSpec value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public AgentUpdateParamsAudio (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="VoiceAgentAudioSpec"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickVoiceAgentAudioSpec(out var value)) {
///     // `value` is of type `VoiceAgentAudioSpec`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickVoiceAgentAudioSpec(
        [NotNullWhen(true)] out VoiceAgentAudioSpec? value
    )
    {
        value =this.Value as VoiceAgentAudioSpec ;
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
///     (VoiceAgentAudioSpec value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<VoiceAgentAudioSpec> voiceAgentAudioSpec,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case VoiceAgentAudioSpec value:
                voiceAgentAudioSpec(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsAudio");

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
///     (VoiceAgentAudioSpec value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<VoiceAgentAudioSpec, T> voiceAgentAudioSpec,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            VoiceAgentAudioSpec value=>voiceAgentAudioSpec(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsAudio")
        } ;
    }

    public static implicit operator AgentUpdateParamsAudio (
        VoiceAgentAudioSpec value
    )=> new(value) ;

    public static implicit operator AgentUpdateParamsAudio (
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
            throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsAudio");
        }
        this.Switch((voiceAgentAudioSpec) => voiceAgentAudioSpec.Validate(),
        (_) => {});
    }

    public virtual bool Equals(AgentUpdateParamsAudio? other)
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
        { VoiceAgentAudioSpec _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}

sealed class AgentUpdateParamsAudioConverter : JsonConverter<AgentUpdateParamsAudio?>
{
    public override AgentUpdateParamsAudio? Read(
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
            var deserialized = JsonSerializer.Deserialize<VoiceAgentAudioSpec>(element, options);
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
        AgentUpdateParamsAudio? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}

/// <summary>
/// A new fallback party, or null for none.
/// </summary>
[JsonConverter(typeof(AgentUpdateParamsFallbackConverter))]
public record class AgentUpdateParamsFallback : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public AgentUpdateParamsFallback (
        VoiceAgentPartySpec value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public AgentUpdateParamsFallback (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="VoiceAgentPartySpec"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickVoiceAgentPartySpec(out var value)) {
///     // `value` is of type `VoiceAgentPartySpec`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickVoiceAgentPartySpec(
        [NotNullWhen(true)] out VoiceAgentPartySpec? value
    )
    {
        value =this.Value as VoiceAgentPartySpec ;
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
///     (VoiceAgentPartySpec value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<VoiceAgentPartySpec> voiceAgentPartySpec,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case VoiceAgentPartySpec value:
                voiceAgentPartySpec(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsFallback");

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
///     (VoiceAgentPartySpec value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<VoiceAgentPartySpec, T> voiceAgentPartySpec,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            VoiceAgentPartySpec value=>voiceAgentPartySpec(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsFallback")
        } ;
    }

    public static implicit operator AgentUpdateParamsFallback (
        VoiceAgentPartySpec value
    )=> new(value) ;

    public static implicit operator AgentUpdateParamsFallback (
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
            throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsFallback");
        }
        this.Switch((voiceAgentPartySpec) => voiceAgentPartySpec.Validate(),
        (_) => {});
    }

    public virtual bool Equals(AgentUpdateParamsFallback? other)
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
        { VoiceAgentPartySpec _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}

sealed class AgentUpdateParamsFallbackConverter : JsonConverter<AgentUpdateParamsFallback?>
{
    public override AgentUpdateParamsFallback? Read(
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
            var deserialized = JsonSerializer.Deserialize<VoiceAgentPartySpec>(element, options);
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
        AgentUpdateParamsFallback? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}

/// <summary>
/// The whole limits object; null restores the defaults.
/// </summary>
[JsonConverter(typeof(AgentUpdateParamsLimitsConverter))]
public record class AgentUpdateParamsLimits : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public AgentUpdateParamsLimits (
        VoiceAgentLimitsSpec value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public AgentUpdateParamsLimits (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="VoiceAgentLimitsSpec"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickVoiceAgentLimitsSpec(out var value)) {
///     // `value` is of type `VoiceAgentLimitsSpec`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickVoiceAgentLimitsSpec(
        [NotNullWhen(true)] out VoiceAgentLimitsSpec? value
    )
    {
        value =this.Value as VoiceAgentLimitsSpec ;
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
///     (VoiceAgentLimitsSpec value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<VoiceAgentLimitsSpec> voiceAgentLimitsSpec,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case VoiceAgentLimitsSpec value:
                voiceAgentLimitsSpec(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsLimits");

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
///     (VoiceAgentLimitsSpec value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<VoiceAgentLimitsSpec, T> voiceAgentLimitsSpec,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            VoiceAgentLimitsSpec value=>voiceAgentLimitsSpec(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsLimits")
        } ;
    }

    public static implicit operator AgentUpdateParamsLimits (
        VoiceAgentLimitsSpec value
    )=> new(value) ;

    public static implicit operator AgentUpdateParamsLimits (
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
            throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsLimits");
        }
        this.Switch((voiceAgentLimitsSpec) => voiceAgentLimitsSpec.Validate(),
        (_) => {});
    }

    public virtual bool Equals(AgentUpdateParamsLimits? other)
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
        { VoiceAgentLimitsSpec _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}

sealed class AgentUpdateParamsLimitsConverter : JsonConverter<AgentUpdateParamsLimits?>
{
    public override AgentUpdateParamsLimits? Read(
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
            var deserialized = JsonSerializer.Deserialize<VoiceAgentLimitsSpec>(element, options);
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
        AgentUpdateParamsLimits? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}

/// <summary>
/// text or audio. Changing it drops the settings the other type cannot have (speech,
/// audio, greeting) unless the body sends them.
/// </summary>
[JsonConverter(typeof(AgentUpdateParamsSessionTypeConverter))]
public enum AgentUpdateParamsSessionType
{
    Text, Audio
}

sealed class AgentUpdateParamsSessionTypeConverter : JsonConverter<AgentUpdateParamsSessionType>
{
    public override AgentUpdateParamsSessionType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text"=>AgentUpdateParamsSessionType.Text,
            "audio"=>AgentUpdateParamsSessionType.Audio,
            _ =>(AgentUpdateParamsSessionType)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AgentUpdateParamsSessionType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            AgentUpdateParamsSessionType.Text=>"text",
            AgentUpdateParamsSessionType.Audio=>"audio",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}

/// <summary>
/// Text sessions: { setting, voice, language }, replaced whole; null restores the defaults.
/// </summary>
[JsonConverter(typeof(AgentUpdateParamsSpeechConverter))]
public record class AgentUpdateParamsSpeech : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public AgentUpdateParamsSpeech (
        VoiceAgentSpeechSpec value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public AgentUpdateParamsSpeech (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="VoiceAgentSpeechSpec"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickVoiceAgentSpeechSpec(out var value)) {
///     // `value` is of type `VoiceAgentSpeechSpec`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickVoiceAgentSpeechSpec(
        [NotNullWhen(true)] out VoiceAgentSpeechSpec? value
    )
    {
        value =this.Value as VoiceAgentSpeechSpec ;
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
///     (VoiceAgentSpeechSpec value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<VoiceAgentSpeechSpec> voiceAgentSpeechSpec,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case VoiceAgentSpeechSpec value:
                voiceAgentSpeechSpec(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsSpeech");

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
///     (VoiceAgentSpeechSpec value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<VoiceAgentSpeechSpec, T> voiceAgentSpeechSpec,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            VoiceAgentSpeechSpec value=>voiceAgentSpeechSpec(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsSpeech")
        } ;
    }

    public static implicit operator AgentUpdateParamsSpeech (
        VoiceAgentSpeechSpec value
    )=> new(value) ;

    public static implicit operator AgentUpdateParamsSpeech (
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
            throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsSpeech");
        }
        this.Switch((voiceAgentSpeechSpec) => voiceAgentSpeechSpec.Validate(),
        (_) => {});
    }

    public virtual bool Equals(AgentUpdateParamsSpeech? other)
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
        { VoiceAgentSpeechSpec _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}

sealed class AgentUpdateParamsSpeechConverter : JsonConverter<AgentUpdateParamsSpeech?>
{
    public override AgentUpdateParamsSpeech? Read(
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
            var deserialized = JsonSerializer.Deserialize<VoiceAgentSpeechSpec>(element, options);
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
        AgentUpdateParamsSpeech? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}

/// <summary>
/// The whole transcripts object; null restores the defaults.
/// </summary>
[JsonConverter(typeof(AgentUpdateParamsTranscriptsConverter))]
public record class AgentUpdateParamsTranscripts : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public AgentUpdateParamsTranscripts (
        VoiceAgentTranscriptsSpec value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public AgentUpdateParamsTranscripts (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="VoiceAgentTranscriptsSpec"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickVoiceAgentTranscriptsSpec(out var value)) {
///     // `value` is of type `VoiceAgentTranscriptsSpec`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickVoiceAgentTranscriptsSpec(
        [NotNullWhen(true)] out VoiceAgentTranscriptsSpec? value
    )
    {
        value =this.Value as VoiceAgentTranscriptsSpec ;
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
///     (VoiceAgentTranscriptsSpec value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<VoiceAgentTranscriptsSpec> voiceAgentTranscriptsSpec,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case VoiceAgentTranscriptsSpec value:
                voiceAgentTranscriptsSpec(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsTranscripts");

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
///     (VoiceAgentTranscriptsSpec value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<VoiceAgentTranscriptsSpec, T> voiceAgentTranscriptsSpec,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            VoiceAgentTranscriptsSpec value=>voiceAgentTranscriptsSpec(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsTranscripts")
        } ;
    }

    public static implicit operator AgentUpdateParamsTranscripts (
        VoiceAgentTranscriptsSpec value
    )=> new(value) ;

    public static implicit operator AgentUpdateParamsTranscripts (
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
            throw new SentInvalidDataException("Data did not match any variant of AgentUpdateParamsTranscripts");
        }
        this.Switch((voiceAgentTranscriptsSpec) => voiceAgentTranscriptsSpec.Validate(),
        (_) => {});
    }

    public virtual bool Equals(AgentUpdateParamsTranscripts? other)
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
        { VoiceAgentTranscriptsSpec _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}

sealed class AgentUpdateParamsTranscriptsConverter : JsonConverter<AgentUpdateParamsTranscripts?>
{
    public override AgentUpdateParamsTranscripts? Read(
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
            var deserialized = JsonSerializer.Deserialize<VoiceAgentTranscriptsSpec>(element, options);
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
        AgentUpdateParamsTranscripts? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}