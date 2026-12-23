using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Voice.Agents;

/// <summary>
/// A voice agent with defaults filled in and its signing secret on create only.
/// Shared by /v3/voice/agents and on the admin API the dashboard uses, so the two
/// cannot drift.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<VoiceAgent, VoiceAgentFromRaw>))]
public sealed record class VoiceAgent : JsonModel
{
    /// <summary>
    /// The agent's id, agent_ and a UUID. It is also what the agent connects to the
    /// gateway as.
    /// </summary>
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
    /// Audio sessions: the sample rate in use.
    /// </summary>
    public VoiceAgentAudio? Audio {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VoiceAgentAudio>(
                "audio"
            );
        }
        init { this._rawData.Set("audio", value); }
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

    public VoiceAgentFallback? Fallback {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VoiceAgentFallback>(
                "fallback"
            );
        }
        init { this._rawData.Set("fallback", value); }
    }

    public string? Greeting {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "greeting"
            );
        }
        init { this._rawData.Set("greeting", value); }
    }

    public VoiceAgentLimits? Limits {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VoiceAgentLimits>(
                "limits"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("limits", value);
        }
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
    /// text or audio.
    /// </summary>
    public string? SessionType {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "session_type"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("session_type", value);
        }
    }

    /// <summary>
    /// The whsec_ secret the gateway signs its handshake to websocket_url with. Present
    /// on create, null on reads and updates. Rotation returns the new secret in a
    /// separate response. Store it immediately.
    /// </summary>
    public string? SigningSecret {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "signing_secret"
            );
        }
        init { this._rawData.Set("signing_secret", value); }
    }

    /// <summary>
    /// Text sessions: the speech setting, voice and language in use.
    /// </summary>
    public VoiceAgentSpeech? Speech {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VoiceAgentSpeech>(
                "speech"
            );
        }
        init { this._rawData.Set("speech", value); }
    }

    public IReadOnlyList<string>? Tools {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>(
                "tools"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "tools",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public VoiceAgentTranscripts? Transcripts {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VoiceAgentTranscripts>(
                "transcripts"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("transcripts", value);
        }
    }

    public IReadOnlyList<VoiceAgentParty>? TransferTargets {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<VoiceAgentParty>>(
                "transfer_targets"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set<ImmutableArray<VoiceAgentParty>?>(
                "transfer_targets",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public DateTimeOffset? UpdatedAt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>(
                "updated_at"
            );
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// Where the gateway dials the agent; null when the agent dials in with your
    /// API key.
    /// </summary>
    public string? WebsocketUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "websocket_url"
            );
        }
        init { this._rawData.Set("websocket_url", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Audio?.Validate();
        _ = this.CreatedAt;
        this.Fallback?.Validate();
        _ = this.Greeting;
        this.Limits?.Validate();
        _ = this.Name;
        _ = this.SessionType;
        _ = this.SigningSecret;
        this.Speech?.Validate();
        _ = this.Tools;
        this.Transcripts?.Validate();
        foreach (var item in this.TransferTargets ?? [])
        {
            item.Validate();
        }
        _ = this.UpdatedAt;
        _ = this.WebsocketUrl;
    }

    public VoiceAgent ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public VoiceAgent (VoiceAgent voiceAgent) : base(voiceAgent)
    {  }
    #pragma warning restore CS8618

    public VoiceAgent (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    VoiceAgent (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="VoiceAgentFromRaw.FromRawUnchecked"/>
    public static VoiceAgent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class VoiceAgentFromRaw : IFromRawJson<VoiceAgent>
{
    /// <inheritdoc/>
    public VoiceAgent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>VoiceAgent.FromRawUnchecked(rawData);
}

/// <summary>
/// Audio sessions: the sample rate in use.
/// </summary>
[JsonConverter(typeof(VoiceAgentAudioConverter))]
public record class VoiceAgentAudio : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public VoiceAgentAudio (
        AgentVoiceAgentAudio value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VoiceAgentAudio (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="AgentVoiceAgentAudio"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickVoiceAgent(out var value)) {
///     // `value` is of type `AgentVoiceAgentAudio`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickVoiceAgent(
        [NotNullWhen(true)] out AgentVoiceAgentAudio? value
    )
    {
        value =this.Value as AgentVoiceAgentAudio ;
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
///     (AgentVoiceAgentAudio value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<AgentVoiceAgentAudio> voiceAgent, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case AgentVoiceAgentAudio value:
                voiceAgent(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of VoiceAgentAudio");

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
///     (AgentVoiceAgentAudio value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<AgentVoiceAgentAudio, T> voiceAgent, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            AgentVoiceAgentAudio value=>voiceAgent(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of VoiceAgentAudio")
        } ;
    }

    public static implicit operator VoiceAgentAudio (
        AgentVoiceAgentAudio value
    )=> new(value) ;

    public static implicit operator VoiceAgentAudio (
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
            throw new SentInvalidDataException("Data did not match any variant of VoiceAgentAudio");
        }
        this.Switch((voiceAgent) => voiceAgent.Validate(), (_) => {});
    }

    public virtual bool Equals(VoiceAgentAudio? other)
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
        { AgentVoiceAgentAudio _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class VoiceAgentAudioConverter : JsonConverter<VoiceAgentAudio?>
{
    public override VoiceAgentAudio? Read(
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
            var deserialized = JsonSerializer.Deserialize<AgentVoiceAgentAudio>(element, options);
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
        VoiceAgentAudio? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}[JsonConverter(typeof(VoiceAgentFallbackConverter))]
public record class VoiceAgentFallback : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public VoiceAgentFallback (
        VoiceAgentParty value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VoiceAgentFallback (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="VoiceAgentParty"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickVoiceAgentParty(out var value)) {
///     // `value` is of type `VoiceAgentParty`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickVoiceAgentParty(
        [NotNullWhen(true)] out VoiceAgentParty? value
    )
    {
        value =this.Value as VoiceAgentParty ;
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
///     (VoiceAgentParty value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<VoiceAgentParty> voiceAgentParty, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case VoiceAgentParty value:
                voiceAgentParty(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of VoiceAgentFallback");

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
///     (VoiceAgentParty value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<VoiceAgentParty, T> voiceAgentParty, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            VoiceAgentParty value=>voiceAgentParty(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of VoiceAgentFallback")
        } ;
    }

    public static implicit operator VoiceAgentFallback (
        VoiceAgentParty value
    )=> new(value) ;

    public static implicit operator VoiceAgentFallback (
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
            throw new SentInvalidDataException("Data did not match any variant of VoiceAgentFallback");
        }
        this.Switch((voiceAgentParty) => voiceAgentParty.Validate(), (_) => {});
    }

    public virtual bool Equals(VoiceAgentFallback? other)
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
        { VoiceAgentParty _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class VoiceAgentFallbackConverter : JsonConverter<VoiceAgentFallback?>
{
    public override VoiceAgentFallback? Read(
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
            var deserialized = JsonSerializer.Deserialize<VoiceAgentParty>(element, options);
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
        VoiceAgentFallback? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// Text sessions: the speech setting, voice and language in use.
/// </summary>
[JsonConverter(typeof(VoiceAgentSpeechConverter))]
public record class VoiceAgentSpeech : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public VoiceAgentSpeech (
        AgentVoiceAgentSpeech value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VoiceAgentSpeech (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="AgentVoiceAgentSpeech"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickVoiceAgent(out var value)) {
///     // `value` is of type `AgentVoiceAgentSpeech`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickVoiceAgent(
        [NotNullWhen(true)] out AgentVoiceAgentSpeech? value
    )
    {
        value =this.Value as AgentVoiceAgentSpeech ;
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
///     (AgentVoiceAgentSpeech value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<AgentVoiceAgentSpeech> voiceAgent,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case AgentVoiceAgentSpeech value:
                voiceAgent(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of VoiceAgentSpeech");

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
///     (AgentVoiceAgentSpeech value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<AgentVoiceAgentSpeech, T> voiceAgent,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            AgentVoiceAgentSpeech value=>voiceAgent(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of VoiceAgentSpeech")
        } ;
    }

    public static implicit operator VoiceAgentSpeech (
        AgentVoiceAgentSpeech value
    )=> new(value) ;

    public static implicit operator VoiceAgentSpeech (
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
            throw new SentInvalidDataException("Data did not match any variant of VoiceAgentSpeech");
        }
        this.Switch((voiceAgent) => voiceAgent.Validate(), (_) => {});
    }

    public virtual bool Equals(VoiceAgentSpeech? other)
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
        { AgentVoiceAgentSpeech _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class VoiceAgentSpeechConverter : JsonConverter<VoiceAgentSpeech?>
{
    public override VoiceAgentSpeech? Read(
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
            var deserialized = JsonSerializer.Deserialize<AgentVoiceAgentSpeech>(element, options);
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
        VoiceAgentSpeech? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}