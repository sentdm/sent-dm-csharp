using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Webhooks;
using System = System;

namespace Sentdm.Models.Templates;

/// <summary>
/// A paginated list of templates.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplatesList, TemplatesListFromRaw>))]
public sealed record class TemplatesList : JsonModel
{
    /// <summary>
    /// Pagination metadata for list responses
    /// </summary>
    public PaginationMeta? Pagination
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<PaginationMeta>("pagination");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("pagination", value);
        }
    }

    /// <summary>
    /// The templates on this page.
    /// </summary>
    public IReadOnlyList<TemplatesListTemplate>? Templates
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<TemplatesListTemplate>>(
                "templates"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplatesListTemplate>?>(
                "templates",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Pagination?.Validate();
        foreach (var item in this.Templates ?? [])
        {
            item.Validate();
        }
    }

    public TemplatesList() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesList(TemplatesList templatesList)
        : base(templatesList) { }
#pragma warning restore CS8618

    public TemplatesList(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesList(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListFromRaw.FromRawUnchecked"/>
    public static TemplatesList FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListFromRaw : IFromRawJson<TemplatesList>
{
    /// <inheritdoc/>
    public TemplatesList FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TemplatesList.FromRawUnchecked(rawData);
}

/// <summary>
/// A template as GET /v3/templates lists it: where it stands on each channel, without
/// its versions.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplatesListTemplate, TemplatesListTemplateFromRaw>))]
public sealed record class TemplatesListTemplate : JsonModel
{
    /// <summary>
    /// Which customer owns this — the key's own, or the profile named in x-profile-id.
    /// Says whose resource this is, which the resource's own id does not.
    /// </summary>
    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    /// <summary>
    /// Unique template identifier
    /// </summary>
    public string? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("id", value);
        }
    }

    /// <summary>
    /// Which consent keyword this template answers, when it is one of Sent's auto-replies:
    /// OPT_IN, OPT_OUT, HELP, or OTHER for a customer-defined keyword. Null for
    /// an ordinary template, and omitted from the response, so its presence is the
    /// answer to "is this an auto-reply".              Deliberately not required,
    /// unlike CustomerId, even though the same "no single mapper" argument applies:
    /// NJsonSchema publishes a C# required member in the schema's required array,
    /// so the contract would have advertised a field this response omits for every
    /// ordinary template, and a generated client could refuse the common case. A
    /// compile-time guard is not worth a wrong published contract. Every mapping
    /// site sets it explicitly, and TemplateResponseSchemaTests pins the field as
    /// optional so it cannot be reintroduced.
    /// </summary>
    public string? AutoReplyAction
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("auto_reply_action");
        }
        init { this._rawData.Set("auto_reply_action", value); }
    }

    /// <summary>
    /// Where the auto-reply applies, with auto_reply_number_type and auto_reply_sender:
    /// the channel (sms, whatsapp, rcs), on sms narrowed to one number type or one
    /// of the account's own numbers. All absent: the whole account. Read-only here;
    /// set in the dashboard.
    /// </summary>
    public string? AutoReplyChannel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("auto_reply_channel");
        }
        init { this._rawData.Set("auto_reply_channel", value); }
    }

    public string? AutoReplyNumberType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("auto_reply_number_type");
        }
        init { this._rawData.Set("auto_reply_number_type", value); }
    }

    public string? AutoReplySender
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("auto_reply_sender");
        }
        init { this._rawData.Set("auto_reply_sender", value); }
    }

    /// <summary>
    /// Template category: MARKETING, UTILITY, AUTHENTICATION
    /// </summary>
    public string? Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("category");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("category", value);
        }
    }

    /// <summary>
    /// Where the template stands on each channel it was submitted for, in canonical
    /// order (sms, whatsapp, rcs, mms). A channel sends the template only while its
    /// entry is APPROVED, whatever status says of the template as a whole. Empty
    /// for a template that was never submitted. GET /v3/templates/{id} has it per
    /// version, in versions.
    /// </summary>
    public IReadOnlyList<ChannelStatus>? ChannelStatuses
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<ChannelStatus>>(
                "channel_statuses"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<ChannelStatus>?>(
                "channel_statuses",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The channels this template's definition can render on, in canonical order:
    /// sms, whatsapp, rcs, mms.              Derived from the definition's body,
    /// mirroring each channel's send-time fallback chain, so a channel is listed
    /// only when a real body would be produced for it: SMS reads sms ?? multiChannel,
    /// WhatsApp reads whatsapp ?? multiChannel, and RCS and MMS read rcs ?? multiChannel
    /// ?? sms and mms ?? multiChannel ?? sms. A multiChannel body therefore reports
    /// all four, and the extra SMS fallback is why an sms/whatsapp pair reports RCS
    /// and MMS too.              This says what the content can render on, not what
    /// may be sent: sending also needs the template approved for that channel, and
    /// MMS needs an attachment, from media_urls or the template's mms body.
    /// </summary>
    public IReadOnlyList<string>? Channels
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("channels");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "channels",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// legacy for a template with a definition, or content for one written as content (STL)
    /// </summary>
    public string? ContentFormat
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("content_format");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("content_format", value);
        }
    }

    /// <summary>
    /// When the template was created
    /// </summary>
    public System::DateTimeOffset? CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("created_at");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("created_at", value);
        }
    }

    /// <summary>
    /// What the template sends, in the shape a create or an update takes, so a caller
    /// can read what the template says before it sends it. For a template written
    /// as content (STL), the document of the newest version some channel sends,
    /// null while none does. versions on GET /v3/templates/{id} has each version's,
    /// and says which one a channel sends.
    /// </summary>
    public TemplatesListTemplateDefinition? Definition
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinition>("definition");
        }
        init { this._rawData.Set("definition", value); }
    }

    /// <summary>
    /// Whether the template is published and active
    /// </summary>
    public bool? IsPublished
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("is_published");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("is_published", value);
        }
    }

    /// <summary>
    /// Template language code (e.g., en_US)
    /// </summary>
    public string? Language
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("language");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("language", value);
        }
    }

    /// <summary>
    /// Template display name
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("name", value);
        }
    }

    /// <summary>
    /// The template's slug: a stable, URL-safe name a send can use in place of the
    /// id (template.slug on POST /v3/messages). Given at creation from the name
    /// and never changed.
    /// </summary>
    public string? Slug
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("slug");
        }
        init { this._rawData.Set("slug", value); }
    }

    /// <summary>
    /// Template status: DRAFT, PENDING, APPROVED, REJECTED, PAUSED, DISABLED or REVOKED.
    /// A template created with submit_for_review: false starts as DRAFT and stays
    /// there until it is submitted.              Describes what the template sends,
    /// as do channels and variables: while an edit of an approved template is in
    /// review, or after it was rejected, the template stays APPROVED and keeps sending
    /// its approved content, and GET /v3/templates/{id} lists the edit in versions.
    /// </summary>
    public string? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("status");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("status", value);
        }
    }

    /// <summary>
    /// When the template was last updated
    /// </summary>
    public System::DateTimeOffset? UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// Template variables for personalization
    /// </summary>
    public IReadOnlyList<string>? Variables
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("variables");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "variables",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CustomerID;
        _ = this.ID;
        _ = this.AutoReplyAction;
        _ = this.AutoReplyChannel;
        _ = this.AutoReplyNumberType;
        _ = this.AutoReplySender;
        _ = this.Category;
        foreach (var item in this.ChannelStatuses ?? [])
        {
            item.Validate();
        }
        _ = this.Channels;
        _ = this.ContentFormat;
        _ = this.CreatedAt;
        this.Definition?.Validate();
        _ = this.IsPublished;
        _ = this.Language;
        _ = this.Name;
        _ = this.Slug;
        _ = this.Status;
        _ = this.UpdatedAt;
        _ = this.Variables;
    }

    public TemplatesListTemplate() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplate(TemplatesListTemplate templatesListTemplate)
        : base(templatesListTemplate) { }
#pragma warning restore CS8618

    public TemplatesListTemplate(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplate(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplatesListTemplate(string customerID)
        : this()
    {
        this.CustomerID = customerID;
    }
}

class TemplatesListTemplateFromRaw : IFromRawJson<TemplatesListTemplate>
{
    /// <inheritdoc/>
    public TemplatesListTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplate.FromRawUnchecked(rawData);
}

/// <summary>
/// Where a template stands on one channel.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ChannelStatus, ChannelStatusFromRaw>))]
public sealed record class ChannelStatus : JsonModel
{
    /// <summary>
    /// The channel: sms, whatsapp, rcs or mms
    /// </summary>
    public string? Channel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("channel");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("channel", value);
        }
    }

    /// <summary>
    /// Why the channel is not approved, when a reason was given
    /// </summary>
    public string? Reason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reason");
        }
        init { this._rawData.Set("reason", value); }
    }

    /// <summary>
    /// APPROVED while the channel sends the template. Otherwise where its review
    /// stands: PENDING while it is in review, REJECTED once it was rejected, REVOKED
    /// when an approval was withdrawn, or the state WhatsApp reports for the template
    /// (PAUSED, DISABLED, DELETED and the like).
    /// </summary>
    public string? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("status");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("status", value);
        }
    }

    /// <summary>
    /// When the channel's status was last decided
    /// </summary>
    public System::DateTimeOffset? UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("updated_at");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("updated_at", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Channel;
        _ = this.Reason;
        _ = this.Status;
        _ = this.UpdatedAt;
    }

    public ChannelStatus() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelStatus(ChannelStatus channelStatus)
        : base(channelStatus) { }
#pragma warning restore CS8618

    public ChannelStatus(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelStatus(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelStatusFromRaw.FromRawUnchecked"/>
    public static ChannelStatus FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelStatusFromRaw : IFromRawJson<ChannelStatus>
{
    /// <inheritdoc/>
    public ChannelStatus FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ChannelStatus.FromRawUnchecked(rawData);
}

/// <summary>
/// What the template sends, in the shape a create or an update takes, so a caller
/// can read what the template says before it sends it. For a template written as
/// content (STL), the document of the newest version some channel sends, null while
/// none does. versions on GET /v3/templates/{id} has each version's, and says which
/// one a channel sends.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionConverter))]
public record class TemplatesListTemplateDefinition : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public TemplatesListTemplateDefinition(TemplateDefinition value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinition(
        TemplatesListTemplateDefinitionStlMessage value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinition(JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TemplateDefinition"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTemplate(out var value)) {
    ///     // `value` is of type `TemplateDefinition`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTemplate([NotNullWhen(true)] out TemplateDefinition? value)
    {
        value = this.Value as TemplateDefinition;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TemplatesListTemplateDefinitionStlMessage"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStlMessage(out var value)) {
    ///     // `value` is of type `TemplatesListTemplateDefinitionStlMessage`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStlMessage(
        [NotNullWhen(true)] out TemplatesListTemplateDefinitionStlMessage? value
    )
    {
        value = this.Value as TemplatesListTemplateDefinitionStlMessage;
        return value != null;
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
        value = this.Value as JsonElement?;
        return value != null;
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
    ///     (TemplateDefinition value) =&gt; {...},
    ///     (TemplatesListTemplateDefinitionStlMessage value) =&gt; {...},
    ///     (JsonElement value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<TemplateDefinition> template,
        System::Action<TemplatesListTemplateDefinitionStlMessage> stlMessage,
        System::Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case TemplateDefinition value:
                template(value);
                break;
            case TemplatesListTemplateDefinitionStlMessage value:
                stlMessage(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplatesListTemplateDefinition"
                );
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
    ///     (TemplateDefinition value) =&gt; {...},
    ///     (TemplatesListTemplateDefinitionStlMessage value) =&gt; {...},
    ///     (JsonElement value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<TemplateDefinition, T> template,
        System::Func<TemplatesListTemplateDefinitionStlMessage, T> stlMessage,
        System::Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            TemplateDefinition value => template(value),
            TemplatesListTemplateDefinitionStlMessage value => stlMessage(value),
            JsonElement value => jsonElement(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinition"
            ),
        };
    }

    public static implicit operator TemplatesListTemplateDefinition(TemplateDefinition value) =>
        new(value);

    public static implicit operator TemplatesListTemplateDefinition(
        TemplatesListTemplateDefinitionStlMessage value
    ) => new(value);

    public static implicit operator TemplatesListTemplateDefinition(JsonElement value) =>
        new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinition"
            );
        }
        this.Switch(
            (template) => template.Validate(),
            (stlMessage) => stlMessage.Validate(),
            (_) => { }
        );
    }

    public virtual bool Equals(TemplatesListTemplateDefinition? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            TemplateDefinition _ => 0,
            TemplatesListTemplateDefinitionStlMessage _ => 1,
            JsonElement _ => 2,
            _ => -1,
        };
    }
}

sealed class TemplatesListTemplateDefinitionConverter
    : JsonConverter<TemplatesListTemplateDefinition?>
{
    public override TemplatesListTemplateDefinition? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized =
                JsonSerializer.Deserialize<TemplatesListTemplateDefinitionStlMessage>(
                    element,
                    options
                );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<TemplateDefinition>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinition? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}

