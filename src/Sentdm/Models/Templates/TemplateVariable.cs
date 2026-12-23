using System = System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Templates;

[JsonConverter(typeof(TemplateVariableConverter))]
public record class TemplateVariable : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public JsonElement Props {
        get {
            return Match(templateVariableUnionMember0: ( x )=>x.Props,
            templateVariableUnionMember1: ( x )=>x.Props,
            templateVariableUnionMember2: ( x )=>x.Props);
        }
    }

    public int? ID {
        get {
            return Match<int?>(templateVariableUnionMember0: ( x )=>x.ID,
            templateVariableUnionMember1: ( x )=>x.ID,
            templateVariableUnionMember2: ( x )=>x.ID);
        }
    }

    public string? Name {
        get {
            return Match<string?>(templateVariableUnionMember0: ( x )=>x.Name,
            templateVariableUnionMember1: ( x )=>x.Name,
            templateVariableUnionMember2: ( x )=>x.Name);
        }
    }

    public TemplateVariable (
        TemplateVariableUnionMember0 value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateVariable (
        TemplateVariableUnionMember1 value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateVariable (
        TemplateVariableUnionMember2 value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateVariable (JsonElement element)
    { this._element = element; }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="TemplateVariableUnionMember0"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickTemplateVariableUnionMember0(out var value)) {
///     // `value` is of type `TemplateVariableUnionMember0`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickTemplateVariableUnionMember0(
        [NotNullWhen(true)] out TemplateVariableUnionMember0? value
    )
    {
        value =this.Value as TemplateVariableUnionMember0 ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="TemplateVariableUnionMember1"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickTemplateVariableUnionMember1(out var value)) {
///     // `value` is of type `TemplateVariableUnionMember1`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickTemplateVariableUnionMember1(
        [NotNullWhen(true)] out TemplateVariableUnionMember1? value
    )
    {
        value =this.Value as TemplateVariableUnionMember1 ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="TemplateVariableUnionMember2"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickTemplateVariableUnionMember2(out var value)) {
///     // `value` is of type `TemplateVariableUnionMember2`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickTemplateVariableUnionMember2(
        [NotNullWhen(true)] out TemplateVariableUnionMember2? value
    )
    {
        value =this.Value as TemplateVariableUnionMember2 ;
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
///     (TemplateVariableUnionMember0 value) =&gt; {...},
///     (TemplateVariableUnionMember1 value) =&gt; {...},
///     (TemplateVariableUnionMember2 value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<TemplateVariableUnionMember0> templateVariableUnionMember0,
        System::Action<TemplateVariableUnionMember1> templateVariableUnionMember1,
        System::Action<TemplateVariableUnionMember2> templateVariableUnionMember2
    )
    {
        switch (this.Value)
        {
            case TemplateVariableUnionMember0 value:
                templateVariableUnionMember0(value);
                break;
            case TemplateVariableUnionMember1 value:
                templateVariableUnionMember1(value);
                break;
            case TemplateVariableUnionMember2 value:
                templateVariableUnionMember2(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of TemplateVariable");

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
///     (TemplateVariableUnionMember0 value) =&gt; {...},
///     (TemplateVariableUnionMember1 value) =&gt; {...},
///     (TemplateVariableUnionMember2 value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<TemplateVariableUnionMember0, T> templateVariableUnionMember0,
        System::Func<TemplateVariableUnionMember1, T> templateVariableUnionMember1,
        System::Func<TemplateVariableUnionMember2, T> templateVariableUnionMember2
    )
    {
        return this.Value switch
        {
            TemplateVariableUnionMember0 value=>templateVariableUnionMember0(value),
            TemplateVariableUnionMember1 value=>templateVariableUnionMember1(value),
            TemplateVariableUnionMember2 value=>templateVariableUnionMember2(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of TemplateVariable")
        } ;
    }

    public static implicit operator TemplateVariable (
        TemplateVariableUnionMember0 value
    )=> new(value) ;

    public static implicit operator TemplateVariable (
        TemplateVariableUnionMember1 value
    )=> new(value) ;

    public static implicit operator TemplateVariable (
        TemplateVariableUnionMember2 value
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
            throw new SentInvalidDataException("Data did not match any variant of TemplateVariable");
        }
        this.Switch((templateVariableUnionMember0) => templateVariableUnionMember0.Validate(),
        (templateVariableUnionMember1) => templateVariableUnionMember1.Validate(),
        (templateVariableUnionMember2) => templateVariableUnionMember2.Validate());
    }

    public virtual bool Equals(TemplateVariable? other)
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
            TemplateVariableUnionMember0 _=>0,
            TemplateVariableUnionMember1 _=>1,
            TemplateVariableUnionMember2 _=>2,
            _ =>-1
        } ;
    }
}

sealed class TemplateVariableConverter : JsonConverter<TemplateVariable>
{
    public override TemplateVariable? Read(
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
            var deserialized = JsonSerializer.Deserialize<TemplateVariableUnionMember0>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<TemplateVariableUnionMember1>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<TemplateVariableUnionMember2>(element, options);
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
        TemplateVariable value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value.Json, options); }
}

