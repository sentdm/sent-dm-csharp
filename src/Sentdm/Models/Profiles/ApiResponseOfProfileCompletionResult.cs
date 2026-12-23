using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Webhooks;

namespace Sentdm.Models.Profiles;

/// <summary>
/// Standard API response envelope for all v3 endpoints
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ApiResponseOfProfileCompletionResult, ApiResponseOfProfileCompletionResultFromRaw>))]
public sealed record class ApiResponseOfProfileCompletionResult : JsonModel
{
    /// <summary>
    /// The response data (null if error)
    /// </summary>
    public ApiResponseOfProfileCompletionResultData? Data {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiResponseOfProfileCompletionResultData>(
                "data"
            );
        }
        init { this._rawData.Set("data", value); }
    }

    /// <summary>
    /// Error details. Omitted on success.
    /// </summary>
    public ApiResponseOfProfileCompletionResultError? Error {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiResponseOfProfileCompletionResultError>(
                "error"
            );
        }
        init { this._rawData.Set("error", value); }
    }

    /// <summary>
    /// Request and response metadata
    /// </summary>
    public ApiMeta? Meta {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiMeta>(
                "meta"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("meta", value);
        }
    }

    /// <summary>
    /// Indicates whether the request was successful
    /// </summary>
    public bool? Success {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "success"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("success", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Data?.Validate();
        this.Error?.Validate();
        this.Meta?.Validate();
        _ = this.Success;
    }

    public ApiResponseOfProfileCompletionResult ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public ApiResponseOfProfileCompletionResult (
        ApiResponseOfProfileCompletionResult apiResponseOfProfileCompletionResult
    ) : base(apiResponseOfProfileCompletionResult)
    {  }
    #pragma warning restore CS8618

    public ApiResponseOfProfileCompletionResult (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    ApiResponseOfProfileCompletionResult (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="ApiResponseOfProfileCompletionResultFromRaw.FromRawUnchecked"/>
    public static ApiResponseOfProfileCompletionResult FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class ApiResponseOfProfileCompletionResultFromRaw : IFromRawJson<ApiResponseOfProfileCompletionResult>
{
    /// <inheritdoc/>
    public ApiResponseOfProfileCompletionResult FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>ApiResponseOfProfileCompletionResult.FromRawUnchecked(rawData);
}

/// <summary>
/// The response data (null if error)
/// </summary>
[JsonConverter(typeof(ApiResponseOfProfileCompletionResultDataConverter))]
public record class ApiResponseOfProfileCompletionResultData : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public ApiResponseOfProfileCompletionResultData (
        ProfileCompletionResult value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ApiResponseOfProfileCompletionResultData (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="ProfileCompletionResult"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickProfileCompletionResult(out var value)) {
///     // `value` is of type `ProfileCompletionResult`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickProfileCompletionResult(
        [NotNullWhen(true)] out ProfileCompletionResult? value
    )
    {
        value =this.Value as ProfileCompletionResult ;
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
///     (ProfileCompletionResult value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<ProfileCompletionResult> profileCompletionResult,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case ProfileCompletionResult value:
                profileCompletionResult(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of ApiResponseOfProfileCompletionResultData");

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
///     (ProfileCompletionResult value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<ProfileCompletionResult, T> profileCompletionResult,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            ProfileCompletionResult value=>profileCompletionResult(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of ApiResponseOfProfileCompletionResultData")
        } ;
    }

    public static implicit operator ApiResponseOfProfileCompletionResultData (
        ProfileCompletionResult value
    )=> new(value) ;

    public static implicit operator ApiResponseOfProfileCompletionResultData (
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
            throw new SentInvalidDataException("Data did not match any variant of ApiResponseOfProfileCompletionResultData");
        }
        this.Switch((profileCompletionResult) => profileCompletionResult.Validate(),
        (_) => {});
    }

    public virtual bool Equals(ApiResponseOfProfileCompletionResultData? other)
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
        { ProfileCompletionResult _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class ApiResponseOfProfileCompletionResultDataConverter : JsonConverter<ApiResponseOfProfileCompletionResultData?>
{
    public override ApiResponseOfProfileCompletionResultData? Read(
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
            var deserialized = JsonSerializer.Deserialize<ProfileCompletionResult>(element, options);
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
        ApiResponseOfProfileCompletionResultData? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// Error details. Omitted on success.
/// </summary>
[JsonConverter(typeof(ApiResponseOfProfileCompletionResultErrorConverter))]
public record class ApiResponseOfProfileCompletionResultError : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public ApiResponseOfProfileCompletionResultError (
        ErrorDetail value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ApiResponseOfProfileCompletionResultError (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="ErrorDetail"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickDetail(out var value)) {
///     // `value` is of type `ErrorDetail`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickDetail([NotNullWhen(true)] out ErrorDetail? value)
    {
        value =this.Value as ErrorDetail ;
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
///     (ErrorDetail value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<ErrorDetail> detail, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case ErrorDetail value:
                detail(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of ApiResponseOfProfileCompletionResultError");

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
///     (ErrorDetail value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<ErrorDetail, T> detail, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            ErrorDetail value=>detail(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of ApiResponseOfProfileCompletionResultError")
        } ;
    }

    public static implicit operator ApiResponseOfProfileCompletionResultError (
        ErrorDetail value
    )=> new(value) ;

    public static implicit operator ApiResponseOfProfileCompletionResultError (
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
            throw new SentInvalidDataException("Data did not match any variant of ApiResponseOfProfileCompletionResultError");
        }
        this.Switch((detail) => detail.Validate(), (_) => {});
    }

    public virtual bool Equals(ApiResponseOfProfileCompletionResultError? other)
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
        { ErrorDetail _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class ApiResponseOfProfileCompletionResultErrorConverter : JsonConverter<ApiResponseOfProfileCompletionResultError?>
{
    public override ApiResponseOfProfileCompletionResultError? Read(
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
            var deserialized = JsonSerializer.Deserialize<ErrorDetail>(element, options);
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
        ApiResponseOfProfileCompletionResultError? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}