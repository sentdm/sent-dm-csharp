using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Channels.Voice;

/// <summary>
/// The verdict of a test question sent to your callback URL
/// </summary>
[JsonConverter(typeof(JsonModelConverter<VoiceCallbackTest, VoiceCallbackTestFromRaw>))]
public sealed record class VoiceCallbackTest : JsonModel
{
    /// <summary>
    /// Your answer as Sent read it, with numbers in E.164 and a missing caller id
    /// filled in. Set only when the outcome is ok.
    /// </summary>
    public Answer? Answer {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Answer>(
                "answer"
            );
        }
        init { this._rawData.Set("answer", value); }
    }

    /// <summary>
    /// The call id the test question carried. It does not exist anywhere else and
    /// cannot be looked up.
    /// </summary>
    public string? CallID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "call_id"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("call_id", value);
        }
    }

    /// <summary>
    /// What was wrong. Set only when the outcome is not ok.
    /// </summary>
    public VoiceCallbackTestError? Error {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VoiceCallbackTestError>(
                "error"
            );
        }
        init { this._rawData.Set("error", value); }
    }

    /// <summary>
    /// What happened: ok, timeout, connection_failed, http_error or invalid_answer
    /// </summary>
    public string? Outcome {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "outcome"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("outcome", value);
        }
    }

    /// <summary>
    /// Prepared request. Null if initial URL validation fails. A connection_failed
    /// result can include a request that never reached your endpoint.
    /// </summary>
    public Request? Request {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Request>(
                "request"
            );
        }
        init { this._rawData.Set("request", value); }
    }

    /// <summary>
    /// What your endpoint answered. Null when no response arrived.
    /// </summary>
    public Response? Response {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Response>(
                "response"
            );
        }
        init { this._rawData.Set("response", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Answer?.Validate();
        _ = this.CallID;
        this.Error?.Validate();
        _ = this.Outcome;
        this.Request?.Validate();
        this.Response?.Validate();
    }

    public VoiceCallbackTest ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public VoiceCallbackTest (VoiceCallbackTest voiceCallbackTest) : base(
        voiceCallbackTest
    )
    {  }
    #pragma warning restore CS8618

    public VoiceCallbackTest (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    VoiceCallbackTest (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="VoiceCallbackTestFromRaw.FromRawUnchecked"/>
    public static VoiceCallbackTest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class VoiceCallbackTestFromRaw : IFromRawJson<VoiceCallbackTest>
{
    /// <inheritdoc/>
    public VoiceCallbackTest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>VoiceCallbackTest.FromRawUnchecked(rawData);
}

/// <summary>
/// Your answer as Sent read it, with numbers in E.164 and a missing caller id filled
/// in. Set only when the outcome is ok.
/// </summary>
[JsonConverter(typeof(AnswerConverter))]
public record class Answer : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Answer (JsonElement element)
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
                throw new SentInvalidDataException("Data did not match any variant of Answer");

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
            _ =>throw new SentInvalidDataException("Data did not match any variant of Answer")
        } ;
    }

    public static implicit operator Answer (JsonElement value)=> new(value) ;

    public static implicit operator Answer (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Answer");
        }
    }

    public virtual bool Equals(Answer? other)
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
}sealed class AnswerConverter : JsonConverter<Answer?>
{
    public override Answer? Read(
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
        Utf8JsonWriter writer, Answer? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// What was wrong. Set only when the outcome is not ok.
/// </summary>
[JsonConverter(typeof(VoiceCallbackTestErrorConverter))]
public record class VoiceCallbackTestError : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public VoiceCallbackTestError (
        VoiceCallbackTestErrorInfo value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VoiceCallbackTestError (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="VoiceCallbackTestErrorInfo"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickVoiceCallbackTestErrorInfo(out var value)) {
///     // `value` is of type `VoiceCallbackTestErrorInfo`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickVoiceCallbackTestErrorInfo(
        [NotNullWhen(true)] out VoiceCallbackTestErrorInfo? value
    )
    {
        value =this.Value as VoiceCallbackTestErrorInfo ;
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
///     (VoiceCallbackTestErrorInfo value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<VoiceCallbackTestErrorInfo> voiceCallbackTestErrorInfo,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case VoiceCallbackTestErrorInfo value:
                voiceCallbackTestErrorInfo(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of VoiceCallbackTestError");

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
///     (VoiceCallbackTestErrorInfo value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<VoiceCallbackTestErrorInfo, T> voiceCallbackTestErrorInfo,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            VoiceCallbackTestErrorInfo value=>voiceCallbackTestErrorInfo(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of VoiceCallbackTestError")
        } ;
    }

    public static implicit operator VoiceCallbackTestError (
        VoiceCallbackTestErrorInfo value
    )=> new(value) ;

    public static implicit operator VoiceCallbackTestError (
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
            throw new SentInvalidDataException("Data did not match any variant of VoiceCallbackTestError");
        }
        this.Switch((voiceCallbackTestErrorInfo) => voiceCallbackTestErrorInfo.Validate(),
        (_) => {});
    }

    public virtual bool Equals(VoiceCallbackTestError? other)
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
        { VoiceCallbackTestErrorInfo _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class VoiceCallbackTestErrorConverter : JsonConverter<VoiceCallbackTestError?>
{
    public override VoiceCallbackTestError? Read(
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
            var deserialized = JsonSerializer.Deserialize<VoiceCallbackTestErrorInfo>(element, options);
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
        VoiceCallbackTestError? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// Prepared request. Null if initial URL validation fails. A connection_failed result
/// can include a request that never reached your endpoint.
/// </summary>
[JsonConverter(typeof(RequestConverter))]
public record class Request : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Request (
        VoiceCallbackTestRequestInfo value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public Request (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="VoiceCallbackTestRequestInfo"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickVoiceCallbackTestRequestInfo(out var value)) {
///     // `value` is of type `VoiceCallbackTestRequestInfo`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickVoiceCallbackTestRequestInfo(
        [NotNullWhen(true)] out VoiceCallbackTestRequestInfo? value
    )
    {
        value =this.Value as VoiceCallbackTestRequestInfo ;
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
///     (VoiceCallbackTestRequestInfo value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<VoiceCallbackTestRequestInfo> voiceCallbackTestRequestInfo,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case VoiceCallbackTestRequestInfo value:
                voiceCallbackTestRequestInfo(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Request");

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
///     (VoiceCallbackTestRequestInfo value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<VoiceCallbackTestRequestInfo, T> voiceCallbackTestRequestInfo,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            VoiceCallbackTestRequestInfo value=>voiceCallbackTestRequestInfo(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Request")
        } ;
    }

    public static implicit operator Request (
        VoiceCallbackTestRequestInfo value
    )=> new(value) ;

    public static implicit operator Request (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Request");
        }
        this.Switch((voiceCallbackTestRequestInfo) => voiceCallbackTestRequestInfo.Validate(),
        (_) => {});
    }

    public virtual bool Equals(Request? other)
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
        { VoiceCallbackTestRequestInfo _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class RequestConverter : JsonConverter<Request?>
{
    public override Request? Read(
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
            var deserialized = JsonSerializer.Deserialize<VoiceCallbackTestRequestInfo>(element, options);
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
        Utf8JsonWriter writer, Request? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// What your endpoint answered. Null when no response arrived.
/// </summary>
[JsonConverter(typeof(ResponseConverter))]
public record class Response : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Response (
        VoiceCallbackTestResponseInfo value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public Response (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="VoiceCallbackTestResponseInfo"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickVoiceCallbackTestResponseInfo(out var value)) {
///     // `value` is of type `VoiceCallbackTestResponseInfo`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickVoiceCallbackTestResponseInfo(
        [NotNullWhen(true)] out VoiceCallbackTestResponseInfo? value
    )
    {
        value =this.Value as VoiceCallbackTestResponseInfo ;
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
///     (VoiceCallbackTestResponseInfo value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<VoiceCallbackTestResponseInfo> voiceCallbackTestResponseInfo,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case VoiceCallbackTestResponseInfo value:
                voiceCallbackTestResponseInfo(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Response");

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
///     (VoiceCallbackTestResponseInfo value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<VoiceCallbackTestResponseInfo, T> voiceCallbackTestResponseInfo,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            VoiceCallbackTestResponseInfo value=>voiceCallbackTestResponseInfo(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Response")
        } ;
    }

    public static implicit operator Response (
        VoiceCallbackTestResponseInfo value
    )=> new(value) ;

    public static implicit operator Response (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Response");
        }
        this.Switch((voiceCallbackTestResponseInfo) => voiceCallbackTestResponseInfo.Validate(),
        (_) => {});
    }

    public virtual bool Equals(Response? other)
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
        { VoiceCallbackTestResponseInfo _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class ResponseConverter : JsonConverter<Response?>
{
    public override Response? Read(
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
            var deserialized = JsonSerializer.Deserialize<VoiceCallbackTestResponseInfo>(element, options);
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
        Utf8JsonWriter writer, Response? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}