/// <summary>
/// One message written in STL. Shared properties work on every channel that has the
/// feature; x_&lt;channel&gt; blocks hold features only one channel has. Channel
/// limits live in the descriptions, not in the shared properties, because they differ
/// per channel. Extension blocks do encode their channel's limits.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessage,
        TemplatesListTemplateDefinitionStlMessageFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessage : JsonModel
{
    /// <summary>
    /// Aliases: Body, SMS body, Text, Caption, Content, Description, Prompt, Paragraph.
    /// Group: Text and length limits. Usage: Map it to the channel's main text field
    /// (body, text, caption, card description or list prompt). Show the main message
    /// text; every channel supports it, so never remove it.
    /// </summary>
    public required string Body
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("body");
        }
        init { this._rawData.Set("body", value); }
    }

    /// <summary>
    /// Aliases: none. Group: none (document). Usage: Read it first to choose the
    /// parsing rules for the rest of the message. Never remove it.
    /// </summary>
    public required ApiEnum<string, TemplatesListTemplateDefinitionStlMessageStlVersion> StlVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageStlVersion>
            >("stlVersion");
        }
        init { this._rawData.Set("stlVersion", value); }
    }

    /// <summary>
    /// Aliases: Authentication template. Group: Payments and authentication. Usage:
    /// Map it to the WhatsApp authentication template or an RCS one-time code read
    /// by the SMS Retriever API. Give the recipient a one-time code; where a channel
    /// has no code feature, a good candidate to fall back to a code in the body.
    /// </summary>
    public TemplatesListTemplateDefinitionStlMessageAuth? Auth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageAuth>(
                "auth"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("auth", value);
        }
    }

    /// <summary>
    /// Aliases: Buttons, Suggestions, Suggested actions, Keyboards, CTA. Group:
    /// Buttons and suggested replies. Usage: Map each item to the channel's buttons,
    /// suggestions, keyboard or quick replies. Let the recipient reply or act in
    /// one tap; past a channel's limit, drop the last items first. Where a channel
    /// lacks a type, put its link, number or code in the body, or drop it.
    /// </summary>
    public IReadOnlyList<TemplatesListTemplateDefinitionStlMessageButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplatesListTemplateDefinitionStlMessageButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplatesListTemplateDefinitionStlMessageButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageCard? Card
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageCard>(
                "card"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("card", value);
        }
    }

    /// <summary>
    /// Aliases: Carousel, Media card carousel, Rich media, Slideshow. Group: Carousel.
    /// Usage: Map it to the WhatsApp media card carousel, the RCS carousel, the Viber
    /// carousel or a Telegram media group or slideshow. Show several cards to swipe
    /// through; where a channel has no carousel, a good candidate to cut to its first
    /// card or to turn into a list.
    /// </summary>
    public TemplatesListTemplateDefinitionStlMessageCarousel? Carousel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageCarousel>(
                "carousel"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("carousel", value);
        }
    }

    public TemplatesListTemplateDefinitionStlMessageContact? Contact
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageContact>(
                "contact"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("contact", value);
        }
    }

    /// <summary>
    /// Aliases: Footer. Group: Footer. Usage: Map it to the WhatsApp footer. Show
    /// a short static note under the body; a good candidate for removal, or for
    /// folding into the body, elsewhere.
    /// </summary>
    public string? Footer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("footer");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("footer", value);
        }
    }

    /// <summary>
    /// Aliases: Formatting; Markdown (markdown). Group: Text formatting. Usage:
    /// Read it to turn STL marks in the text into the channel's markup. Where a channel
    /// has no formatting, strip the marks and keep the words; a good candidate to
    /// simplify to plain.
    /// </summary>
    public ApiEnum<string, TemplatesListTemplateDefinitionStlMessageFormat>? Format
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageFormat>
            >("format");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("format", value);
        }
    }

    /// <summary>
    /// Aliases: Header, Bubble title. Group: Header. Usage: Map it to the WhatsApp
    /// text header, the RCS card title, or the Apple bubble title (on a text message,
    /// its bold subject). Show a short title above the body; a good candidate to
    /// fold into the first line of the body where a channel has no header.
    /// </summary>
    public string? Header
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("header");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("header", value);
        }
    }

    /// <summary>
    /// Aliases: Link preview, Rich link, URL message. Group: Other message types.
    /// Usage: Map it to an RCS link preview, an Apple rich link or a Viber URL message.
    /// Show a web page as a tappable preview; elsewhere a good candidate to simplify
    /// into the URL in the body.
    /// </summary>
    public TemplatesListTemplateDefinitionStlMessageLink? Link
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageLink>(
                "link"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("link", value);
        }
    }

    /// <summary>
    /// Aliases: List message, List picker. Group: Lists and pickers. Usage: Map it
    /// to the Viber list message or the Apple list picker; the body is the list's
    /// prompt. Let the recipient pick from a menu; elsewhere a good candidate to
    /// simplify into reply buttons or numbered lines in the body.
    /// </summary>
    public TemplatesListTemplateDefinitionStlMessageList? List
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageList>(
                "list"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("list", value);
        }
    }

    public TemplatesListTemplateDefinitionStlMessageLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageLocation>(
                "location"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("location", value);
        }
    }

    /// <summary>
    /// Aliases: Media, Attachments, Header media, Media group. Group: Media attachments.
    /// Usage: Map each item to the channel's media field (header media, attachment,
    /// picture, file, or a Telegram media group). Show files with the message; where
    /// a channel takes fewer items, send the rest as messages of their own or drop them.
    /// </summary>
    public IReadOnlyList<TemplatesListTemplateDefinitionStlMessageMedia>? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplatesListTemplateDefinitionStlMessageMedia>
            >("media");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplatesListTemplateDefinitionStlMessageMedia>?>(
                "media",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: Limited-time offer. Group: Commerce and offers. Usage: Map it to
    /// the WhatsApp limited-time offer's expiry date and countdown timer; elsewhere
    /// write the expiry as a date in the body. Show how long an offer lasts; elsewhere
    /// a good candidate to simplify into a date in the body.
    /// </summary>
    public TemplatesListTemplateDefinitionStlMessageOffer? Offer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageOffer>(
                "offer"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("offer", value);
        }
    }

    /// <summary>
    /// Aliases: Subject, MMS subject. Group: Header. Usage: Map it to the MMS subject
    /// line. Show a short line above the message where the channel has a subject;
    /// channels without one ignore it, so never fold it into the body.
    /// </summary>
    public string? Subject
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subject");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("subject", value);
        }
    }

    /// <summary>
    /// Aliases: Message template, Templates. Group: Approved templates and free-form
    /// messages. Usage: Map it to the channel's template object where one exists
    /// (WhatsApp; Viber in Russia, Ukraine and Belarus) to submit for approval;
    /// free-form channels read only its variables. Leave it out for a free-form message.
    /// </summary>
    public TemplatesListTemplateDefinitionStlMessageTemplate? Template
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageTemplate>(
                "template"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("template", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Body;
        this.StlVersion.Validate();
        this.Auth?.Validate();
        foreach (var item in this.Buttons ?? [])
        {
            item.Validate();
        }
        this.Card?.Validate();
        this.Carousel?.Validate();
        this.Contact?.Validate();
        _ = this.Footer;
        this.Format?.Validate();
        _ = this.Header;
        this.Link?.Validate();
        this.List?.Validate();
        this.Location?.Validate();
        foreach (var item in this.Media ?? [])
        {
            item.Validate();
        }
        this.Offer?.Validate();
        _ = this.Subject;
        this.Template?.Validate();
    }

    public TemplatesListTemplateDefinitionStlMessage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessage(
        TemplatesListTemplateDefinitionStlMessage templatesListTemplateDefinitionStlMessage
    )
        : base(templatesListTemplateDefinitionStlMessage) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessage(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessage>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessage.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: none (document). Usage: Read it first to choose the parsing
/// rules for the rest of the message. Never remove it.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageStlVersionConverter))]
public enum TemplatesListTemplateDefinitionStlMessageStlVersion
{
    V1_0,
}

sealed class TemplatesListTemplateDefinitionStlMessageStlVersionConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageStlVersion>
{
    public override TemplatesListTemplateDefinitionStlMessageStlVersion Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "1.0" => TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0,
            _ => (TemplatesListTemplateDefinitionStlMessageStlVersion)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageStlVersion value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageStlVersion.V1_0 => "1.0",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Aliases: Authentication template. Group: Payments and authentication. Usage:
/// Map it to the WhatsApp authentication template or an RCS one-time code read by
/// the SMS Retriever API. Give the recipient a one-time code; where a channel has
/// no code feature, a good candidate to fall back to a code in the body.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageAuth,
        TemplatesListTemplateDefinitionStlMessageAuthFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageAuth : JsonModel
{
    /// <summary>
    /// Aliases: OTP code. Group: Payments and authentication. Usage: Map it to the
    /// one-time code (on WhatsApp, the only variable). Give the recipient the code;
    /// never remove it.
    /// </summary>
    public required string Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("code");
        }
        init { this._rawData.Set("code", value); }
    }

    /// <summary>
    /// Aliases: OTP (otp). Group: Payments and authentication. Usage: Read it to
    /// choose the kind of authentication; STL 1.0 has one-time codes only. Never
    /// remove it.
    /// </summary>
    public required ApiEnum<string, TemplatesListTemplateDefinitionStlMessageAuthMethod> Method
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageAuthMethod>
            >("method");
        }
        init { this._rawData.Set("method", value); }
    }

    /// <summary>
    /// Aliases: Supported apps, Autofill apps. Group: Payments and authentication.
    /// Usage: Map it to WhatsApp's supported apps for a one-tap button. Needed for
    /// one-tap; other channels ignore it today.
    /// </summary>
    public IReadOnlyList<TemplatesListTemplateDefinitionStlMessageAuthApp>? Apps
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplatesListTemplateDefinitionStlMessageAuthApp>
            >("apps");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplatesListTemplateDefinitionStlMessageAuthApp>?>(
                "apps",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: OTP button; Copy code (copyCode); One-tap (oneTap). Group: Payments
    /// and authentication. Usage: Map it to the WhatsApp authentication button type.
    /// Let the recipient copy or autofill the code in one tap; drop it on channels
    /// without code buttons.
    /// </summary>
    public ApiEnum<string, TemplatesListTemplateDefinitionStlMessageAuthDelivery>? Delivery
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageAuthDelivery>
            >("delivery");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("delivery", value);
        }
    }

    /// <summary>
    /// Aliases: Code expiration, Expiry note. Group: Payments and authentication.
    /// Usage: Map it to the expiry footer WhatsApp adds ("This code expires in 10
    /// minutes."). Say how long the code lasts; other channels ignore it, since their
    /// text is the body.
    /// </summary>
    public long? ExpiryMinutes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("expiryMinutes");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("expiryMinutes", value);
        }
    }

    /// <summary>
    /// Aliases: Button label. Group: Payments and authentication. Usage: Map it
    /// to the label of the code button. Name the action; channels that set their
    /// own label ignore it.
    /// </summary>
    public string? Label
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("label");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("label", value);
        }
    }

    /// <summary>
    /// Aliases: Security recommendation. Group: Payments and authentication. Usage:
    /// Map it to the security line WhatsApp adds after the code ("For your security,
    /// do not share this code."). Warn the recipient not to share the code; other
    /// channels ignore it, since their text is the body.
    /// </summary>
    public bool? SecurityNote
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("securityNote");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("securityNote", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Code;
        this.Method.Validate();
        foreach (var item in this.Apps ?? [])
        {
            item.Validate();
        }
        this.Delivery?.Validate();
        _ = this.ExpiryMinutes;
        _ = this.Label;
        _ = this.SecurityNote;
    }

    public TemplatesListTemplateDefinitionStlMessageAuth() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageAuth(
        TemplatesListTemplateDefinitionStlMessageAuth templatesListTemplateDefinitionStlMessageAuth
    )
        : base(templatesListTemplateDefinitionStlMessageAuth) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageAuth(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageAuth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageAuthFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageAuthFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageAuth>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageAuth.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: OTP (otp). Group: Payments and authentication. Usage: Read it to choose
/// the kind of authentication; STL 1.0 has one-time codes only. Never remove it.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageAuthMethodConverter))]
public enum TemplatesListTemplateDefinitionStlMessageAuthMethod
{
    Otp,
}

sealed class TemplatesListTemplateDefinitionStlMessageAuthMethodConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageAuthMethod>
{
    public override TemplatesListTemplateDefinitionStlMessageAuthMethod Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "otp" => TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp,
            _ => (TemplatesListTemplateDefinitionStlMessageAuthMethod)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageAuthMethod value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageAuthMethod.Otp => "otp",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageAuthApp,
        TemplatesListTemplateDefinitionStlMessageAuthAppFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageAuthApp : JsonModel
{
    /// <summary>
    /// Aliases: Package name. Group: Payments and authentication. Usage: Map it
    /// to the Android package name of the app that fills in the code. Name the app;
    /// never remove it.
    /// </summary>
    public required string PackageName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("packageName");
        }
        init { this._rawData.Set("packageName", value); }
    }

    /// <summary>
    /// Aliases: App signature hash. Group: Payments and authentication. Usage: Map
    /// it to the app's 11-character signing-key hash, the one Android's SMS Retriever
    /// uses. Prove the app is the one named; never remove it.
    /// </summary>
    public required string SignatureHash
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("signatureHash");
        }
        init { this._rawData.Set("signatureHash", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.PackageName;
        _ = this.SignatureHash;
    }

    public TemplatesListTemplateDefinitionStlMessageAuthApp() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageAuthApp(
        TemplatesListTemplateDefinitionStlMessageAuthApp templatesListTemplateDefinitionStlMessageAuthApp
    )
        : base(templatesListTemplateDefinitionStlMessageAuthApp) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageAuthApp(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageAuthApp(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageAuthAppFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageAuthApp FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageAuthAppFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageAuthApp>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageAuthApp FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageAuthApp.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: OTP button; Copy code (copyCode); One-tap (oneTap). Group: Payments
/// and authentication. Usage: Map it to the WhatsApp authentication button type.
/// Let the recipient copy or autofill the code in one tap; drop it on channels without
/// code buttons.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageAuthDeliveryConverter))]
public enum TemplatesListTemplateDefinitionStlMessageAuthDelivery
{
    CopyCode,
    OneTap,
}

sealed class TemplatesListTemplateDefinitionStlMessageAuthDeliveryConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageAuthDelivery>
{
    public override TemplatesListTemplateDefinitionStlMessageAuthDelivery Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "copyCode" => TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode,
            "oneTap" => TemplatesListTemplateDefinitionStlMessageAuthDelivery.OneTap,
            _ => (TemplatesListTemplateDefinitionStlMessageAuthDelivery)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageAuthDelivery value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageAuthDelivery.CopyCode => "copyCode",
                TemplatesListTemplateDefinitionStlMessageAuthDelivery.OneTap => "oneTap",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageButton,
        TemplatesListTemplateDefinitionStlMessageButtonFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageButton : JsonModel
{
    /// <summary>
    /// Aliases: Button label. Group: Buttons and suggested replies. Usage: Map it
    /// to the button's text. Name the action; never remove it, and shorten it to
    /// the channel's limit (25 on WhatsApp and RCS, 30 on Viber).
    /// </summary>
    public required string Label
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("label");
        }
        init { this._rawData.Set("label", value); }
    }

    /// <summary>
    /// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open
    /// URL, Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text,
    /// Coupon code (copyCode); Share location, Request location (shareLocation);
    /// View location (viewLocation); Create calendar event (calendar); WhatsApp Flow
    /// (flow). Group: Buttons and suggested replies. Usage: Read it to pick the
    /// channel's button kind. Do the right thing on tap; drop the button where a
    /// channel lacks the kind.
    /// </summary>
    public required ApiEnum<string, TemplatesListTemplateDefinitionStlMessageButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageButtonType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Aliases: Code. Group: Buttons and suggested replies. Usage: Map it to the
    /// code a copyCode button copies (WhatsApp up to 20 characters). Put the code
    /// on the clipboard; required for copyCode.
    /// </summary>
    public string? Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("code");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("code", value);
        }
    }

    /// <summary>
    /// Aliases: Calendar event. Group: Buttons and suggested replies. Usage: Map
    /// it to the event an RCS create-calendar-event action adds. Save the event
    /// to the recipient's calendar; required for calendar.
    /// </summary>
    public TemplatesListTemplateDefinitionStlMessageButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageButtonEvent>(
                "event"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("event", value);
        }
    }

    /// <summary>
    /// Aliases: Flow ID. Group: Buttons and suggested replies. Usage: Map it to
    /// the flow_id of a WhatsApp FLOW button: the id WhatsApp Manager shows for a
    /// Flow published on the WhatsApp account that sends the template. Open the
    /// Flow; required for flow. Only WhatsApp shows a flow button; drop it on every
    /// other channel.
    /// </summary>
    public string? FlowID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("flowId");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("flowId", value);
        }
    }

    public TemplatesListTemplateDefinitionStlMessageButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageButtonLocation>(
                "location"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("location", value);
        }
    }

    /// <summary>
    /// Aliases: Webview (webview). Group: Buttons and suggested replies. Usage: Map
    /// it to the RCS browser or webview choice, or a Telegram Mini App for webview.
    /// Open the page in a browser or inside the chat; where a channel opens a browser
    /// only, a good candidate to remove.
    /// </summary>
    public ApiEnum<string, TemplatesListTemplateDefinitionStlMessageButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageButtonOpen>
            >("open");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("open", value);
        }
    }

    /// <summary>
    /// Aliases: Postback data, Callback data. Group: Buttons and suggested replies.
    /// Usage: Send it back when a reply button is tapped (RCS up to 2,048 characters;
    /// Telegram 1–64 bytes). Tell the replies apart; where a channel sends back the
    /// label only, a good candidate to remove.
    /// </summary>
    public string? Payload
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payload");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("payload", value);
        }
    }

    /// <summary>
    /// Aliases: Number. Group: Buttons and suggested replies. Usage: Map it to the
    /// number a call button dials (WhatsApp 20 characters). Start a phone call;
    /// required for call.
    /// </summary>
    public string? Phone
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("phone");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("phone", value);
        }
    }

    /// <summary>
    /// Aliases: Webview mode. Group: Buttons and suggested replies. Usage: Map it
    /// to the RCS webview mode. Size the in-chat page; drop it on every other channel.
    /// </summary>
    public ApiEnum<string, TemplatesListTemplateDefinitionStlMessageButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageButtonSize>
            >("size");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("size", value);
        }
    }

    /// <summary>
    /// Aliases: none. Group: Buttons and suggested replies. Usage: Map it to the
    /// address a url button opens (WhatsApp up to 2,000 characters with 1 variable
    /// at the end; Viber 1,000). Open the page; required for url.
    /// </summary>
    public JsonElement? Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("url");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("url", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Label;
        this.Type.Validate();
        _ = this.Code;
        this.Event?.Validate();
        _ = this.FlowID;
        this.Location?.Validate();
        this.Open?.Validate();
        _ = this.Payload;
        _ = this.Phone;
        this.Size?.Validate();
        _ = this.Url;
    }

    public TemplatesListTemplateDefinitionStlMessageButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageButton(
        TemplatesListTemplateDefinitionStlMessageButton templatesListTemplateDefinitionStlMessageButton
    )
        : base(templatesListTemplateDefinitionStlMessageButton) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageButton(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageButtonFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageButtonFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageButton>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageButtonTypeConverter))]
