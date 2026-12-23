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

[JsonConverter(typeof(JsonModelConverter<TemplateMmsBodyContent, TemplateMmsBodyContentFromRaw>))]
public sealed record class TemplateMmsBodyContent : JsonModel
{
    /// <summary>
    /// The body copy, with variables written as {{index:variable}}.
    ///  Up to 1,024 characters for multiChannel, sms and whatsapp, 1,600 for mms
    /// and 3,072 for rcs. MMS may omit text when it supplies an attachment.
    ///         Meta requires every variable to carry surrounding context, so a body
    /// is refused unless it also satisfies all of the following (enforced by TemplateDefinitionValidator):
    /// At least one letter before the first variable and after the last — trailing
    /// punctuation such as "... {{1:variable}}." does not count. At least (2 × variable
    /// count) + 1 words once the placeholders are removed. No two variables adjacent
    /// with only whitespace between them. No leading or trailing newline, no more
    /// than two consecutive line breaks, and no more than four consecutive spaces.
    ///              Example: "Hello {{0:variable}}! Welcome to {{1:variable}}. We
    /// are glad to have you on board." — two variables, so at least five words are
    /// required, and the copy after the final variable contains letters.
    /// </summary>
    public string? Template {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "template"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("template", value);
        }
    }

    /// <summary>
    /// The type of body content. Defaults to "text" when omitted, which also fills
    /// it in when reading stored bodies saved without it; the template editor refuses
    /// to load a body with no type.
    /// </summary>
    public string? Type {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The variables referenced by the body copy, one entry per {{index:variable}} placeholder.
    /// </summary>
    public IReadOnlyList<TemplateVariable>? Variables {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<TemplateVariable>>(
                "variables"
            );
        }
        init {
            this._rawData.Set<ImmutableArray<TemplateVariable>?>(
                "variables",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Attachments carried by every send on this template, in order. A per-send
    /// media_urls on the request replaces this list rather than adding to it, so
    /// a template can hold a default creative and a caller can still send something recipient-specific.
    /// </summary>
    public IReadOnlyList<TemplateMediaItem>? Media {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<TemplateMediaItem>>(
                "media"
            );
        }
        init {
            this._rawData.Set<ImmutableArray<TemplateMediaItem>?>(
                "media",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// MMS subject line. Optional — most handsets render it above the body, some
    /// ignore it entirely. Deliberately its own field rather than riding TemplateHeader:
    /// the header is authored once and shared across every channel, and carries
    /// Meta's 60-character cap plus its no-newline, no-emoji text rules, none of
    /// which describe an MMS subject.
    /// </summary>
    public string? Subject {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "subject"
            );
        }
        init { this._rawData.Set("subject", value); }
    }

    public static implicit operator TemplateBodyContent (
        TemplateMmsBodyContent templateMmsBodyContent
    )=> new() {
        Template = templateMmsBodyContent.Template,
        Type = templateMmsBodyContent.Type,
        Variables = templateMmsBodyContent.Variables
    } ;

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Template;
        _ = this.Type;
        foreach (var item in this.Variables ?? [])
        {
            item.Validate();
        }
        foreach (var item in this.Media ?? [])
        {
            item.Validate();
        }
        _ = this.Subject;
    }

    public TemplateMmsBodyContent ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateMmsBodyContent (
        TemplateMmsBodyContent templateMmsBodyContent
    ) : base(templateMmsBodyContent)
    {  }
    #pragma warning restore CS8618

    public TemplateMmsBodyContent (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateMmsBodyContent (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplateMmsBodyContentFromRaw.FromRawUnchecked"/>
    public static TemplateMmsBodyContent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class TemplateMmsBodyContentFromRaw : IFromRawJson<TemplateMmsBodyContent>
{
    /// <inheritdoc/>
    public TemplateMmsBodyContent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateMmsBodyContent.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(TemplateMmsBodyContentIntersectionMember1Converter))]
public record class TemplateMmsBodyContentIntersectionMember1 : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public TemplateMmsBodyContentIntersectionMember1 (
        TemplateMmsBodyContentIntersectionMember1Template value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateMmsBodyContentIntersectionMember1 (
        TemplateMmsBodyContentIntersectionMember1Media value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateMmsBodyContentIntersectionMember1 (JsonElement element)
    { this._element = element; }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="TemplateMmsBodyContentIntersectionMember1Template"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickTemplateMmsBodyContentIntersectionMember1Template(out var value)) {
///     // `value` is of type `TemplateMmsBodyContentIntersectionMember1Template`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickTemplateMmsBodyContentIntersectionMember1Template(
        [NotNullWhen(true)] out TemplateMmsBodyContentIntersectionMember1Template? value
    )
    {
        value =this.Value as TemplateMmsBodyContentIntersectionMember1Template ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="TemplateMmsBodyContentIntersectionMember1Media"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickTemplateMmsBodyContentIntersectionMember1Media(out var value)) {
///     // `value` is of type `TemplateMmsBodyContentIntersectionMember1Media`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickTemplateMmsBodyContentIntersectionMember1Media(
        [NotNullWhen(true)] out TemplateMmsBodyContentIntersectionMember1Media? value
    )
    {
        value =this.Value as TemplateMmsBodyContentIntersectionMember1Media ;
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
///     (TemplateMmsBodyContentIntersectionMember1Template value) =&gt; {...},
///     (TemplateMmsBodyContentIntersectionMember1Media value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<TemplateMmsBodyContentIntersectionMember1Template> templateMmsBodyContentIntersectionMember1Template,
        System::Action<TemplateMmsBodyContentIntersectionMember1Media> templateMmsBodyContentIntersectionMember1Media
    )
    {
        switch (this.Value)
        {
            case TemplateMmsBodyContentIntersectionMember1Template value:
                templateMmsBodyContentIntersectionMember1Template(value);
                break;
            case TemplateMmsBodyContentIntersectionMember1Media value:
                templateMmsBodyContentIntersectionMember1Media(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of TemplateMmsBodyContentIntersectionMember1");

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
///     (TemplateMmsBodyContentIntersectionMember1Template value) =&gt; {...},
///     (TemplateMmsBodyContentIntersectionMember1Media value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<TemplateMmsBodyContentIntersectionMember1Template, T> templateMmsBodyContentIntersectionMember1Template,
        System::Func<TemplateMmsBodyContentIntersectionMember1Media, T> templateMmsBodyContentIntersectionMember1Media
    )
    {
        return this.Value switch
        {
            TemplateMmsBodyContentIntersectionMember1Template value=>templateMmsBodyContentIntersectionMember1Template(value),
            TemplateMmsBodyContentIntersectionMember1Media value=>templateMmsBodyContentIntersectionMember1Media(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of TemplateMmsBodyContentIntersectionMember1")
        } ;
    }

    public static implicit operator TemplateMmsBodyContentIntersectionMember1 (
        TemplateMmsBodyContentIntersectionMember1Template value
    )=> new(value) ;

    public static implicit operator TemplateMmsBodyContentIntersectionMember1 (
        TemplateMmsBodyContentIntersectionMember1Media value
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
            throw new SentInvalidDataException("Data did not match any variant of TemplateMmsBodyContentIntersectionMember1");
        }
        this.Switch((templateMmsBodyContentIntersectionMember1Template) => templateMmsBodyContentIntersectionMember1Template.Validate(),
        (templateMmsBodyContentIntersectionMember1Media) => templateMmsBodyContentIntersectionMember1Media.Validate());
    }

    public virtual bool Equals(TemplateMmsBodyContentIntersectionMember1? other)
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
            TemplateMmsBodyContentIntersectionMember1Template _=>0,
            TemplateMmsBodyContentIntersectionMember1Media _=>1,
            _ =>-1
        } ;
    }
}sealed class TemplateMmsBodyContentIntersectionMember1Converter : JsonConverter<TemplateMmsBodyContentIntersectionMember1>
{
    public override TemplateMmsBodyContentIntersectionMember1? Read(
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
            var deserialized = JsonSerializer.Deserialize<TemplateMmsBodyContentIntersectionMember1Template>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<TemplateMmsBodyContentIntersectionMember1Media>(element, options);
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
        TemplateMmsBodyContentIntersectionMember1 value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value.Json, options); }
}[JsonConverter(typeof(JsonModelConverter<TemplateMmsBodyContentIntersectionMember1Template, TemplateMmsBodyContentIntersectionMember1TemplateFromRaw>))]
public sealed record class TemplateMmsBodyContentIntersectionMember1Template : JsonModel
{
    public required string Template {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "template"
            );
        }
        init { this._rawData.Set("template", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    { _ = this.Template; }

    public TemplateMmsBodyContentIntersectionMember1Template ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateMmsBodyContentIntersectionMember1Template (
        TemplateMmsBodyContentIntersectionMember1Template templateMmsBodyContentIntersectionMember1Template
    ) : base(templateMmsBodyContentIntersectionMember1Template)
    {  }
    #pragma warning restore CS8618

    public TemplateMmsBodyContentIntersectionMember1Template (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateMmsBodyContentIntersectionMember1Template (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplateMmsBodyContentIntersectionMember1TemplateFromRaw.FromRawUnchecked"/>
    public static TemplateMmsBodyContentIntersectionMember1Template FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public TemplateMmsBodyContentIntersectionMember1Template (
        string template
    ) : this()
    { this.Template = template; }
}class TemplateMmsBodyContentIntersectionMember1TemplateFromRaw : IFromRawJson<TemplateMmsBodyContentIntersectionMember1Template>
{
    /// <inheritdoc/>
    public TemplateMmsBodyContentIntersectionMember1Template FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateMmsBodyContentIntersectionMember1Template.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<TemplateMmsBodyContentIntersectionMember1Media, TemplateMmsBodyContentIntersectionMember1MediaFromRaw>))]
public sealed record class TemplateMmsBodyContentIntersectionMember1Media : JsonModel
{
    public required IReadOnlyList<JsonElement> Media {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<JsonElement>>(
                "media"
            );
        }
        init {
            this._rawData.Set<ImmutableArray<JsonElement>>(
                "media",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    { _ = this.Media; }

    public TemplateMmsBodyContentIntersectionMember1Media ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateMmsBodyContentIntersectionMember1Media (
        TemplateMmsBodyContentIntersectionMember1Media templateMmsBodyContentIntersectionMember1Media
    ) : base(templateMmsBodyContentIntersectionMember1Media)
    {  }
    #pragma warning restore CS8618

    public TemplateMmsBodyContentIntersectionMember1Media (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateMmsBodyContentIntersectionMember1Media (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplateMmsBodyContentIntersectionMember1MediaFromRaw.FromRawUnchecked"/>
    public static TemplateMmsBodyContentIntersectionMember1Media FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public TemplateMmsBodyContentIntersectionMember1Media (
        IReadOnlyList<JsonElement> media
    ) : this()
    { this.Media = media; }
}class TemplateMmsBodyContentIntersectionMember1MediaFromRaw : IFromRawJson<TemplateMmsBodyContentIntersectionMember1Media>
{
    /// <inheritdoc/>
    public TemplateMmsBodyContentIntersectionMember1Media FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateMmsBodyContentIntersectionMember1Media.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<IntersectionMember2, IntersectionMember2FromRaw>))]
public sealed record class IntersectionMember2 : JsonModel
{
    /// <summary>
    /// Attachments carried by every send on this template, in order. A per-send
    /// media_urls on the request replaces this list rather than adding to it, so
    /// a template can hold a default creative and a caller can still send something recipient-specific.
    /// </summary>
    public IReadOnlyList<TemplateMediaItem>? Media {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<TemplateMediaItem>>(
                "media"
            );
        }
        init {
            this._rawData.Set<ImmutableArray<TemplateMediaItem>?>(
                "media",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// MMS subject line. Optional — most handsets render it above the body, some
    /// ignore it entirely. Deliberately its own field rather than riding TemplateHeader:
    /// the header is authored once and shared across every channel, and carries
    /// Meta's 60-character cap plus its no-newline, no-emoji text rules, none of
    /// which describe an MMS subject.
    /// </summary>
    public string? Subject {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "subject"
            );
        }
        init { this._rawData.Set("subject", value); }
    }

    public string? Template {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "template"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("template", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Media ?? [])
        {
            item.Validate();
        }
        _ = this.Subject;
        _ = this.Template;
    }

    public IntersectionMember2 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public IntersectionMember2 (IntersectionMember2 intersectionMember2) : base(
        intersectionMember2
    )
    {  }
    #pragma warning restore CS8618

    public IntersectionMember2 (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    IntersectionMember2 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="IntersectionMember2FromRaw.FromRawUnchecked"/>
    public static IntersectionMember2 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class IntersectionMember2FromRaw : IFromRawJson<IntersectionMember2>
{
    /// <inheritdoc/>
    public IntersectionMember2 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>IntersectionMember2.FromRawUnchecked(rawData);
}