[JsonConverter(typeof(JsonModelConverter<TemplateVariableUnionMember0, TemplateVariableUnionMember0FromRaw>))]
public sealed record class TemplateVariableUnionMember0 : JsonModel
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

    public required ApiEnum<string, TemplateVariableUnionMember0Type> Type {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, TemplateVariableUnionMember0Type>>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The variable's index, and the number its {{index:variable}} placeholder refers
    /// to.              Omitting it is only safe for a section holding a single
    /// variable. The field is a non-nullable int, so every variable that leaves
    /// it out defaults to 0, and a section with two such variables is refused by
    /// the unique-id rule ("variables must have unique IDs"). Number them from 0
    /// in the order they appear.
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

    /// <summary>
    /// The variable's name, and the key callers use for it in a send request's parameters
    /// object. Must start with a letter and hold only letters, digits and underscores.
    /// </summary>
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Props;
        this.Type.Validate();
        _ = this.ID;
        _ = this.Name;
    }

    public TemplateVariableUnionMember0 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateVariableUnionMember0 (
        TemplateVariableUnionMember0 templateVariableUnionMember0
    ) : base(templateVariableUnionMember0)
    {  }
    #pragma warning restore CS8618

    public TemplateVariableUnionMember0 (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateVariableUnionMember0 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplateVariableUnionMember0FromRaw.FromRawUnchecked"/>
    public static TemplateVariableUnionMember0 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class TemplateVariableUnionMember0FromRaw : IFromRawJson<TemplateVariableUnionMember0>
{
    /// <inheritdoc/>
    public TemplateVariableUnionMember0 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateVariableUnionMember0.FromRawUnchecked(rawData);
}[JsonConverter(typeof(TemplateVariableUnionMember0TypeConverter))]
public enum TemplateVariableUnionMember0Type
{
    Variable
}sealed class TemplateVariableUnionMember0TypeConverter : JsonConverter<TemplateVariableUnionMember0Type>
{
    public override TemplateVariableUnionMember0Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "variable"=>TemplateVariableUnionMember0Type.Variable,
            _ =>(TemplateVariableUnionMember0Type)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateVariableUnionMember0Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            TemplateVariableUnionMember0Type.Variable=>"variable",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(JsonModelConverter<TemplateVariableUnionMember1, TemplateVariableUnionMember1FromRaw>))]