public enum TemplatesListTemplateDefinitionStlMessageButtonType
{
    Reply,
    Url,
    Call,
    CopyCode,
    ShareLocation,
    ViewLocation,
    Calendar,
    Flow,
}

sealed class TemplatesListTemplateDefinitionStlMessageButtonTypeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageButtonType>
{
    public override TemplatesListTemplateDefinitionStlMessageButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => TemplatesListTemplateDefinitionStlMessageButtonType.Reply,
            "url" => TemplatesListTemplateDefinitionStlMessageButtonType.Url,
            "call" => TemplatesListTemplateDefinitionStlMessageButtonType.Call,
            "copyCode" => TemplatesListTemplateDefinitionStlMessageButtonType.CopyCode,
            "shareLocation" => TemplatesListTemplateDefinitionStlMessageButtonType.ShareLocation,
            "viewLocation" => TemplatesListTemplateDefinitionStlMessageButtonType.ViewLocation,
            "calendar" => TemplatesListTemplateDefinitionStlMessageButtonType.Calendar,
            "flow" => TemplatesListTemplateDefinitionStlMessageButtonType.Flow,
            _ => (TemplatesListTemplateDefinitionStlMessageButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageButtonType.Reply => "reply",
                TemplatesListTemplateDefinitionStlMessageButtonType.Url => "url",
                TemplatesListTemplateDefinitionStlMessageButtonType.Call => "call",
                TemplatesListTemplateDefinitionStlMessageButtonType.CopyCode => "copyCode",
                TemplatesListTemplateDefinitionStlMessageButtonType.ShareLocation =>
                    "shareLocation",
                TemplatesListTemplateDefinitionStlMessageButtonType.ViewLocation => "viewLocation",
                TemplatesListTemplateDefinitionStlMessageButtonType.Calendar => "calendar",
                TemplatesListTemplateDefinitionStlMessageButtonType.Flow => "flow",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Aliases: Calendar event. Group: Buttons and suggested replies. Usage: Map it to
/// the event an RCS create-calendar-event action adds. Save the event to the recipient's
/// calendar; required for calendar.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageButtonEvent,
        TemplatesListTemplateDefinitionStlMessageButtonEventFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageButtonEvent : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Buttons and suggested replies. Usage: Map it to the
    /// event's end time. Place the event in the calendar; never remove it.
    /// </summary>
    public required System::DateTimeOffset End
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("end");
        }
        init { this._rawData.Set("end", value); }
    }

    /// <summary>
    /// Aliases: none. Group: Buttons and suggested replies. Usage: Map it to the
    /// event's start time. Place the event in the calendar; never remove it.
    /// </summary>
    public required System::DateTimeOffset Start
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("start");
        }
        init { this._rawData.Set("start", value); }
    }

    /// <summary>
    /// Aliases: Event title. Group: Buttons and suggested replies. Usage: Map it
    /// to the event title (RCS up to 100 characters). Name the event; never remove it.
    /// </summary>
    public required string Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("title");
        }
        init { this._rawData.Set("title", value); }
    }

    /// <summary>
    /// Aliases: Event description. Group: Buttons and suggested replies. Usage: Map
    /// it to the event description (RCS up to 500 characters). Describe the event;
    /// a good candidate to remove when space is short.
    /// </summary>
    public string? Body
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("body");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("body", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.End;
        _ = this.Start;
        _ = this.Title;
        _ = this.Body;
    }

    public TemplatesListTemplateDefinitionStlMessageButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageButtonEvent(
        TemplatesListTemplateDefinitionStlMessageButtonEvent templatesListTemplateDefinitionStlMessageButtonEvent
    )
        : base(templatesListTemplateDefinitionStlMessageButtonEvent) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageButtonEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageButtonEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageButtonEventFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageButtonEventFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageButtonEvent>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageButtonLocation,
        TemplatesListTemplateDefinitionStlMessageButtonLocationFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude>(
                "latitude"
            );
        }
        init { this._rawData.Set("latitude", value); }
    }

    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// longitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude>(
                "longitude"
            );
        }
        init { this._rawData.Set("longitude", value); }
    }

    /// <summary>
    /// Aliases: Venue address. Group: Location and contact. Usage: Map it to the
    /// place's address (a Telegram venue's address). Describe where the place is;
    /// drop it where a channel shows the pin only.
    /// </summary>
    public string? Address
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("address");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("address", value);
        }
    }

    /// <summary>
    /// Aliases: Place name, Venue title. Group: Location and contact. Usage: Map
    /// it to the place's name (a Telegram venue's title). Name the place; drop it
    /// where a channel shows the pin only.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("name", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Latitude.Validate();
        this.Longitude.Validate();
        _ = this.Address;
        _ = this.Name;
    }

    public TemplatesListTemplateDefinitionStlMessageButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageButtonLocation(
        TemplatesListTemplateDefinitionStlMessageButtonLocation templatesListTemplateDefinitionStlMessageButtonLocation
    )
        : base(templatesListTemplateDefinitionStlMessageButtonLocation) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageButtonLocation(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageButtonLocationFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageButtonLocationFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageButtonLocation>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageButtonLocationLatitudeConverter))]
