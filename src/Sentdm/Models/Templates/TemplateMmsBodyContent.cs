using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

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
    public required string Template {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "template"
            );
        }
        init { this._rawData.Set("template", value); }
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

    [SetsRequiredMembers]
    public TemplateMmsBodyContent (string template) : this()
    { this.Template = template; }
}

class TemplateMmsBodyContentFromRaw : IFromRawJson<TemplateMmsBodyContent>
{
    /// <inheritdoc/>
    public TemplateMmsBodyContent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateMmsBodyContent.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<TemplateMmsBodyContentIntersectionMember1, TemplateMmsBodyContentIntersectionMember1FromRaw>))]
public sealed record class TemplateMmsBodyContentIntersectionMember1 : JsonModel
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

    public TemplateMmsBodyContentIntersectionMember1 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateMmsBodyContentIntersectionMember1 (
        TemplateMmsBodyContentIntersectionMember1 templateMmsBodyContentIntersectionMember1
    ) : base(templateMmsBodyContentIntersectionMember1)
    {  }
    #pragma warning restore CS8618

    public TemplateMmsBodyContentIntersectionMember1 (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateMmsBodyContentIntersectionMember1 (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplateMmsBodyContentIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static TemplateMmsBodyContentIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class TemplateMmsBodyContentIntersectionMember1FromRaw : IFromRawJson<TemplateMmsBodyContentIntersectionMember1>
{
    /// <inheritdoc/>
    public TemplateMmsBodyContentIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateMmsBodyContentIntersectionMember1.FromRawUnchecked(rawData);
}