public sealed record class TemplateVariableUnionMember1 : JsonModel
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

    public required ApiEnum<string, TemplateVariableUnionMember1Type> Type {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, TemplateVariableUnionMember1Type>>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The variable's index, and the number its {{index:variable}} placeholder refers
    /// to.              Omitting it is only safe for a section holding a single
    /// variable. The field is a non-nullable int, so every variable that leaves
    /// it out defaults to 0, and a section with two such variables is refused by
    /// the unique-id rule ("variables must have unique IDs"). Number them from 0
    /// in the order they appear.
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

    /// <summary>
    /// The variable's name, and the key callers use for it in a send request's parameters
    /// object. Must start with a letter and hold only letters, digits and underscores.
    /// </summary>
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Props;
        this.Type.Validate();
        _ = this.ID;
        _ = this.Name;
    }

    public TemplateVariableUnionMember1 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateVariableUnionMember1 (
        TemplateVariableUnionMember1 templateVariableUnionMember1
    ) : base(templateVariableUnionMember1)
    {  }
    #pragma warning restore CS8618

    public TemplateVariableUnionMember1 (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateVariableUnionMember1 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplateVariableUnionMember1FromRaw.FromRawUnchecked"/>
    public static TemplateVariableUnionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class TemplateVariableUnionMember1FromRaw : IFromRawJson<TemplateVariableUnionMember1>
{
    /// <inheritdoc/>
    public TemplateVariableUnionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateVariableUnionMember1.FromRawUnchecked(rawData);
}[JsonConverter(typeof(TemplateVariableUnionMember1TypeConverter))]
public enum TemplateVariableUnionMember1Type
{
    Link
}sealed class TemplateVariableUnionMember1TypeConverter : JsonConverter<TemplateVariableUnionMember1Type>
{
    public override TemplateVariableUnionMember1Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "link"=>TemplateVariableUnionMember1Type.Link,
            _ =>(TemplateVariableUnionMember1Type)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateVariableUnionMember1Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            TemplateVariableUnionMember1Type.Link=>"link",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(JsonModelConverter<TemplateVariableUnionMember2, TemplateVariableUnionMember2FromRaw>))]
public sealed record class TemplateVariableUnionMember2 : JsonModel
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

    public required ApiEnum<string, TemplateVariableUnionMember2Type> Type {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, TemplateVariableUnionMember2Type>>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The variable's index, and the number its {{index:variable}} placeholder refers
    /// to.              Omitting it is only safe for a section holding a single
    /// variable. The field is a non-nullable int, so every variable that leaves
    /// it out defaults to 0, and a section with two such variables is refused by
    /// the unique-id rule ("variables must have unique IDs"). Number them from 0
    /// in the order they appear.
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

    /// <summary>
    /// The variable's name, and the key callers use for it in a send request's parameters
    /// object. Must start with a letter and hold only letters, digits and underscores.
    /// </summary>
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Props;
        this.Type.Validate();
        _ = this.ID;
        _ = this.Name;
    }

    public TemplateVariableUnionMember2 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateVariableUnionMember2 (
        TemplateVariableUnionMember2 templateVariableUnionMember2
    ) : base(templateVariableUnionMember2)
    {  }
    #pragma warning restore CS8618

    public TemplateVariableUnionMember2 (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateVariableUnionMember2 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplateVariableUnionMember2FromRaw.FromRawUnchecked"/>
    public static TemplateVariableUnionMember2 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class TemplateVariableUnionMember2FromRaw : IFromRawJson<TemplateVariableUnionMember2>
{
    /// <inheritdoc/>
    public TemplateVariableUnionMember2 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateVariableUnionMember2.FromRawUnchecked(rawData);
}[JsonConverter(typeof(TemplateVariableUnionMember2TypeConverter))]
public enum TemplateVariableUnionMember2Type
{
    Media
}sealed class TemplateVariableUnionMember2TypeConverter : JsonConverter<TemplateVariableUnionMember2Type>
{
    public override TemplateVariableUnionMember2Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "media"=>TemplateVariableUnionMember2Type.Media,
            _ =>(TemplateVariableUnionMember2Type)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateVariableUnionMember2Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            TemplateVariableUnionMember2Type.Media=>"media",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}