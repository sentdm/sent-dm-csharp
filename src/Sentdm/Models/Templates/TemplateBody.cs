using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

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
    public TemplateMmsBodyContent? Mms {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateMmsBodyContent>(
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
/// The shared body, used for every channel. One half of the choice described above.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MultiChannel, MultiChannelFromRaw>))]
public sealed record class MultiChannel : JsonModel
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
        MultiChannel multiChannel
    )=> new() {
        Template = multiChannel.Template,
        Type = multiChannel.Type,
        Variables = multiChannel.Variables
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

    public MultiChannel ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public MultiChannel (MultiChannel multiChannel) : base(multiChannel)
    {  }
    #pragma warning restore CS8618

    public MultiChannel (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    MultiChannel (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="MultiChannelFromRaw.FromRawUnchecked"/>
    public static MultiChannel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public MultiChannel (string template) : this()
    { this.Template = template; }
}class MultiChannelFromRaw : IFromRawJson<MultiChannel>
{
    /// <inheritdoc/>
    public MultiChannel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>MultiChannel.FromRawUnchecked(rawData);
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
}/// <summary>
/// RCS-specific copy that overrides the chosen strategy for RCS only. The one true
/// override: optional on top of either strategy, but it cannot be the only body present.
/// Its length cap is the higher one described on Template.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Rcs, RcsFromRaw>))]
public sealed record class Rcs : JsonModel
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

    public static implicit operator TemplateBodyContent (Rcs rcs)=> new() {
        Template = rcs.Template, Type = rcs.Type, Variables = rcs.Variables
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

    public Rcs ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public Rcs (Rcs rcs) : base(rcs)
    {  }
    #pragma warning restore CS8618

    public Rcs (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    Rcs (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="RcsFromRaw.FromRawUnchecked"/>
    public static Rcs FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public Rcs (string template) : this()
    { this.Template = template; }
}class RcsFromRaw : IFromRawJson<Rcs>
{
    /// <inheritdoc/>
    public Rcs FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>Rcs.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<RcsIntersectionMember1, RcsIntersectionMember1FromRaw>))]
public sealed record class RcsIntersectionMember1 : JsonModel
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

    public RcsIntersectionMember1 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public RcsIntersectionMember1 (
        RcsIntersectionMember1 rcsIntersectionMember1
    ) : base(rcsIntersectionMember1)
    {  }
    #pragma warning restore CS8618

    public RcsIntersectionMember1 (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    RcsIntersectionMember1 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="RcsIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static RcsIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public RcsIntersectionMember1 (string template) : this()
    { this.Template = template; }
}class RcsIntersectionMember1FromRaw : IFromRawJson<RcsIntersectionMember1>
{
    /// <inheritdoc/>
    public RcsIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>RcsIntersectionMember1.FromRawUnchecked(rawData);
}/// <summary>
/// The SMS body. It does not override multiChannel, it replaces it.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Sms, SmsFromRaw>))]
public sealed record class Sms : JsonModel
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

    public static implicit operator TemplateBodyContent (Sms sms)=> new() {
        Template = sms.Template, Type = sms.Type, Variables = sms.Variables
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

    public Sms ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public Sms (Sms sms) : base(sms)
    {  }
    #pragma warning restore CS8618

    public Sms (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    Sms (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="SmsFromRaw.FromRawUnchecked"/>
    public static Sms FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public Sms (string template) : this()
    { this.Template = template; }
}class SmsFromRaw : IFromRawJson<Sms>
{
    /// <inheritdoc/>
    public Sms FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>Sms.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<SmsIntersectionMember1, SmsIntersectionMember1FromRaw>))]
public sealed record class SmsIntersectionMember1 : JsonModel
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

    public SmsIntersectionMember1 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SmsIntersectionMember1 (
        SmsIntersectionMember1 smsIntersectionMember1
    ) : base(smsIntersectionMember1)
    {  }
    #pragma warning restore CS8618

    public SmsIntersectionMember1 (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    SmsIntersectionMember1 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="SmsIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static SmsIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public SmsIntersectionMember1 (string template) : this()
    { this.Template = template; }
}class SmsIntersectionMember1FromRaw : IFromRawJson<SmsIntersectionMember1>
{
    /// <inheritdoc/>
    public SmsIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>SmsIntersectionMember1.FromRawUnchecked(rawData);
}/// <summary>
/// The WhatsApp body. It does not override multiChannel, it replaces it.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Whatsapp, WhatsappFromRaw>))]
public sealed record class Whatsapp : JsonModel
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
        Whatsapp whatsapp
    )=> new() {
        Template = whatsapp.Template,
        Type = whatsapp.Type,
        Variables = whatsapp.Variables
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

    public Whatsapp ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public Whatsapp (Whatsapp whatsapp) : base(whatsapp)
    {  }
    #pragma warning restore CS8618

    public Whatsapp (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    Whatsapp (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="WhatsappFromRaw.FromRawUnchecked"/>
    public static Whatsapp FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public Whatsapp (string template) : this()
    { this.Template = template; }
}class WhatsappFromRaw : IFromRawJson<Whatsapp>
{
    /// <inheritdoc/>
    public Whatsapp FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>Whatsapp.FromRawUnchecked(rawData);
}[JsonConverter(typeof(JsonModelConverter<WhatsappIntersectionMember1, WhatsappIntersectionMember1FromRaw>))]
public sealed record class WhatsappIntersectionMember1 : JsonModel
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

    public WhatsappIntersectionMember1 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public WhatsappIntersectionMember1 (
        WhatsappIntersectionMember1 whatsappIntersectionMember1
    ) : base(whatsappIntersectionMember1)
    {  }
    #pragma warning restore CS8618

    public WhatsappIntersectionMember1 (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    WhatsappIntersectionMember1 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="WhatsappIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static WhatsappIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public WhatsappIntersectionMember1 (string template) : this()
    { this.Template = template; }
}class WhatsappIntersectionMember1FromRaw : IFromRawJson<WhatsappIntersectionMember1>
{
    /// <inheritdoc/>
    public WhatsappIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>WhatsappIntersectionMember1.FromRawUnchecked(rawData);
}