public record class TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="double"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDouble(out var value)) {
    ///     // `value` is of type `double`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDouble([NotNullWhen(true)] out double? value)
    {
        value = this.Value as double?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<double> @double, System::Action<string> @string)
    {
        switch (this.Value)
        {
            case double value:
                @double(value);
                break;
            case string value:
                @string(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude"
                );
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<double, T> @double, System::Func<string, T> @string)
    {
        return this.Value switch
        {
            double value => @double(value),
            string value => @string(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude(
        string value
    ) => new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(
        TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude? other
    ) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            double _ => 0,
            string _ => 1,
            _ => -1,
        };
    }
}

sealed class TemplatesListTemplateDefinitionStlMessageButtonLocationLatitudeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude>
{
    public override TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            return new(JsonSerializer.Deserialize<double>(element, options), element);
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageButtonLocationLatitude value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's longitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageButtonLocationLongitudeConverter))]
public record class TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="double"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDouble(out var value)) {
    ///     // `value` is of type `double`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDouble([NotNullWhen(true)] out double? value)
    {
        value = this.Value as double?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<double> @double, System::Action<string> @string)
    {
        switch (this.Value)
        {
            case double value:
                @double(value);
                break;
            case string value:
                @string(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude"
                );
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<double, T> @double, System::Func<string, T> @string)
    {
        return this.Value switch
        {
            double value => @double(value),
            string value => @string(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude(
        string value
    ) => new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(
        TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude? other
    ) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            double _ => 0,
            string _ => 1,
            _ => -1,
        };
    }
}

sealed class TemplatesListTemplateDefinitionStlMessageButtonLocationLongitudeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude>
{
    public override TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            return new(JsonSerializer.Deserialize<double>(element, options), element);
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageButtonLocationLongitude value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Aliases: Webview (webview). Group: Buttons and suggested replies. Usage: Map
/// it to the RCS browser or webview choice, or a Telegram Mini App for webview. Open
/// the page in a browser or inside the chat; where a channel opens a browser only,
/// a good candidate to remove.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageButtonOpenConverter))]
public enum TemplatesListTemplateDefinitionStlMessageButtonOpen
{
    Browser,
    Webview,
}

sealed class TemplatesListTemplateDefinitionStlMessageButtonOpenConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageButtonOpen>
{
    public override TemplatesListTemplateDefinitionStlMessageButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser,
            "webview" => TemplatesListTemplateDefinitionStlMessageButtonOpen.Webview,
            _ => (TemplatesListTemplateDefinitionStlMessageButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageButtonOpen.Browser => "browser",
                TemplatesListTemplateDefinitionStlMessageButtonOpen.Webview => "webview",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Aliases: Webview mode. Group: Buttons and suggested replies. Usage: Map it to
/// the RCS webview mode. Size the in-chat page; drop it on every other channel.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageButtonSizeConverter))]
public enum TemplatesListTemplateDefinitionStlMessageButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class TemplatesListTemplateDefinitionStlMessageButtonSizeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageButtonSize>
{
    public override TemplatesListTemplateDefinitionStlMessageButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => TemplatesListTemplateDefinitionStlMessageButtonSize.Full,
            "half" => TemplatesListTemplateDefinitionStlMessageButtonSize.Half,
            "tall" => TemplatesListTemplateDefinitionStlMessageButtonSize.Tall,
            _ => (TemplatesListTemplateDefinitionStlMessageButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageButtonSize.Full => "full",
                TemplatesListTemplateDefinitionStlMessageButtonSize.Half => "half",
                TemplatesListTemplateDefinitionStlMessageButtonSize.Tall => "tall",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageCard,
        TemplatesListTemplateDefinitionStlMessageCardFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageCard : JsonModel
{
    /// <summary>
    /// Aliases: Card body. Group: Rich card. Usage: Map it to the card text (RCS
    /// description 2,000; WhatsApp card body 160; Viber content 1,000, 200 recommended).
    /// Describe the card; shorten it to the channel's limit.
    /// </summary>
    public string? Body
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("body");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("body", value);
        }
    }

    /// <summary>
    /// Aliases: Card buttons, Card suggestions. Group: Rich card. Usage: Map each
    /// item to a card button (RCS up to 4, WhatsApp carousel up to 2). Let the recipient
    /// act on this card; past the limit, drop the last items.
    /// </summary>
    public IReadOnlyList<TemplatesListTemplateDefinitionStlMessageCardButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplatesListTemplateDefinitionStlMessageCardButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplatesListTemplateDefinitionStlMessageCardButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: Card layout. Group: Rich card. Usage: Map it to the RCS standalone
    /// card's orientation and media height. Arrange the card; drop it on every other channel.
    /// </summary>
    public TemplatesListTemplateDefinitionStlMessageCardLayout? Layout
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageCardLayout>(
                "layout"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("layout", value);
        }
    }

    public TemplatesListTemplateDefinitionStlMessageCardMedia? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageCardMedia>(
                "media"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("media", value);
        }
    }

    /// <summary>
    /// Aliases: Title, Card title. Group: Rich card. Usage: Map it to the card title
    /// (RCS 200 characters; Viber 38). Name the card; a good candidate to fold into
    /// the card text where a channel has no card title (WhatsApp).
    /// </summary>
    public string? Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("title");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("title", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Body;
        foreach (var item in this.Buttons ?? [])
        {
            item.Validate();
        }
        this.Layout?.Validate();
        this.Media?.Validate();
        _ = this.Title;
    }

    public TemplatesListTemplateDefinitionStlMessageCard() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageCard(
        TemplatesListTemplateDefinitionStlMessageCard templatesListTemplateDefinitionStlMessageCard
    )
        : base(templatesListTemplateDefinitionStlMessageCard) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageCard(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageCard(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageCardFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageCardFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageCard>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageCard.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageCardButton,
        TemplatesListTemplateDefinitionStlMessageCardButtonFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageCardButton : JsonModel
{
    /// <summary>
    /// Aliases: Button label. Group: Buttons and suggested replies. Usage: Map it
    /// to the button's text. Name the action; never remove it, and shorten it to
    /// the channel's limit (25 on WhatsApp and RCS, 30 on Viber).
    /// </summary>
    public required string Label
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("label");
        }
        init { this._rawData.Set("label", value); }
    }

    /// <summary>
    /// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open
    /// URL, Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text,
    /// Coupon code (copyCode); Share location, Request location (shareLocation);
    /// View location (viewLocation); Create calendar event (calendar); WhatsApp Flow
    /// (flow). Group: Buttons and suggested replies. Usage: Read it to pick the
    /// channel's button kind. Do the right thing on tap; drop the button where a
    /// channel lacks the kind.
    /// </summary>
    public required ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCardButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCardButtonType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Aliases: Code. Group: Buttons and suggested replies. Usage: Map it to the
    /// code a copyCode button copies (WhatsApp up to 20 characters). Put the code
    /// on the clipboard; required for copyCode.
    /// </summary>
    public string? Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("code");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("code", value);
        }
    }

    /// <summary>
    /// Aliases: Calendar event. Group: Buttons and suggested replies. Usage: Map
    /// it to the event an RCS create-calendar-event action adds. Save the event
    /// to the recipient's calendar; required for calendar.
    /// </summary>
    public TemplatesListTemplateDefinitionStlMessageCardButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageCardButtonEvent>(
                "event"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("event", value);
        }
    }

    /// <summary>
    /// Aliases: Flow ID. Group: Buttons and suggested replies. Usage: Map it to
    /// the flow_id of a WhatsApp FLOW button: the id WhatsApp Manager shows for a
    /// Flow published on the WhatsApp account that sends the template. Open the
    /// Flow; required for flow. Only WhatsApp shows a flow button; drop it on every
    /// other channel.
    /// </summary>
    public string? FlowID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("flowId");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("flowId", value);
        }
    }

    public TemplatesListTemplateDefinitionStlMessageCardButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageCardButtonLocation>(
                "location"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("location", value);
        }
    }

    /// <summary>
    /// Aliases: Webview (webview). Group: Buttons and suggested replies. Usage: Map
    /// it to the RCS browser or webview choice, or a Telegram Mini App for webview.
    /// Open the page in a browser or inside the chat; where a channel opens a browser
    /// only, a good candidate to remove.
    /// </summary>
    public ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCardButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCardButtonOpen>
            >("open");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("open", value);
        }
    }

    /// <summary>
    /// Aliases: Postback data, Callback data. Group: Buttons and suggested replies.
    /// Usage: Send it back when a reply button is tapped (RCS up to 2,048 characters;
    /// Telegram 1–64 bytes). Tell the replies apart; where a channel sends back the
    /// label only, a good candidate to remove.
    /// </summary>
    public string? Payload
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payload");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("payload", value);
        }
    }

    /// <summary>
    /// Aliases: Number. Group: Buttons and suggested replies. Usage: Map it to the
    /// number a call button dials (WhatsApp 20 characters). Start a phone call;
    /// required for call.
    /// </summary>
    public string? Phone
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("phone");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("phone", value);
        }
    }

    /// <summary>
    /// Aliases: Webview mode. Group: Buttons and suggested replies. Usage: Map it
    /// to the RCS webview mode. Size the in-chat page; drop it on every other channel.
    /// </summary>
    public ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCardButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCardButtonSize>
            >("size");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("size", value);
        }
    }

    /// <summary>
    /// Aliases: none. Group: Buttons and suggested replies. Usage: Map it to the
    /// address a url button opens (WhatsApp up to 2,000 characters with 1 variable
    /// at the end; Viber 1,000). Open the page; required for url.
    /// </summary>
    public JsonElement? Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("url");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("url", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Label;
        this.Type.Validate();
        _ = this.Code;
        this.Event?.Validate();
        _ = this.FlowID;
        this.Location?.Validate();
        this.Open?.Validate();
        _ = this.Payload;
        _ = this.Phone;
        this.Size?.Validate();
        _ = this.Url;
    }

    public TemplatesListTemplateDefinitionStlMessageCardButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageCardButton(
        TemplatesListTemplateDefinitionStlMessageCardButton templatesListTemplateDefinitionStlMessageCardButton
    )
        : base(templatesListTemplateDefinitionStlMessageCardButton) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageCardButton(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageCardButton(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageCardButtonFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageCardButtonFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageCardButton>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageCardButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageCardButtonTypeConverter))]
public enum TemplatesListTemplateDefinitionStlMessageCardButtonType
{
    Reply,
    Url,
    Call,
    CopyCode,
    ShareLocation,
    ViewLocation,
    Calendar,
    Flow,
}

