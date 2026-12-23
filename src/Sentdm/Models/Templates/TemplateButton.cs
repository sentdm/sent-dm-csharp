using System = System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Templates;

/// <summary>
/// Interactive button in a message template
/// </summary>
[JsonConverter(typeof(TemplateButtonConverter))]
public record class TemplateButton : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public int? ID {
        get {
            return Match<int?>(unionMember0: ( x )=>x.ID,
            unionMember1: ( x )=>x.ID,
            unionMember2: ( x )=>x.ID,
            unionMember3: ( x )=>x.ID,
            unionMember4: ( x )=>x.ID,
            unionMember5: ( x )=>x.ID);
        }
    }

    public TemplateButton (UnionMember0 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateButton (UnionMember1 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateButton (UnionMember2 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateButton (UnionMember3 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateButton (UnionMember4 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateButton (UnionMember5 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateButton (JsonElement element)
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
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="UnionMember2"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickUnionMember2(out var value)) {
///     // `value` is of type `UnionMember2`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickUnionMember2([NotNullWhen(true)] out UnionMember2? value)
    {
        value =this.Value as UnionMember2 ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="UnionMember3"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickUnionMember3(out var value)) {
///     // `value` is of type `UnionMember3`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickUnionMember3([NotNullWhen(true)] out UnionMember3? value)
    {
        value =this.Value as UnionMember3 ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="UnionMember4"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickUnionMember4(out var value)) {
///     // `value` is of type `UnionMember4`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickUnionMember4([NotNullWhen(true)] out UnionMember4? value)
    {
        value =this.Value as UnionMember4 ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="UnionMember5"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickUnionMember5(out var value)) {
///     // `value` is of type `UnionMember5`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickUnionMember5([NotNullWhen(true)] out UnionMember5? value)
    {
        value =this.Value as UnionMember5 ;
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
///     (UnionMember1 value) =&gt; {...},
///     (UnionMember2 value) =&gt; {...},
///     (UnionMember3 value) =&gt; {...},
///     (UnionMember4 value) =&gt; {...},
///     (UnionMember5 value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<UnionMember0> unionMember0,
        System::Action<UnionMember1> unionMember1,
        System::Action<UnionMember2> unionMember2,
        System::Action<UnionMember3> unionMember3,
        System::Action<UnionMember4> unionMember4,
        System::Action<UnionMember5> unionMember5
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
            case UnionMember2 value:
                unionMember2(value);
                break;
            case UnionMember3 value:
                unionMember3(value);
                break;
            case UnionMember4 value:
                unionMember4(value);
                break;
            case UnionMember5 value:
                unionMember5(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of TemplateButton");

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
///     (UnionMember1 value) =&gt; {...},
///     (UnionMember2 value) =&gt; {...},
///     (UnionMember3 value) =&gt; {...},
///     (UnionMember4 value) =&gt; {...},
///     (UnionMember5 value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<UnionMember0, T> unionMember0,
        System::Func<UnionMember1, T> unionMember1,
        System::Func<UnionMember2, T> unionMember2,
        System::Func<UnionMember3, T> unionMember3,
        System::Func<UnionMember4, T> unionMember4,
        System::Func<UnionMember5, T> unionMember5
    )
    {
        return this.Value switch
        {
            UnionMember0 value=>unionMember0(value),
            UnionMember1 value=>unionMember1(value),
            UnionMember2 value=>unionMember2(value),
            UnionMember3 value=>unionMember3(value),
            UnionMember4 value=>unionMember4(value),
            UnionMember5 value=>unionMember5(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of TemplateButton")
        } ;
    }

    public static implicit operator TemplateButton (
        UnionMember0 value
    )=> new(value) ;

    public static implicit operator TemplateButton (
        UnionMember1 value
    )=> new(value) ;

    public static implicit operator TemplateButton (
        UnionMember2 value
    )=> new(value) ;

    public static implicit operator TemplateButton (
        UnionMember3 value
    )=> new(value) ;

    public static implicit operator TemplateButton (
        UnionMember4 value
    )=> new(value) ;

    public static implicit operator TemplateButton (
        UnionMember5 value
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
            throw new SentInvalidDataException("Data did not match any variant of TemplateButton");
        }
        this.Switch((unionMember0) => unionMember0.Validate(),
        (unionMember1) => unionMember1.Validate(),
        (unionMember2) => unionMember2.Validate(),
        (unionMember3) => unionMember3.Validate(),
        (unionMember4) => unionMember4.Validate(),
        (unionMember5) => unionMember5.Validate());
    }

    public virtual bool Equals(TemplateButton? other)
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
            UnionMember0 _=>0,
            UnionMember1 _=>1,
            UnionMember2 _=>2,
            UnionMember3 _=>3,
            UnionMember4 _=>4,
            UnionMember5 _=>5,
            _ =>-1
        } ;
    }
}

sealed class TemplateButtonConverter : JsonConverter<TemplateButton>
{
    public override TemplateButton? Read(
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

        try
        {
            var deserialized = JsonSerializer.Deserialize<UnionMember2>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<UnionMember3>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<UnionMember4>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<UnionMember5>(element, options);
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
        TemplateButton value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value.Json, options); }
}

[JsonConverter(typeof(JsonModelConverter<UnionMember0, UnionMember0FromRaw>))]
public sealed record class UnionMember0 : JsonModel
{
    public required JsonElement Props {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotAbsentElement(
                "props"
            );
        }
        init { this._rawData.Set("props", value); }
    }

    public required ApiEnum<string, global::Sentdm.Models.Templates.Type> Type {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, global::Sentdm.Models.Templates.Type>>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The button's identifier (1-based index), unique within the template.
    ///         Omitting it is only safe for a template holding a single button. The
    /// field is a non-nullable int, so every button that leaves it out defaults to
    /// 0, and two such buttons are refused by the unique-id rule ("Button IDs must
    /// be unique"). Number them from 1 in the order they should appear — order matters
    /// on RCS, where only the first four buttons render.
    /// </summary>
    public int? ID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Props;
        this.Type.Validate();
        _ = this.ID;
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
}[JsonConverter(typeof(TypeConverter))]
public enum Type
{
    QuickReply
}sealed class TypeConverter : JsonConverter<global::Sentdm.Models.Templates.Type>
{
    public override global::Sentdm.Models.Templates.Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "QUICK_REPLY"=>global::Sentdm.Models.Templates.Type.QuickReply,
            _ =>(global::Sentdm.Models.Templates.Type)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        global::Sentdm.Models.Templates.Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            global::Sentdm.Models.Templates.Type.QuickReply=>"QUICK_REPLY",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(JsonModelConverter<UnionMember1, UnionMember1FromRaw>))]
public sealed record class UnionMember1 : JsonModel
{
    public required JsonElement Props {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotAbsentElement(
                "props"
            );
        }
        init { this._rawData.Set("props", value); }
    }

    public required ApiEnum<string, UnionMember1Type> Type {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, UnionMember1Type>>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The button's identifier (1-based index), unique within the template.
    ///         Omitting it is only safe for a template holding a single button. The
    /// field is a non-nullable int, so every button that leaves it out defaults to
    /// 0, and two such buttons are refused by the unique-id rule ("Button IDs must
    /// be unique"). Number them from 1 in the order they should appear — order matters
    /// on RCS, where only the first four buttons render.
    /// </summary>
    public int? ID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Props;
        this.Type.Validate();
        _ = this.ID;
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
}[JsonConverter(typeof(UnionMember1TypeConverter))]
public enum UnionMember1Type
{
    PhoneNumber
}sealed class UnionMember1TypeConverter : JsonConverter<UnionMember1Type>
{
    public override UnionMember1Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "PHONE_NUMBER"=>UnionMember1Type.PhoneNumber,
            _ =>(UnionMember1Type)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UnionMember1Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            UnionMember1Type.PhoneNumber=>"PHONE_NUMBER",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(JsonModelConverter<UnionMember2, UnionMember2FromRaw>))]
public sealed record class UnionMember2 : JsonModel
{
    public required JsonElement Props {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotAbsentElement(
                "props"
            );
        }
        init { this._rawData.Set("props", value); }
    }

    public required ApiEnum<string, UnionMember2Type> Type {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, UnionMember2Type>>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The button's identifier (1-based index), unique within the template.
    ///         Omitting it is only safe for a template holding a single button. The
    /// field is a non-nullable int, so every button that leaves it out defaults to
    /// 0, and two such buttons are refused by the unique-id rule ("Button IDs must
    /// be unique"). Number them from 1 in the order they should appear — order matters
    /// on RCS, where only the first four buttons render.
    /// </summary>
    public int? ID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Props;
        this.Type.Validate();
        _ = this.ID;
    }

    public UnionMember2 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public UnionMember2 (UnionMember2 unionMember2) : base(unionMember2)
    {  }
    #pragma warning restore CS8618

    public UnionMember2 (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    UnionMember2 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="UnionMember2FromRaw.FromRawUnchecked"/>
    public static UnionMember2 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class UnionMember2FromRaw : IFromRawJson<UnionMember2>
{
    /// <inheritdoc/>
    public UnionMember2 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>UnionMember2.FromRawUnchecked(rawData);
}[JsonConverter(typeof(UnionMember2TypeConverter))]
public enum UnionMember2Type
{
    CopyCode
}sealed class UnionMember2TypeConverter : JsonConverter<UnionMember2Type>
{
    public override UnionMember2Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        { "COPY_CODE"=>UnionMember2Type.CopyCode, _ =>(UnionMember2Type)(-1) };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UnionMember2Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            UnionMember2Type.CopyCode=>"COPY_CODE",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(JsonModelConverter<UnionMember3, UnionMember3FromRaw>))]
public sealed record class UnionMember3 : JsonModel
{
    public required JsonElement Props {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotAbsentElement(
                "props"
            );
        }
        init { this._rawData.Set("props", value); }
    }

    public required ApiEnum<string, UnionMember3Type> Type {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, UnionMember3Type>>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The button's identifier (1-based index), unique within the template.
    ///         Omitting it is only safe for a template holding a single button. The
    /// field is a non-nullable int, so every button that leaves it out defaults to
    /// 0, and two such buttons are refused by the unique-id rule ("Button IDs must
    /// be unique"). Number them from 1 in the order they should appear — order matters
    /// on RCS, where only the first four buttons render.
    /// </summary>
    public int? ID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Props;
        this.Type.Validate();
        _ = this.ID;
    }

    public UnionMember3 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public UnionMember3 (UnionMember3 unionMember3) : base(unionMember3)
    {  }
    #pragma warning restore CS8618

    public UnionMember3 (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    UnionMember3 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="UnionMember3FromRaw.FromRawUnchecked"/>
    public static UnionMember3 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class UnionMember3FromRaw : IFromRawJson<UnionMember3>
{
    /// <inheritdoc/>
    public UnionMember3 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>UnionMember3.FromRawUnchecked(rawData);
}[JsonConverter(typeof(UnionMember3TypeConverter))]
public enum UnionMember3Type
{
    VoiceCall
}sealed class UnionMember3TypeConverter : JsonConverter<UnionMember3Type>
{
    public override UnionMember3Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "VOICE_CALL"=>UnionMember3Type.VoiceCall, _ =>(UnionMember3Type)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UnionMember3Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            UnionMember3Type.VoiceCall=>"VOICE_CALL",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(JsonModelConverter<UnionMember4, UnionMember4FromRaw>))]
public sealed record class UnionMember4 : JsonModel
{
    public required JsonElement Props {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotAbsentElement(
                "props"
            );
        }
        init { this._rawData.Set("props", value); }
    }

    public required ApiEnum<string, UnionMember4Type> Type {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, UnionMember4Type>>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The button's identifier (1-based index), unique within the template.
    ///         Omitting it is only safe for a template holding a single button. The
    /// field is a non-nullable int, so every button that leaves it out defaults to
    /// 0, and two such buttons are refused by the unique-id rule ("Button IDs must
    /// be unique"). Number them from 1 in the order they should appear — order matters
    /// on RCS, where only the first four buttons render.
    /// </summary>
    public int? ID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Props;
        this.Type.Validate();
        _ = this.ID;
    }

    public UnionMember4 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public UnionMember4 (UnionMember4 unionMember4) : base(unionMember4)
    {  }
    #pragma warning restore CS8618

    public UnionMember4 (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    UnionMember4 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="UnionMember4FromRaw.FromRawUnchecked"/>
    public static UnionMember4 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class UnionMember4FromRaw : IFromRawJson<UnionMember4>
{
    /// <inheritdoc/>
    public UnionMember4 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>UnionMember4.FromRawUnchecked(rawData);
}[JsonConverter(typeof(UnionMember4TypeConverter))]
public enum UnionMember4Type
{
    Otp
}sealed class UnionMember4TypeConverter : JsonConverter<UnionMember4Type>
{
    public override UnionMember4Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        { "OTP"=>UnionMember4Type.Otp, _ =>(UnionMember4Type)(-1) };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UnionMember4Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            UnionMember4Type.Otp=>"OTP",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(JsonModelConverter<UnionMember5, UnionMember5FromRaw>))]
public sealed record class UnionMember5 : JsonModel
{
    public required Props Props {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Props>(
                "props"
            );
        }
        init { this._rawData.Set("props", value); }
    }

    public required ApiEnum<string, UnionMember5Type> Type {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, UnionMember5Type>>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The button's identifier (1-based index), unique within the template.
    ///         Omitting it is only safe for a template holding a single button. The
    /// field is a non-nullable int, so every button that leaves it out defaults to
    /// 0, and two such buttons are refused by the unique-id rule ("Button IDs must
    /// be unique"). Number them from 1 in the order they should appear — order matters
    /// on RCS, where only the first four buttons render.
    /// </summary>
    public int? ID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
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

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Props.Validate();
        this.Type.Validate();
        _ = this.ID;
    }

    public UnionMember5 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public UnionMember5 (UnionMember5 unionMember5) : base(unionMember5)
    {  }
    #pragma warning restore CS8618

    public UnionMember5 (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    UnionMember5 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="UnionMember5FromRaw.FromRawUnchecked"/>
    public static UnionMember5 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class UnionMember5FromRaw : IFromRawJson<UnionMember5>
{
    /// <inheritdoc/>
    public UnionMember5 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>UnionMember5.FromRawUnchecked(rawData);
}[JsonConverter(typeof(PropsConverter))]
public record class Props : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Props (UrlType value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Props (PropsUnionMember1 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Props (JsonElement element)
    { this._element = element; }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="UrlType"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickUrlType(out var value)) {
///     // `value` is of type `UrlType`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickUrlType([NotNullWhen(true)] out UrlType? value)
    {
        value =this.Value as UrlType ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="PropsUnionMember1"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickPropsUnionMember1(out var value)) {
///     // `value` is of type `PropsUnionMember1`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickPropsUnionMember1(
        [NotNullWhen(true)] out PropsUnionMember1? value
    )
    {
        value =this.Value as PropsUnionMember1 ;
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
///     (UrlType value) =&gt; {...},
///     (PropsUnionMember1 value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<UrlType> urlType,
        System::Action<PropsUnionMember1> propsUnionMember1
    )
    {
        switch (this.Value)
        {
            case UrlType value:
                urlType(value);
                break;
            case PropsUnionMember1 value:
                propsUnionMember1(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Props");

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
///     (UrlType value) =&gt; {...},
///     (PropsUnionMember1 value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<UrlType, T> urlType,
        System::Func<PropsUnionMember1, T> propsUnionMember1
    )
    {
        return this.Value switch
        {
            UrlType value=>urlType(value),
            PropsUnionMember1 value=>propsUnionMember1(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Props")
        } ;
    }

    public static implicit operator Props (UrlType value)=> new(value) ;

    public static implicit operator Props (
        PropsUnionMember1 value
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
            throw new SentInvalidDataException("Data did not match any variant of Props");
        }
        this.Switch((urlType) => urlType.Validate(),
        (propsUnionMember1) => propsUnionMember1.Validate());
    }

    public virtual bool Equals(Props? other)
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
        { UrlType _=>0, PropsUnionMember1 _=>1, _ =>-1 } ;
    }
}sealed class PropsConverter : JsonConverter<Props>
{
    public override Props? Read(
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
            var deserialized = JsonSerializer.Deserialize<UrlType>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<PropsUnionMember1>(element, options);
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
        Utf8JsonWriter writer, Props value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value.Json, options); }
}[JsonConverter(typeof(JsonModelConverter<UrlType, UrlTypeFromRaw>))]
public sealed record class UrlType : JsonModel
{
    public required ApiEnum<string, UrlTypeUrlType> UrlTypeValue {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, UrlTypeUrlType>>(
                "urlType"
            );
        }
        init { this._rawData.Set("urlType", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    { this.UrlTypeValue.Validate(); }

    public UrlType ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public UrlType (UrlType urlType) : base(urlType)
    {  }
    #pragma warning restore CS8618

    public UrlType (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    UrlType (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="UrlTypeFromRaw.FromRawUnchecked"/>
    public static UrlType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public UrlType (ApiEnum<string, UrlTypeUrlType> urlTypeValue) : this()
    { this.UrlTypeValue = urlTypeValue; }
}class UrlTypeFromRaw : IFromRawJson<UrlType>
{
    /// <inheritdoc/>
    public UrlType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>UrlType.FromRawUnchecked(rawData);
}[JsonConverter(typeof(UrlTypeUrlTypeConverter))]
public enum UrlTypeUrlType
{
    Static
}sealed class UrlTypeUrlTypeConverter : JsonConverter<UrlTypeUrlType>
{
    public override UrlTypeUrlType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        { "static"=>UrlTypeUrlType.Static, _ =>(UrlTypeUrlType)(-1) };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UrlTypeUrlType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            UrlTypeUrlType.Static=>"static",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(JsonModelConverter<PropsUnionMember1, PropsUnionMember1FromRaw>))]
public sealed record class PropsUnionMember1 : JsonModel
{
    public required IReadOnlyList<JsonElement> Variables {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<JsonElement>>(
                "variables"
            );
        }
        init {
            this._rawData.Set<ImmutableArray<JsonElement>>(
                "variables",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public string? Url {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "url"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("url", value);
        }
    }

    public ApiEnum<string, PropsUnionMember1UrlType>? UrlType {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, PropsUnionMember1UrlType>>(
                "urlType"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("urlType", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Variables;
        _ = this.Url;
        this.UrlType?.Validate();
    }

    public PropsUnionMember1 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public PropsUnionMember1 (PropsUnionMember1 propsUnionMember1) : base(
        propsUnionMember1
    )
    {  }
    #pragma warning restore CS8618

    public PropsUnionMember1 (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    PropsUnionMember1 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="PropsUnionMember1FromRaw.FromRawUnchecked"/>
    public static PropsUnionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public PropsUnionMember1 (IReadOnlyList<JsonElement> variables) : this()
    { this.Variables = variables; }
}class PropsUnionMember1FromRaw : IFromRawJson<PropsUnionMember1>
{
    /// <inheritdoc/>
    public PropsUnionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>PropsUnionMember1.FromRawUnchecked(rawData);
}[JsonConverter(typeof(PropsUnionMember1UrlTypeConverter))]
public enum PropsUnionMember1UrlType
{
    Dynamic
}sealed class PropsUnionMember1UrlTypeConverter : JsonConverter<PropsUnionMember1UrlType>
{
    public override PropsUnionMember1UrlType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "dynamic"=>PropsUnionMember1UrlType.Dynamic,
            _ =>(PropsUnionMember1UrlType)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PropsUnionMember1UrlType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            PropsUnionMember1UrlType.Dynamic=>"dynamic",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(UnionMember5TypeConverter))]
public enum UnionMember5Type
{
    Url
}sealed class UnionMember5TypeConverter : JsonConverter<UnionMember5Type>
{
    public override UnionMember5Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        { "URL"=>UnionMember5Type.Url, _ =>(UnionMember5Type)(-1) };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UnionMember5Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            UnionMember5Type.Url=>"URL",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}