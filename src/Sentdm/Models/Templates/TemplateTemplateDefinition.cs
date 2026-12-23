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
/// Complete definition of a message template including header, body, footer, and buttons
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateTemplateDefinition, TemplateTemplateDefinitionFromRaw>))]
public sealed record class TemplateTemplateDefinition : JsonModel
{
    /// <summary>
    /// Body section of a message template.              A body picks one of two
    /// authoring strategies, and mixing them is refused (TemplateDefinitionValidator.HaveValidChannelConfiguration):
    /// a shared multiChannel body on its own, or an explicit sms + whatsapp pair,
    /// both present.              multiChannel together with sms or whatsapp is rejected,
    /// and so is sms or whatsapp on its own — every template is expected to be deliverable
    /// on every channel. rcs is the one true override: it may accompany either strategy
    /// to vary the copy, but cannot stand alone.
    /// </summary>
    public required TemplateBody Body {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateBody>(
                "body"
            );
        }
        init { this._rawData.Set("body", value); }
    }

    /// <summary>
    /// Configuration specific to AUTHENTICATION category templates (optional)
    /// </summary>
    public TemplateTemplateDefinitionAuthenticationConfig? AuthenticationConfig {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionAuthenticationConfig>(
                "authenticationConfig"
            );
        }
        init { this._rawData.Set("authenticationConfig", value); }
    }

    /// <summary>
    /// Optional list of interactive buttons (e.g., quick replies, URLs, phone numbers)
    /// </summary>
    public IReadOnlyList<TemplateButton>? Buttons {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<TemplateButton>>(
                "buttons"
            );
        }
        init {
            this._rawData.Set<ImmutableArray<TemplateButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The version of the template definition format
    /// </summary>
    public string? DefinitionVersion {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "definitionVersion"
            );
        }
        init { this._rawData.Set("definitionVersion", value); }
    }

    /// <summary>
    /// Optional template footer with optional variables
    /// </summary>
    public Footer? Footer {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Footer>(
                "footer"
            );
        }
        init { this._rawData.Set("footer", value); }
    }

    /// <summary>
    /// Optional template header with optional variables
    /// </summary>
    public Header? Header {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Header>(
                "header"
            );
        }
        init { this._rawData.Set("header", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Body.Validate();
        this.AuthenticationConfig?.Validate();
        foreach (var item in this.Buttons ?? [])
        {
            item.Validate();
        }
        _ = this.DefinitionVersion;
        this.Footer?.Validate();
        this.Header?.Validate();
    }

    public TemplateTemplateDefinition ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinition (
        TemplateTemplateDefinition templateTemplateDefinition
    ) : base(templateTemplateDefinition)
    {  }
    #pragma warning restore CS8618

    public TemplateTemplateDefinition (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinition (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinition FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public TemplateTemplateDefinition (TemplateBody body) : this()
    { this.Body = body; }
}

class TemplateTemplateDefinitionFromRaw : IFromRawJson<TemplateTemplateDefinition>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinition FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateTemplateDefinition.FromRawUnchecked(rawData);
}

/// <summary>
/// Configuration specific to AUTHENTICATION category templates (optional)
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionAuthenticationConfigConverter))]
public record class TemplateTemplateDefinitionAuthenticationConfig : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public TemplateTemplateDefinitionAuthenticationConfig (
        AuthenticationConfig value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionAuthenticationConfig (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="AuthenticationConfig"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickAuthenticationConfig(out var value)) {
///     // `value` is of type `AuthenticationConfig`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickAuthenticationConfig(
        [NotNullWhen(true)] out AuthenticationConfig? value
    )
    {
        value =this.Value as AuthenticationConfig ;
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
///     (AuthenticationConfig value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<AuthenticationConfig> authenticationConfig,
        System::Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case AuthenticationConfig value:
                authenticationConfig(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of TemplateTemplateDefinitionAuthenticationConfig");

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
///     (AuthenticationConfig value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<AuthenticationConfig, T> authenticationConfig,
        System::Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            AuthenticationConfig value=>authenticationConfig(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of TemplateTemplateDefinitionAuthenticationConfig")
        } ;
    }

    public static implicit operator TemplateTemplateDefinitionAuthenticationConfig (
        AuthenticationConfig value
    )=> new(value) ;

    public static implicit operator TemplateTemplateDefinitionAuthenticationConfig (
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
            throw new SentInvalidDataException("Data did not match any variant of TemplateTemplateDefinitionAuthenticationConfig");
        }
        this.Switch((authenticationConfig) => authenticationConfig.Validate(),
        (_) => {});
    }

    public virtual bool Equals(
        TemplateTemplateDefinitionAuthenticationConfig? other
    )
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
        { AuthenticationConfig _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class TemplateTemplateDefinitionAuthenticationConfigConverter : JsonConverter<TemplateTemplateDefinitionAuthenticationConfig?>
{
    public override TemplateTemplateDefinitionAuthenticationConfig? Read(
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
            var deserialized = JsonSerializer.Deserialize<AuthenticationConfig>(element, options);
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
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (System::Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionAuthenticationConfig? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// Optional template footer with optional variables
/// </summary>
[JsonConverter(typeof(FooterConverter))]
public record class Footer : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Footer (TemplateFooter value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Footer (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="TemplateFooter"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickTemplate(out var value)) {
///     // `value` is of type `TemplateFooter`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickTemplate([NotNullWhen(true)] out TemplateFooter? value)
    {
        value =this.Value as TemplateFooter ;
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
///     (TemplateFooter value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<TemplateFooter> template,
        System::Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case TemplateFooter value:
                template(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Footer");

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
///     (TemplateFooter value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<TemplateFooter, T> template,
        System::Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            TemplateFooter value=>template(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Footer")
        } ;
    }

    public static implicit operator Footer (TemplateFooter value)=> new(value) ;

    public static implicit operator Footer (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Footer");
        }
        this.Switch((template) => template.Validate(), (_) => {});
    }

    public virtual bool Equals(Footer? other)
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
        { TemplateFooter _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class FooterConverter : JsonConverter<Footer?>
{
    public override Footer? Read(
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
            var deserialized = JsonSerializer.Deserialize<TemplateFooter>(element, options);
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
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (System::Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer, Footer? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// Optional template header with optional variables
/// </summary>
[JsonConverter(typeof(HeaderConverter))]
public record class Header : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Header (TemplateHeader value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Header (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="TemplateHeader"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickTemplate(out var value)) {
///     // `value` is of type `TemplateHeader`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickTemplate([NotNullWhen(true)] out TemplateHeader? value)
    {
        value =this.Value as TemplateHeader ;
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
///     (TemplateHeader value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<TemplateHeader> template,
        System::Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case TemplateHeader value:
                template(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Header");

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
///     (TemplateHeader value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<TemplateHeader, T> template,
        System::Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            TemplateHeader value=>template(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Header")
        } ;
    }

    public static implicit operator Header (TemplateHeader value)=> new(value) ;

    public static implicit operator Header (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Header");
        }
        this.Switch((template) => template.Validate(), (_) => {});
    }

    public virtual bool Equals(Header? other)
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
        { TemplateHeader _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class HeaderConverter : JsonConverter<Header?>
{
    public override Header? Read(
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
            var deserialized = JsonSerializer.Deserialize<TemplateHeader>(element, options);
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
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (System::Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer, Header? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}