sealed class TemplatesListTemplateDefinitionStlMessageCardButtonTypeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCardButtonType>
{
    public override TemplatesListTemplateDefinitionStlMessageCardButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply,
            "url" => TemplatesListTemplateDefinitionStlMessageCardButtonType.Url,
            "call" => TemplatesListTemplateDefinitionStlMessageCardButtonType.Call,
            "copyCode" => TemplatesListTemplateDefinitionStlMessageCardButtonType.CopyCode,
            "shareLocation" =>
                TemplatesListTemplateDefinitionStlMessageCardButtonType.ShareLocation,
            "viewLocation" => TemplatesListTemplateDefinitionStlMessageCardButtonType.ViewLocation,
            "calendar" => TemplatesListTemplateDefinitionStlMessageCardButtonType.Calendar,
            "flow" => TemplatesListTemplateDefinitionStlMessageCardButtonType.Flow,
            _ => (TemplatesListTemplateDefinitionStlMessageCardButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCardButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageCardButtonType.Reply => "reply",
                TemplatesListTemplateDefinitionStlMessageCardButtonType.Url => "url",
                TemplatesListTemplateDefinitionStlMessageCardButtonType.Call => "call",
                TemplatesListTemplateDefinitionStlMessageCardButtonType.CopyCode => "copyCode",
                TemplatesListTemplateDefinitionStlMessageCardButtonType.ShareLocation =>
                    "shareLocation",
                TemplatesListTemplateDefinitionStlMessageCardButtonType.ViewLocation =>
                    "viewLocation",
                TemplatesListTemplateDefinitionStlMessageCardButtonType.Calendar => "calendar",
                TemplatesListTemplateDefinitionStlMessageCardButtonType.Flow => "flow",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Aliases: Calendar event. Group: Buttons and suggested replies. Usage: Map it to
/// the event an RCS create-calendar-event action adds. Save the event to the recipient's
/// calendar; required for calendar.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageCardButtonEvent,
        TemplatesListTemplateDefinitionStlMessageCardButtonEventFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageCardButtonEvent : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Buttons and suggested replies. Usage: Map it to the
    /// event's end time. Place the event in the calendar; never remove it.
    /// </summary>
    public required System::DateTimeOffset End
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("end");
        }
        init { this._rawData.Set("end", value); }
    }

    /// <summary>
    /// Aliases: none. Group: Buttons and suggested replies. Usage: Map it to the
    /// event's start time. Place the event in the calendar; never remove it.
    /// </summary>
    public required System::DateTimeOffset Start
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("start");
        }
        init { this._rawData.Set("start", value); }
    }

    /// <summary>
    /// Aliases: Event title. Group: Buttons and suggested replies. Usage: Map it
    /// to the event title (RCS up to 100 characters). Name the event; never remove it.
    /// </summary>
    public required string Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("title");
        }
        init { this._rawData.Set("title", value); }
    }

    /// <summary>
    /// Aliases: Event description. Group: Buttons and suggested replies. Usage: Map
    /// it to the event description (RCS up to 500 characters). Describe the event;
    /// a good candidate to remove when space is short.
    /// </summary>
    public string? Body
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("body");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("body", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.End;
        _ = this.Start;
        _ = this.Title;
        _ = this.Body;
    }

    public TemplatesListTemplateDefinitionStlMessageCardButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageCardButtonEvent(
        TemplatesListTemplateDefinitionStlMessageCardButtonEvent templatesListTemplateDefinitionStlMessageCardButtonEvent
    )
        : base(templatesListTemplateDefinitionStlMessageCardButtonEvent) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageCardButtonEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageCardButtonEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageCardButtonEventFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageCardButtonEventFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageCardButtonEvent>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageCardButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageCardButtonLocation,
        TemplatesListTemplateDefinitionStlMessageCardButtonLocationFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageCardButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude>(
                "latitude"
            );
        }
        init { this._rawData.Set("latitude", value); }
    }

    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// longitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude>(
                "longitude"
            );
        }
        init { this._rawData.Set("longitude", value); }
    }

    /// <summary>
    /// Aliases: Venue address. Group: Location and contact. Usage: Map it to the
    /// place's address (a Telegram venue's address). Describe where the place is;
    /// drop it where a channel shows the pin only.
    /// </summary>
    public string? Address
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("address");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("address", value);
        }
    }

    /// <summary>
    /// Aliases: Place name, Venue title. Group: Location and contact. Usage: Map
    /// it to the place's name (a Telegram venue's title). Name the place; drop it
    /// where a channel shows the pin only.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("name", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Latitude.Validate();
        this.Longitude.Validate();
        _ = this.Address;
        _ = this.Name;
    }

    public TemplatesListTemplateDefinitionStlMessageCardButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageCardButtonLocation(
        TemplatesListTemplateDefinitionStlMessageCardButtonLocation templatesListTemplateDefinitionStlMessageCardButtonLocation
    )
        : base(templatesListTemplateDefinitionStlMessageCardButtonLocation) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageCardButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageCardButtonLocation(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageCardButtonLocationFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageCardButtonLocationFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageCardButtonLocation>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageCardButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(
    typeof(TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitudeConverter)
)]
public record class TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="double"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDouble(out var value)) {
    ///     // `value` is of type `double`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDouble([NotNullWhen(true)] out double? value)
    {
        value = this.Value as double?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<double> @double, System::Action<string> @string)
    {
        switch (this.Value)
        {
            case double value:
                @double(value);
                break;
            case string value:
                @string(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude"
                );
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<double, T> @double, System::Func<string, T> @string)
    {
        return this.Value switch
        {
            double value => @double(value),
            string value => @string(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude(
        string value
    ) => new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(
        TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude? other
    ) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            double _ => 0,
            string _ => 1,
            _ => -1,
        };
    }
}

sealed class TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitudeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude>
{
    public override TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            return new(JsonSerializer.Deserialize<double>(element, options), element);
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCardButtonLocationLatitude value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's longitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(
    typeof(TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitudeConverter)
)]
public record class TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="double"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDouble(out var value)) {
    ///     // `value` is of type `double`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDouble([NotNullWhen(true)] out double? value)
    {
        value = this.Value as double?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<double> @double, System::Action<string> @string)
    {
        switch (this.Value)
        {
            case double value:
                @double(value);
                break;
            case string value:
                @string(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude"
                );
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<double, T> @double, System::Func<string, T> @string)
    {
        return this.Value switch
        {
            double value => @double(value),
            string value => @string(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude(
        string value
    ) => new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(
        TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude? other
    ) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            double _ => 0,
            string _ => 1,
            _ => -1,
        };
    }
}

sealed class TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitudeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude>
{
    public override TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            return new(JsonSerializer.Deserialize<double>(element, options), element);
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCardButtonLocationLongitude value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Aliases: Webview (webview). Group: Buttons and suggested replies. Usage: Map
/// it to the RCS browser or webview choice, or a Telegram Mini App for webview. Open
/// the page in a browser or inside the chat; where a channel opens a browser only,
/// a good candidate to remove.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageCardButtonOpenConverter))]
public enum TemplatesListTemplateDefinitionStlMessageCardButtonOpen
{
    Browser,
    Webview,
}

sealed class TemplatesListTemplateDefinitionStlMessageCardButtonOpenConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCardButtonOpen>
{
    public override TemplatesListTemplateDefinitionStlMessageCardButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser,
            "webview" => TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Webview,
            _ => (TemplatesListTemplateDefinitionStlMessageCardButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCardButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Browser => "browser",
                TemplatesListTemplateDefinitionStlMessageCardButtonOpen.Webview => "webview",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Aliases: Webview mode. Group: Buttons and suggested replies. Usage: Map it to
/// the RCS webview mode. Size the in-chat page; drop it on every other channel.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageCardButtonSizeConverter))]
public enum TemplatesListTemplateDefinitionStlMessageCardButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class TemplatesListTemplateDefinitionStlMessageCardButtonSizeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCardButtonSize>
{
    public override TemplatesListTemplateDefinitionStlMessageCardButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full,
            "half" => TemplatesListTemplateDefinitionStlMessageCardButtonSize.Half,
            "tall" => TemplatesListTemplateDefinitionStlMessageCardButtonSize.Tall,
            _ => (TemplatesListTemplateDefinitionStlMessageCardButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCardButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageCardButtonSize.Full => "full",
                TemplatesListTemplateDefinitionStlMessageCardButtonSize.Half => "half",
                TemplatesListTemplateDefinitionStlMessageCardButtonSize.Tall => "tall",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Aliases: Card layout. Group: Rich card. Usage: Map it to the RCS standalone card's
/// orientation and media height. Arrange the card; drop it on every other channel.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageCardLayout,
        TemplatesListTemplateDefinitionStlMessageCardLayoutFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageCardLayout : JsonModel
{
    /// <summary>
    /// Aliases: Media height. Group: Rich card. Usage: Map it to the RCS media height
    /// (short 112, medium 168, tall 264 DP). Size the card's media; drop it elsewhere.
    /// </summary>
    public ApiEnum<
        string,
        TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight
    >? MediaHeight
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight>
            >("mediaHeight");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("mediaHeight", value);
        }
    }

    /// <summary>
    /// Aliases: Card orientation. Group: Rich card. Usage: Map it to the RCS card
    /// orientation. Put the media above or beside the text; drop it elsewhere.
    /// </summary>
    public ApiEnum<
        string,
        TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation
    >? Orientation
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation>
            >("orientation");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("orientation", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.MediaHeight?.Validate();
        this.Orientation?.Validate();
    }

    public TemplatesListTemplateDefinitionStlMessageCardLayout() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageCardLayout(
        TemplatesListTemplateDefinitionStlMessageCardLayout templatesListTemplateDefinitionStlMessageCardLayout
    )
        : base(templatesListTemplateDefinitionStlMessageCardLayout) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageCardLayout(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageCardLayout(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageCardLayoutFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageCardLayout FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageCardLayoutFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageCardLayout>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageCardLayout FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageCardLayout.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Media height. Group: Rich card. Usage: Map it to the RCS media height
/// (short 112, medium 168, tall 264 DP). Size the card's media; drop it elsewhere.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeightConverter))]
public enum TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight
{
    Short,
    Medium,
    Tall,
}

sealed class TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeightConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight>
{
    public override TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "short" => TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
            "medium" => TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Medium,
            "tall" => TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Tall,
            _ => (TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Short => "short",
                TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Medium => "medium",
                TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight.Tall => "tall",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Aliases: Card orientation. Group: Rich card. Usage: Map it to the RCS card orientation.
/// Put the media above or beside the text; drop it elsewhere.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageCardLayoutOrientationConverter))]
public enum TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation
{
    Vertical,
    Horizontal,
}

sealed class TemplatesListTemplateDefinitionStlMessageCardLayoutOrientationConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation>
{
    public override TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "vertical" => TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
            "horizontal" =>
                TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Horizontal,
            _ => (TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Vertical =>
                    "vertical",
                TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation.Horizontal =>
                    "horizontal",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageCardMedia,
        TemplatesListTemplateDefinitionStlMessageCardMediaFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageCardMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCardMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCardMediaType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Aliases: Media URL. Group: Media attachments. Usage: Read it to fetch or
    /// upload the file for the channel. Point to the file; never remove it. May
    /// be a variable alone ({{name}}) or contain variables, filled per send, so
    /// an approved template can send a different file each time.
    /// </summary>
    public required TemplatesListTemplateDefinitionStlMessageCardMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplatesListTemplateDefinitionStlMessageCardMediaUrl>(
                "url"
            );
        }
        init { this._rawData.Set("url", value); }
    }

    /// <summary>
    /// Aliases: Thumbnail. Group: Media attachments. Usage: Map it to the RCS thumbnail
    /// or the Viber video thumbnail. Show a preview while the file loads; drop it
    /// where a channel makes its own.
    /// </summary>
    public string? Thumbnail
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("thumbnail");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("thumbnail", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Type.Validate();
        this.Url.Validate();
        _ = this.Thumbnail;
    }

    public TemplatesListTemplateDefinitionStlMessageCardMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageCardMedia(
        TemplatesListTemplateDefinitionStlMessageCardMedia templatesListTemplateDefinitionStlMessageCardMedia
    )
        : base(templatesListTemplateDefinitionStlMessageCardMedia) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageCardMedia(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageCardMedia(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageCardMediaFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageCardMediaFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageCardMedia>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageCardMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageCardMediaTypeConverter))]
public enum TemplatesListTemplateDefinitionStlMessageCardMediaType
{
    Image,
    Video,
    Audio,
    Document,
    Animation,
    Sticker,
    Voice,
    VideoNote,
    LivePhoto,
}

sealed class TemplatesListTemplateDefinitionStlMessageCardMediaTypeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCardMediaType>
{
    public override TemplatesListTemplateDefinitionStlMessageCardMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => TemplatesListTemplateDefinitionStlMessageCardMediaType.Image,
            "video" => TemplatesListTemplateDefinitionStlMessageCardMediaType.Video,
            "audio" => TemplatesListTemplateDefinitionStlMessageCardMediaType.Audio,
            "document" => TemplatesListTemplateDefinitionStlMessageCardMediaType.Document,
            "animation" => TemplatesListTemplateDefinitionStlMessageCardMediaType.Animation,
            "sticker" => TemplatesListTemplateDefinitionStlMessageCardMediaType.Sticker,
            "voice" => TemplatesListTemplateDefinitionStlMessageCardMediaType.Voice,
            "videoNote" => TemplatesListTemplateDefinitionStlMessageCardMediaType.VideoNote,
            "livePhoto" => TemplatesListTemplateDefinitionStlMessageCardMediaType.LivePhoto,
            _ => (TemplatesListTemplateDefinitionStlMessageCardMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCardMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageCardMediaType.Image => "image",
                TemplatesListTemplateDefinitionStlMessageCardMediaType.Video => "video",
                TemplatesListTemplateDefinitionStlMessageCardMediaType.Audio => "audio",
                TemplatesListTemplateDefinitionStlMessageCardMediaType.Document => "document",
                TemplatesListTemplateDefinitionStlMessageCardMediaType.Animation => "animation",
                TemplatesListTemplateDefinitionStlMessageCardMediaType.Sticker => "sticker",
                TemplatesListTemplateDefinitionStlMessageCardMediaType.Voice => "voice",
                TemplatesListTemplateDefinitionStlMessageCardMediaType.VideoNote => "videoNote",
                TemplatesListTemplateDefinitionStlMessageCardMediaType.LivePhoto => "livePhoto",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Aliases: Media URL. Group: Media attachments. Usage: Read it to fetch or upload
/// the file for the channel. Point to the file; never remove it. May be a variable
/// alone ({{name}}) or contain variables, filled per send, so an approved template
/// can send a different file each time.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageCardMediaUrlConverter))]
public record class TemplatesListTemplateDefinitionStlMessageCardMediaUrl : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageCardMediaUrl(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageCardMediaUrl(JsonElement element)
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
    /// if (instance.TryPickJsonElement(out var value)) {
    ///     // `value` is of type `JsonElement`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickJsonElement([NotNullWhen(true)] out JsonElement? value)
    {
        value = this.Value as JsonElement?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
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
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<JsonElement> jsonElement, System::Action<string> @string)
    {
        switch (this.Value)
        {
            case JsonElement value:
                jsonElement(value);
                break;
            case string value:
                @string(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCardMediaUrl"
                );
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
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<JsonElement, T> jsonElement, System::Func<string, T> @string)
    {
        return this.Value switch
        {
            JsonElement value => jsonElement(value),
            string value => @string(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCardMediaUrl"
            ),
        };
    }

    public static implicit operator TemplatesListTemplateDefinitionStlMessageCardMediaUrl(
        JsonElement value
    ) => new(value);

    public static implicit operator TemplatesListTemplateDefinitionStlMessageCardMediaUrl(
        string value
    ) => new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCardMediaUrl"
            );
        }
    }

    public virtual bool Equals(TemplatesListTemplateDefinitionStlMessageCardMediaUrl? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            JsonElement _ => 0,
            string _ => 1,
            _ => -1,
        };
    }
}

sealed class TemplatesListTemplateDefinitionStlMessageCardMediaUrlConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCardMediaUrl>
{
    public override TemplatesListTemplateDefinitionStlMessageCardMediaUrl? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCardMediaUrl value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Aliases: Carousel, Media card carousel, Rich media, Slideshow. Group: Carousel.
/// Usage: Map it to the WhatsApp media card carousel, the RCS carousel, the Viber
/// carousel or a Telegram media group or slideshow. Show several cards to swipe through;
/// where a channel has no carousel, a good candidate to cut to its first card or
/// to turn into a list.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageCarousel,
        TemplatesListTemplateDefinitionStlMessageCarouselFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageCarousel : JsonModel
{
    /// <summary>
    /// Aliases: Cards. Group: Carousel. Usage: Map each item to one carousel card,
    /// in order. Show one swipeable card per item; past a channel's count (Viber
    /// 2–5), drop the last cards.
    /// </summary>
    public required IReadOnlyList<TemplatesListTemplateDefinitionStlMessageCarouselCard> Cards
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<TemplatesListTemplateDefinitionStlMessageCarouselCard>
            >("cards");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<TemplatesListTemplateDefinitionStlMessageCarouselCard>
            >("cards", ImmutableArray.ToImmutableArray(value));
        }
    }

    /// <summary>
    /// Aliases: Card width. Group: Carousel. Usage: Map it to the RCS carousel card
    /// width (small 180 DP, medium 296 DP). Size the cards; drop it on every other channel.
    /// </summary>
    public ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCarouselWidth>? Width
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCarouselWidth>
            >("width");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("width", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Cards)
        {
            item.Validate();
        }
        this.Width?.Validate();
    }

    public TemplatesListTemplateDefinitionStlMessageCarousel() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageCarousel(
        TemplatesListTemplateDefinitionStlMessageCarousel templatesListTemplateDefinitionStlMessageCarousel
    )
        : base(templatesListTemplateDefinitionStlMessageCarousel) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageCarousel(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageCarousel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageCarouselFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageCarousel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageCarousel(
        IReadOnlyList<TemplatesListTemplateDefinitionStlMessageCarouselCard> cards
    )
        : this()
    {
        this.Cards = cards;
    }
}

class TemplatesListTemplateDefinitionStlMessageCarouselFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageCarousel>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageCarousel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageCarousel.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageCarouselCard,
        TemplatesListTemplateDefinitionStlMessageCarouselCardFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageCarouselCard : JsonModel
{
    /// <summary>
    /// Aliases: Card body. Group: Rich card. Usage: Map it to the card text (RCS
    /// description 2,000; WhatsApp card body 160; Viber content 1,000, 200 recommended).
    /// Describe the card; shorten it to the channel's limit.
    /// </summary>
    public string? Body
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("body");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("body", value);
        }
    }

    /// <summary>
    /// Aliases: Card buttons, Card suggestions. Group: Rich card. Usage: Map each
    /// item to a card button (RCS up to 4, WhatsApp carousel up to 2). Let the recipient
    /// act on this card; past the limit, drop the last items.
    /// </summary>
    public IReadOnlyList<TemplatesListTemplateDefinitionStlMessageCarouselCardButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplatesListTemplateDefinitionStlMessageCarouselCardButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplatesListTemplateDefinitionStlMessageCarouselCardButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardMedia? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageCarouselCardMedia>(
                "media"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("media", value);
        }
    }

    /// <summary>
    /// Aliases: Title, Card title. Group: Rich card. Usage: Map it to the card title
    /// (RCS 200 characters; Viber 38). Name the card; a good candidate to fold into
    /// the card text where a channel has no card title (WhatsApp).
    /// </summary>
    public string? Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("title");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("title", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Body;
        foreach (var item in this.Buttons ?? [])
        {
            item.Validate();
        }
        this.Media?.Validate();
        _ = this.Title;
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCard() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageCarouselCard(
        TemplatesListTemplateDefinitionStlMessageCarouselCard templatesListTemplateDefinitionStlMessageCarouselCard
    )
        : base(templatesListTemplateDefinitionStlMessageCarouselCard) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageCarouselCard(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageCarouselCard(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageCarouselCardFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageCarouselCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageCarouselCardFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageCarouselCard>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageCarouselCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageCarouselCard.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageCarouselCardButton,
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageCarouselCardButton : JsonModel
{
    /// <summary>
    /// Aliases: Button label. Group: Buttons and suggested replies. Usage: Map it
    /// to the button's text. Name the action; never remove it, and shorten it to
    /// the channel's limit (25 on WhatsApp and RCS, 30 on Viber).
    /// </summary>
    public required string Label
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("label");
        }
        init { this._rawData.Set("label", value); }
    }

    /// <summary>
    /// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open
    /// URL, Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text,
    /// Coupon code (copyCode); Share location, Request location (shareLocation);
    /// View location (viewLocation); Create calendar event (calendar); WhatsApp Flow
    /// (flow). Group: Buttons and suggested replies. Usage: Read it to pick the
    /// channel's button kind. Do the right thing on tap; drop the button where a
    /// channel lacks the kind.
    /// </summary>
    public required ApiEnum<
        string,
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType
    > Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Aliases: Code. Group: Buttons and suggested replies. Usage: Map it to the
    /// code a copyCode button copies (WhatsApp up to 20 characters). Put the code
    /// on the clipboard; required for copyCode.
    /// </summary>
    public string? Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("code");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("code", value);
        }
    }

    /// <summary>
    /// Aliases: Calendar event. Group: Buttons and suggested replies. Usage: Map
    /// it to the event an RCS create-calendar-event action adds. Save the event
    /// to the recipient's calendar; required for calendar.
    /// </summary>
    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent>(
                "event"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("event", value);
        }
    }

    /// <summary>
    /// Aliases: Flow ID. Group: Buttons and suggested replies. Usage: Map it to
    /// the flow_id of a WhatsApp FLOW button: the id WhatsApp Manager shows for a
    /// Flow published on the WhatsApp account that sends the template. Open the
    /// Flow; required for flow. Only WhatsApp shows a flow button; drop it on every
    /// other channel.
    /// </summary>
    public string? FlowID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("flowId");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("flowId", value);
        }
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation>(
                "location"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("location", value);
        }
    }

    /// <summary>
    /// Aliases: Webview (webview). Group: Buttons and suggested replies. Usage: Map
    /// it to the RCS browser or webview choice, or a Telegram Mini App for webview.
    /// Open the page in a browser or inside the chat; where a channel opens a browser
    /// only, a good candidate to remove.
    /// </summary>
    public ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen>
            >("open");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("open", value);
        }
    }

    /// <summary>
    /// Aliases: Postback data, Callback data. Group: Buttons and suggested replies.
    /// Usage: Send it back when a reply button is tapped (RCS up to 2,048 characters;
    /// Telegram 1–64 bytes). Tell the replies apart; where a channel sends back the
    /// label only, a good candidate to remove.
    /// </summary>
    public string? Payload
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payload");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("payload", value);
        }
    }

    /// <summary>
    /// Aliases: Number. Group: Buttons and suggested replies. Usage: Map it to the
    /// number a call button dials (WhatsApp 20 characters). Start a phone call;
    /// required for call.
    /// </summary>
    public string? Phone
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("phone");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("phone", value);
        }
    }

    /// <summary>
    /// Aliases: Webview mode. Group: Buttons and suggested replies. Usage: Map it
    /// to the RCS webview mode. Size the in-chat page; drop it on every other channel.
    /// </summary>
    public ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize>
            >("size");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("size", value);
        }
    }

    /// <summary>
    /// Aliases: none. Group: Buttons and suggested replies. Usage: Map it to the
    /// address a url button opens (WhatsApp up to 2,000 characters with 1 variable
    /// at the end; Viber 1,000). Open the page; required for url.
    /// </summary>
    public JsonElement? Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("url");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("url", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Label;
        this.Type.Validate();
        _ = this.Code;
        this.Event?.Validate();
        _ = this.FlowID;
        this.Location?.Validate();
        this.Open?.Validate();
        _ = this.Payload;
        _ = this.Phone;
        this.Size?.Validate();
        _ = this.Url;
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageCarouselCardButton(
        TemplatesListTemplateDefinitionStlMessageCarouselCardButton templatesListTemplateDefinitionStlMessageCarouselCardButton
    )
        : base(templatesListTemplateDefinitionStlMessageCarouselCardButton) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageCarouselCardButton(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageCarouselCardButton(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageCarouselCardButtonFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageCarouselCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageCarouselCardButton>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageCarouselCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageCarouselCardButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageCarouselCardButtonTypeConverter))]
