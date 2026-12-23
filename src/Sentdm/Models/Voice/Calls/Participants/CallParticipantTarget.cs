using System = System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Voice.Calls.Participants;

/// <summary>
/// A participant to add to a call
/// </summary>
[JsonConverter(typeof(CallParticipantTargetConverter))]
public record class CallParticipantTarget : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public string? ValueValue {
        get {
            return Match<string?>(unionMember0: ( x )=>x.ValueValue,
            unionMember1: ( x )=>x.Value);
        }
    }

    public CallParticipantTarget (
        UnionMember0 value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public CallParticipantTarget (
        UnionMember1 value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public CallParticipantTarget (JsonElement element)
    { this._element = element; }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="UnionMember0"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickUnionMember0(out var value)) {
///     // `value` is of type `UnionMember0`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickUnionMember0([NotNullWhen(true)] out UnionMember0? value)
    {
        value =this.Value as UnionMember0 ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="UnionMember1"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickUnionMember1(out var value)) {
///     // `value` is of type `UnionMember1`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickUnionMember1([NotNullWhen(true)] out UnionMember1? value)
    {
        value =this.Value as UnionMember1 ;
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
///     (UnionMember0 value) =&gt; {...},
///     (UnionMember1 value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<UnionMember0> unionMember0,
        System::Action<UnionMember1> unionMember1
    )
    {
        switch (this.Value)
        {
            case UnionMember0 value:
                unionMember0(value);
                break;
            case UnionMember1 value:
                unionMember1(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of CallParticipantTarget");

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
///     (UnionMember0 value) =&gt; {...},
///     (UnionMember1 value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<UnionMember0, T> unionMember0,
        System::Func<UnionMember1, T> unionMember1
    )
    {
        return this.Value switch
        {
            UnionMember0 value=>unionMember0(value),
            UnionMember1 value=>unionMember1(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of CallParticipantTarget")
        } ;
    }

    public static implicit operator CallParticipantTarget (
        UnionMember0 value
    )=> new(value) ;

    public static implicit operator CallParticipantTarget (
        UnionMember1 value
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
            throw new SentInvalidDataException("Data did not match any variant of CallParticipantTarget");
        }
        this.Switch((unionMember0) => unionMember0.Validate(),
        (unionMember1) => unionMember1.Validate());
    }

    public virtual bool Equals(CallParticipantTarget? other)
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
        { UnionMember0 _=>0, UnionMember1 _=>1, _ =>-1 } ;
    }
}

sealed class CallParticipantTargetConverter : JsonConverter<CallParticipantTarget>
{
    public override CallParticipantTarget? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(
            ref reader,
            options
        );
        try
        {
            var deserialized = JsonSerializer.Deserialize<UnionMember0>(element, options);
            if (deserialized != null) {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<UnionMember1>(element, options);
            if (deserialized != null) {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        CallParticipantTarget value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value.Json, options); }
}

[JsonConverter(typeof(JsonModelConverter<UnionMember0, UnionMember0FromRaw>))]
public sealed record class UnionMember0 : JsonModel
{
    public ApiEnum<string, Kind>? Kind {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Kind>>(
                "kind"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("kind", value);
        }
    }

    /// <summary>
    /// For user, an identity matching ^[A-Za-z0-9_-]{1,200}$. For number, an E.164
    /// phone number.
    /// </summary>
    public string? ValueValue {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "value"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("value", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Kind?.Validate();
        _ = this.ValueValue;
    }

    public UnionMember0 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public UnionMember0 (UnionMember0 unionMember0) : base(unionMember0)
    {  }
    #pragma warning restore CS8618

    public UnionMember0 (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    UnionMember0 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="UnionMember0FromRaw.FromRawUnchecked"/>
    public static UnionMember0 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class UnionMember0FromRaw : IFromRawJson<UnionMember0>
{
    /// <inheritdoc/>
    public UnionMember0 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>UnionMember0.FromRawUnchecked(rawData);
}[JsonConverter(typeof(KindConverter))]
public enum Kind
{
    Number
}sealed class KindConverter : JsonConverter<Kind>
{
    public override Kind Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        { "number"=>Kind.Number, _ =>(Kind)(-1) };
    }

    public override void Write(
        Utf8JsonWriter writer, Kind value, JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            Kind.Number=>"number",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(JsonModelConverter<UnionMember1, UnionMember1FromRaw>))]
public sealed record class UnionMember1 : JsonModel
{
    /// <summary>
    /// user for one of your app users, number for a phone number
    /// </summary>
    public ApiEnum<string, UnionMember1Kind>? Kind {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, UnionMember1Kind>>(
                "kind"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("kind", value);
        }
    }

    public string? Value {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "value"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("value", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Kind?.Validate();
        _ = this.Value;
    }

    public UnionMember1 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public UnionMember1 (UnionMember1 unionMember1) : base(unionMember1)
    {  }
    #pragma warning restore CS8618

    public UnionMember1 (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    UnionMember1 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="UnionMember1FromRaw.FromRawUnchecked"/>
    public static UnionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class UnionMember1FromRaw : IFromRawJson<UnionMember1>
{
    /// <inheritdoc/>
    public UnionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>UnionMember1.FromRawUnchecked(rawData);
}/// <summary>
/// user for one of your app users, number for a phone number
/// </summary>
[JsonConverter(typeof(UnionMember1KindConverter))]
public enum UnionMember1Kind
{
    User, Number
}sealed class UnionMember1KindConverter : JsonConverter<UnionMember1Kind>
{
    public override UnionMember1Kind Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user"=>UnionMember1Kind.User,
            "number"=>UnionMember1Kind.Number,
            _ =>(UnionMember1Kind)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UnionMember1Kind value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            UnionMember1Kind.User=>"user",
            UnionMember1Kind.Number=>"number",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}