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
/// Body section of a message template.              A body picks one of two authoring
/// strategies, and mixing them is refused (TemplateDefinitionValidator.HaveValidChannelConfiguration):
/// a shared multiChannel body on its own, or an explicit sms + whatsapp pair, both
/// present.              multiChannel together with sms or whatsapp is rejected,
/// and so is sms or whatsapp on its own — every template is expected to be deliverable
/// on every channel. rcs is the one true override: it may accompany either strategy
/// to vary the copy, but cannot stand alone.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateBody, TemplateBodyFromRaw>))]
public sealed record class TemplateBody : JsonModel
{
    /// <summary>
    /// MMS-specific content — subject, text and attachments.              Like Rcs,
    /// an override that cannot stand on its own: a template still needs a MultiChannel
    /// body or the Sms + Whatsapp pair to be deliverable at all. Without this slot
    /// MMS renders the shared or SMS body, so it is only needed for MMS-specific
    /// copy, a subject or attachments. When present it replaces that body on MMS
    /// rather than adding to it.
    /// </summary>
    public Mms? Mms {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Mms>(
                "mms"
            );
        }
        init { this._rawData.Set("mms", value); }
    }

    /// <summary>
    /// The shared body, used for every channel. One half of the choice described above.
    /// </summary>
    public MultiChannel? MultiChannel {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MultiChannel>(
                "multiChannel"
            );
        }
        init { this._rawData.Set("multiChannel", value); }
    }

    /// <summary>
    /// RCS-specific copy that overrides the chosen strategy for RCS only. The one
    /// true override: optional on top of either strategy, but it cannot be the only
    /// body present. Its length cap is the higher one described on Template.
    /// </summary>
    public Rcs? Rcs {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Rcs>(
                "rcs"
            );
        }
        init { this._rawData.Set("rcs", value); }
    }

    /// <summary>
    /// The SMS body. It does not override multiChannel, it replaces it.
    /// </summary>
    public Sms? Sms {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Sms>(
                "sms"
            );
        }
        init { this._rawData.Set("sms", value); }
    }

    /// <summary>
    /// The WhatsApp body. It does not override multiChannel, it replaces it.
    /// </summary>
    public Whatsapp? Whatsapp {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Whatsapp>(
                "whatsapp"
            );
        }
        init { this._rawData.Set("whatsapp", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Mms?.Validate();
        this.MultiChannel?.Validate();
        this.Rcs?.Validate();
        this.Sms?.Validate();
        this.Whatsapp?.Validate();
    }

    public TemplateBody ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateBody (TemplateBody templateBody) : base(templateBody)
    {  }
    #pragma warning restore CS8618

    public TemplateBody (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateBody (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplateBodyFromRaw.FromRawUnchecked"/>
    public static TemplateBody FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class TemplateBodyFromRaw : IFromRawJson<TemplateBody>
{
    /// <inheritdoc/>
    public TemplateBody FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateBody.FromRawUnchecked(rawData);
}

/// <summary>
/// MMS-specific content — subject, text and attachments.              Like Rcs, an
/// override that cannot stand on its own: a template still needs a MultiChannel body
/// or the Sms + Whatsapp pair to be deliverable at all. Without this slot MMS renders
/// the shared or SMS body, so it is only needed for MMS-specific copy, a subject
/// or attachments. When present it replaces that body on MMS rather than adding
/// to it.
/// </summary>
[JsonConverter(typeof(MmsConverter))]
public record class Mms : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Mms (MmsTemplate value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Mms (Media value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Mms (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="MmsTemplate"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickMmsTemplate(out var value)) {
///     // `value` is of type `MmsTemplate`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickMmsTemplate([NotNullWhen(true)] out MmsTemplate? value)
    {
        value =this.Value as MmsTemplate ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="Media"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickMedia(out var value)) {
///     // `value` is of type `Media`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickMedia([NotNullWhen(true)] out Media? value)
    {
        value =this.Value as Media ;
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
///     (MmsTemplate value) =&gt; {...},
///     (Media value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<MmsTemplate> mmsTemplate,
        System::Action<Media> media,
        System::Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case MmsTemplate value:
                mmsTemplate(value);
                break;
            case Media value:
                media(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Mms");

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
///     (MmsTemplate value) =&gt; {...},
///     (Media value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<MmsTemplate, T> mmsTemplate,
        System::Func<Media, T> media,
        System::Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            MmsTemplate value=>mmsTemplate(value),
            Media value=>media(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Mms")
        } ;
    }

    public static implicit operator Mms (MmsTemplate value)=> new(value) ;

    public static implicit operator Mms (Media value)=> new(value) ;

    public static implicit operator Mms (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Mms");
        }
        this.Switch((mmsTemplate) => mmsTemplate.Validate(),
        (media) => media.Validate(),
        (_) => {});
    }

    public virtual bool Equals(Mms? other)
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
        { MmsTemplate _=>0, Media _=>1, JsonElement _=>2, _ =>-1 } ;
    }
}sealed class MmsConverter : JsonConverter<Mms?>
{
    public override Mms? Read(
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
            var deserialized = JsonSerializer.Deserialize<MmsTemplate>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<Media>(element, options);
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
        Utf8JsonWriter writer, Mms? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}[JsonConverter(typeof(JsonModelConverter<MmsTemplate, MmsTemplateFromRaw>))]
public sealed record class MmsTemplate : JsonModel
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

    public MmsTemplate ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public MmsTemplate (MmsTemplate mmsTemplate) : base(mmsTemplate)
    {  }
    #pragma warning restore CS8618

    public MmsTemplate (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    MmsTemplate (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="MmsTemplateFromRaw.FromRawUnchecked"/>
    public static MmsTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public MmsTemplate (string template) : this()
    { this.Template = template; }
}class MmsTemplateFromRaw : IFromRawJson<MmsTemplate>
{
    /// <inheritdoc/>
    public MmsTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>MmsTemplate.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<Media, MediaFromRaw>))]
public sealed record class Media : JsonModel
{
    public required IReadOnlyList<JsonElement> MediaValue {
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
    { _ = this.MediaValue; }

    public Media ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public Media (Media media) : base(media)
    {  }
    #pragma warning restore CS8618

    public Media (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    Media (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="MediaFromRaw.FromRawUnchecked"/>
    public static Media FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public Media (IReadOnlyList<JsonElement> mediaValue) : this()
    { this.MediaValue = mediaValue; }
}class MediaFromRaw : IFromRawJson<Media>
{
    /// <inheritdoc/>
    public Media FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>Media.FromRawUnchecked(rawData);
}/// <summary>
/// The shared body, used for every channel. One half of the choice described above.
/// </summary>
[JsonConverter(typeof(MultiChannelConverter))]
public record class MultiChannel : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public string? Template {
        get {
            return Match<string?>(templatesTemplateBodyContent: ( x )=>x.Template,
            multiChannelTemplate: ( x )=>x.Template);
        }
    }

    public MultiChannel (
        TemplatesTemplateBodyContent value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public MultiChannel (
        MultiChannelTemplate value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public MultiChannel (JsonElement element)
    { this._element = element; }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="TemplatesTemplateBodyContent"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickTemplatesTemplateBodyContent(out var value)) {
///     // `value` is of type `TemplatesTemplateBodyContent`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickTemplatesTemplateBodyContent(
        [NotNullWhen(true)] out TemplatesTemplateBodyContent? value
    )
    {
        value =this.Value as TemplatesTemplateBodyContent ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="MultiChannelTemplate"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickMultiChannelTemplate(out var value)) {
///     // `value` is of type `MultiChannelTemplate`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickMultiChannelTemplate(
        [NotNullWhen(true)] out MultiChannelTemplate? value
    )
    {
        value =this.Value as MultiChannelTemplate ;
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
///     (TemplatesTemplateBodyContent value) =&gt; {...},
///     (MultiChannelTemplate value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<TemplatesTemplateBodyContent> templatesTemplateBodyContent,
        System::Action<MultiChannelTemplate> multiChannelTemplate
    )
    {
        switch (this.Value)
        {
            case TemplatesTemplateBodyContent value:
                templatesTemplateBodyContent(value);
                break;
            case MultiChannelTemplate value:
                multiChannelTemplate(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of MultiChannel");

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
///     (TemplatesTemplateBodyContent value) =&gt; {...},
///     (MultiChannelTemplate value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<TemplatesTemplateBodyContent, T> templatesTemplateBodyContent,
        System::Func<MultiChannelTemplate, T> multiChannelTemplate
    )
    {
        return this.Value switch
        {
            TemplatesTemplateBodyContent value=>templatesTemplateBodyContent(value),
            MultiChannelTemplate value=>multiChannelTemplate(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of MultiChannel")
        } ;
    }

    public static implicit operator MultiChannel (
        TemplatesTemplateBodyContent value
    )=> new(value) ;

    public static implicit operator MultiChannel (
        MultiChannelTemplate value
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
            throw new SentInvalidDataException("Data did not match any variant of MultiChannel");
        }
        this.Switch((templatesTemplateBodyContent) => templatesTemplateBodyContent.Validate(),
        (multiChannelTemplate) => multiChannelTemplate?.Validate());
    }

    public virtual bool Equals(MultiChannel? other)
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
            TemplatesTemplateBodyContent _=>0, MultiChannelTemplate _=>1, _ =>-1
        } ;
    }
}sealed class MultiChannelConverter : JsonConverter<MultiChannel?>
{
    public override MultiChannel? Read(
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
            var deserialized = JsonSerializer.Deserialize<TemplatesTemplateBodyContent>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<MultiChannelTemplate>(element, options);
            if (deserialized != null) {
                deserialized?.Validate();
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
        MultiChannel? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}[JsonConverter(typeof(JsonModelConverter<TemplatesTemplateBodyContent, TemplatesTemplateBodyContentFromRaw>))]
public sealed record class TemplatesTemplateBodyContent : JsonModel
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

    public static implicit operator TemplateBodyContent (
        TemplatesTemplateBodyContent templatesTemplateBodyContent
    )=> new() {
        Template = templatesTemplateBodyContent.Template,
        Type = templatesTemplateBodyContent.Type,
        Variables = templatesTemplateBodyContent.Variables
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
    }

    public TemplatesTemplateBodyContent ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesTemplateBodyContent (
        TemplatesTemplateBodyContent templatesTemplateBodyContent
    ) : base(templatesTemplateBodyContent)
    {  }
    #pragma warning restore CS8618

    public TemplatesTemplateBodyContent (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesTemplateBodyContent (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesTemplateBodyContentFromRaw.FromRawUnchecked"/>
    public static TemplatesTemplateBodyContent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public TemplatesTemplateBodyContent (string template) : this()
    { this.Template = template; }
}class TemplatesTemplateBodyContentFromRaw : IFromRawJson<TemplatesTemplateBodyContent>
{
    /// <inheritdoc/>
    public TemplatesTemplateBodyContent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplatesTemplateBodyContent.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<IntersectionMember1, IntersectionMember1FromRaw>))]
public sealed record class IntersectionMember1 : JsonModel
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

    public IntersectionMember1 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public IntersectionMember1 (IntersectionMember1 intersectionMember1) : base(
        intersectionMember1
    )
    {  }
    #pragma warning restore CS8618

    public IntersectionMember1 (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    IntersectionMember1 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="IntersectionMember1FromRaw.FromRawUnchecked"/>
    public static IntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public IntersectionMember1 (string template) : this()
    { this.Template = template; }
}class IntersectionMember1FromRaw : IFromRawJson<IntersectionMember1>
{
    /// <inheritdoc/>
    public IntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>IntersectionMember1.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<MultiChannelTemplate, MultiChannelTemplateFromRaw>))]
public sealed record class MultiChannelTemplate : JsonModel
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

    public MultiChannelTemplate ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public MultiChannelTemplate (
        MultiChannelTemplate multiChannelTemplate
    ) : base(multiChannelTemplate)
    {  }
    #pragma warning restore CS8618

    public MultiChannelTemplate (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    MultiChannelTemplate (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="MultiChannelTemplateFromRaw.FromRawUnchecked"/>
    public static MultiChannelTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public MultiChannelTemplate (string template) : this()
    { this.Template = template; }
}class MultiChannelTemplateFromRaw : IFromRawJson<MultiChannelTemplate>
{
    /// <inheritdoc/>
    public MultiChannelTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>MultiChannelTemplate.FromRawUnchecked(rawData);
}/// <summary>
/// RCS-specific copy that overrides the chosen strategy for RCS only. The one true
/// override: optional on top of either strategy, but it cannot be the only body present.
/// Its length cap is the higher one described on Template.
/// </summary>
[JsonConverter(typeof(RcsConverter))]
public record class Rcs : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public string? Template {
        get {
            return Match<string?>(templatesTemplateBodyContent: ( x )=>x.Template,
            rcsTemplate: ( x )=>x.Template);
        }
    }

    public Rcs (
        RcsTemplatesTemplateBodyContent value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public Rcs (RcsTemplate value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Rcs (JsonElement element)
    { this._element = element; }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="RcsTemplatesTemplateBodyContent"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickTemplatesTemplateBodyContent(out var value)) {
///     // `value` is of type `RcsTemplatesTemplateBodyContent`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickTemplatesTemplateBodyContent(
        [NotNullWhen(true)] out RcsTemplatesTemplateBodyContent? value
    )
    {
        value =this.Value as RcsTemplatesTemplateBodyContent ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="RcsTemplate"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickRcsTemplate(out var value)) {
///     // `value` is of type `RcsTemplate`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickRcsTemplate([NotNullWhen(true)] out RcsTemplate? value)
    {
        value =this.Value as RcsTemplate ;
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
///     (RcsTemplatesTemplateBodyContent value) =&gt; {...},
///     (RcsTemplate value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<RcsTemplatesTemplateBodyContent> templatesTemplateBodyContent,
        System::Action<RcsTemplate> rcsTemplate
    )
    {
        switch (this.Value)
        {
            case RcsTemplatesTemplateBodyContent value:
                templatesTemplateBodyContent(value);
                break;
            case RcsTemplate value:
                rcsTemplate(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Rcs");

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
///     (RcsTemplatesTemplateBodyContent value) =&gt; {...},
///     (RcsTemplate value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<RcsTemplatesTemplateBodyContent, T> templatesTemplateBodyContent,
        System::Func<RcsTemplate, T> rcsTemplate
    )
    {
        return this.Value switch
        {
            RcsTemplatesTemplateBodyContent value=>templatesTemplateBodyContent(value),
            RcsTemplate value=>rcsTemplate(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Rcs")
        } ;
    }

    public static implicit operator Rcs (
        RcsTemplatesTemplateBodyContent value
    )=> new(value) ;

    public static implicit operator Rcs (RcsTemplate value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Rcs");
        }
        this.Switch((templatesTemplateBodyContent) => templatesTemplateBodyContent.Validate(),
        (rcsTemplate) => rcsTemplate?.Validate());
    }

    public virtual bool Equals(Rcs? other)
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
        { RcsTemplatesTemplateBodyContent _=>0, RcsTemplate _=>1, _ =>-1 } ;
    }
}sealed class RcsConverter : JsonConverter<Rcs?>
{
    public override Rcs? Read(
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
            var deserialized = JsonSerializer.Deserialize<RcsTemplatesTemplateBodyContent>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<RcsTemplate>(element, options);
            if (deserialized != null) {
                deserialized?.Validate();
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
        Utf8JsonWriter writer, Rcs? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}[JsonConverter(typeof(JsonModelConverter<RcsTemplatesTemplateBodyContent, RcsTemplatesTemplateBodyContentFromRaw>))]
public sealed record class RcsTemplatesTemplateBodyContent : JsonModel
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

    public static implicit operator TemplateBodyContent (
        RcsTemplatesTemplateBodyContent rcsTemplatesTemplateBodyContent
    )=> new() {
        Template = rcsTemplatesTemplateBodyContent.Template,
        Type = rcsTemplatesTemplateBodyContent.Type,
        Variables = rcsTemplatesTemplateBodyContent.Variables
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
    }

    public RcsTemplatesTemplateBodyContent ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public RcsTemplatesTemplateBodyContent (
        RcsTemplatesTemplateBodyContent rcsTemplatesTemplateBodyContent
    ) : base(rcsTemplatesTemplateBodyContent)
    {  }
    #pragma warning restore CS8618

    public RcsTemplatesTemplateBodyContent (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    RcsTemplatesTemplateBodyContent (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="RcsTemplatesTemplateBodyContentFromRaw.FromRawUnchecked"/>
    public static RcsTemplatesTemplateBodyContent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public RcsTemplatesTemplateBodyContent (string template) : this()
    { this.Template = template; }
}class RcsTemplatesTemplateBodyContentFromRaw : IFromRawJson<RcsTemplatesTemplateBodyContent>
{
    /// <inheritdoc/>
    public RcsTemplatesTemplateBodyContent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>RcsTemplatesTemplateBodyContent.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<RcsTemplatesTemplateBodyContentIntersectionMember1, RcsTemplatesTemplateBodyContentIntersectionMember1FromRaw>))]
public sealed record class RcsTemplatesTemplateBodyContentIntersectionMember1 : JsonModel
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

    public RcsTemplatesTemplateBodyContentIntersectionMember1 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public RcsTemplatesTemplateBodyContentIntersectionMember1 (
        RcsTemplatesTemplateBodyContentIntersectionMember1 rcsTemplatesTemplateBodyContentIntersectionMember1
    ) : base(rcsTemplatesTemplateBodyContentIntersectionMember1)
    {  }
    #pragma warning restore CS8618

    public RcsTemplatesTemplateBodyContentIntersectionMember1 (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    RcsTemplatesTemplateBodyContentIntersectionMember1 (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="RcsTemplatesTemplateBodyContentIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static RcsTemplatesTemplateBodyContentIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public RcsTemplatesTemplateBodyContentIntersectionMember1 (
        string template
    ) : this()
    { this.Template = template; }
}class RcsTemplatesTemplateBodyContentIntersectionMember1FromRaw : IFromRawJson<RcsTemplatesTemplateBodyContentIntersectionMember1>
{
    /// <inheritdoc/>
    public RcsTemplatesTemplateBodyContentIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>RcsTemplatesTemplateBodyContentIntersectionMember1.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<RcsTemplate, RcsTemplateFromRaw>))]
public sealed record class RcsTemplate : JsonModel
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

    public RcsTemplate ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public RcsTemplate (RcsTemplate rcsTemplate) : base(rcsTemplate)
    {  }
    #pragma warning restore CS8618

    public RcsTemplate (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    RcsTemplate (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="RcsTemplateFromRaw.FromRawUnchecked"/>
    public static RcsTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public RcsTemplate (string template) : this()
    { this.Template = template; }
}class RcsTemplateFromRaw : IFromRawJson<RcsTemplate>
{
    /// <inheritdoc/>
    public RcsTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>RcsTemplate.FromRawUnchecked(rawData);
}/// <summary>
/// The SMS body. It does not override multiChannel, it replaces it.
/// </summary>
[JsonConverter(typeof(SmsConverter))]
public record class Sms : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public string? Template {
        get {
            return Match<string?>(templatesTemplateBodyContent: ( x )=>x.Template,
            smsTemplate: ( x )=>x.Template);
        }
    }

    public Sms (
        SmsTemplatesTemplateBodyContent value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public Sms (SmsTemplate value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Sms (JsonElement element)
    { this._element = element; }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="SmsTemplatesTemplateBodyContent"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickTemplatesTemplateBodyContent(out var value)) {
///     // `value` is of type `SmsTemplatesTemplateBodyContent`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickTemplatesTemplateBodyContent(
        [NotNullWhen(true)] out SmsTemplatesTemplateBodyContent? value
    )
    {
        value =this.Value as SmsTemplatesTemplateBodyContent ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="SmsTemplate"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSmsTemplate(out var value)) {
///     // `value` is of type `SmsTemplate`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSmsTemplate([NotNullWhen(true)] out SmsTemplate? value)
    {
        value =this.Value as SmsTemplate ;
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
///     (SmsTemplatesTemplateBodyContent value) =&gt; {...},
///     (SmsTemplate value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<SmsTemplatesTemplateBodyContent> templatesTemplateBodyContent,
        System::Action<SmsTemplate> smsTemplate
    )
    {
        switch (this.Value)
        {
            case SmsTemplatesTemplateBodyContent value:
                templatesTemplateBodyContent(value);
                break;
            case SmsTemplate value:
                smsTemplate(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Sms");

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
///     (SmsTemplatesTemplateBodyContent value) =&gt; {...},
///     (SmsTemplate value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<SmsTemplatesTemplateBodyContent, T> templatesTemplateBodyContent,
        System::Func<SmsTemplate, T> smsTemplate
    )
    {
        return this.Value switch
        {
            SmsTemplatesTemplateBodyContent value=>templatesTemplateBodyContent(value),
            SmsTemplate value=>smsTemplate(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Sms")
        } ;
    }

    public static implicit operator Sms (
        SmsTemplatesTemplateBodyContent value
    )=> new(value) ;

    public static implicit operator Sms (SmsTemplate value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Sms");
        }
        this.Switch((templatesTemplateBodyContent) => templatesTemplateBodyContent.Validate(),
        (smsTemplate) => smsTemplate?.Validate());
    }

    public virtual bool Equals(Sms? other)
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
        { SmsTemplatesTemplateBodyContent _=>0, SmsTemplate _=>1, _ =>-1 } ;
    }
}sealed class SmsConverter : JsonConverter<Sms?>
{
    public override Sms? Read(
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
            var deserialized = JsonSerializer.Deserialize<SmsTemplatesTemplateBodyContent>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<SmsTemplate>(element, options);
            if (deserialized != null) {
                deserialized?.Validate();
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
        Utf8JsonWriter writer, Sms? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}[JsonConverter(typeof(JsonModelConverter<SmsTemplatesTemplateBodyContent, SmsTemplatesTemplateBodyContentFromRaw>))]
public sealed record class SmsTemplatesTemplateBodyContent : JsonModel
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

    public static implicit operator TemplateBodyContent (
        SmsTemplatesTemplateBodyContent smsTemplatesTemplateBodyContent
    )=> new() {
        Template = smsTemplatesTemplateBodyContent.Template,
        Type = smsTemplatesTemplateBodyContent.Type,
        Variables = smsTemplatesTemplateBodyContent.Variables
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
    }

    public SmsTemplatesTemplateBodyContent ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SmsTemplatesTemplateBodyContent (
        SmsTemplatesTemplateBodyContent smsTemplatesTemplateBodyContent
    ) : base(smsTemplatesTemplateBodyContent)
    {  }
    #pragma warning restore CS8618

    public SmsTemplatesTemplateBodyContent (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    SmsTemplatesTemplateBodyContent (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="SmsTemplatesTemplateBodyContentFromRaw.FromRawUnchecked"/>
    public static SmsTemplatesTemplateBodyContent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public SmsTemplatesTemplateBodyContent (string template) : this()
    { this.Template = template; }
}class SmsTemplatesTemplateBodyContentFromRaw : IFromRawJson<SmsTemplatesTemplateBodyContent>
{
    /// <inheritdoc/>
    public SmsTemplatesTemplateBodyContent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>SmsTemplatesTemplateBodyContent.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<SmsTemplatesTemplateBodyContentIntersectionMember1, SmsTemplatesTemplateBodyContentIntersectionMember1FromRaw>))]
public sealed record class SmsTemplatesTemplateBodyContentIntersectionMember1 : JsonModel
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

    public SmsTemplatesTemplateBodyContentIntersectionMember1 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SmsTemplatesTemplateBodyContentIntersectionMember1 (
        SmsTemplatesTemplateBodyContentIntersectionMember1 smsTemplatesTemplateBodyContentIntersectionMember1
    ) : base(smsTemplatesTemplateBodyContentIntersectionMember1)
    {  }
    #pragma warning restore CS8618

    public SmsTemplatesTemplateBodyContentIntersectionMember1 (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    SmsTemplatesTemplateBodyContentIntersectionMember1 (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="SmsTemplatesTemplateBodyContentIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static SmsTemplatesTemplateBodyContentIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public SmsTemplatesTemplateBodyContentIntersectionMember1 (
        string template
    ) : this()
    { this.Template = template; }
}class SmsTemplatesTemplateBodyContentIntersectionMember1FromRaw : IFromRawJson<SmsTemplatesTemplateBodyContentIntersectionMember1>
{
    /// <inheritdoc/>
    public SmsTemplatesTemplateBodyContentIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>SmsTemplatesTemplateBodyContentIntersectionMember1.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<SmsTemplate, SmsTemplateFromRaw>))]
public sealed record class SmsTemplate : JsonModel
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

    public SmsTemplate ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SmsTemplate (SmsTemplate smsTemplate) : base(smsTemplate)
    {  }
    #pragma warning restore CS8618

    public SmsTemplate (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    SmsTemplate (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="SmsTemplateFromRaw.FromRawUnchecked"/>
    public static SmsTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public SmsTemplate (string template) : this()
    { this.Template = template; }
}class SmsTemplateFromRaw : IFromRawJson<SmsTemplate>
{
    /// <inheritdoc/>
    public SmsTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>SmsTemplate.FromRawUnchecked(rawData);
}/// <summary>
/// The WhatsApp body. It does not override multiChannel, it replaces it.
/// </summary>
[JsonConverter(typeof(WhatsappConverter))]
public record class Whatsapp : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public string? Template {
        get {
            return Match<string?>(templatesTemplateBodyContent: ( x )=>x.Template,
            whatsappTemplate: ( x )=>x.Template);
        }
    }

    public Whatsapp (
        WhatsappTemplatesTemplateBodyContent value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public Whatsapp (WhatsappTemplate value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Whatsapp (JsonElement element)
    { this._element = element; }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="WhatsappTemplatesTemplateBodyContent"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickTemplatesTemplateBodyContent(out var value)) {
///     // `value` is of type `WhatsappTemplatesTemplateBodyContent`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickTemplatesTemplateBodyContent(
        [NotNullWhen(true)] out WhatsappTemplatesTemplateBodyContent? value
    )
    {
        value =this.Value as WhatsappTemplatesTemplateBodyContent ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="WhatsappTemplate"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickWhatsappTemplate(out var value)) {
///     // `value` is of type `WhatsappTemplate`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickWhatsappTemplate(
        [NotNullWhen(true)] out WhatsappTemplate? value
    )
    {
        value =this.Value as WhatsappTemplate ;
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
///     (WhatsappTemplatesTemplateBodyContent value) =&gt; {...},
///     (WhatsappTemplate value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<WhatsappTemplatesTemplateBodyContent> templatesTemplateBodyContent,
        System::Action<WhatsappTemplate> whatsappTemplate
    )
    {
        switch (this.Value)
        {
            case WhatsappTemplatesTemplateBodyContent value:
                templatesTemplateBodyContent(value);
                break;
            case WhatsappTemplate value:
                whatsappTemplate(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Whatsapp");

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
///     (WhatsappTemplatesTemplateBodyContent value) =&gt; {...},
///     (WhatsappTemplate value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<WhatsappTemplatesTemplateBodyContent, T> templatesTemplateBodyContent,
        System::Func<WhatsappTemplate, T> whatsappTemplate
    )
    {
        return this.Value switch
        {
            WhatsappTemplatesTemplateBodyContent value=>templatesTemplateBodyContent(value),
            WhatsappTemplate value=>whatsappTemplate(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Whatsapp")
        } ;
    }

    public static implicit operator Whatsapp (
        WhatsappTemplatesTemplateBodyContent value
    )=> new(value) ;

    public static implicit operator Whatsapp (
        WhatsappTemplate value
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
            throw new SentInvalidDataException("Data did not match any variant of Whatsapp");
        }
        this.Switch((templatesTemplateBodyContent) => templatesTemplateBodyContent.Validate(),
        (whatsappTemplate) => whatsappTemplate?.Validate());
    }

    public virtual bool Equals(Whatsapp? other)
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
            WhatsappTemplatesTemplateBodyContent _=>0,
            WhatsappTemplate _=>1,
            _ =>-1
        } ;
    }
}sealed class WhatsappConverter : JsonConverter<Whatsapp?>
{
    public override Whatsapp? Read(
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
            var deserialized = JsonSerializer.Deserialize<WhatsappTemplatesTemplateBodyContent>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<WhatsappTemplate>(element, options);
            if (deserialized != null) {
                deserialized?.Validate();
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
        Utf8JsonWriter writer, Whatsapp? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}[JsonConverter(typeof(JsonModelConverter<WhatsappTemplatesTemplateBodyContent, WhatsappTemplatesTemplateBodyContentFromRaw>))]
public sealed record class WhatsappTemplatesTemplateBodyContent : JsonModel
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

    public static implicit operator TemplateBodyContent (
        WhatsappTemplatesTemplateBodyContent whatsappTemplatesTemplateBodyContent
    )=> new() {
        Template = whatsappTemplatesTemplateBodyContent.Template,
        Type = whatsappTemplatesTemplateBodyContent.Type,
        Variables = whatsappTemplatesTemplateBodyContent.Variables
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
    }

    public WhatsappTemplatesTemplateBodyContent ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public WhatsappTemplatesTemplateBodyContent (
        WhatsappTemplatesTemplateBodyContent whatsappTemplatesTemplateBodyContent
    ) : base(whatsappTemplatesTemplateBodyContent)
    {  }
    #pragma warning restore CS8618

    public WhatsappTemplatesTemplateBodyContent (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    WhatsappTemplatesTemplateBodyContent (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="WhatsappTemplatesTemplateBodyContentFromRaw.FromRawUnchecked"/>
    public static WhatsappTemplatesTemplateBodyContent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public WhatsappTemplatesTemplateBodyContent (string template) : this()
    { this.Template = template; }
}class WhatsappTemplatesTemplateBodyContentFromRaw : IFromRawJson<WhatsappTemplatesTemplateBodyContent>
{
    /// <inheritdoc/>
    public WhatsappTemplatesTemplateBodyContent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>WhatsappTemplatesTemplateBodyContent.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<WhatsappTemplatesTemplateBodyContentIntersectionMember1, WhatsappTemplatesTemplateBodyContentIntersectionMember1FromRaw>))]
public sealed record class WhatsappTemplatesTemplateBodyContentIntersectionMember1 : JsonModel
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

    public WhatsappTemplatesTemplateBodyContentIntersectionMember1 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public WhatsappTemplatesTemplateBodyContentIntersectionMember1 (
        WhatsappTemplatesTemplateBodyContentIntersectionMember1 whatsappTemplatesTemplateBodyContentIntersectionMember1
    ) : base(whatsappTemplatesTemplateBodyContentIntersectionMember1)
    {  }
    #pragma warning restore CS8618

    public WhatsappTemplatesTemplateBodyContentIntersectionMember1 (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    WhatsappTemplatesTemplateBodyContentIntersectionMember1 (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="WhatsappTemplatesTemplateBodyContentIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static WhatsappTemplatesTemplateBodyContentIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public WhatsappTemplatesTemplateBodyContentIntersectionMember1 (
        string template
    ) : this()
    { this.Template = template; }
}class WhatsappTemplatesTemplateBodyContentIntersectionMember1FromRaw : IFromRawJson<WhatsappTemplatesTemplateBodyContentIntersectionMember1>
{
    /// <inheritdoc/>
    public WhatsappTemplatesTemplateBodyContentIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>WhatsappTemplatesTemplateBodyContentIntersectionMember1.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<WhatsappTemplate, WhatsappTemplateFromRaw>))]
public sealed record class WhatsappTemplate : JsonModel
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

    public WhatsappTemplate ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public WhatsappTemplate (WhatsappTemplate whatsappTemplate) : base(
        whatsappTemplate
    )
    {  }
    #pragma warning restore CS8618

    public WhatsappTemplate (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    WhatsappTemplate (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="WhatsappTemplateFromRaw.FromRawUnchecked"/>
    public static WhatsappTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public WhatsappTemplate (string template) : this()
    { this.Template = template; }
}class WhatsappTemplateFromRaw : IFromRawJson<WhatsappTemplate>
{
    /// <inheritdoc/>
    public WhatsappTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>WhatsappTemplate.FromRawUnchecked(rawData);
}