public enum TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType
{
    Reply,
    Url,
    Call,
    CopyCode,
    ShareLocation,
    ViewLocation,
    Calendar,
    Flow,
}

sealed class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonTypeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType>
{
    public override TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
            "url" => TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Url,
            "call" => TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Call,
            "copyCode" => TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.CopyCode,
            "shareLocation" =>
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.ShareLocation,
            "viewLocation" =>
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.ViewLocation,
            "calendar" => TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Calendar,
            "flow" => TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Flow,
            _ => (TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Reply => "reply",
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Url => "url",
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Call => "call",
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.CopyCode =>
                    "copyCode",
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.ShareLocation =>
                    "shareLocation",
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.ViewLocation =>
                    "viewLocation",
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Calendar =>
                    "calendar",
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType.Flow => "flow",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Aliases: Calendar event. Group: Buttons and suggested replies. Usage: Map it to
/// the event an RCS create-calendar-event action adds. Save the event to the recipient's
/// calendar; required for calendar.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent,
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEventFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent
    : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Buttons and suggested replies. Usage: Map it to the
    /// event's end time. Place the event in the calendar; never remove it.
    /// </summary>
    public required System::DateTimeOffset End
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("end");
        }
        init { this._rawData.Set("end", value); }
    }

    /// <summary>
    /// Aliases: none. Group: Buttons and suggested replies. Usage: Map it to the
    /// event's start time. Place the event in the calendar; never remove it.
    /// </summary>
    public required System::DateTimeOffset Start
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("start");
        }
        init { this._rawData.Set("start", value); }
    }

    /// <summary>
    /// Aliases: Event title. Group: Buttons and suggested replies. Usage: Map it
    /// to the event title (RCS up to 100 characters). Name the event; never remove it.
    /// </summary>
    public required string Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("title");
        }
        init { this._rawData.Set("title", value); }
    }

    /// <summary>
    /// Aliases: Event description. Group: Buttons and suggested replies. Usage: Map
    /// it to the event description (RCS up to 500 characters). Describe the event;
    /// a good candidate to remove when space is short.
    /// </summary>
    public string? Body
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("body");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("body", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.End;
        _ = this.Start;
        _ = this.Title;
        _ = this.Body;
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent(
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent templatesListTemplateDefinitionStlMessageCarouselCardButtonEvent
    )
        : base(templatesListTemplateDefinitionStlMessageCarouselCardButtonEvent) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEventFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEventFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageCarouselCardButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation,
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation
    : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude>(
                "latitude"
            );
        }
        init { this._rawData.Set("latitude", value); }
    }

    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// longitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude>(
                "longitude"
            );
        }
        init { this._rawData.Set("longitude", value); }
    }

    /// <summary>
    /// Aliases: Venue address. Group: Location and contact. Usage: Map it to the
    /// place's address (a Telegram venue's address). Describe where the place is;
    /// drop it where a channel shows the pin only.
    /// </summary>
    public string? Address
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("address");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("address", value);
        }
    }

    /// <summary>
    /// Aliases: Place name, Venue title. Group: Location and contact. Usage: Map
    /// it to the place's name (a Telegram venue's title). Name the place; drop it
    /// where a channel shows the pin only.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("name", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Latitude.Validate();
        this.Longitude.Validate();
        _ = this.Address;
        _ = this.Name;
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation(
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation templatesListTemplateDefinitionStlMessageCarouselCardButtonLocation
    )
        : base(templatesListTemplateDefinitionStlMessageCarouselCardButtonLocation) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocation.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(
    typeof(TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitudeConverter)
)]
public record class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude
    : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude(
        JsonElement element
    )
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="double"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDouble(out var value)) {
    ///     // `value` is of type `double`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDouble([NotNullWhen(true)] out double? value)
    {
        value = this.Value as double?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<double> @double, System::Action<string> @string)
    {
        switch (this.Value)
        {
            case double value:
                @double(value);
                break;
            case string value:
                @string(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude"
                );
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<double, T> @double, System::Func<string, T> @string)
    {
        return this.Value switch
        {
            double value => @double(value),
            string value => @string(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude(
        string value
    ) => new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude? other
    ) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            double _ => 0,
            string _ => 1,
            _ => -1,
        };
    }
}

sealed class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitudeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude>
{
    public override TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            return new(JsonSerializer.Deserialize<double>(element, options), element);
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's longitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(
    typeof(TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitudeConverter)
)]
public record class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude
    : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude(
        JsonElement element
    )
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="double"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDouble(out var value)) {
    ///     // `value` is of type `double`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDouble([NotNullWhen(true)] out double? value)
    {
        value = this.Value as double?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<double> @double, System::Action<string> @string)
    {
        switch (this.Value)
        {
            case double value:
                @double(value);
                break;
            case string value:
                @string(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude"
                );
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<double, T> @double, System::Func<string, T> @string)
    {
        return this.Value switch
        {
            double value => @double(value),
            string value => @string(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude(
        string value
    ) => new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude? other
    ) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            double _ => 0,
            string _ => 1,
            _ => -1,
        };
    }
}

sealed class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitudeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude>
{
    public override TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            return new(JsonSerializer.Deserialize<double>(element, options), element);
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Aliases: Webview (webview). Group: Buttons and suggested replies. Usage: Map
/// it to the RCS browser or webview choice, or a Telegram Mini App for webview. Open
/// the page in a browser or inside the chat; where a channel opens a browser only,
/// a good candidate to remove.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpenConverter))]
public enum TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen
{
    Browser,
    Webview,
}

sealed class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpenConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen>
{
    public override TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
            "webview" => TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Webview,
            _ => (TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser =>
                    "browser",
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen.Webview =>
                    "webview",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Aliases: Webview mode. Group: Buttons and suggested replies. Usage: Map it to
/// the RCS webview mode. Size the in-chat page; drop it on every other channel.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSizeConverter))]
public enum TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSizeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize>
{
    public override TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
            "half" => TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Half,
            "tall" => TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Tall,
            _ => (TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Full => "full",
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Half => "half",
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize.Tall => "tall",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageCarouselCardMedia,
        TemplatesListTemplateDefinitionStlMessageCarouselCardMediaFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageCarouselCardMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<
        string,
        TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType
    > Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Aliases: Media URL. Group: Media attachments. Usage: Read it to fetch or
    /// upload the file for the channel. Point to the file; never remove it. May
    /// be a variable alone ({{name}}) or contain variables, filled per send, so
    /// an approved template can send a different file each time.
    /// </summary>
    public required TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl>(
                "url"
            );
        }
        init { this._rawData.Set("url", value); }
    }

    /// <summary>
    /// Aliases: Thumbnail. Group: Media attachments. Usage: Map it to the RCS thumbnail
    /// or the Viber video thumbnail. Show a preview while the file loads; drop it
    /// where a channel makes its own.
    /// </summary>
    public string? Thumbnail
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("thumbnail");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("thumbnail", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Type.Validate();
        this.Url.Validate();
        _ = this.Thumbnail;
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageCarouselCardMedia(
        TemplatesListTemplateDefinitionStlMessageCarouselCardMedia templatesListTemplateDefinitionStlMessageCarouselCardMedia
    )
        : base(templatesListTemplateDefinitionStlMessageCarouselCardMedia) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageCarouselCardMedia(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageCarouselCardMedia(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageCarouselCardMediaFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageCarouselCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageCarouselCardMediaFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageCarouselCardMedia>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageCarouselCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageCarouselCardMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageCarouselCardMediaTypeConverter))]
public enum TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType
{
    Image,
    Video,
    Audio,
    Document,
    Animation,
    Sticker,
    Voice,
    VideoNote,
    LivePhoto,
}

sealed class TemplatesListTemplateDefinitionStlMessageCarouselCardMediaTypeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType>
{
    public override TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image,
            "video" => TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Video,
            "audio" => TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Audio,
            "document" => TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Document,
            "animation" => TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Animation,
            "sticker" => TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Sticker,
            "voice" => TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Voice,
            "videoNote" => TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.VideoNote,
            "livePhoto" => TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.LivePhoto,
            _ => (TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Image => "image",
                TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Video => "video",
                TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Audio => "audio",
                TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Document =>
                    "document",
                TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Animation =>
                    "animation",
                TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Sticker => "sticker",
                TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.Voice => "voice",
                TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.VideoNote =>
                    "videoNote",
                TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType.LivePhoto =>
                    "livePhoto",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Aliases: Media URL. Group: Media attachments. Usage: Read it to fetch or upload
/// the file for the channel. Point to the file; never remove it. May be a variable
/// alone ({{name}}) or contain variables, filled per send, so an approved template
/// can send a different file each time.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrlConverter))]
public record class TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl(JsonElement element)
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
    /// if (instance.TryPickJsonElement(out var value)) {
    ///     // `value` is of type `JsonElement`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickJsonElement([NotNullWhen(true)] out JsonElement? value)
    {
        value = this.Value as JsonElement?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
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
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<JsonElement> jsonElement, System::Action<string> @string)
    {
        switch (this.Value)
        {
            case JsonElement value:
                jsonElement(value);
                break;
            case string value:
                @string(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl"
                );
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
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<JsonElement, T> jsonElement, System::Func<string, T> @string)
    {
        return this.Value switch
        {
            JsonElement value => jsonElement(value),
            string value => @string(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl"
            ),
        };
    }

    public static implicit operator TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl(
        JsonElement value
    ) => new(value);

    public static implicit operator TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl(
        string value
    ) => new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl"
            );
        }
    }

    public virtual bool Equals(
        TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl? other
    ) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            JsonElement _ => 0,
            string _ => 1,
            _ => -1,
        };
    }
}

sealed class TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrlConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl>
{
    public override TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCarouselCardMediaUrl value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Aliases: Card width. Group: Carousel. Usage: Map it to the RCS carousel card width
/// (small 180 DP, medium 296 DP). Size the cards; drop it on every other channel.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageCarouselWidthConverter))]
public enum TemplatesListTemplateDefinitionStlMessageCarouselWidth
{
    Small,
    Medium,
}

sealed class TemplatesListTemplateDefinitionStlMessageCarouselWidthConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageCarouselWidth>
{
    public override TemplatesListTemplateDefinitionStlMessageCarouselWidth Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "small" => TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small,
            "medium" => TemplatesListTemplateDefinitionStlMessageCarouselWidth.Medium,
            _ => (TemplatesListTemplateDefinitionStlMessageCarouselWidth)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageCarouselWidth value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageCarouselWidth.Small => "small",
                TemplatesListTemplateDefinitionStlMessageCarouselWidth.Medium => "medium",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageContact,
        TemplatesListTemplateDefinitionStlMessageContactFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageContact : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the contact
    /// card's name. Name the contact; never remove it.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the contact
    /// card's phone number. Let the recipient save or call the number; keep it where
    /// the channel's card takes one.
    /// </summary>
    public string? Phone
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("phone");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("phone", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Name;
        _ = this.Phone;
    }

    public TemplatesListTemplateDefinitionStlMessageContact() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageContact(
        TemplatesListTemplateDefinitionStlMessageContact templatesListTemplateDefinitionStlMessageContact
    )
        : base(templatesListTemplateDefinitionStlMessageContact) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageContact(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageContact(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageContactFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageContact FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageContact(string name)
        : this()
    {
        this.Name = name;
    }
}

class TemplatesListTemplateDefinitionStlMessageContactFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageContact>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageContact FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageContact.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Formatting; Markdown (markdown). Group: Text formatting. Usage: Read
/// it to turn STL marks in the text into the channel's markup. Where a channel has
/// no formatting, strip the marks and keep the words; a good candidate to simplify
/// to plain.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageFormatConverter))]
public enum TemplatesListTemplateDefinitionStlMessageFormat
{
    Plain,
    Markdown,
}

sealed class TemplatesListTemplateDefinitionStlMessageFormatConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageFormat>
{
    public override TemplatesListTemplateDefinitionStlMessageFormat Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "plain" => TemplatesListTemplateDefinitionStlMessageFormat.Plain,
            "markdown" => TemplatesListTemplateDefinitionStlMessageFormat.Markdown,
            _ => (TemplatesListTemplateDefinitionStlMessageFormat)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageFormat value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageFormat.Plain => "plain",
                TemplatesListTemplateDefinitionStlMessageFormat.Markdown => "markdown",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Aliases: Link preview, Rich link, URL message. Group: Other message types. Usage:
/// Map it to an RCS link preview, an Apple rich link or a Viber URL message. Show
/// a web page as a tappable preview; elsewhere a good candidate to simplify into
/// the URL in the body.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageLink,
        TemplatesListTemplateDefinitionStlMessageLinkFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageLink : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Other message types. Usage: Map it to the previewed
    /// page's address. Open the page; never remove it.
    /// </summary>
    public required string Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("url");
        }
        init { this._rawData.Set("url", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Url;
    }

    public TemplatesListTemplateDefinitionStlMessageLink() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageLink(
        TemplatesListTemplateDefinitionStlMessageLink templatesListTemplateDefinitionStlMessageLink
    )
        : base(templatesListTemplateDefinitionStlMessageLink) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageLink(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageLink(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageLinkFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageLink FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageLink(string url)
        : this()
    {
        this.Url = url;
    }
}

class TemplatesListTemplateDefinitionStlMessageLinkFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageLink>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageLink FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageLink.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: List message, List picker. Group: Lists and pickers. Usage: Map it to
/// the Viber list message or the Apple list picker; the body is the list's prompt.
/// Let the recipient pick from a menu; elsewhere a good candidate to simplify into
/// reply buttons or numbered lines in the body.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageList,
        TemplatesListTemplateDefinitionStlMessageListFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageList : JsonModel
{
    /// <summary>
    /// Aliases: Sections. Group: Lists and pickers. Usage: Map each item to an Apple
    /// list picker section; Viber takes one section. Group the options; merge them
    /// into one section where a channel has no sections.
    /// </summary>
    public required IReadOnlyList<TemplatesListTemplateDefinitionStlMessageListSection> Sections
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<TemplatesListTemplateDefinitionStlMessageListSection>
            >("sections");
        }
        init
        {
            this._rawData.Set<ImmutableArray<TemplatesListTemplateDefinitionStlMessageListSection>>(
                "sections",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Sections)
        {
            item.Validate();
        }
    }

    public TemplatesListTemplateDefinitionStlMessageList() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageList(
        TemplatesListTemplateDefinitionStlMessageList templatesListTemplateDefinitionStlMessageList
    )
        : base(templatesListTemplateDefinitionStlMessageList) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageList(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageList(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageListFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageList FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageList(
        IReadOnlyList<TemplatesListTemplateDefinitionStlMessageListSection> sections
    )
        : this()
    {
        this.Sections = sections;
    }
}

class TemplatesListTemplateDefinitionStlMessageListFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageList>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageList FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageList.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageListSection,
        TemplatesListTemplateDefinitionStlMessageListSectionFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageListSection : JsonModel
{
    /// <summary>
    /// Aliases: Selectable replies, Items. Group: Lists and pickers. Usage: Map
    /// each item to one list option. Show the options to pick from; past a channel's
    /// count (Viber 2–5), drop the last items.
    /// </summary>
    public required IReadOnlyList<TemplatesListTemplateDefinitionStlMessageListSectionItem> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<TemplatesListTemplateDefinitionStlMessageListSectionItem>
            >("items");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<TemplatesListTemplateDefinitionStlMessageListSectionItem>
            >("items", ImmutableArray.ToImmutableArray(value));
        }
    }

    /// <summary>
    /// Aliases: Multi-select. Group: Lists and pickers. Usage: Map it to the Apple
    /// per-section multi-select flag. Let the recipient pick more than one option;
    /// where a channel allows one pick only, a good candidate to remove.
    /// </summary>
    public bool? Multiple
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("multiple");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("multiple", value);
        }
    }

    /// <summary>
    /// Aliases: Section title. Group: Lists and pickers. Usage: Map it to the Apple
    /// list picker section title. Name a group of options; drop it where a channel
    /// has no sections.
    /// </summary>
    public string? Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("title");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("title", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Items)
        {
            item.Validate();
        }
        _ = this.Multiple;
        _ = this.Title;
    }

    public TemplatesListTemplateDefinitionStlMessageListSection() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageListSection(
        TemplatesListTemplateDefinitionStlMessageListSection templatesListTemplateDefinitionStlMessageListSection
    )
        : base(templatesListTemplateDefinitionStlMessageListSection) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageListSection(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageListSection(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageListSectionFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageListSection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageListSection(
        IReadOnlyList<TemplatesListTemplateDefinitionStlMessageListSectionItem> items
    )
        : this()
    {
        this.Items = items;
    }
}

class TemplatesListTemplateDefinitionStlMessageListSectionFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageListSection>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageListSection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageListSection.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageListSectionItem,
        TemplatesListTemplateDefinitionStlMessageListSectionItemFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageListSectionItem : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Lists and pickers. Usage: Send it back as the answer
    /// when the option is picked. Keep it on every channel that has lists.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Aliases: Item title. Group: Lists and pickers. Usage: Map it to the option's
    /// text. Name the option; never remove it.
    /// </summary>
    public required string Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("title");
        }
        init { this._rawData.Set("title", value); }
    }

    /// <summary>
    /// Aliases: Item image. Group: Lists and pickers. Usage: Map it to the Apple
    /// list picker item image (60×60 pt, 180 px @3x). Show a picture beside the option;
    /// drop it on Viber.
    /// </summary>
    public string? Image
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("image");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("image", value);
        }
    }

    /// <summary>
    /// Aliases: Item subtitle. Group: Lists and pickers. Usage: Map it to the WhatsApp
    /// list row description (72 characters) or the Apple list picker item subtitle.
    /// Add a second line to the option; drop it on Viber.
    /// </summary>
    public string? Subtitle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subtitle");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("subtitle", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Title;
        _ = this.Image;
        _ = this.Subtitle;
    }

    public TemplatesListTemplateDefinitionStlMessageListSectionItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageListSectionItem(
        TemplatesListTemplateDefinitionStlMessageListSectionItem templatesListTemplateDefinitionStlMessageListSectionItem
    )
        : base(templatesListTemplateDefinitionStlMessageListSectionItem) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageListSectionItem(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageListSectionItem(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageListSectionItemFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageListSectionItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageListSectionItemFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageListSectionItem>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageListSectionItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageListSectionItem.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageLocation,
        TemplatesListTemplateDefinitionStlMessageLocationFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplatesListTemplateDefinitionStlMessageLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplatesListTemplateDefinitionStlMessageLocationLatitude>(
                "latitude"
            );
        }
        init { this._rawData.Set("latitude", value); }
    }

    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// longitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplatesListTemplateDefinitionStlMessageLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplatesListTemplateDefinitionStlMessageLocationLongitude>(
                "longitude"
            );
        }
        init { this._rawData.Set("longitude", value); }
    }

    /// <summary>
    /// Aliases: Venue address. Group: Location and contact. Usage: Map it to the
    /// place's address (a Telegram venue's address). Describe where the place is;
    /// drop it where a channel shows the pin only.
    /// </summary>
    public string? Address
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("address");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("address", value);
        }
    }

    /// <summary>
    /// Aliases: Place name, Venue title. Group: Location and contact. Usage: Map
    /// it to the place's name (a Telegram venue's title). Name the place; drop it
    /// where a channel shows the pin only.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("name", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Latitude.Validate();
        this.Longitude.Validate();
        _ = this.Address;
        _ = this.Name;
    }

    public TemplatesListTemplateDefinitionStlMessageLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageLocation(
        TemplatesListTemplateDefinitionStlMessageLocation templatesListTemplateDefinitionStlMessageLocation
    )
        : base(templatesListTemplateDefinitionStlMessageLocation) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageLocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageLocationFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageLocationFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageLocation>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageLocationLatitudeConverter))]
