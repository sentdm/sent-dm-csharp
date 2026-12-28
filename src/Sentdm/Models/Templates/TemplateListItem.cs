using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;
using System = System;

namespace Sentdm.Models.Templates;

/// <summary>
/// A template as GET /v3/templates lists it: where it stands on each channel, without
/// its versions.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateListItem, TemplateListItemFromRaw>))]
public sealed record class TemplateListItem : JsonModel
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
    public IReadOnlyList<TemplateChannelStatus>? ChannelStatuses
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<TemplateChannelStatus>>(
                "channel_statuses"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateChannelStatus>?>(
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
    public TemplateListItemDefinition? Definition
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateListItemDefinition>("definition");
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

    public TemplateListItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateListItem(TemplateListItem templateListItem)
        : base(templateListItem) { }
#pragma warning restore CS8618

    public TemplateListItem(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateListItem(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateListItemFromRaw.FromRawUnchecked"/>
    public static TemplateListItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateListItem(string customerID)
        : this()
    {
        this.CustomerID = customerID;
    }
}

class TemplateListItemFromRaw : IFromRawJson<TemplateListItem>
{
    /// <inheritdoc/>
    public TemplateListItem FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TemplateListItem.FromRawUnchecked(rawData);
}

/// <summary>
/// What the template sends, in the shape a create or an update takes, so a caller
/// can read what the template says before it sends it. For a template written as
/// content (STL), the document of the newest version some channel sends, null while
/// none does. versions on GET /v3/templates/{id} has each version's, and says which
/// one a channel sends.
/// </summary>
[JsonConverter(typeof(TemplateListItemDefinitionConverter))]
public record class TemplateListItemDefinition : ModelBase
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

    public TemplateListItemDefinition(TemplateTemplateDefinition value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateListItemDefinition(StlDocument value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateListItemDefinition(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TemplateTemplateDefinition"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTemplate(out var value)) {
    ///     // `value` is of type `TemplateTemplateDefinition`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTemplate([NotNullWhen(true)] out TemplateTemplateDefinition? value)
    {
        value = this.Value as TemplateTemplateDefinition;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="StlDocument"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStlDocument(out var value)) {
    ///     // `value` is of type `StlDocument`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStlDocument([NotNullWhen(true)] out StlDocument? value)
    {
        value = this.Value as StlDocument;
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
    ///     (TemplateTemplateDefinition value) =&gt; {...},
    ///     (StlDocument value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<TemplateTemplateDefinition> template,
        System::Action<StlDocument> stlDocument
    )
    {
        switch (this.Value)
        {
            case TemplateTemplateDefinition value:
                template(value);
                break;
            case StlDocument value:
                stlDocument(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplateListItemDefinition"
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
    ///     (TemplateTemplateDefinition value) =&gt; {...},
    ///     (StlDocument value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<TemplateTemplateDefinition, T> template,
        System::Func<StlDocument, T> stlDocument
    )
    {
        return this.Value switch
        {
            TemplateTemplateDefinition value => template(value),
            StlDocument value => stlDocument(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplateListItemDefinition"
            ),
        };
    }

    public static implicit operator TemplateListItemDefinition(TemplateTemplateDefinition value) =>
        new(value);

    public static implicit operator TemplateListItemDefinition(StlDocument value) => new(value);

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
                "Data did not match any variant of TemplateListItemDefinition"
            );
        }
        this.Switch((template) => template.Validate(), (stlDocument) => stlDocument.Validate());
    }

    public virtual bool Equals(TemplateListItemDefinition? other) =>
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
            TemplateTemplateDefinition _ => 0,
            StlDocument _ => 1,
            _ => -1,
        };
    }
}

sealed class TemplateListItemDefinitionConverter : JsonConverter<TemplateListItemDefinition?>
{
    public override TemplateListItemDefinition? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<StlDocument>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<TemplateTemplateDefinition>(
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

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateListItemDefinition? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}