public record class TemplatesListTemplateDefinitionStlMessageLocationLatitude : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageLocationLatitude(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="double"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDouble(out var value)) {
    ///     // `value` is of type `double`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDouble([NotNullWhen(true)] out double? value)
    {
        value = this.Value as double?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<double> @double, System::Action<string> @string)
    {
        switch (this.Value)
        {
            case double value:
                @double(value);
                break;
            case string value:
                @string(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageLocationLatitude"
                );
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<double, T> @double, System::Func<string, T> @string)
    {
        return this.Value switch
        {
            double value => @double(value),
            string value => @string(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageLocationLatitude"
            ),
        };
    }

    public static implicit operator TemplatesListTemplateDefinitionStlMessageLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator TemplatesListTemplateDefinitionStlMessageLocationLatitude(
        string value
    ) => new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageLocationLatitude"
            );
        }
    }

    public virtual bool Equals(TemplatesListTemplateDefinitionStlMessageLocationLatitude? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            double _ => 0,
            string _ => 1,
            _ => -1,
        };
    }
}

sealed class TemplatesListTemplateDefinitionStlMessageLocationLatitudeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageLocationLatitude>
{
    public override TemplatesListTemplateDefinitionStlMessageLocationLatitude? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            return new(JsonSerializer.Deserialize<double>(element, options), element);
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageLocationLatitude value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's longitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageLocationLongitudeConverter))]
public record class TemplatesListTemplateDefinitionStlMessageLocationLongitude : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageLocationLongitude(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="double"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDouble(out var value)) {
    ///     // `value` is of type `double`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDouble([NotNullWhen(true)] out double? value)
    {
        value = this.Value as double?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<double> @double, System::Action<string> @string)
    {
        switch (this.Value)
        {
            case double value:
                @double(value);
                break;
            case string value:
                @string(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageLocationLongitude"
                );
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
    ///     (double value) =&gt; {...},
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<double, T> @double, System::Func<string, T> @string)
    {
        return this.Value switch
        {
            double value => @double(value),
            string value => @string(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageLocationLongitude"
            ),
        };
    }

    public static implicit operator TemplatesListTemplateDefinitionStlMessageLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator TemplatesListTemplateDefinitionStlMessageLocationLongitude(
        string value
    ) => new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageLocationLongitude"
            );
        }
    }

    public virtual bool Equals(TemplatesListTemplateDefinitionStlMessageLocationLongitude? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            double _ => 0,
            string _ => 1,
            _ => -1,
        };
    }
}

sealed class TemplatesListTemplateDefinitionStlMessageLocationLongitudeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageLocationLongitude>
{
    public override TemplatesListTemplateDefinitionStlMessageLocationLongitude? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            return new(JsonSerializer.Deserialize<double>(element, options), element);
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageLocationLongitude value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageMedia,
        TemplatesListTemplateDefinitionStlMessageMediaFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, TemplatesListTemplateDefinitionStlMessageMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageMediaType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Aliases: Media URL. Group: Media attachments. Usage: Read it to fetch or
    /// upload the file for the channel. Point to the file; never remove it. May
    /// be a variable alone ({{name}}) or contain variables, filled per send, so
    /// an approved template can send a different file each time.
    /// </summary>
    public required TemplatesListTemplateDefinitionStlMessageMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplatesListTemplateDefinitionStlMessageMediaUrl>(
                "url"
            );
        }
        init { this._rawData.Set("url", value); }
    }

    /// <summary>
    /// Aliases: Thumbnail. Group: Media attachments. Usage: Map it to the RCS thumbnail
    /// or the Viber video thumbnail. Show a preview while the file loads; drop it
    /// where a channel makes its own.
    /// </summary>
    public string? Thumbnail
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("thumbnail");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("thumbnail", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Type.Validate();
        this.Url.Validate();
        _ = this.Thumbnail;
    }

    public TemplatesListTemplateDefinitionStlMessageMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageMedia(
        TemplatesListTemplateDefinitionStlMessageMedia templatesListTemplateDefinitionStlMessageMedia
    )
        : base(templatesListTemplateDefinitionStlMessageMedia) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageMedia(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageMedia(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageMediaFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageMediaFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageMedia>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageMediaTypeConverter))]
public enum TemplatesListTemplateDefinitionStlMessageMediaType
{
    Image,
    Video,
    Audio,
    Document,
    Animation,
    Sticker,
    Voice,
    VideoNote,
    LivePhoto,
}

sealed class TemplatesListTemplateDefinitionStlMessageMediaTypeConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageMediaType>
{
    public override TemplatesListTemplateDefinitionStlMessageMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => TemplatesListTemplateDefinitionStlMessageMediaType.Image,
            "video" => TemplatesListTemplateDefinitionStlMessageMediaType.Video,
            "audio" => TemplatesListTemplateDefinitionStlMessageMediaType.Audio,
            "document" => TemplatesListTemplateDefinitionStlMessageMediaType.Document,
            "animation" => TemplatesListTemplateDefinitionStlMessageMediaType.Animation,
            "sticker" => TemplatesListTemplateDefinitionStlMessageMediaType.Sticker,
            "voice" => TemplatesListTemplateDefinitionStlMessageMediaType.Voice,
            "videoNote" => TemplatesListTemplateDefinitionStlMessageMediaType.VideoNote,
            "livePhoto" => TemplatesListTemplateDefinitionStlMessageMediaType.LivePhoto,
            _ => (TemplatesListTemplateDefinitionStlMessageMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageMediaType.Image => "image",
                TemplatesListTemplateDefinitionStlMessageMediaType.Video => "video",
                TemplatesListTemplateDefinitionStlMessageMediaType.Audio => "audio",
                TemplatesListTemplateDefinitionStlMessageMediaType.Document => "document",
                TemplatesListTemplateDefinitionStlMessageMediaType.Animation => "animation",
                TemplatesListTemplateDefinitionStlMessageMediaType.Sticker => "sticker",
                TemplatesListTemplateDefinitionStlMessageMediaType.Voice => "voice",
                TemplatesListTemplateDefinitionStlMessageMediaType.VideoNote => "videoNote",
                TemplatesListTemplateDefinitionStlMessageMediaType.LivePhoto => "livePhoto",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Aliases: Media URL. Group: Media attachments. Usage: Read it to fetch or upload
/// the file for the channel. Point to the file; never remove it. May be a variable
/// alone ({{name}}) or contain variables, filled per send, so an approved template
/// can send a different file each time.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageMediaUrlConverter))]
public record class TemplatesListTemplateDefinitionStlMessageMediaUrl : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageMediaUrl(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageMediaUrl(JsonElement element)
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
    /// if (instance.TryPickJsonElement(out var value)) {
    ///     // `value` is of type `JsonElement`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickJsonElement([NotNullWhen(true)] out JsonElement? value)
    {
        value = this.Value as JsonElement?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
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
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<JsonElement> jsonElement, System::Action<string> @string)
    {
        switch (this.Value)
        {
            case JsonElement value:
                jsonElement(value);
                break;
            case string value:
                @string(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageMediaUrl"
                );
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
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<JsonElement, T> jsonElement, System::Func<string, T> @string)
    {
        return this.Value switch
        {
            JsonElement value => jsonElement(value),
            string value => @string(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageMediaUrl"
            ),
        };
    }

    public static implicit operator TemplatesListTemplateDefinitionStlMessageMediaUrl(
        JsonElement value
    ) => new(value);

    public static implicit operator TemplatesListTemplateDefinitionStlMessageMediaUrl(
        string value
    ) => new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageMediaUrl"
            );
        }
    }

    public virtual bool Equals(TemplatesListTemplateDefinitionStlMessageMediaUrl? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            JsonElement _ => 0,
            string _ => 1,
            _ => -1,
        };
    }
}

sealed class TemplatesListTemplateDefinitionStlMessageMediaUrlConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageMediaUrl>
{
    public override TemplatesListTemplateDefinitionStlMessageMediaUrl? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageMediaUrl value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Aliases: Limited-time offer. Group: Commerce and offers. Usage: Map it to the
/// WhatsApp limited-time offer's expiry date and countdown timer; elsewhere write
/// the expiry as a date in the body. Show how long an offer lasts; elsewhere a good
/// candidate to simplify into a date in the body.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageOffer,
        TemplatesListTemplateDefinitionStlMessageOfferFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageOffer : JsonModel
{
    /// <summary>
    /// Aliases: Countdown timer. Group: Commerce and offers. Usage: Map it to the
    /// offer's countdown timer (WhatsApp's has_expiration). Show the time left; false
    /// shows no expiry, and an offer without a countdown may leave out expiry.
    /// </summary>
    public bool? Countdown
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("countdown");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("countdown", value);
        }
    }

    /// <summary>
    /// Aliases: Expiry date. Group: Commerce and offers. Usage: Map it to the offer's
    /// expiry date. Say when the offer ends. May be a variable ({{name}}) filled
    /// with an ISO 8601 date-time per send. Required unless countdown is false.
    /// </summary>
    public TemplatesListTemplateDefinitionStlMessageOfferExpiry? Expiry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplatesListTemplateDefinitionStlMessageOfferExpiry>(
                "expiry"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("expiry", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Countdown;
        this.Expiry?.Validate();
    }

    public TemplatesListTemplateDefinitionStlMessageOffer() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageOffer(
        TemplatesListTemplateDefinitionStlMessageOffer templatesListTemplateDefinitionStlMessageOffer
    )
        : base(templatesListTemplateDefinitionStlMessageOffer) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageOffer(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageOffer(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageOfferFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageOffer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageOfferFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageOffer>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageOffer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageOffer.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Expiry date. Group: Commerce and offers. Usage: Map it to the offer's
/// expiry date. Say when the offer ends. May be a variable ({{name}}) filled with
/// an ISO 8601 date-time per send. Required unless countdown is false.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageOfferExpiryConverter))]
public record class TemplatesListTemplateDefinitionStlMessageOfferExpiry : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public TemplatesListTemplateDefinitionStlMessageOfferExpiry(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplatesListTemplateDefinitionStlMessageOfferExpiry(JsonElement element)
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
    /// if (instance.TryPickJsonElement(out var value)) {
    ///     // `value` is of type `JsonElement`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickJsonElement([NotNullWhen(true)] out JsonElement? value)
    {
        value = this.Value as JsonElement?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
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
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<JsonElement> jsonElement, System::Action<string> @string)
    {
        switch (this.Value)
        {
            case JsonElement value:
                jsonElement(value);
                break;
            case string value:
                @string(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageOfferExpiry"
                );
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
    ///     (string value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<JsonElement, T> jsonElement, System::Func<string, T> @string)
    {
        return this.Value switch
        {
            JsonElement value => jsonElement(value),
            string value => @string(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageOfferExpiry"
            ),
        };
    }

    public static implicit operator TemplatesListTemplateDefinitionStlMessageOfferExpiry(
        JsonElement value
    ) => new(value);

    public static implicit operator TemplatesListTemplateDefinitionStlMessageOfferExpiry(
        string value
    ) => new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of TemplatesListTemplateDefinitionStlMessageOfferExpiry"
            );
        }
    }

    public virtual bool Equals(TemplatesListTemplateDefinitionStlMessageOfferExpiry? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            JsonElement _ => 0,
            string _ => 1,
            _ => -1,
        };
    }
}

sealed class TemplatesListTemplateDefinitionStlMessageOfferExpiryConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageOfferExpiry>
{
    public override TemplatesListTemplateDefinitionStlMessageOfferExpiry? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (System::Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageOfferExpiry value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Aliases: Message template, Templates. Group: Approved templates and free-form
/// messages. Usage: Map it to the channel's template object where one exists (WhatsApp;
/// Viber in Russia, Ukraine and Belarus) to submit for approval; free-form channels
/// read only its variables. Leave it out for a free-form message.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageTemplate,
        TemplatesListTemplateDefinitionStlMessageTemplateFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageTemplate : JsonModel
{
    /// <summary>
    /// Aliases: Template category. Group: Approved templates and free-form messages.
    /// Usage: Map it to the template category for review, and check category-only
    /// features against it (a carousel is marketing only; a location header is utility
    /// and marketing only). Drop it on free-form channels.
    /// </summary>
    public ApiEnum<string, TemplatesListTemplateDefinitionStlMessageTemplateCategory>? Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplatesListTemplateDefinitionStlMessageTemplateCategory>
            >("category");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("category", value);
        }
    }

    /// <summary>
    /// Aliases: Template name. Group: Approved templates and free-form messages.
    /// Usage: Map it to the template name when submitting for approval. Not used
    /// on free-form channels; drop it there.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("name", value);
        }
    }

    /// <summary>
    /// Aliases: Variables. Group: Approved templates and free-form messages. Usage:
    /// Read it to find each {{name}} in the text and its example value; send the
    /// examples for template review and fill the real values at send time. Keep it
    /// on every channel that sends personalized text.
    /// </summary>
    public IReadOnlyDictionary<
        string,
        TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
    >? Variables
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                FrozenDictionary<
                    string,
                    TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
                >
            >("variables");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<FrozenDictionary<
                string,
                TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
            >?>("variables", value == null ? null : FrozenDictionary.ToFrozenDictionary(value));
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Category?.Validate();
        _ = this.Name;
        if (this.Variables != null)
        {
            foreach (var item in this.Variables.Values)
            {
                item.Validate();
            }
        }
    }

    public TemplatesListTemplateDefinitionStlMessageTemplate() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageTemplate(
        TemplatesListTemplateDefinitionStlMessageTemplate templatesListTemplateDefinitionStlMessageTemplate
    )
        : base(templatesListTemplateDefinitionStlMessageTemplate) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageTemplate(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageTemplate(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageTemplateFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplatesListTemplateDefinitionStlMessageTemplateFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageTemplate>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageTemplate.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Template category. Group: Approved templates and free-form messages.
/// Usage: Map it to the template category for review, and check category-only features
/// against it (a carousel is marketing only; a location header is utility and marketing
/// only). Drop it on free-form channels.
/// </summary>
[JsonConverter(typeof(TemplatesListTemplateDefinitionStlMessageTemplateCategoryConverter))]
public enum TemplatesListTemplateDefinitionStlMessageTemplateCategory
{
    Marketing,
    Utility,
    Authentication,
}

sealed class TemplatesListTemplateDefinitionStlMessageTemplateCategoryConverter
    : JsonConverter<TemplatesListTemplateDefinitionStlMessageTemplateCategory>
{
    public override TemplatesListTemplateDefinitionStlMessageTemplateCategory Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "marketing" => TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing,
            "utility" => TemplatesListTemplateDefinitionStlMessageTemplateCategory.Utility,
            "authentication" =>
                TemplatesListTemplateDefinitionStlMessageTemplateCategory.Authentication,
            _ => (TemplatesListTemplateDefinitionStlMessageTemplateCategory)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplatesListTemplateDefinitionStlMessageTemplateCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplatesListTemplateDefinitionStlMessageTemplateCategory.Marketing => "marketing",
                TemplatesListTemplateDefinitionStlMessageTemplateCategory.Utility => "utility",
                TemplatesListTemplateDefinitionStlMessageTemplateCategory.Authentication =>
                    "authentication",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem,
        TemplatesListTemplateDefinitionStlMessageTemplateVariablesItemFromRaw
    >)
)]
public sealed record class TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem
    : JsonModel
{
    /// <summary>
    /// Aliases: Sample value. Group: Approved templates and free-form messages. Usage:
    /// Send it as the variable's sample for template review, and show it in previews.
    /// Not needed on free-form channels.
    /// </summary>
    public required string Example
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("example");
        }
        init { this._rawData.Set("example", value); }
    }

    /// <summary>
    /// Aliases: Fallback value, Saved value. Group: Approved templates and free-form
    /// messages. Usage: Fill the variable with it when a send gives no value, so
    /// the variable is optional; a send that gives one overrides it. Leave it out
    /// to make every send give a value.
    /// </summary>
    public string? Default
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("default");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("default", value);
        }
    }

    /// <summary>
    /// Aliases: Format, Validation, Regex. Group: Approved templates and free-form
    /// messages. Usage: Refuse a send whose value for the variable does not match
    /// this regular expression, which is not anchored: write ^ and $ to match the
    /// whole value. The example and the default must match it. Only for a variable
    /// standing for text; a file's address, a coordinate or a date-time has its own format.
    /// </summary>
    public string? Pattern
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("pattern");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("pattern", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Example;
        _ = this.Default;
        _ = this.Pattern;
    }

    public TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem(
        TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem templatesListTemplateDefinitionStlMessageTemplateVariablesItem
    )
        : base(templatesListTemplateDefinitionStlMessageTemplateVariablesItem) { }
#pragma warning restore CS8618

    public TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplatesListTemplateDefinitionStlMessageTemplateVariablesItemFromRaw.FromRawUnchecked"/>
    public static TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem(string example)
        : this()
    {
        this.Example = example;
    }
}

class TemplatesListTemplateDefinitionStlMessageTemplateVariablesItemFromRaw
    : IFromRawJson<TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem>
{
    /// <inheritdoc/>
    public TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplatesListTemplateDefinitionStlMessageTemplateVariablesItem.FromRawUnchecked(rawData);
}
