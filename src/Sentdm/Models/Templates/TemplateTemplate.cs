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
/// Template response for v3 API
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateTemplate, TemplateTemplateFromRaw>))]
public sealed record class TemplateTemplate : JsonModel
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
    public TemplateTemplateDefinition? Definition
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinition>("definition");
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

    /// <summary>
    /// The template's versions, newest first, with the content of each and its review
    /// on each channel: the latest version, each older one a channel still needs
    /// (it sends it, or its newest review is there) with only those channels, and
    /// the draft when it was not submitted or was edited since. GET /v3/templates/{id}?version=
    /// lists that version alone. A legacy template keeps no earlier versions, so
    /// it lists one, number 1: the template as it is now.
    /// </summary>
    public IReadOnlyList<Version>? Versions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Version>>("versions");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<Version>?>(
                "versions",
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
        foreach (var item in this.Versions ?? [])
        {
            item.Validate();
        }
    }

    public TemplateTemplate() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplate(TemplateTemplate templateTemplate)
        : base(templateTemplate) { }
#pragma warning restore CS8618

    public TemplateTemplate(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplate(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateFromRaw.FromRawUnchecked"/>
    public static TemplateTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateTemplate(string customerID)
        : this()
    {
        this.CustomerID = customerID;
    }
}

class TemplateTemplateFromRaw : IFromRawJson<TemplateTemplate>
{
    /// <inheritdoc/>
    public TemplateTemplate FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TemplateTemplate.FromRawUnchecked(rawData);
}

/// <summary>
/// What the template sends, in the shape a create or an update takes, so a caller
/// can read what the template says before it sends it. For a template written as
/// content (STL), the document of the newest version some channel sends, null while
/// none does. versions on GET /v3/templates/{id} has each version's, and says which
/// one a channel sends.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionConverter))]
public record class TemplateTemplateDefinition : ModelBase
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

    public TemplateTemplateDefinition(TemplateDefinition value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinition(
        TemplateTemplateDefinitionStlMessage value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinition(JsonElement element)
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
    /// type <see cref="TemplateTemplateDefinitionStlMessage"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStlMessage(out var value)) {
    ///     // `value` is of type `TemplateTemplateDefinitionStlMessage`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStlMessage(
        [NotNullWhen(true)] out TemplateTemplateDefinitionStlMessage? value
    )
    {
        value = this.Value as TemplateTemplateDefinitionStlMessage;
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
    ///     (TemplateTemplateDefinitionStlMessage value) =&gt; {...},
    ///     (JsonElement value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<TemplateDefinition> template,
        System::Action<TemplateTemplateDefinitionStlMessage> stlMessage,
        System::Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case TemplateDefinition value:
                template(value);
                break;
            case TemplateTemplateDefinitionStlMessage value:
                stlMessage(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplateTemplateDefinition"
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
    ///     (TemplateTemplateDefinitionStlMessage value) =&gt; {...},
    ///     (JsonElement value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<TemplateDefinition, T> template,
        System::Func<TemplateTemplateDefinitionStlMessage, T> stlMessage,
        System::Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            TemplateDefinition value => template(value),
            TemplateTemplateDefinitionStlMessage value => stlMessage(value),
            JsonElement value => jsonElement(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplateTemplateDefinition"
            ),
        };
    }

    public static implicit operator TemplateTemplateDefinition(TemplateDefinition value) =>
        new(value);

    public static implicit operator TemplateTemplateDefinition(
        TemplateTemplateDefinitionStlMessage value
    ) => new(value);

    public static implicit operator TemplateTemplateDefinition(JsonElement value) => new(value);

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
                "Data did not match any variant of TemplateTemplateDefinition"
            );
        }
        this.Switch(
            (template) => template.Validate(),
            (stlMessage) => stlMessage.Validate(),
            (_) => { }
        );
    }

    public virtual bool Equals(TemplateTemplateDefinition? other) =>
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
            TemplateTemplateDefinitionStlMessage _ => 1,
            JsonElement _ => 2,
            _ => -1,
        };
    }
}

sealed class TemplateTemplateDefinitionConverter : JsonConverter<TemplateTemplateDefinition?>
{
    public override TemplateTemplateDefinition? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<TemplateTemplateDefinitionStlMessage>(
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
        TemplateTemplateDefinition? value,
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
        TemplateTemplateDefinitionStlMessage,
        TemplateTemplateDefinitionStlMessageFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessage : JsonModel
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
    public required ApiEnum<string, TemplateTemplateDefinitionStlMessageStlVersion> StlVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageStlVersion>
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
    public TemplateTemplateDefinitionStlMessageAuth? Auth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageAuth>("auth");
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
    public IReadOnlyList<TemplateTemplateDefinitionStlMessageButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplateTemplateDefinitionStlMessageButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateTemplateDefinitionStlMessageButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public TemplateTemplateDefinitionStlMessageCard? Card
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageCard>("card");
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
    public TemplateTemplateDefinitionStlMessageCarousel? Carousel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageCarousel>(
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

    public TemplateTemplateDefinitionStlMessageContact? Contact
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageContact>(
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
    public ApiEnum<string, TemplateTemplateDefinitionStlMessageFormat>? Format
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageFormat>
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
    public TemplateTemplateDefinitionStlMessageLink? Link
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageLink>("link");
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
    public TemplateTemplateDefinitionStlMessageList? List
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageList>("list");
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

    public TemplateTemplateDefinitionStlMessageLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageLocation>(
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
    public IReadOnlyList<TemplateTemplateDefinitionStlMessageMedia>? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplateTemplateDefinitionStlMessageMedia>
            >("media");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateTemplateDefinitionStlMessageMedia>?>(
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
    public TemplateTemplateDefinitionStlMessageOffer? Offer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageOffer>(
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
    public TemplateTemplateDefinitionStlMessageTemplate? Template
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageTemplate>(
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

    public TemplateTemplateDefinitionStlMessage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessage(
        TemplateTemplateDefinitionStlMessage templateTemplateDefinitionStlMessage
    )
        : base(templateTemplateDefinitionStlMessage) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessage>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessage.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: none (document). Usage: Read it first to choose the parsing
/// rules for the rest of the message. Never remove it.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageStlVersionConverter))]
public enum TemplateTemplateDefinitionStlMessageStlVersion
{
    V1_0,
}

sealed class TemplateTemplateDefinitionStlMessageStlVersionConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageStlVersion>
{
    public override TemplateTemplateDefinitionStlMessageStlVersion Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "1.0" => TemplateTemplateDefinitionStlMessageStlVersion.V1_0,
            _ => (TemplateTemplateDefinitionStlMessageStlVersion)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageStlVersion value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageStlVersion.V1_0 => "1.0",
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
        TemplateTemplateDefinitionStlMessageAuth,
        TemplateTemplateDefinitionStlMessageAuthFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageAuth : JsonModel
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
    public required ApiEnum<string, TemplateTemplateDefinitionStlMessageAuthMethod> Method
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageAuthMethod>
            >("method");
        }
        init { this._rawData.Set("method", value); }
    }

    /// <summary>
    /// Aliases: Supported apps, Autofill apps. Group: Payments and authentication.
    /// Usage: Map it to WhatsApp's supported apps for a one-tap button. Needed for
    /// one-tap; other channels ignore it today.
    /// </summary>
    public IReadOnlyList<TemplateTemplateDefinitionStlMessageAuthApp>? Apps
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplateTemplateDefinitionStlMessageAuthApp>
            >("apps");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateTemplateDefinitionStlMessageAuthApp>?>(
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
    public ApiEnum<string, TemplateTemplateDefinitionStlMessageAuthDelivery>? Delivery
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageAuthDelivery>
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

    public TemplateTemplateDefinitionStlMessageAuth() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageAuth(
        TemplateTemplateDefinitionStlMessageAuth templateTemplateDefinitionStlMessageAuth
    )
        : base(templateTemplateDefinitionStlMessageAuth) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageAuth(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageAuth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageAuthFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageAuthFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageAuth>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageAuth.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: OTP (otp). Group: Payments and authentication. Usage: Read it to choose
/// the kind of authentication; STL 1.0 has one-time codes only. Never remove it.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageAuthMethodConverter))]
public enum TemplateTemplateDefinitionStlMessageAuthMethod
{
    Otp,
}

sealed class TemplateTemplateDefinitionStlMessageAuthMethodConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageAuthMethod>
{
    public override TemplateTemplateDefinitionStlMessageAuthMethod Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "otp" => TemplateTemplateDefinitionStlMessageAuthMethod.Otp,
            _ => (TemplateTemplateDefinitionStlMessageAuthMethod)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageAuthMethod value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageAuthMethod.Otp => "otp",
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
        TemplateTemplateDefinitionStlMessageAuthApp,
        TemplateTemplateDefinitionStlMessageAuthAppFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageAuthApp : JsonModel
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

    public TemplateTemplateDefinitionStlMessageAuthApp() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageAuthApp(
        TemplateTemplateDefinitionStlMessageAuthApp templateTemplateDefinitionStlMessageAuthApp
    )
        : base(templateTemplateDefinitionStlMessageAuthApp) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageAuthApp(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageAuthApp(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageAuthAppFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageAuthApp FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageAuthAppFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageAuthApp>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageAuthApp FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageAuthApp.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: OTP button; Copy code (copyCode); One-tap (oneTap). Group: Payments
/// and authentication. Usage: Map it to the WhatsApp authentication button type.
/// Let the recipient copy or autofill the code in one tap; drop it on channels without
/// code buttons.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageAuthDeliveryConverter))]
public enum TemplateTemplateDefinitionStlMessageAuthDelivery
{
    CopyCode,
    OneTap,
}

sealed class TemplateTemplateDefinitionStlMessageAuthDeliveryConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageAuthDelivery>
{
    public override TemplateTemplateDefinitionStlMessageAuthDelivery Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "copyCode" => TemplateTemplateDefinitionStlMessageAuthDelivery.CopyCode,
            "oneTap" => TemplateTemplateDefinitionStlMessageAuthDelivery.OneTap,
            _ => (TemplateTemplateDefinitionStlMessageAuthDelivery)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageAuthDelivery value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageAuthDelivery.CopyCode => "copyCode",
                TemplateTemplateDefinitionStlMessageAuthDelivery.OneTap => "oneTap",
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
        TemplateTemplateDefinitionStlMessageButton,
        TemplateTemplateDefinitionStlMessageButtonFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageButton : JsonModel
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
    public required ApiEnum<string, TemplateTemplateDefinitionStlMessageButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageButtonType>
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
    public TemplateTemplateDefinitionStlMessageButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageButtonEvent>(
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

    public TemplateTemplateDefinitionStlMessageButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageButtonLocation>(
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
    public ApiEnum<string, TemplateTemplateDefinitionStlMessageButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageButtonOpen>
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
    public ApiEnum<string, TemplateTemplateDefinitionStlMessageButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageButtonSize>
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

    public TemplateTemplateDefinitionStlMessageButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageButton(
        TemplateTemplateDefinitionStlMessageButton templateTemplateDefinitionStlMessageButton
    )
        : base(templateTemplateDefinitionStlMessageButton) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageButton(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageButtonFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageButtonFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageButton>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageButtonTypeConverter))]
public enum TemplateTemplateDefinitionStlMessageButtonType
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

sealed class TemplateTemplateDefinitionStlMessageButtonTypeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageButtonType>
{
    public override TemplateTemplateDefinitionStlMessageButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => TemplateTemplateDefinitionStlMessageButtonType.Reply,
            "url" => TemplateTemplateDefinitionStlMessageButtonType.Url,
            "call" => TemplateTemplateDefinitionStlMessageButtonType.Call,
            "copyCode" => TemplateTemplateDefinitionStlMessageButtonType.CopyCode,
            "shareLocation" => TemplateTemplateDefinitionStlMessageButtonType.ShareLocation,
            "viewLocation" => TemplateTemplateDefinitionStlMessageButtonType.ViewLocation,
            "calendar" => TemplateTemplateDefinitionStlMessageButtonType.Calendar,
            "flow" => TemplateTemplateDefinitionStlMessageButtonType.Flow,
            _ => (TemplateTemplateDefinitionStlMessageButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageButtonType.Reply => "reply",
                TemplateTemplateDefinitionStlMessageButtonType.Url => "url",
                TemplateTemplateDefinitionStlMessageButtonType.Call => "call",
                TemplateTemplateDefinitionStlMessageButtonType.CopyCode => "copyCode",
                TemplateTemplateDefinitionStlMessageButtonType.ShareLocation => "shareLocation",
                TemplateTemplateDefinitionStlMessageButtonType.ViewLocation => "viewLocation",
                TemplateTemplateDefinitionStlMessageButtonType.Calendar => "calendar",
                TemplateTemplateDefinitionStlMessageButtonType.Flow => "flow",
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
        TemplateTemplateDefinitionStlMessageButtonEvent,
        TemplateTemplateDefinitionStlMessageButtonEventFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageButtonEvent : JsonModel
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

    public TemplateTemplateDefinitionStlMessageButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageButtonEvent(
        TemplateTemplateDefinitionStlMessageButtonEvent templateTemplateDefinitionStlMessageButtonEvent
    )
        : base(templateTemplateDefinitionStlMessageButtonEvent) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageButtonEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageButtonEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageButtonEventFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageButtonEventFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageButtonEvent>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateTemplateDefinitionStlMessageButtonLocation,
        TemplateTemplateDefinitionStlMessageButtonLocationFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplateTemplateDefinitionStlMessageButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateTemplateDefinitionStlMessageButtonLocationLatitude>(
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
    public required TemplateTemplateDefinitionStlMessageButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateTemplateDefinitionStlMessageButtonLocationLongitude>(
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

    public TemplateTemplateDefinitionStlMessageButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageButtonLocation(
        TemplateTemplateDefinitionStlMessageButtonLocation templateTemplateDefinitionStlMessageButtonLocation
    )
        : base(templateTemplateDefinitionStlMessageButtonLocation) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageButtonLocation(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageButtonLocationFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageButtonLocationFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageButtonLocation>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageButtonLocationLatitudeConverter))]
public record class TemplateTemplateDefinitionStlMessageButtonLocationLatitude : ModelBase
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

    public TemplateTemplateDefinitionStlMessageButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageButtonLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of TemplateTemplateDefinitionStlMessageButtonLocationLatitude"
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator TemplateTemplateDefinitionStlMessageButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator TemplateTemplateDefinitionStlMessageButtonLocationLatitude(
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(TemplateTemplateDefinitionStlMessageButtonLocationLatitude? other) =>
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

sealed class TemplateTemplateDefinitionStlMessageButtonLocationLatitudeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageButtonLocationLatitude>
{
    public override TemplateTemplateDefinitionStlMessageButtonLocationLatitude? Read(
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
        TemplateTemplateDefinitionStlMessageButtonLocationLatitude value,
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageButtonLocationLongitudeConverter))]
public record class TemplateTemplateDefinitionStlMessageButtonLocationLongitude : ModelBase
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

    public TemplateTemplateDefinitionStlMessageButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageButtonLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of TemplateTemplateDefinitionStlMessageButtonLocationLongitude"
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator TemplateTemplateDefinitionStlMessageButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator TemplateTemplateDefinitionStlMessageButtonLocationLongitude(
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(
        TemplateTemplateDefinitionStlMessageButtonLocationLongitude? other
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

sealed class TemplateTemplateDefinitionStlMessageButtonLocationLongitudeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageButtonLocationLongitude>
{
    public override TemplateTemplateDefinitionStlMessageButtonLocationLongitude? Read(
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
        TemplateTemplateDefinitionStlMessageButtonLocationLongitude value,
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageButtonOpenConverter))]
public enum TemplateTemplateDefinitionStlMessageButtonOpen
{
    Browser,
    Webview,
}

sealed class TemplateTemplateDefinitionStlMessageButtonOpenConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageButtonOpen>
{
    public override TemplateTemplateDefinitionStlMessageButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => TemplateTemplateDefinitionStlMessageButtonOpen.Browser,
            "webview" => TemplateTemplateDefinitionStlMessageButtonOpen.Webview,
            _ => (TemplateTemplateDefinitionStlMessageButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageButtonOpen.Browser => "browser",
                TemplateTemplateDefinitionStlMessageButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageButtonSizeConverter))]
public enum TemplateTemplateDefinitionStlMessageButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class TemplateTemplateDefinitionStlMessageButtonSizeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageButtonSize>
{
    public override TemplateTemplateDefinitionStlMessageButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => TemplateTemplateDefinitionStlMessageButtonSize.Full,
            "half" => TemplateTemplateDefinitionStlMessageButtonSize.Half,
            "tall" => TemplateTemplateDefinitionStlMessageButtonSize.Tall,
            _ => (TemplateTemplateDefinitionStlMessageButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageButtonSize.Full => "full",
                TemplateTemplateDefinitionStlMessageButtonSize.Half => "half",
                TemplateTemplateDefinitionStlMessageButtonSize.Tall => "tall",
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
        TemplateTemplateDefinitionStlMessageCard,
        TemplateTemplateDefinitionStlMessageCardFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageCard : JsonModel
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
    public IReadOnlyList<TemplateTemplateDefinitionStlMessageCardButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplateTemplateDefinitionStlMessageCardButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateTemplateDefinitionStlMessageCardButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: Card layout. Group: Rich card. Usage: Map it to the RCS standalone
    /// card's orientation and media height. Arrange the card; drop it on every other channel.
    /// </summary>
    public TemplateTemplateDefinitionStlMessageCardLayout? Layout
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageCardLayout>(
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

    public TemplateTemplateDefinitionStlMessageCardMedia? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageCardMedia>(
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

    public TemplateTemplateDefinitionStlMessageCard() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageCard(
        TemplateTemplateDefinitionStlMessageCard templateTemplateDefinitionStlMessageCard
    )
        : base(templateTemplateDefinitionStlMessageCard) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageCard(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageCard(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageCardFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageCardFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageCard>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageCard.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateTemplateDefinitionStlMessageCardButton,
        TemplateTemplateDefinitionStlMessageCardButtonFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageCardButton : JsonModel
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
    public required ApiEnum<string, TemplateTemplateDefinitionStlMessageCardButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageCardButtonType>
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
    public TemplateTemplateDefinitionStlMessageCardButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageCardButtonEvent>(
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

    public TemplateTemplateDefinitionStlMessageCardButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageCardButtonLocation>(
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
    public ApiEnum<string, TemplateTemplateDefinitionStlMessageCardButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageCardButtonOpen>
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
    public ApiEnum<string, TemplateTemplateDefinitionStlMessageCardButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageCardButtonSize>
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

    public TemplateTemplateDefinitionStlMessageCardButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageCardButton(
        TemplateTemplateDefinitionStlMessageCardButton templateTemplateDefinitionStlMessageCardButton
    )
        : base(templateTemplateDefinitionStlMessageCardButton) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageCardButton(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageCardButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageCardButtonFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageCardButtonFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageCardButton>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageCardButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCardButtonTypeConverter))]
public enum TemplateTemplateDefinitionStlMessageCardButtonType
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

sealed class TemplateTemplateDefinitionStlMessageCardButtonTypeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCardButtonType>
{
    public override TemplateTemplateDefinitionStlMessageCardButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => TemplateTemplateDefinitionStlMessageCardButtonType.Reply,
            "url" => TemplateTemplateDefinitionStlMessageCardButtonType.Url,
            "call" => TemplateTemplateDefinitionStlMessageCardButtonType.Call,
            "copyCode" => TemplateTemplateDefinitionStlMessageCardButtonType.CopyCode,
            "shareLocation" => TemplateTemplateDefinitionStlMessageCardButtonType.ShareLocation,
            "viewLocation" => TemplateTemplateDefinitionStlMessageCardButtonType.ViewLocation,
            "calendar" => TemplateTemplateDefinitionStlMessageCardButtonType.Calendar,
            "flow" => TemplateTemplateDefinitionStlMessageCardButtonType.Flow,
            _ => (TemplateTemplateDefinitionStlMessageCardButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageCardButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageCardButtonType.Reply => "reply",
                TemplateTemplateDefinitionStlMessageCardButtonType.Url => "url",
                TemplateTemplateDefinitionStlMessageCardButtonType.Call => "call",
                TemplateTemplateDefinitionStlMessageCardButtonType.CopyCode => "copyCode",
                TemplateTemplateDefinitionStlMessageCardButtonType.ShareLocation => "shareLocation",
                TemplateTemplateDefinitionStlMessageCardButtonType.ViewLocation => "viewLocation",
                TemplateTemplateDefinitionStlMessageCardButtonType.Calendar => "calendar",
                TemplateTemplateDefinitionStlMessageCardButtonType.Flow => "flow",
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
        TemplateTemplateDefinitionStlMessageCardButtonEvent,
        TemplateTemplateDefinitionStlMessageCardButtonEventFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageCardButtonEvent : JsonModel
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

    public TemplateTemplateDefinitionStlMessageCardButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageCardButtonEvent(
        TemplateTemplateDefinitionStlMessageCardButtonEvent templateTemplateDefinitionStlMessageCardButtonEvent
    )
        : base(templateTemplateDefinitionStlMessageCardButtonEvent) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageCardButtonEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageCardButtonEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageCardButtonEventFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageCardButtonEventFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageCardButtonEvent>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageCardButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateTemplateDefinitionStlMessageCardButtonLocation,
        TemplateTemplateDefinitionStlMessageCardButtonLocationFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageCardButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude>(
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
    public required TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude>(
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

    public TemplateTemplateDefinitionStlMessageCardButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageCardButtonLocation(
        TemplateTemplateDefinitionStlMessageCardButtonLocation templateTemplateDefinitionStlMessageCardButtonLocation
    )
        : base(templateTemplateDefinitionStlMessageCardButtonLocation) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageCardButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageCardButtonLocation(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageCardButtonLocationFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageCardButtonLocationFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageCardButtonLocation>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageCardButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCardButtonLocationLatitudeConverter))]
public record class TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude : ModelBase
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

    public TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude"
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude(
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(
        TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude? other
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

sealed class TemplateTemplateDefinitionStlMessageCardButtonLocationLatitudeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude>
{
    public override TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude? Read(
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
        TemplateTemplateDefinitionStlMessageCardButtonLocationLatitude value,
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCardButtonLocationLongitudeConverter))]
public record class TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude : ModelBase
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

    public TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude"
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude(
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(
        TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude? other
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

sealed class TemplateTemplateDefinitionStlMessageCardButtonLocationLongitudeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude>
{
    public override TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude? Read(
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
        TemplateTemplateDefinitionStlMessageCardButtonLocationLongitude value,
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCardButtonOpenConverter))]
public enum TemplateTemplateDefinitionStlMessageCardButtonOpen
{
    Browser,
    Webview,
}

sealed class TemplateTemplateDefinitionStlMessageCardButtonOpenConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCardButtonOpen>
{
    public override TemplateTemplateDefinitionStlMessageCardButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => TemplateTemplateDefinitionStlMessageCardButtonOpen.Browser,
            "webview" => TemplateTemplateDefinitionStlMessageCardButtonOpen.Webview,
            _ => (TemplateTemplateDefinitionStlMessageCardButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageCardButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageCardButtonOpen.Browser => "browser",
                TemplateTemplateDefinitionStlMessageCardButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCardButtonSizeConverter))]
public enum TemplateTemplateDefinitionStlMessageCardButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class TemplateTemplateDefinitionStlMessageCardButtonSizeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCardButtonSize>
{
    public override TemplateTemplateDefinitionStlMessageCardButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => TemplateTemplateDefinitionStlMessageCardButtonSize.Full,
            "half" => TemplateTemplateDefinitionStlMessageCardButtonSize.Half,
            "tall" => TemplateTemplateDefinitionStlMessageCardButtonSize.Tall,
            _ => (TemplateTemplateDefinitionStlMessageCardButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageCardButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageCardButtonSize.Full => "full",
                TemplateTemplateDefinitionStlMessageCardButtonSize.Half => "half",
                TemplateTemplateDefinitionStlMessageCardButtonSize.Tall => "tall",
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
        TemplateTemplateDefinitionStlMessageCardLayout,
        TemplateTemplateDefinitionStlMessageCardLayoutFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageCardLayout : JsonModel
{
    /// <summary>
    /// Aliases: Media height. Group: Rich card. Usage: Map it to the RCS media height
    /// (short 112, medium 168, tall 264 DP). Size the card's media; drop it elsewhere.
    /// </summary>
    public ApiEnum<string, TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight>? MediaHeight
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight>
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
    public ApiEnum<string, TemplateTemplateDefinitionStlMessageCardLayoutOrientation>? Orientation
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageCardLayoutOrientation>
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

    public TemplateTemplateDefinitionStlMessageCardLayout() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageCardLayout(
        TemplateTemplateDefinitionStlMessageCardLayout templateTemplateDefinitionStlMessageCardLayout
    )
        : base(templateTemplateDefinitionStlMessageCardLayout) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageCardLayout(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageCardLayout(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageCardLayoutFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageCardLayout FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageCardLayoutFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageCardLayout>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageCardLayout FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageCardLayout.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Media height. Group: Rich card. Usage: Map it to the RCS media height
/// (short 112, medium 168, tall 264 DP). Size the card's media; drop it elsewhere.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCardLayoutMediaHeightConverter))]
public enum TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight
{
    Short,
    Medium,
    Tall,
}

sealed class TemplateTemplateDefinitionStlMessageCardLayoutMediaHeightConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight>
{
    public override TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "short" => TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight.Short,
            "medium" => TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight.Medium,
            "tall" => TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight.Tall,
            _ => (TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight.Short => "short",
                TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight.Medium => "medium",
                TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight.Tall => "tall",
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCardLayoutOrientationConverter))]
public enum TemplateTemplateDefinitionStlMessageCardLayoutOrientation
{
    Vertical,
    Horizontal,
}

sealed class TemplateTemplateDefinitionStlMessageCardLayoutOrientationConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCardLayoutOrientation>
{
    public override TemplateTemplateDefinitionStlMessageCardLayoutOrientation Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "vertical" => TemplateTemplateDefinitionStlMessageCardLayoutOrientation.Vertical,
            "horizontal" => TemplateTemplateDefinitionStlMessageCardLayoutOrientation.Horizontal,
            _ => (TemplateTemplateDefinitionStlMessageCardLayoutOrientation)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageCardLayoutOrientation value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageCardLayoutOrientation.Vertical => "vertical",
                TemplateTemplateDefinitionStlMessageCardLayoutOrientation.Horizontal =>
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
        TemplateTemplateDefinitionStlMessageCardMedia,
        TemplateTemplateDefinitionStlMessageCardMediaFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageCardMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, TemplateTemplateDefinitionStlMessageCardMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageCardMediaType>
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
    public required TemplateTemplateDefinitionStlMessageCardMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateTemplateDefinitionStlMessageCardMediaUrl>(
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

    public TemplateTemplateDefinitionStlMessageCardMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageCardMedia(
        TemplateTemplateDefinitionStlMessageCardMedia templateTemplateDefinitionStlMessageCardMedia
    )
        : base(templateTemplateDefinitionStlMessageCardMedia) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageCardMedia(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageCardMedia(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageCardMediaFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageCardMediaFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageCardMedia>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageCardMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCardMediaTypeConverter))]
public enum TemplateTemplateDefinitionStlMessageCardMediaType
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

sealed class TemplateTemplateDefinitionStlMessageCardMediaTypeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCardMediaType>
{
    public override TemplateTemplateDefinitionStlMessageCardMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => TemplateTemplateDefinitionStlMessageCardMediaType.Image,
            "video" => TemplateTemplateDefinitionStlMessageCardMediaType.Video,
            "audio" => TemplateTemplateDefinitionStlMessageCardMediaType.Audio,
            "document" => TemplateTemplateDefinitionStlMessageCardMediaType.Document,
            "animation" => TemplateTemplateDefinitionStlMessageCardMediaType.Animation,
            "sticker" => TemplateTemplateDefinitionStlMessageCardMediaType.Sticker,
            "voice" => TemplateTemplateDefinitionStlMessageCardMediaType.Voice,
            "videoNote" => TemplateTemplateDefinitionStlMessageCardMediaType.VideoNote,
            "livePhoto" => TemplateTemplateDefinitionStlMessageCardMediaType.LivePhoto,
            _ => (TemplateTemplateDefinitionStlMessageCardMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageCardMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageCardMediaType.Image => "image",
                TemplateTemplateDefinitionStlMessageCardMediaType.Video => "video",
                TemplateTemplateDefinitionStlMessageCardMediaType.Audio => "audio",
                TemplateTemplateDefinitionStlMessageCardMediaType.Document => "document",
                TemplateTemplateDefinitionStlMessageCardMediaType.Animation => "animation",
                TemplateTemplateDefinitionStlMessageCardMediaType.Sticker => "sticker",
                TemplateTemplateDefinitionStlMessageCardMediaType.Voice => "voice",
                TemplateTemplateDefinitionStlMessageCardMediaType.VideoNote => "videoNote",
                TemplateTemplateDefinitionStlMessageCardMediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCardMediaUrlConverter))]
public record class TemplateTemplateDefinitionStlMessageCardMediaUrl : ModelBase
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

    public TemplateTemplateDefinitionStlMessageCardMediaUrl(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageCardMediaUrl(JsonElement element)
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
                    "Data did not match any variant of TemplateTemplateDefinitionStlMessageCardMediaUrl"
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageCardMediaUrl"
            ),
        };
    }

    public static implicit operator TemplateTemplateDefinitionStlMessageCardMediaUrl(
        JsonElement value
    ) => new(value);

    public static implicit operator TemplateTemplateDefinitionStlMessageCardMediaUrl(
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageCardMediaUrl"
            );
        }
    }

    public virtual bool Equals(TemplateTemplateDefinitionStlMessageCardMediaUrl? other) =>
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

sealed class TemplateTemplateDefinitionStlMessageCardMediaUrlConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCardMediaUrl>
{
    public override TemplateTemplateDefinitionStlMessageCardMediaUrl? Read(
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
        TemplateTemplateDefinitionStlMessageCardMediaUrl value,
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
        TemplateTemplateDefinitionStlMessageCarousel,
        TemplateTemplateDefinitionStlMessageCarouselFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageCarousel : JsonModel
{
    /// <summary>
    /// Aliases: Cards. Group: Carousel. Usage: Map each item to one carousel card,
    /// in order. Show one swipeable card per item; past a channel's count (Viber
    /// 2–5), drop the last cards.
    /// </summary>
    public required IReadOnlyList<TemplateTemplateDefinitionStlMessageCarouselCard> Cards
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<TemplateTemplateDefinitionStlMessageCarouselCard>
            >("cards");
        }
        init
        {
            this._rawData.Set<ImmutableArray<TemplateTemplateDefinitionStlMessageCarouselCard>>(
                "cards",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: Card width. Group: Carousel. Usage: Map it to the RCS carousel card
    /// width (small 180 DP, medium 296 DP). Size the cards; drop it on every other channel.
    /// </summary>
    public ApiEnum<string, TemplateTemplateDefinitionStlMessageCarouselWidth>? Width
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageCarouselWidth>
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

    public TemplateTemplateDefinitionStlMessageCarousel() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageCarousel(
        TemplateTemplateDefinitionStlMessageCarousel templateTemplateDefinitionStlMessageCarousel
    )
        : base(templateTemplateDefinitionStlMessageCarousel) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageCarousel(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageCarousel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageCarouselFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageCarousel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageCarousel(
        IReadOnlyList<TemplateTemplateDefinitionStlMessageCarouselCard> cards
    )
        : this()
    {
        this.Cards = cards;
    }
}

class TemplateTemplateDefinitionStlMessageCarouselFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageCarousel>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageCarousel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageCarousel.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateTemplateDefinitionStlMessageCarouselCard,
        TemplateTemplateDefinitionStlMessageCarouselCardFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageCarouselCard : JsonModel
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
    public IReadOnlyList<TemplateTemplateDefinitionStlMessageCarouselCardButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplateTemplateDefinitionStlMessageCarouselCardButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateTemplateDefinitionStlMessageCarouselCardButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public TemplateTemplateDefinitionStlMessageCarouselCardMedia? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageCarouselCardMedia>(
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

    public TemplateTemplateDefinitionStlMessageCarouselCard() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageCarouselCard(
        TemplateTemplateDefinitionStlMessageCarouselCard templateTemplateDefinitionStlMessageCarouselCard
    )
        : base(templateTemplateDefinitionStlMessageCarouselCard) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageCarouselCard(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageCarouselCard(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageCarouselCardFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageCarouselCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageCarouselCardFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageCarouselCard>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageCarouselCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageCarouselCard.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateTemplateDefinitionStlMessageCarouselCardButton,
        TemplateTemplateDefinitionStlMessageCarouselCardButtonFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageCarouselCardButton : JsonModel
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
    public required ApiEnum<string, TemplateTemplateDefinitionStlMessageCarouselCardButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageCarouselCardButtonType>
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
    public TemplateTemplateDefinitionStlMessageCarouselCardButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageCarouselCardButtonEvent>(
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

    public TemplateTemplateDefinitionStlMessageCarouselCardButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageCarouselCardButtonLocation>(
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
    public ApiEnum<string, TemplateTemplateDefinitionStlMessageCarouselCardButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageCarouselCardButtonOpen>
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
    public ApiEnum<string, TemplateTemplateDefinitionStlMessageCarouselCardButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageCarouselCardButtonSize>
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

    public TemplateTemplateDefinitionStlMessageCarouselCardButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageCarouselCardButton(
        TemplateTemplateDefinitionStlMessageCarouselCardButton templateTemplateDefinitionStlMessageCarouselCardButton
    )
        : base(templateTemplateDefinitionStlMessageCarouselCardButton) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageCarouselCardButton(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageCarouselCardButton(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageCarouselCardButtonFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageCarouselCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageCarouselCardButtonFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageCarouselCardButton>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageCarouselCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageCarouselCardButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCarouselCardButtonTypeConverter))]
public enum TemplateTemplateDefinitionStlMessageCarouselCardButtonType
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

sealed class TemplateTemplateDefinitionStlMessageCarouselCardButtonTypeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCarouselCardButtonType>
{
    public override TemplateTemplateDefinitionStlMessageCarouselCardButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => TemplateTemplateDefinitionStlMessageCarouselCardButtonType.Reply,
            "url" => TemplateTemplateDefinitionStlMessageCarouselCardButtonType.Url,
            "call" => TemplateTemplateDefinitionStlMessageCarouselCardButtonType.Call,
            "copyCode" => TemplateTemplateDefinitionStlMessageCarouselCardButtonType.CopyCode,
            "shareLocation" =>
                TemplateTemplateDefinitionStlMessageCarouselCardButtonType.ShareLocation,
            "viewLocation" =>
                TemplateTemplateDefinitionStlMessageCarouselCardButtonType.ViewLocation,
            "calendar" => TemplateTemplateDefinitionStlMessageCarouselCardButtonType.Calendar,
            "flow" => TemplateTemplateDefinitionStlMessageCarouselCardButtonType.Flow,
            _ => (TemplateTemplateDefinitionStlMessageCarouselCardButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageCarouselCardButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageCarouselCardButtonType.Reply => "reply",
                TemplateTemplateDefinitionStlMessageCarouselCardButtonType.Url => "url",
                TemplateTemplateDefinitionStlMessageCarouselCardButtonType.Call => "call",
                TemplateTemplateDefinitionStlMessageCarouselCardButtonType.CopyCode => "copyCode",
                TemplateTemplateDefinitionStlMessageCarouselCardButtonType.ShareLocation =>
                    "shareLocation",
                TemplateTemplateDefinitionStlMessageCarouselCardButtonType.ViewLocation =>
                    "viewLocation",
                TemplateTemplateDefinitionStlMessageCarouselCardButtonType.Calendar => "calendar",
                TemplateTemplateDefinitionStlMessageCarouselCardButtonType.Flow => "flow",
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
        TemplateTemplateDefinitionStlMessageCarouselCardButtonEvent,
        TemplateTemplateDefinitionStlMessageCarouselCardButtonEventFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageCarouselCardButtonEvent : JsonModel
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

    public TemplateTemplateDefinitionStlMessageCarouselCardButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageCarouselCardButtonEvent(
        TemplateTemplateDefinitionStlMessageCarouselCardButtonEvent templateTemplateDefinitionStlMessageCarouselCardButtonEvent
    )
        : base(templateTemplateDefinitionStlMessageCarouselCardButtonEvent) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageCarouselCardButtonEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageCarouselCardButtonEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageCarouselCardButtonEventFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageCarouselCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageCarouselCardButtonEventFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageCarouselCardButtonEvent>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageCarouselCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageCarouselCardButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateTemplateDefinitionStlMessageCarouselCardButtonLocation,
        TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageCarouselCardButtonLocation
    : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude>(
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
    public required TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude>(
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

    public TemplateTemplateDefinitionStlMessageCarouselCardButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageCarouselCardButtonLocation(
        TemplateTemplateDefinitionStlMessageCarouselCardButtonLocation templateTemplateDefinitionStlMessageCarouselCardButtonLocation
    )
        : base(templateTemplateDefinitionStlMessageCarouselCardButtonLocation) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageCarouselCardButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageCarouselCardButtonLocation(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageCarouselCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageCarouselCardButtonLocation>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageCarouselCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageCarouselCardButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(
    typeof(TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitudeConverter)
)]
public record class TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude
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

    public TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude(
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
                    "Data did not match any variant of TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude"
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude(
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(
        TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude? other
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

sealed class TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitudeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude>
{
    public override TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude? Read(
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
        TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLatitude value,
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
    typeof(TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitudeConverter)
)]
public record class TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude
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

    public TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude(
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
                    "Data did not match any variant of TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude"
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude(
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(
        TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude? other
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

sealed class TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitudeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude>
{
    public override TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude? Read(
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
        TemplateTemplateDefinitionStlMessageCarouselCardButtonLocationLongitude value,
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCarouselCardButtonOpenConverter))]
public enum TemplateTemplateDefinitionStlMessageCarouselCardButtonOpen
{
    Browser,
    Webview,
}

sealed class TemplateTemplateDefinitionStlMessageCarouselCardButtonOpenConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCarouselCardButtonOpen>
{
    public override TemplateTemplateDefinitionStlMessageCarouselCardButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => TemplateTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser,
            "webview" => TemplateTemplateDefinitionStlMessageCarouselCardButtonOpen.Webview,
            _ => (TemplateTemplateDefinitionStlMessageCarouselCardButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageCarouselCardButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageCarouselCardButtonOpen.Browser => "browser",
                TemplateTemplateDefinitionStlMessageCarouselCardButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCarouselCardButtonSizeConverter))]
public enum TemplateTemplateDefinitionStlMessageCarouselCardButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class TemplateTemplateDefinitionStlMessageCarouselCardButtonSizeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCarouselCardButtonSize>
{
    public override TemplateTemplateDefinitionStlMessageCarouselCardButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => TemplateTemplateDefinitionStlMessageCarouselCardButtonSize.Full,
            "half" => TemplateTemplateDefinitionStlMessageCarouselCardButtonSize.Half,
            "tall" => TemplateTemplateDefinitionStlMessageCarouselCardButtonSize.Tall,
            _ => (TemplateTemplateDefinitionStlMessageCarouselCardButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageCarouselCardButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageCarouselCardButtonSize.Full => "full",
                TemplateTemplateDefinitionStlMessageCarouselCardButtonSize.Half => "half",
                TemplateTemplateDefinitionStlMessageCarouselCardButtonSize.Tall => "tall",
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
        TemplateTemplateDefinitionStlMessageCarouselCardMedia,
        TemplateTemplateDefinitionStlMessageCarouselCardMediaFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageCarouselCardMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, TemplateTemplateDefinitionStlMessageCarouselCardMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageCarouselCardMediaType>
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
    public required TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl>(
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

    public TemplateTemplateDefinitionStlMessageCarouselCardMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageCarouselCardMedia(
        TemplateTemplateDefinitionStlMessageCarouselCardMedia templateTemplateDefinitionStlMessageCarouselCardMedia
    )
        : base(templateTemplateDefinitionStlMessageCarouselCardMedia) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageCarouselCardMedia(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageCarouselCardMedia(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageCarouselCardMediaFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageCarouselCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageCarouselCardMediaFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageCarouselCardMedia>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageCarouselCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageCarouselCardMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCarouselCardMediaTypeConverter))]
public enum TemplateTemplateDefinitionStlMessageCarouselCardMediaType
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

sealed class TemplateTemplateDefinitionStlMessageCarouselCardMediaTypeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCarouselCardMediaType>
{
    public override TemplateTemplateDefinitionStlMessageCarouselCardMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Image,
            "video" => TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Video,
            "audio" => TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Audio,
            "document" => TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Document,
            "animation" => TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Animation,
            "sticker" => TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Sticker,
            "voice" => TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Voice,
            "videoNote" => TemplateTemplateDefinitionStlMessageCarouselCardMediaType.VideoNote,
            "livePhoto" => TemplateTemplateDefinitionStlMessageCarouselCardMediaType.LivePhoto,
            _ => (TemplateTemplateDefinitionStlMessageCarouselCardMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageCarouselCardMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Image => "image",
                TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Video => "video",
                TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Audio => "audio",
                TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Document => "document",
                TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Animation => "animation",
                TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Sticker => "sticker",
                TemplateTemplateDefinitionStlMessageCarouselCardMediaType.Voice => "voice",
                TemplateTemplateDefinitionStlMessageCarouselCardMediaType.VideoNote => "videoNote",
                TemplateTemplateDefinitionStlMessageCarouselCardMediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCarouselCardMediaUrlConverter))]
public record class TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl : ModelBase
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

    public TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl(JsonElement element)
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
                    "Data did not match any variant of TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl"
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl"
            ),
        };
    }

    public static implicit operator TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl(
        JsonElement value
    ) => new(value);

    public static implicit operator TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl(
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl"
            );
        }
    }

    public virtual bool Equals(TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl? other) =>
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

sealed class TemplateTemplateDefinitionStlMessageCarouselCardMediaUrlConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl>
{
    public override TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl? Read(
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
        TemplateTemplateDefinitionStlMessageCarouselCardMediaUrl value,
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageCarouselWidthConverter))]
public enum TemplateTemplateDefinitionStlMessageCarouselWidth
{
    Small,
    Medium,
}

sealed class TemplateTemplateDefinitionStlMessageCarouselWidthConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageCarouselWidth>
{
    public override TemplateTemplateDefinitionStlMessageCarouselWidth Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "small" => TemplateTemplateDefinitionStlMessageCarouselWidth.Small,
            "medium" => TemplateTemplateDefinitionStlMessageCarouselWidth.Medium,
            _ => (TemplateTemplateDefinitionStlMessageCarouselWidth)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageCarouselWidth value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageCarouselWidth.Small => "small",
                TemplateTemplateDefinitionStlMessageCarouselWidth.Medium => "medium",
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
        TemplateTemplateDefinitionStlMessageContact,
        TemplateTemplateDefinitionStlMessageContactFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageContact : JsonModel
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

    public TemplateTemplateDefinitionStlMessageContact() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageContact(
        TemplateTemplateDefinitionStlMessageContact templateTemplateDefinitionStlMessageContact
    )
        : base(templateTemplateDefinitionStlMessageContact) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageContact(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageContact(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageContactFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageContact FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageContact(string name)
        : this()
    {
        this.Name = name;
    }
}

class TemplateTemplateDefinitionStlMessageContactFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageContact>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageContact FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageContact.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Formatting; Markdown (markdown). Group: Text formatting. Usage: Read
/// it to turn STL marks in the text into the channel's markup. Where a channel has
/// no formatting, strip the marks and keep the words; a good candidate to simplify
/// to plain.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageFormatConverter))]
public enum TemplateTemplateDefinitionStlMessageFormat
{
    Plain,
    Markdown,
}

sealed class TemplateTemplateDefinitionStlMessageFormatConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageFormat>
{
    public override TemplateTemplateDefinitionStlMessageFormat Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "plain" => TemplateTemplateDefinitionStlMessageFormat.Plain,
            "markdown" => TemplateTemplateDefinitionStlMessageFormat.Markdown,
            _ => (TemplateTemplateDefinitionStlMessageFormat)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageFormat value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageFormat.Plain => "plain",
                TemplateTemplateDefinitionStlMessageFormat.Markdown => "markdown",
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
        TemplateTemplateDefinitionStlMessageLink,
        TemplateTemplateDefinitionStlMessageLinkFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageLink : JsonModel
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

    public TemplateTemplateDefinitionStlMessageLink() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageLink(
        TemplateTemplateDefinitionStlMessageLink templateTemplateDefinitionStlMessageLink
    )
        : base(templateTemplateDefinitionStlMessageLink) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageLink(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageLink(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageLinkFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageLink FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageLink(string url)
        : this()
    {
        this.Url = url;
    }
}

class TemplateTemplateDefinitionStlMessageLinkFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageLink>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageLink FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageLink.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: List message, List picker. Group: Lists and pickers. Usage: Map it to
/// the Viber list message or the Apple list picker; the body is the list's prompt.
/// Let the recipient pick from a menu; elsewhere a good candidate to simplify into
/// reply buttons or numbered lines in the body.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TemplateTemplateDefinitionStlMessageList,
        TemplateTemplateDefinitionStlMessageListFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageList : JsonModel
{
    /// <summary>
    /// Aliases: Sections. Group: Lists and pickers. Usage: Map each item to an Apple
    /// list picker section; Viber takes one section. Group the options; merge them
    /// into one section where a channel has no sections.
    /// </summary>
    public required IReadOnlyList<TemplateTemplateDefinitionStlMessageListSection> Sections
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<TemplateTemplateDefinitionStlMessageListSection>
            >("sections");
        }
        init
        {
            this._rawData.Set<ImmutableArray<TemplateTemplateDefinitionStlMessageListSection>>(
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

    public TemplateTemplateDefinitionStlMessageList() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageList(
        TemplateTemplateDefinitionStlMessageList templateTemplateDefinitionStlMessageList
    )
        : base(templateTemplateDefinitionStlMessageList) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageList(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageList(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageListFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageList FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageList(
        IReadOnlyList<TemplateTemplateDefinitionStlMessageListSection> sections
    )
        : this()
    {
        this.Sections = sections;
    }
}

class TemplateTemplateDefinitionStlMessageListFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageList>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageList FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageList.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateTemplateDefinitionStlMessageListSection,
        TemplateTemplateDefinitionStlMessageListSectionFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageListSection : JsonModel
{
    /// <summary>
    /// Aliases: Selectable replies, Items. Group: Lists and pickers. Usage: Map
    /// each item to one list option. Show the options to pick from; past a channel's
    /// count (Viber 2–5), drop the last items.
    /// </summary>
    public required IReadOnlyList<TemplateTemplateDefinitionStlMessageListSectionItem> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<TemplateTemplateDefinitionStlMessageListSectionItem>
            >("items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<TemplateTemplateDefinitionStlMessageListSectionItem>>(
                "items",
                ImmutableArray.ToImmutableArray(value)
            );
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

    public TemplateTemplateDefinitionStlMessageListSection() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageListSection(
        TemplateTemplateDefinitionStlMessageListSection templateTemplateDefinitionStlMessageListSection
    )
        : base(templateTemplateDefinitionStlMessageListSection) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageListSection(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageListSection(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageListSectionFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageListSection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageListSection(
        IReadOnlyList<TemplateTemplateDefinitionStlMessageListSectionItem> items
    )
        : this()
    {
        this.Items = items;
    }
}

class TemplateTemplateDefinitionStlMessageListSectionFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageListSection>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageListSection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageListSection.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateTemplateDefinitionStlMessageListSectionItem,
        TemplateTemplateDefinitionStlMessageListSectionItemFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageListSectionItem : JsonModel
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

    public TemplateTemplateDefinitionStlMessageListSectionItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageListSectionItem(
        TemplateTemplateDefinitionStlMessageListSectionItem templateTemplateDefinitionStlMessageListSectionItem
    )
        : base(templateTemplateDefinitionStlMessageListSectionItem) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageListSectionItem(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageListSectionItem(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageListSectionItemFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageListSectionItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageListSectionItemFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageListSectionItem>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageListSectionItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageListSectionItem.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateTemplateDefinitionStlMessageLocation,
        TemplateTemplateDefinitionStlMessageLocationFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplateTemplateDefinitionStlMessageLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateTemplateDefinitionStlMessageLocationLatitude>(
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
    public required TemplateTemplateDefinitionStlMessageLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateTemplateDefinitionStlMessageLocationLongitude>(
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

    public TemplateTemplateDefinitionStlMessageLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageLocation(
        TemplateTemplateDefinitionStlMessageLocation templateTemplateDefinitionStlMessageLocation
    )
        : base(templateTemplateDefinitionStlMessageLocation) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageLocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageLocationFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageLocationFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageLocation>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageLocationLatitudeConverter))]
public record class TemplateTemplateDefinitionStlMessageLocationLatitude : ModelBase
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

    public TemplateTemplateDefinitionStlMessageLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of TemplateTemplateDefinitionStlMessageLocationLatitude"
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageLocationLatitude"
            ),
        };
    }

    public static implicit operator TemplateTemplateDefinitionStlMessageLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator TemplateTemplateDefinitionStlMessageLocationLatitude(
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageLocationLatitude"
            );
        }
    }

    public virtual bool Equals(TemplateTemplateDefinitionStlMessageLocationLatitude? other) =>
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

sealed class TemplateTemplateDefinitionStlMessageLocationLatitudeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageLocationLatitude>
{
    public override TemplateTemplateDefinitionStlMessageLocationLatitude? Read(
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
        TemplateTemplateDefinitionStlMessageLocationLatitude value,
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageLocationLongitudeConverter))]
public record class TemplateTemplateDefinitionStlMessageLocationLongitude : ModelBase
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

    public TemplateTemplateDefinitionStlMessageLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of TemplateTemplateDefinitionStlMessageLocationLongitude"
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageLocationLongitude"
            ),
        };
    }

    public static implicit operator TemplateTemplateDefinitionStlMessageLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator TemplateTemplateDefinitionStlMessageLocationLongitude(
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageLocationLongitude"
            );
        }
    }

    public virtual bool Equals(TemplateTemplateDefinitionStlMessageLocationLongitude? other) =>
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

sealed class TemplateTemplateDefinitionStlMessageLocationLongitudeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageLocationLongitude>
{
    public override TemplateTemplateDefinitionStlMessageLocationLongitude? Read(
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
        TemplateTemplateDefinitionStlMessageLocationLongitude value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateTemplateDefinitionStlMessageMedia,
        TemplateTemplateDefinitionStlMessageMediaFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, TemplateTemplateDefinitionStlMessageMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageMediaType>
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
    public required TemplateTemplateDefinitionStlMessageMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateTemplateDefinitionStlMessageMediaUrl>(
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

    public TemplateTemplateDefinitionStlMessageMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageMedia(
        TemplateTemplateDefinitionStlMessageMedia templateTemplateDefinitionStlMessageMedia
    )
        : base(templateTemplateDefinitionStlMessageMedia) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageMedia(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageMedia(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageMediaFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageMediaFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageMedia>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageMediaTypeConverter))]
public enum TemplateTemplateDefinitionStlMessageMediaType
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

sealed class TemplateTemplateDefinitionStlMessageMediaTypeConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageMediaType>
{
    public override TemplateTemplateDefinitionStlMessageMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => TemplateTemplateDefinitionStlMessageMediaType.Image,
            "video" => TemplateTemplateDefinitionStlMessageMediaType.Video,
            "audio" => TemplateTemplateDefinitionStlMessageMediaType.Audio,
            "document" => TemplateTemplateDefinitionStlMessageMediaType.Document,
            "animation" => TemplateTemplateDefinitionStlMessageMediaType.Animation,
            "sticker" => TemplateTemplateDefinitionStlMessageMediaType.Sticker,
            "voice" => TemplateTemplateDefinitionStlMessageMediaType.Voice,
            "videoNote" => TemplateTemplateDefinitionStlMessageMediaType.VideoNote,
            "livePhoto" => TemplateTemplateDefinitionStlMessageMediaType.LivePhoto,
            _ => (TemplateTemplateDefinitionStlMessageMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageMediaType.Image => "image",
                TemplateTemplateDefinitionStlMessageMediaType.Video => "video",
                TemplateTemplateDefinitionStlMessageMediaType.Audio => "audio",
                TemplateTemplateDefinitionStlMessageMediaType.Document => "document",
                TemplateTemplateDefinitionStlMessageMediaType.Animation => "animation",
                TemplateTemplateDefinitionStlMessageMediaType.Sticker => "sticker",
                TemplateTemplateDefinitionStlMessageMediaType.Voice => "voice",
                TemplateTemplateDefinitionStlMessageMediaType.VideoNote => "videoNote",
                TemplateTemplateDefinitionStlMessageMediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageMediaUrlConverter))]
public record class TemplateTemplateDefinitionStlMessageMediaUrl : ModelBase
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

    public TemplateTemplateDefinitionStlMessageMediaUrl(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageMediaUrl(JsonElement element)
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
                    "Data did not match any variant of TemplateTemplateDefinitionStlMessageMediaUrl"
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageMediaUrl"
            ),
        };
    }

    public static implicit operator TemplateTemplateDefinitionStlMessageMediaUrl(
        JsonElement value
    ) => new(value);

    public static implicit operator TemplateTemplateDefinitionStlMessageMediaUrl(string value) =>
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageMediaUrl"
            );
        }
    }

    public virtual bool Equals(TemplateTemplateDefinitionStlMessageMediaUrl? other) =>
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

sealed class TemplateTemplateDefinitionStlMessageMediaUrlConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageMediaUrl>
{
    public override TemplateTemplateDefinitionStlMessageMediaUrl? Read(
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
        TemplateTemplateDefinitionStlMessageMediaUrl value,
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
        TemplateTemplateDefinitionStlMessageOffer,
        TemplateTemplateDefinitionStlMessageOfferFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageOffer : JsonModel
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
    public TemplateTemplateDefinitionStlMessageOfferExpiry? Expiry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateTemplateDefinitionStlMessageOfferExpiry>(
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

    public TemplateTemplateDefinitionStlMessageOffer() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageOffer(
        TemplateTemplateDefinitionStlMessageOffer templateTemplateDefinitionStlMessageOffer
    )
        : base(templateTemplateDefinitionStlMessageOffer) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageOffer(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageOffer(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageOfferFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageOffer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageOfferFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageOffer>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageOffer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageOffer.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Expiry date. Group: Commerce and offers. Usage: Map it to the offer's
/// expiry date. Say when the offer ends. May be a variable ({{name}}) filled with
/// an ISO 8601 date-time per send. Required unless countdown is false.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageOfferExpiryConverter))]
public record class TemplateTemplateDefinitionStlMessageOfferExpiry : ModelBase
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

    public TemplateTemplateDefinitionStlMessageOfferExpiry(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateTemplateDefinitionStlMessageOfferExpiry(JsonElement element)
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
                    "Data did not match any variant of TemplateTemplateDefinitionStlMessageOfferExpiry"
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageOfferExpiry"
            ),
        };
    }

    public static implicit operator TemplateTemplateDefinitionStlMessageOfferExpiry(
        JsonElement value
    ) => new(value);

    public static implicit operator TemplateTemplateDefinitionStlMessageOfferExpiry(string value) =>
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
                "Data did not match any variant of TemplateTemplateDefinitionStlMessageOfferExpiry"
            );
        }
    }

    public virtual bool Equals(TemplateTemplateDefinitionStlMessageOfferExpiry? other) =>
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

sealed class TemplateTemplateDefinitionStlMessageOfferExpiryConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageOfferExpiry>
{
    public override TemplateTemplateDefinitionStlMessageOfferExpiry? Read(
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
        TemplateTemplateDefinitionStlMessageOfferExpiry value,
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
        TemplateTemplateDefinitionStlMessageTemplate,
        TemplateTemplateDefinitionStlMessageTemplateFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageTemplate : JsonModel
{
    /// <summary>
    /// Aliases: Template category. Group: Approved templates and free-form messages.
    /// Usage: Map it to the template category for review, and check category-only
    /// features against it (a carousel is marketing only; a location header is utility
    /// and marketing only). Drop it on free-form channels.
    /// </summary>
    public ApiEnum<string, TemplateTemplateDefinitionStlMessageTemplateCategory>? Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateTemplateDefinitionStlMessageTemplateCategory>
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
        TemplateTemplateDefinitionStlMessageTemplateVariablesItem
    >? Variables
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                FrozenDictionary<string, TemplateTemplateDefinitionStlMessageTemplateVariablesItem>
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
                TemplateTemplateDefinitionStlMessageTemplateVariablesItem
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

    public TemplateTemplateDefinitionStlMessageTemplate() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageTemplate(
        TemplateTemplateDefinitionStlMessageTemplate templateTemplateDefinitionStlMessageTemplate
    )
        : base(templateTemplateDefinitionStlMessageTemplate) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageTemplate(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageTemplate(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageTemplateFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateTemplateDefinitionStlMessageTemplateFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageTemplate>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageTemplate.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Template category. Group: Approved templates and free-form messages.
/// Usage: Map it to the template category for review, and check category-only features
/// against it (a carousel is marketing only; a location header is utility and marketing
/// only). Drop it on free-form channels.
/// </summary>
[JsonConverter(typeof(TemplateTemplateDefinitionStlMessageTemplateCategoryConverter))]
public enum TemplateTemplateDefinitionStlMessageTemplateCategory
{
    Marketing,
    Utility,
    Authentication,
}

sealed class TemplateTemplateDefinitionStlMessageTemplateCategoryConverter
    : JsonConverter<TemplateTemplateDefinitionStlMessageTemplateCategory>
{
    public override TemplateTemplateDefinitionStlMessageTemplateCategory Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "marketing" => TemplateTemplateDefinitionStlMessageTemplateCategory.Marketing,
            "utility" => TemplateTemplateDefinitionStlMessageTemplateCategory.Utility,
            "authentication" => TemplateTemplateDefinitionStlMessageTemplateCategory.Authentication,
            _ => (TemplateTemplateDefinitionStlMessageTemplateCategory)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateTemplateDefinitionStlMessageTemplateCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateTemplateDefinitionStlMessageTemplateCategory.Marketing => "marketing",
                TemplateTemplateDefinitionStlMessageTemplateCategory.Utility => "utility",
                TemplateTemplateDefinitionStlMessageTemplateCategory.Authentication =>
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
        TemplateTemplateDefinitionStlMessageTemplateVariablesItem,
        TemplateTemplateDefinitionStlMessageTemplateVariablesItemFromRaw
    >)
)]
public sealed record class TemplateTemplateDefinitionStlMessageTemplateVariablesItem : JsonModel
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

    public TemplateTemplateDefinitionStlMessageTemplateVariablesItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageTemplateVariablesItem(
        TemplateTemplateDefinitionStlMessageTemplateVariablesItem templateTemplateDefinitionStlMessageTemplateVariablesItem
    )
        : base(templateTemplateDefinitionStlMessageTemplateVariablesItem) { }
#pragma warning restore CS8618

    public TemplateTemplateDefinitionStlMessageTemplateVariablesItem(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateTemplateDefinitionStlMessageTemplateVariablesItem(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateTemplateDefinitionStlMessageTemplateVariablesItemFromRaw.FromRawUnchecked"/>
    public static TemplateTemplateDefinitionStlMessageTemplateVariablesItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateTemplateDefinitionStlMessageTemplateVariablesItem(string example)
        : this()
    {
        this.Example = example;
    }
}

class TemplateTemplateDefinitionStlMessageTemplateVariablesItemFromRaw
    : IFromRawJson<TemplateTemplateDefinitionStlMessageTemplateVariablesItem>
{
    /// <inheritdoc/>
    public TemplateTemplateDefinitionStlMessageTemplateVariablesItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateTemplateDefinitionStlMessageTemplateVariablesItem.FromRawUnchecked(rawData);
}

/// <summary>
/// One version of a template.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Version, VersionFromRaw>))]
public sealed record class Version : JsonModel
{
    /// <summary>
    /// For a template written as content (STL): the content of the channels that
    /// have their own, by channel. A channel not listed uses definition. Omitted
    /// when there is none.
    /// </summary>
    public IReadOnlyDictionary<string, ChannelDefinition>? ChannelDefinitions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, ChannelDefinition>>(
                "channel_definitions"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, ChannelDefinition>?>(
                "channel_definitions",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// The review on each channel, in canonical order: sms, whatsapp, rcs, mms.
    /// A channel whose content did not change is not reviewed again and stays on
    /// its older version, which is listed too.
    /// </summary>
    public IReadOnlyList<Channel>? Channels
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Channel>>("channels");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<Channel>?>(
                "channels",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The version's content
    /// </summary>
    public VersionDefinition? Definition
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinition>("definition");
        }
        init { this._rawData.Set("definition", value); }
    }

    /// <summary>
    /// DRAFT for an edit not submitted yet, PENDING while it is in review, APPROVED
    /// once at least one channel approved it, REJECTED when no channel approved
    /// it or is reviewing it, or SUPERSEDED when a newer version replaced it before
    /// it was decided. A legacy template's is the template's own status.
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
    /// When it was submitted for review. Null for a draft, and for a legacy template,
    /// which does not record it.
    /// </summary>
    public System::DateTimeOffset? SubmittedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("submitted_at");
        }
        init { this._rawData.Set("submitted_at", value); }
    }

    /// <summary>
    /// 1 for the first version, counting up
    /// </summary>
    public int? VersionValue
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("version");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("version", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (this.ChannelDefinitions != null)
        {
            foreach (var item in this.ChannelDefinitions.Values)
            {
                item.Validate();
            }
        }
        foreach (var item in this.Channels ?? [])
        {
            item.Validate();
        }
        this.Definition?.Validate();
        _ = this.Status;
        _ = this.SubmittedAt;
        _ = this.VersionValue;
    }

    public Version() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Version(Version version)
        : base(version) { }
#pragma warning restore CS8618

    public Version(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Version(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionFromRaw.FromRawUnchecked"/>
    public static Version FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionFromRaw : IFromRawJson<Version>
{
    /// <inheritdoc/>
    public Version FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Version.FromRawUnchecked(rawData);
}

/// <summary>
/// Complete definition of a message template including header, body, footer, and
/// buttons (the legacy definition). Legacy definitions are deprecated and stop being
/// accepted on 1 March 2027; write templates as STL (an object with `stlVersion`).
/// </summary>
[JsonConverter(typeof(ChannelDefinitionConverter))]
public record class ChannelDefinition : ModelBase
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

    public ChannelDefinition(TemplateDefinition value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinition(ChannelDefinitionStlMessage value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinition(JsonElement element)
    {
        this._element = element;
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
    /// type <see cref="ChannelDefinitionStlMessage"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStlMessage(out var value)) {
    ///     // `value` is of type `ChannelDefinitionStlMessage`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStlMessage([NotNullWhen(true)] out ChannelDefinitionStlMessage? value)
    {
        value = this.Value as ChannelDefinitionStlMessage;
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
    ///     (ChannelDefinitionStlMessage value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<TemplateDefinition> template,
        System::Action<ChannelDefinitionStlMessage> stlMessage
    )
    {
        switch (this.Value)
        {
            case TemplateDefinition value:
                template(value);
                break;
            case ChannelDefinitionStlMessage value:
                stlMessage(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of ChannelDefinition"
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
    ///     (ChannelDefinitionStlMessage value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<TemplateDefinition, T> template,
        System::Func<ChannelDefinitionStlMessage, T> stlMessage
    )
    {
        return this.Value switch
        {
            TemplateDefinition value => template(value),
            ChannelDefinitionStlMessage value => stlMessage(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of ChannelDefinition"
            ),
        };
    }

    public static implicit operator ChannelDefinition(TemplateDefinition value) => new(value);

    public static implicit operator ChannelDefinition(ChannelDefinitionStlMessage value) =>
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
                "Data did not match any variant of ChannelDefinition"
            );
        }
        this.Switch((template) => template.Validate(), (stlMessage) => stlMessage.Validate());
    }

    public virtual bool Equals(ChannelDefinition? other) =>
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
            ChannelDefinitionStlMessage _ => 1,
            _ => -1,
        };
    }
}

sealed class ChannelDefinitionConverter : JsonConverter<ChannelDefinition>
{
    public override ChannelDefinition? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<ChannelDefinitionStlMessage>(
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

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinition value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// One message written in STL. Shared properties work on every channel that has the
/// feature; x_&lt;channel&gt; blocks hold features only one channel has. Channel
/// limits live in the descriptions, not in the shared properties, because they differ
/// per channel. Extension blocks do encode their channel's limits.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ChannelDefinitionStlMessage, ChannelDefinitionStlMessageFromRaw>)
)]
public sealed record class ChannelDefinitionStlMessage : JsonModel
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
    public required ApiEnum<string, ChannelDefinitionStlMessageStlVersion> StlVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ChannelDefinitionStlMessageStlVersion>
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
    public ChannelDefinitionStlMessageAuth? Auth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageAuth>("auth");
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
    public IReadOnlyList<ChannelDefinitionStlMessageButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<ChannelDefinitionStlMessageButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<ChannelDefinitionStlMessageButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public ChannelDefinitionStlMessageCard? Card
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageCard>("card");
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
    public ChannelDefinitionStlMessageCarousel? Carousel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageCarousel>("carousel");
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

    public ChannelDefinitionStlMessageContact? Contact
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageContact>("contact");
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
    public ApiEnum<string, ChannelDefinitionStlMessageFormat>? Format
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ChannelDefinitionStlMessageFormat>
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
    public ChannelDefinitionStlMessageLink? Link
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageLink>("link");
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
    public ChannelDefinitionStlMessageList? List
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageList>("list");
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

    public ChannelDefinitionStlMessageLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageLocation>("location");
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
    public IReadOnlyList<ChannelDefinitionStlMessageMedia>? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<ChannelDefinitionStlMessageMedia>
            >("media");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<ChannelDefinitionStlMessageMedia>?>(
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
    public ChannelDefinitionStlMessageOffer? Offer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageOffer>("offer");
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
    public ChannelDefinitionStlMessageTemplate? Template
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageTemplate>("template");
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

    public ChannelDefinitionStlMessage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessage(ChannelDefinitionStlMessage channelDefinitionStlMessage)
        : base(channelDefinitionStlMessage) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageFromRaw : IFromRawJson<ChannelDefinitionStlMessage>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessage.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: none (document). Usage: Read it first to choose the parsing
/// rules for the rest of the message. Never remove it.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageStlVersionConverter))]
public enum ChannelDefinitionStlMessageStlVersion
{
    V1_0,
}

sealed class ChannelDefinitionStlMessageStlVersionConverter
    : JsonConverter<ChannelDefinitionStlMessageStlVersion>
{
    public override ChannelDefinitionStlMessageStlVersion Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "1.0" => ChannelDefinitionStlMessageStlVersion.V1_0,
            _ => (ChannelDefinitionStlMessageStlVersion)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageStlVersion value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageStlVersion.V1_0 => "1.0",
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
        ChannelDefinitionStlMessageAuth,
        ChannelDefinitionStlMessageAuthFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageAuth : JsonModel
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
    public required ApiEnum<string, ChannelDefinitionStlMessageAuthMethod> Method
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ChannelDefinitionStlMessageAuthMethod>
            >("method");
        }
        init { this._rawData.Set("method", value); }
    }

    /// <summary>
    /// Aliases: Supported apps, Autofill apps. Group: Payments and authentication.
    /// Usage: Map it to WhatsApp's supported apps for a one-tap button. Needed for
    /// one-tap; other channels ignore it today.
    /// </summary>
    public IReadOnlyList<ChannelDefinitionStlMessageAuthApp>? Apps
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<ChannelDefinitionStlMessageAuthApp>
            >("apps");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<ChannelDefinitionStlMessageAuthApp>?>(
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
    public ApiEnum<string, ChannelDefinitionStlMessageAuthDelivery>? Delivery
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ChannelDefinitionStlMessageAuthDelivery>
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

    public ChannelDefinitionStlMessageAuth() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageAuth(
        ChannelDefinitionStlMessageAuth channelDefinitionStlMessageAuth
    )
        : base(channelDefinitionStlMessageAuth) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageAuth(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageAuth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageAuthFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageAuthFromRaw : IFromRawJson<ChannelDefinitionStlMessageAuth>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageAuth.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: OTP (otp). Group: Payments and authentication. Usage: Read it to choose
/// the kind of authentication; STL 1.0 has one-time codes only. Never remove it.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageAuthMethodConverter))]
public enum ChannelDefinitionStlMessageAuthMethod
{
    Otp,
}

sealed class ChannelDefinitionStlMessageAuthMethodConverter
    : JsonConverter<ChannelDefinitionStlMessageAuthMethod>
{
    public override ChannelDefinitionStlMessageAuthMethod Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "otp" => ChannelDefinitionStlMessageAuthMethod.Otp,
            _ => (ChannelDefinitionStlMessageAuthMethod)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageAuthMethod value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageAuthMethod.Otp => "otp",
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
        ChannelDefinitionStlMessageAuthApp,
        ChannelDefinitionStlMessageAuthAppFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageAuthApp : JsonModel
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

    public ChannelDefinitionStlMessageAuthApp() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageAuthApp(
        ChannelDefinitionStlMessageAuthApp channelDefinitionStlMessageAuthApp
    )
        : base(channelDefinitionStlMessageAuthApp) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageAuthApp(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageAuthApp(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageAuthAppFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageAuthApp FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageAuthAppFromRaw : IFromRawJson<ChannelDefinitionStlMessageAuthApp>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageAuthApp FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageAuthApp.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: OTP button; Copy code (copyCode); One-tap (oneTap). Group: Payments
/// and authentication. Usage: Map it to the WhatsApp authentication button type.
/// Let the recipient copy or autofill the code in one tap; drop it on channels without
/// code buttons.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageAuthDeliveryConverter))]
public enum ChannelDefinitionStlMessageAuthDelivery
{
    CopyCode,
    OneTap,
}

sealed class ChannelDefinitionStlMessageAuthDeliveryConverter
    : JsonConverter<ChannelDefinitionStlMessageAuthDelivery>
{
    public override ChannelDefinitionStlMessageAuthDelivery Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "copyCode" => ChannelDefinitionStlMessageAuthDelivery.CopyCode,
            "oneTap" => ChannelDefinitionStlMessageAuthDelivery.OneTap,
            _ => (ChannelDefinitionStlMessageAuthDelivery)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageAuthDelivery value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageAuthDelivery.CopyCode => "copyCode",
                ChannelDefinitionStlMessageAuthDelivery.OneTap => "oneTap",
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
        ChannelDefinitionStlMessageButton,
        ChannelDefinitionStlMessageButtonFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageButton : JsonModel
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
    public required ApiEnum<string, ChannelDefinitionStlMessageButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ChannelDefinitionStlMessageButtonType>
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
    public ChannelDefinitionStlMessageButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageButtonEvent>("event");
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

    public ChannelDefinitionStlMessageButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageButtonLocation>(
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
    public ApiEnum<string, ChannelDefinitionStlMessageButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ChannelDefinitionStlMessageButtonOpen>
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
    public ApiEnum<string, ChannelDefinitionStlMessageButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ChannelDefinitionStlMessageButtonSize>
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

    public ChannelDefinitionStlMessageButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageButton(
        ChannelDefinitionStlMessageButton channelDefinitionStlMessageButton
    )
        : base(channelDefinitionStlMessageButton) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageButton(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageButtonFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageButtonFromRaw : IFromRawJson<ChannelDefinitionStlMessageButton>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageButtonTypeConverter))]
public enum ChannelDefinitionStlMessageButtonType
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

sealed class ChannelDefinitionStlMessageButtonTypeConverter
    : JsonConverter<ChannelDefinitionStlMessageButtonType>
{
    public override ChannelDefinitionStlMessageButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => ChannelDefinitionStlMessageButtonType.Reply,
            "url" => ChannelDefinitionStlMessageButtonType.Url,
            "call" => ChannelDefinitionStlMessageButtonType.Call,
            "copyCode" => ChannelDefinitionStlMessageButtonType.CopyCode,
            "shareLocation" => ChannelDefinitionStlMessageButtonType.ShareLocation,
            "viewLocation" => ChannelDefinitionStlMessageButtonType.ViewLocation,
            "calendar" => ChannelDefinitionStlMessageButtonType.Calendar,
            "flow" => ChannelDefinitionStlMessageButtonType.Flow,
            _ => (ChannelDefinitionStlMessageButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageButtonType.Reply => "reply",
                ChannelDefinitionStlMessageButtonType.Url => "url",
                ChannelDefinitionStlMessageButtonType.Call => "call",
                ChannelDefinitionStlMessageButtonType.CopyCode => "copyCode",
                ChannelDefinitionStlMessageButtonType.ShareLocation => "shareLocation",
                ChannelDefinitionStlMessageButtonType.ViewLocation => "viewLocation",
                ChannelDefinitionStlMessageButtonType.Calendar => "calendar",
                ChannelDefinitionStlMessageButtonType.Flow => "flow",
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
        ChannelDefinitionStlMessageButtonEvent,
        ChannelDefinitionStlMessageButtonEventFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageButtonEvent : JsonModel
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

    public ChannelDefinitionStlMessageButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageButtonEvent(
        ChannelDefinitionStlMessageButtonEvent channelDefinitionStlMessageButtonEvent
    )
        : base(channelDefinitionStlMessageButtonEvent) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageButtonEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageButtonEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageButtonEventFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageButtonEventFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageButtonEvent>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ChannelDefinitionStlMessageButtonLocation,
        ChannelDefinitionStlMessageButtonLocationFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required ChannelDefinitionStlMessageButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ChannelDefinitionStlMessageButtonLocationLatitude>(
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
    public required ChannelDefinitionStlMessageButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ChannelDefinitionStlMessageButtonLocationLongitude>(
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

    public ChannelDefinitionStlMessageButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageButtonLocation(
        ChannelDefinitionStlMessageButtonLocation channelDefinitionStlMessageButtonLocation
    )
        : base(channelDefinitionStlMessageButtonLocation) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageButtonLocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageButtonLocationFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageButtonLocationFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageButtonLocation>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageButtonLocationLatitudeConverter))]
public record class ChannelDefinitionStlMessageButtonLocationLatitude : ModelBase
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

    public ChannelDefinitionStlMessageButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageButtonLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of ChannelDefinitionStlMessageButtonLocationLatitude"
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
                "Data did not match any variant of ChannelDefinitionStlMessageButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator ChannelDefinitionStlMessageButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator ChannelDefinitionStlMessageButtonLocationLatitude(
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
                "Data did not match any variant of ChannelDefinitionStlMessageButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(ChannelDefinitionStlMessageButtonLocationLatitude? other) =>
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

sealed class ChannelDefinitionStlMessageButtonLocationLatitudeConverter
    : JsonConverter<ChannelDefinitionStlMessageButtonLocationLatitude>
{
    public override ChannelDefinitionStlMessageButtonLocationLatitude? Read(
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
        ChannelDefinitionStlMessageButtonLocationLatitude value,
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
[JsonConverter(typeof(ChannelDefinitionStlMessageButtonLocationLongitudeConverter))]
public record class ChannelDefinitionStlMessageButtonLocationLongitude : ModelBase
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

    public ChannelDefinitionStlMessageButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageButtonLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of ChannelDefinitionStlMessageButtonLocationLongitude"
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
                "Data did not match any variant of ChannelDefinitionStlMessageButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator ChannelDefinitionStlMessageButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator ChannelDefinitionStlMessageButtonLocationLongitude(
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
                "Data did not match any variant of ChannelDefinitionStlMessageButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(ChannelDefinitionStlMessageButtonLocationLongitude? other) =>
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

sealed class ChannelDefinitionStlMessageButtonLocationLongitudeConverter
    : JsonConverter<ChannelDefinitionStlMessageButtonLocationLongitude>
{
    public override ChannelDefinitionStlMessageButtonLocationLongitude? Read(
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
        ChannelDefinitionStlMessageButtonLocationLongitude value,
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
[JsonConverter(typeof(ChannelDefinitionStlMessageButtonOpenConverter))]
public enum ChannelDefinitionStlMessageButtonOpen
{
    Browser,
    Webview,
}

sealed class ChannelDefinitionStlMessageButtonOpenConverter
    : JsonConverter<ChannelDefinitionStlMessageButtonOpen>
{
    public override ChannelDefinitionStlMessageButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => ChannelDefinitionStlMessageButtonOpen.Browser,
            "webview" => ChannelDefinitionStlMessageButtonOpen.Webview,
            _ => (ChannelDefinitionStlMessageButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageButtonOpen.Browser => "browser",
                ChannelDefinitionStlMessageButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(ChannelDefinitionStlMessageButtonSizeConverter))]
public enum ChannelDefinitionStlMessageButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class ChannelDefinitionStlMessageButtonSizeConverter
    : JsonConverter<ChannelDefinitionStlMessageButtonSize>
{
    public override ChannelDefinitionStlMessageButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => ChannelDefinitionStlMessageButtonSize.Full,
            "half" => ChannelDefinitionStlMessageButtonSize.Half,
            "tall" => ChannelDefinitionStlMessageButtonSize.Tall,
            _ => (ChannelDefinitionStlMessageButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageButtonSize.Full => "full",
                ChannelDefinitionStlMessageButtonSize.Half => "half",
                ChannelDefinitionStlMessageButtonSize.Tall => "tall",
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
        ChannelDefinitionStlMessageCard,
        ChannelDefinitionStlMessageCardFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageCard : JsonModel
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
    public IReadOnlyList<ChannelDefinitionStlMessageCardButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<ChannelDefinitionStlMessageCardButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<ChannelDefinitionStlMessageCardButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: Card layout. Group: Rich card. Usage: Map it to the RCS standalone
    /// card's orientation and media height. Arrange the card; drop it on every other channel.
    /// </summary>
    public ChannelDefinitionStlMessageCardLayout? Layout
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageCardLayout>("layout");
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

    public ChannelDefinitionStlMessageCardMedia? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageCardMedia>("media");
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

    public ChannelDefinitionStlMessageCard() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageCard(
        ChannelDefinitionStlMessageCard channelDefinitionStlMessageCard
    )
        : base(channelDefinitionStlMessageCard) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageCard(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageCard(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageCardFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageCardFromRaw : IFromRawJson<ChannelDefinitionStlMessageCard>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageCard.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ChannelDefinitionStlMessageCardButton,
        ChannelDefinitionStlMessageCardButtonFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageCardButton : JsonModel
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
    public required ApiEnum<string, ChannelDefinitionStlMessageCardButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ChannelDefinitionStlMessageCardButtonType>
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
    public ChannelDefinitionStlMessageCardButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageCardButtonEvent>(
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

    public ChannelDefinitionStlMessageCardButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageCardButtonLocation>(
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
    public ApiEnum<string, ChannelDefinitionStlMessageCardButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ChannelDefinitionStlMessageCardButtonOpen>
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
    public ApiEnum<string, ChannelDefinitionStlMessageCardButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ChannelDefinitionStlMessageCardButtonSize>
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

    public ChannelDefinitionStlMessageCardButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageCardButton(
        ChannelDefinitionStlMessageCardButton channelDefinitionStlMessageCardButton
    )
        : base(channelDefinitionStlMessageCardButton) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageCardButton(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageCardButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageCardButtonFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageCardButtonFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageCardButton>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageCardButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageCardButtonTypeConverter))]
public enum ChannelDefinitionStlMessageCardButtonType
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

sealed class ChannelDefinitionStlMessageCardButtonTypeConverter
    : JsonConverter<ChannelDefinitionStlMessageCardButtonType>
{
    public override ChannelDefinitionStlMessageCardButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => ChannelDefinitionStlMessageCardButtonType.Reply,
            "url" => ChannelDefinitionStlMessageCardButtonType.Url,
            "call" => ChannelDefinitionStlMessageCardButtonType.Call,
            "copyCode" => ChannelDefinitionStlMessageCardButtonType.CopyCode,
            "shareLocation" => ChannelDefinitionStlMessageCardButtonType.ShareLocation,
            "viewLocation" => ChannelDefinitionStlMessageCardButtonType.ViewLocation,
            "calendar" => ChannelDefinitionStlMessageCardButtonType.Calendar,
            "flow" => ChannelDefinitionStlMessageCardButtonType.Flow,
            _ => (ChannelDefinitionStlMessageCardButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageCardButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageCardButtonType.Reply => "reply",
                ChannelDefinitionStlMessageCardButtonType.Url => "url",
                ChannelDefinitionStlMessageCardButtonType.Call => "call",
                ChannelDefinitionStlMessageCardButtonType.CopyCode => "copyCode",
                ChannelDefinitionStlMessageCardButtonType.ShareLocation => "shareLocation",
                ChannelDefinitionStlMessageCardButtonType.ViewLocation => "viewLocation",
                ChannelDefinitionStlMessageCardButtonType.Calendar => "calendar",
                ChannelDefinitionStlMessageCardButtonType.Flow => "flow",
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
        ChannelDefinitionStlMessageCardButtonEvent,
        ChannelDefinitionStlMessageCardButtonEventFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageCardButtonEvent : JsonModel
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

    public ChannelDefinitionStlMessageCardButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageCardButtonEvent(
        ChannelDefinitionStlMessageCardButtonEvent channelDefinitionStlMessageCardButtonEvent
    )
        : base(channelDefinitionStlMessageCardButtonEvent) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageCardButtonEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageCardButtonEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageCardButtonEventFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageCardButtonEventFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageCardButtonEvent>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageCardButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ChannelDefinitionStlMessageCardButtonLocation,
        ChannelDefinitionStlMessageCardButtonLocationFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageCardButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required ChannelDefinitionStlMessageCardButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ChannelDefinitionStlMessageCardButtonLocationLatitude>(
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
    public required ChannelDefinitionStlMessageCardButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ChannelDefinitionStlMessageCardButtonLocationLongitude>(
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

    public ChannelDefinitionStlMessageCardButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageCardButtonLocation(
        ChannelDefinitionStlMessageCardButtonLocation channelDefinitionStlMessageCardButtonLocation
    )
        : base(channelDefinitionStlMessageCardButtonLocation) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageCardButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageCardButtonLocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageCardButtonLocationFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageCardButtonLocationFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageCardButtonLocation>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageCardButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageCardButtonLocationLatitudeConverter))]
public record class ChannelDefinitionStlMessageCardButtonLocationLatitude : ModelBase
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

    public ChannelDefinitionStlMessageCardButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageCardButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageCardButtonLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of ChannelDefinitionStlMessageCardButtonLocationLatitude"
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
                "Data did not match any variant of ChannelDefinitionStlMessageCardButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator ChannelDefinitionStlMessageCardButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator ChannelDefinitionStlMessageCardButtonLocationLatitude(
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
                "Data did not match any variant of ChannelDefinitionStlMessageCardButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(ChannelDefinitionStlMessageCardButtonLocationLatitude? other) =>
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

sealed class ChannelDefinitionStlMessageCardButtonLocationLatitudeConverter
    : JsonConverter<ChannelDefinitionStlMessageCardButtonLocationLatitude>
{
    public override ChannelDefinitionStlMessageCardButtonLocationLatitude? Read(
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
        ChannelDefinitionStlMessageCardButtonLocationLatitude value,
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
[JsonConverter(typeof(ChannelDefinitionStlMessageCardButtonLocationLongitudeConverter))]
public record class ChannelDefinitionStlMessageCardButtonLocationLongitude : ModelBase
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

    public ChannelDefinitionStlMessageCardButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageCardButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageCardButtonLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of ChannelDefinitionStlMessageCardButtonLocationLongitude"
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
                "Data did not match any variant of ChannelDefinitionStlMessageCardButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator ChannelDefinitionStlMessageCardButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator ChannelDefinitionStlMessageCardButtonLocationLongitude(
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
                "Data did not match any variant of ChannelDefinitionStlMessageCardButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(ChannelDefinitionStlMessageCardButtonLocationLongitude? other) =>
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

sealed class ChannelDefinitionStlMessageCardButtonLocationLongitudeConverter
    : JsonConverter<ChannelDefinitionStlMessageCardButtonLocationLongitude>
{
    public override ChannelDefinitionStlMessageCardButtonLocationLongitude? Read(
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
        ChannelDefinitionStlMessageCardButtonLocationLongitude value,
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
[JsonConverter(typeof(ChannelDefinitionStlMessageCardButtonOpenConverter))]
public enum ChannelDefinitionStlMessageCardButtonOpen
{
    Browser,
    Webview,
}

sealed class ChannelDefinitionStlMessageCardButtonOpenConverter
    : JsonConverter<ChannelDefinitionStlMessageCardButtonOpen>
{
    public override ChannelDefinitionStlMessageCardButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => ChannelDefinitionStlMessageCardButtonOpen.Browser,
            "webview" => ChannelDefinitionStlMessageCardButtonOpen.Webview,
            _ => (ChannelDefinitionStlMessageCardButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageCardButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageCardButtonOpen.Browser => "browser",
                ChannelDefinitionStlMessageCardButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(ChannelDefinitionStlMessageCardButtonSizeConverter))]
public enum ChannelDefinitionStlMessageCardButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class ChannelDefinitionStlMessageCardButtonSizeConverter
    : JsonConverter<ChannelDefinitionStlMessageCardButtonSize>
{
    public override ChannelDefinitionStlMessageCardButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => ChannelDefinitionStlMessageCardButtonSize.Full,
            "half" => ChannelDefinitionStlMessageCardButtonSize.Half,
            "tall" => ChannelDefinitionStlMessageCardButtonSize.Tall,
            _ => (ChannelDefinitionStlMessageCardButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageCardButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageCardButtonSize.Full => "full",
                ChannelDefinitionStlMessageCardButtonSize.Half => "half",
                ChannelDefinitionStlMessageCardButtonSize.Tall => "tall",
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
        ChannelDefinitionStlMessageCardLayout,
        ChannelDefinitionStlMessageCardLayoutFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageCardLayout : JsonModel
{
    /// <summary>
    /// Aliases: Media height. Group: Rich card. Usage: Map it to the RCS media height
    /// (short 112, medium 168, tall 264 DP). Size the card's media; drop it elsewhere.
    /// </summary>
    public ApiEnum<string, ChannelDefinitionStlMessageCardLayoutMediaHeight>? MediaHeight
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ChannelDefinitionStlMessageCardLayoutMediaHeight>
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
    public ApiEnum<string, ChannelDefinitionStlMessageCardLayoutOrientation>? Orientation
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ChannelDefinitionStlMessageCardLayoutOrientation>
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

    public ChannelDefinitionStlMessageCardLayout() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageCardLayout(
        ChannelDefinitionStlMessageCardLayout channelDefinitionStlMessageCardLayout
    )
        : base(channelDefinitionStlMessageCardLayout) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageCardLayout(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageCardLayout(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageCardLayoutFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageCardLayout FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageCardLayoutFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageCardLayout>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageCardLayout FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageCardLayout.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Media height. Group: Rich card. Usage: Map it to the RCS media height
/// (short 112, medium 168, tall 264 DP). Size the card's media; drop it elsewhere.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageCardLayoutMediaHeightConverter))]
public enum ChannelDefinitionStlMessageCardLayoutMediaHeight
{
    Short,
    Medium,
    Tall,
}

sealed class ChannelDefinitionStlMessageCardLayoutMediaHeightConverter
    : JsonConverter<ChannelDefinitionStlMessageCardLayoutMediaHeight>
{
    public override ChannelDefinitionStlMessageCardLayoutMediaHeight Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "short" => ChannelDefinitionStlMessageCardLayoutMediaHeight.Short,
            "medium" => ChannelDefinitionStlMessageCardLayoutMediaHeight.Medium,
            "tall" => ChannelDefinitionStlMessageCardLayoutMediaHeight.Tall,
            _ => (ChannelDefinitionStlMessageCardLayoutMediaHeight)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageCardLayoutMediaHeight value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageCardLayoutMediaHeight.Short => "short",
                ChannelDefinitionStlMessageCardLayoutMediaHeight.Medium => "medium",
                ChannelDefinitionStlMessageCardLayoutMediaHeight.Tall => "tall",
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
[JsonConverter(typeof(ChannelDefinitionStlMessageCardLayoutOrientationConverter))]
public enum ChannelDefinitionStlMessageCardLayoutOrientation
{
    Vertical,
    Horizontal,
}

sealed class ChannelDefinitionStlMessageCardLayoutOrientationConverter
    : JsonConverter<ChannelDefinitionStlMessageCardLayoutOrientation>
{
    public override ChannelDefinitionStlMessageCardLayoutOrientation Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "vertical" => ChannelDefinitionStlMessageCardLayoutOrientation.Vertical,
            "horizontal" => ChannelDefinitionStlMessageCardLayoutOrientation.Horizontal,
            _ => (ChannelDefinitionStlMessageCardLayoutOrientation)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageCardLayoutOrientation value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageCardLayoutOrientation.Vertical => "vertical",
                ChannelDefinitionStlMessageCardLayoutOrientation.Horizontal => "horizontal",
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
        ChannelDefinitionStlMessageCardMedia,
        ChannelDefinitionStlMessageCardMediaFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageCardMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, ChannelDefinitionStlMessageCardMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ChannelDefinitionStlMessageCardMediaType>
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
    public required ChannelDefinitionStlMessageCardMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ChannelDefinitionStlMessageCardMediaUrl>("url");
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

    public ChannelDefinitionStlMessageCardMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageCardMedia(
        ChannelDefinitionStlMessageCardMedia channelDefinitionStlMessageCardMedia
    )
        : base(channelDefinitionStlMessageCardMedia) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageCardMedia(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageCardMedia(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageCardMediaFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageCardMediaFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageCardMedia>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageCardMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageCardMediaTypeConverter))]
public enum ChannelDefinitionStlMessageCardMediaType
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

sealed class ChannelDefinitionStlMessageCardMediaTypeConverter
    : JsonConverter<ChannelDefinitionStlMessageCardMediaType>
{
    public override ChannelDefinitionStlMessageCardMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => ChannelDefinitionStlMessageCardMediaType.Image,
            "video" => ChannelDefinitionStlMessageCardMediaType.Video,
            "audio" => ChannelDefinitionStlMessageCardMediaType.Audio,
            "document" => ChannelDefinitionStlMessageCardMediaType.Document,
            "animation" => ChannelDefinitionStlMessageCardMediaType.Animation,
            "sticker" => ChannelDefinitionStlMessageCardMediaType.Sticker,
            "voice" => ChannelDefinitionStlMessageCardMediaType.Voice,
            "videoNote" => ChannelDefinitionStlMessageCardMediaType.VideoNote,
            "livePhoto" => ChannelDefinitionStlMessageCardMediaType.LivePhoto,
            _ => (ChannelDefinitionStlMessageCardMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageCardMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageCardMediaType.Image => "image",
                ChannelDefinitionStlMessageCardMediaType.Video => "video",
                ChannelDefinitionStlMessageCardMediaType.Audio => "audio",
                ChannelDefinitionStlMessageCardMediaType.Document => "document",
                ChannelDefinitionStlMessageCardMediaType.Animation => "animation",
                ChannelDefinitionStlMessageCardMediaType.Sticker => "sticker",
                ChannelDefinitionStlMessageCardMediaType.Voice => "voice",
                ChannelDefinitionStlMessageCardMediaType.VideoNote => "videoNote",
                ChannelDefinitionStlMessageCardMediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(ChannelDefinitionStlMessageCardMediaUrlConverter))]
public record class ChannelDefinitionStlMessageCardMediaUrl : ModelBase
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

    public ChannelDefinitionStlMessageCardMediaUrl(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageCardMediaUrl(JsonElement element)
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
                    "Data did not match any variant of ChannelDefinitionStlMessageCardMediaUrl"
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
                "Data did not match any variant of ChannelDefinitionStlMessageCardMediaUrl"
            ),
        };
    }

    public static implicit operator ChannelDefinitionStlMessageCardMediaUrl(JsonElement value) =>
        new(value);

    public static implicit operator ChannelDefinitionStlMessageCardMediaUrl(string value) =>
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
                "Data did not match any variant of ChannelDefinitionStlMessageCardMediaUrl"
            );
        }
    }

    public virtual bool Equals(ChannelDefinitionStlMessageCardMediaUrl? other) =>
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

sealed class ChannelDefinitionStlMessageCardMediaUrlConverter
    : JsonConverter<ChannelDefinitionStlMessageCardMediaUrl>
{
    public override ChannelDefinitionStlMessageCardMediaUrl? Read(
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
        ChannelDefinitionStlMessageCardMediaUrl value,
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
        ChannelDefinitionStlMessageCarousel,
        ChannelDefinitionStlMessageCarouselFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageCarousel : JsonModel
{
    /// <summary>
    /// Aliases: Cards. Group: Carousel. Usage: Map each item to one carousel card,
    /// in order. Show one swipeable card per item; past a channel's count (Viber
    /// 2–5), drop the last cards.
    /// </summary>
    public required IReadOnlyList<ChannelDefinitionStlMessageCarouselCard> Cards
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ChannelDefinitionStlMessageCarouselCard>
            >("cards");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ChannelDefinitionStlMessageCarouselCard>>(
                "cards",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: Card width. Group: Carousel. Usage: Map it to the RCS carousel card
    /// width (small 180 DP, medium 296 DP). Size the cards; drop it on every other channel.
    /// </summary>
    public ApiEnum<string, ChannelDefinitionStlMessageCarouselWidth>? Width
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ChannelDefinitionStlMessageCarouselWidth>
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

    public ChannelDefinitionStlMessageCarousel() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageCarousel(
        ChannelDefinitionStlMessageCarousel channelDefinitionStlMessageCarousel
    )
        : base(channelDefinitionStlMessageCarousel) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageCarousel(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageCarousel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageCarouselFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageCarousel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageCarousel(
        IReadOnlyList<ChannelDefinitionStlMessageCarouselCard> cards
    )
        : this()
    {
        this.Cards = cards;
    }
}

class ChannelDefinitionStlMessageCarouselFromRaw : IFromRawJson<ChannelDefinitionStlMessageCarousel>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageCarousel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageCarousel.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ChannelDefinitionStlMessageCarouselCard,
        ChannelDefinitionStlMessageCarouselCardFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageCarouselCard : JsonModel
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
    public IReadOnlyList<ChannelDefinitionStlMessageCarouselCardButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<ChannelDefinitionStlMessageCarouselCardButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<ChannelDefinitionStlMessageCarouselCardButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public ChannelDefinitionStlMessageCarouselCardMedia? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageCarouselCardMedia>(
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

    public ChannelDefinitionStlMessageCarouselCard() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageCarouselCard(
        ChannelDefinitionStlMessageCarouselCard channelDefinitionStlMessageCarouselCard
    )
        : base(channelDefinitionStlMessageCarouselCard) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageCarouselCard(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageCarouselCard(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageCarouselCardFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageCarouselCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageCarouselCardFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageCarouselCard>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageCarouselCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageCarouselCard.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ChannelDefinitionStlMessageCarouselCardButton,
        ChannelDefinitionStlMessageCarouselCardButtonFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageCarouselCardButton : JsonModel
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
    public required ApiEnum<string, ChannelDefinitionStlMessageCarouselCardButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ChannelDefinitionStlMessageCarouselCardButtonType>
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
    public ChannelDefinitionStlMessageCarouselCardButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageCarouselCardButtonEvent>(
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

    public ChannelDefinitionStlMessageCarouselCardButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageCarouselCardButtonLocation>(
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
    public ApiEnum<string, ChannelDefinitionStlMessageCarouselCardButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ChannelDefinitionStlMessageCarouselCardButtonOpen>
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
    public ApiEnum<string, ChannelDefinitionStlMessageCarouselCardButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ChannelDefinitionStlMessageCarouselCardButtonSize>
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

    public ChannelDefinitionStlMessageCarouselCardButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageCarouselCardButton(
        ChannelDefinitionStlMessageCarouselCardButton channelDefinitionStlMessageCarouselCardButton
    )
        : base(channelDefinitionStlMessageCarouselCardButton) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageCarouselCardButton(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageCarouselCardButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageCarouselCardButtonFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageCarouselCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageCarouselCardButtonFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageCarouselCardButton>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageCarouselCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageCarouselCardButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageCarouselCardButtonTypeConverter))]
public enum ChannelDefinitionStlMessageCarouselCardButtonType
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

sealed class ChannelDefinitionStlMessageCarouselCardButtonTypeConverter
    : JsonConverter<ChannelDefinitionStlMessageCarouselCardButtonType>
{
    public override ChannelDefinitionStlMessageCarouselCardButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => ChannelDefinitionStlMessageCarouselCardButtonType.Reply,
            "url" => ChannelDefinitionStlMessageCarouselCardButtonType.Url,
            "call" => ChannelDefinitionStlMessageCarouselCardButtonType.Call,
            "copyCode" => ChannelDefinitionStlMessageCarouselCardButtonType.CopyCode,
            "shareLocation" => ChannelDefinitionStlMessageCarouselCardButtonType.ShareLocation,
            "viewLocation" => ChannelDefinitionStlMessageCarouselCardButtonType.ViewLocation,
            "calendar" => ChannelDefinitionStlMessageCarouselCardButtonType.Calendar,
            "flow" => ChannelDefinitionStlMessageCarouselCardButtonType.Flow,
            _ => (ChannelDefinitionStlMessageCarouselCardButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageCarouselCardButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageCarouselCardButtonType.Reply => "reply",
                ChannelDefinitionStlMessageCarouselCardButtonType.Url => "url",
                ChannelDefinitionStlMessageCarouselCardButtonType.Call => "call",
                ChannelDefinitionStlMessageCarouselCardButtonType.CopyCode => "copyCode",
                ChannelDefinitionStlMessageCarouselCardButtonType.ShareLocation => "shareLocation",
                ChannelDefinitionStlMessageCarouselCardButtonType.ViewLocation => "viewLocation",
                ChannelDefinitionStlMessageCarouselCardButtonType.Calendar => "calendar",
                ChannelDefinitionStlMessageCarouselCardButtonType.Flow => "flow",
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
        ChannelDefinitionStlMessageCarouselCardButtonEvent,
        ChannelDefinitionStlMessageCarouselCardButtonEventFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageCarouselCardButtonEvent : JsonModel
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

    public ChannelDefinitionStlMessageCarouselCardButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageCarouselCardButtonEvent(
        ChannelDefinitionStlMessageCarouselCardButtonEvent channelDefinitionStlMessageCarouselCardButtonEvent
    )
        : base(channelDefinitionStlMessageCarouselCardButtonEvent) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageCarouselCardButtonEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageCarouselCardButtonEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageCarouselCardButtonEventFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageCarouselCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageCarouselCardButtonEventFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageCarouselCardButtonEvent>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageCarouselCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageCarouselCardButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ChannelDefinitionStlMessageCarouselCardButtonLocation,
        ChannelDefinitionStlMessageCarouselCardButtonLocationFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageCarouselCardButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude>(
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
    public required ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude>(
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

    public ChannelDefinitionStlMessageCarouselCardButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageCarouselCardButtonLocation(
        ChannelDefinitionStlMessageCarouselCardButtonLocation channelDefinitionStlMessageCarouselCardButtonLocation
    )
        : base(channelDefinitionStlMessageCarouselCardButtonLocation) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageCarouselCardButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageCarouselCardButtonLocation(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageCarouselCardButtonLocationFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageCarouselCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageCarouselCardButtonLocationFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageCarouselCardButtonLocation>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageCarouselCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageCarouselCardButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageCarouselCardButtonLocationLatitudeConverter))]
public record class ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude : ModelBase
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

    public ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude"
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
                "Data did not match any variant of ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude(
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
                "Data did not match any variant of ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(
        ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude? other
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

sealed class ChannelDefinitionStlMessageCarouselCardButtonLocationLatitudeConverter
    : JsonConverter<ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude>
{
    public override ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude? Read(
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
        ChannelDefinitionStlMessageCarouselCardButtonLocationLatitude value,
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
[JsonConverter(typeof(ChannelDefinitionStlMessageCarouselCardButtonLocationLongitudeConverter))]
public record class ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude : ModelBase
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

    public ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude"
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
                "Data did not match any variant of ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude(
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
                "Data did not match any variant of ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(
        ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude? other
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

sealed class ChannelDefinitionStlMessageCarouselCardButtonLocationLongitudeConverter
    : JsonConverter<ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude>
{
    public override ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude? Read(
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
        ChannelDefinitionStlMessageCarouselCardButtonLocationLongitude value,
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
[JsonConverter(typeof(ChannelDefinitionStlMessageCarouselCardButtonOpenConverter))]
public enum ChannelDefinitionStlMessageCarouselCardButtonOpen
{
    Browser,
    Webview,
}

sealed class ChannelDefinitionStlMessageCarouselCardButtonOpenConverter
    : JsonConverter<ChannelDefinitionStlMessageCarouselCardButtonOpen>
{
    public override ChannelDefinitionStlMessageCarouselCardButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => ChannelDefinitionStlMessageCarouselCardButtonOpen.Browser,
            "webview" => ChannelDefinitionStlMessageCarouselCardButtonOpen.Webview,
            _ => (ChannelDefinitionStlMessageCarouselCardButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageCarouselCardButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageCarouselCardButtonOpen.Browser => "browser",
                ChannelDefinitionStlMessageCarouselCardButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(ChannelDefinitionStlMessageCarouselCardButtonSizeConverter))]
public enum ChannelDefinitionStlMessageCarouselCardButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class ChannelDefinitionStlMessageCarouselCardButtonSizeConverter
    : JsonConverter<ChannelDefinitionStlMessageCarouselCardButtonSize>
{
    public override ChannelDefinitionStlMessageCarouselCardButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => ChannelDefinitionStlMessageCarouselCardButtonSize.Full,
            "half" => ChannelDefinitionStlMessageCarouselCardButtonSize.Half,
            "tall" => ChannelDefinitionStlMessageCarouselCardButtonSize.Tall,
            _ => (ChannelDefinitionStlMessageCarouselCardButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageCarouselCardButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageCarouselCardButtonSize.Full => "full",
                ChannelDefinitionStlMessageCarouselCardButtonSize.Half => "half",
                ChannelDefinitionStlMessageCarouselCardButtonSize.Tall => "tall",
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
        ChannelDefinitionStlMessageCarouselCardMedia,
        ChannelDefinitionStlMessageCarouselCardMediaFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageCarouselCardMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, ChannelDefinitionStlMessageCarouselCardMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ChannelDefinitionStlMessageCarouselCardMediaType>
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
    public required ChannelDefinitionStlMessageCarouselCardMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ChannelDefinitionStlMessageCarouselCardMediaUrl>(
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

    public ChannelDefinitionStlMessageCarouselCardMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageCarouselCardMedia(
        ChannelDefinitionStlMessageCarouselCardMedia channelDefinitionStlMessageCarouselCardMedia
    )
        : base(channelDefinitionStlMessageCarouselCardMedia) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageCarouselCardMedia(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageCarouselCardMedia(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageCarouselCardMediaFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageCarouselCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageCarouselCardMediaFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageCarouselCardMedia>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageCarouselCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageCarouselCardMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageCarouselCardMediaTypeConverter))]
public enum ChannelDefinitionStlMessageCarouselCardMediaType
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

sealed class ChannelDefinitionStlMessageCarouselCardMediaTypeConverter
    : JsonConverter<ChannelDefinitionStlMessageCarouselCardMediaType>
{
    public override ChannelDefinitionStlMessageCarouselCardMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => ChannelDefinitionStlMessageCarouselCardMediaType.Image,
            "video" => ChannelDefinitionStlMessageCarouselCardMediaType.Video,
            "audio" => ChannelDefinitionStlMessageCarouselCardMediaType.Audio,
            "document" => ChannelDefinitionStlMessageCarouselCardMediaType.Document,
            "animation" => ChannelDefinitionStlMessageCarouselCardMediaType.Animation,
            "sticker" => ChannelDefinitionStlMessageCarouselCardMediaType.Sticker,
            "voice" => ChannelDefinitionStlMessageCarouselCardMediaType.Voice,
            "videoNote" => ChannelDefinitionStlMessageCarouselCardMediaType.VideoNote,
            "livePhoto" => ChannelDefinitionStlMessageCarouselCardMediaType.LivePhoto,
            _ => (ChannelDefinitionStlMessageCarouselCardMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageCarouselCardMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageCarouselCardMediaType.Image => "image",
                ChannelDefinitionStlMessageCarouselCardMediaType.Video => "video",
                ChannelDefinitionStlMessageCarouselCardMediaType.Audio => "audio",
                ChannelDefinitionStlMessageCarouselCardMediaType.Document => "document",
                ChannelDefinitionStlMessageCarouselCardMediaType.Animation => "animation",
                ChannelDefinitionStlMessageCarouselCardMediaType.Sticker => "sticker",
                ChannelDefinitionStlMessageCarouselCardMediaType.Voice => "voice",
                ChannelDefinitionStlMessageCarouselCardMediaType.VideoNote => "videoNote",
                ChannelDefinitionStlMessageCarouselCardMediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(ChannelDefinitionStlMessageCarouselCardMediaUrlConverter))]
public record class ChannelDefinitionStlMessageCarouselCardMediaUrl : ModelBase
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

    public ChannelDefinitionStlMessageCarouselCardMediaUrl(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageCarouselCardMediaUrl(JsonElement element)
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
                    "Data did not match any variant of ChannelDefinitionStlMessageCarouselCardMediaUrl"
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
                "Data did not match any variant of ChannelDefinitionStlMessageCarouselCardMediaUrl"
            ),
        };
    }

    public static implicit operator ChannelDefinitionStlMessageCarouselCardMediaUrl(
        JsonElement value
    ) => new(value);

    public static implicit operator ChannelDefinitionStlMessageCarouselCardMediaUrl(string value) =>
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
                "Data did not match any variant of ChannelDefinitionStlMessageCarouselCardMediaUrl"
            );
        }
    }

    public virtual bool Equals(ChannelDefinitionStlMessageCarouselCardMediaUrl? other) =>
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

sealed class ChannelDefinitionStlMessageCarouselCardMediaUrlConverter
    : JsonConverter<ChannelDefinitionStlMessageCarouselCardMediaUrl>
{
    public override ChannelDefinitionStlMessageCarouselCardMediaUrl? Read(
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
        ChannelDefinitionStlMessageCarouselCardMediaUrl value,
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
[JsonConverter(typeof(ChannelDefinitionStlMessageCarouselWidthConverter))]
public enum ChannelDefinitionStlMessageCarouselWidth
{
    Small,
    Medium,
}

sealed class ChannelDefinitionStlMessageCarouselWidthConverter
    : JsonConverter<ChannelDefinitionStlMessageCarouselWidth>
{
    public override ChannelDefinitionStlMessageCarouselWidth Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "small" => ChannelDefinitionStlMessageCarouselWidth.Small,
            "medium" => ChannelDefinitionStlMessageCarouselWidth.Medium,
            _ => (ChannelDefinitionStlMessageCarouselWidth)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageCarouselWidth value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageCarouselWidth.Small => "small",
                ChannelDefinitionStlMessageCarouselWidth.Medium => "medium",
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
        ChannelDefinitionStlMessageContact,
        ChannelDefinitionStlMessageContactFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageContact : JsonModel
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

    public ChannelDefinitionStlMessageContact() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageContact(
        ChannelDefinitionStlMessageContact channelDefinitionStlMessageContact
    )
        : base(channelDefinitionStlMessageContact) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageContact(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageContact(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageContactFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageContact FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageContact(string name)
        : this()
    {
        this.Name = name;
    }
}

class ChannelDefinitionStlMessageContactFromRaw : IFromRawJson<ChannelDefinitionStlMessageContact>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageContact FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageContact.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Formatting; Markdown (markdown). Group: Text formatting. Usage: Read
/// it to turn STL marks in the text into the channel's markup. Where a channel has
/// no formatting, strip the marks and keep the words; a good candidate to simplify
/// to plain.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageFormatConverter))]
public enum ChannelDefinitionStlMessageFormat
{
    Plain,
    Markdown,
}

sealed class ChannelDefinitionStlMessageFormatConverter
    : JsonConverter<ChannelDefinitionStlMessageFormat>
{
    public override ChannelDefinitionStlMessageFormat Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "plain" => ChannelDefinitionStlMessageFormat.Plain,
            "markdown" => ChannelDefinitionStlMessageFormat.Markdown,
            _ => (ChannelDefinitionStlMessageFormat)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageFormat value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageFormat.Plain => "plain",
                ChannelDefinitionStlMessageFormat.Markdown => "markdown",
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
        ChannelDefinitionStlMessageLink,
        ChannelDefinitionStlMessageLinkFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageLink : JsonModel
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

    public ChannelDefinitionStlMessageLink() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageLink(
        ChannelDefinitionStlMessageLink channelDefinitionStlMessageLink
    )
        : base(channelDefinitionStlMessageLink) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageLink(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageLink(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageLinkFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageLink FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageLink(string url)
        : this()
    {
        this.Url = url;
    }
}

class ChannelDefinitionStlMessageLinkFromRaw : IFromRawJson<ChannelDefinitionStlMessageLink>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageLink FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageLink.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: List message, List picker. Group: Lists and pickers. Usage: Map it to
/// the Viber list message or the Apple list picker; the body is the list's prompt.
/// Let the recipient pick from a menu; elsewhere a good candidate to simplify into
/// reply buttons or numbered lines in the body.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ChannelDefinitionStlMessageList,
        ChannelDefinitionStlMessageListFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageList : JsonModel
{
    /// <summary>
    /// Aliases: Sections. Group: Lists and pickers. Usage: Map each item to an Apple
    /// list picker section; Viber takes one section. Group the options; merge them
    /// into one section where a channel has no sections.
    /// </summary>
    public required IReadOnlyList<ChannelDefinitionStlMessageListSection> Sections
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ChannelDefinitionStlMessageListSection>
            >("sections");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ChannelDefinitionStlMessageListSection>>(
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

    public ChannelDefinitionStlMessageList() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageList(
        ChannelDefinitionStlMessageList channelDefinitionStlMessageList
    )
        : base(channelDefinitionStlMessageList) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageList(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageList(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageListFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageList FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageList(
        IReadOnlyList<ChannelDefinitionStlMessageListSection> sections
    )
        : this()
    {
        this.Sections = sections;
    }
}

class ChannelDefinitionStlMessageListFromRaw : IFromRawJson<ChannelDefinitionStlMessageList>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageList FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageList.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ChannelDefinitionStlMessageListSection,
        ChannelDefinitionStlMessageListSectionFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageListSection : JsonModel
{
    /// <summary>
    /// Aliases: Selectable replies, Items. Group: Lists and pickers. Usage: Map
    /// each item to one list option. Show the options to pick from; past a channel's
    /// count (Viber 2–5), drop the last items.
    /// </summary>
    public required IReadOnlyList<ChannelDefinitionStlMessageListSectionItem> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ChannelDefinitionStlMessageListSectionItem>
            >("items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ChannelDefinitionStlMessageListSectionItem>>(
                "items",
                ImmutableArray.ToImmutableArray(value)
            );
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

    public ChannelDefinitionStlMessageListSection() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageListSection(
        ChannelDefinitionStlMessageListSection channelDefinitionStlMessageListSection
    )
        : base(channelDefinitionStlMessageListSection) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageListSection(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageListSection(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageListSectionFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageListSection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageListSection(
        IReadOnlyList<ChannelDefinitionStlMessageListSectionItem> items
    )
        : this()
    {
        this.Items = items;
    }
}

class ChannelDefinitionStlMessageListSectionFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageListSection>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageListSection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageListSection.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ChannelDefinitionStlMessageListSectionItem,
        ChannelDefinitionStlMessageListSectionItemFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageListSectionItem : JsonModel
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

    public ChannelDefinitionStlMessageListSectionItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageListSectionItem(
        ChannelDefinitionStlMessageListSectionItem channelDefinitionStlMessageListSectionItem
    )
        : base(channelDefinitionStlMessageListSectionItem) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageListSectionItem(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageListSectionItem(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageListSectionItemFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageListSectionItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageListSectionItemFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageListSectionItem>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageListSectionItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageListSectionItem.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ChannelDefinitionStlMessageLocation,
        ChannelDefinitionStlMessageLocationFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required ChannelDefinitionStlMessageLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ChannelDefinitionStlMessageLocationLatitude>(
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
    public required ChannelDefinitionStlMessageLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ChannelDefinitionStlMessageLocationLongitude>(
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

    public ChannelDefinitionStlMessageLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageLocation(
        ChannelDefinitionStlMessageLocation channelDefinitionStlMessageLocation
    )
        : base(channelDefinitionStlMessageLocation) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageLocation(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageLocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageLocationFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageLocationFromRaw : IFromRawJson<ChannelDefinitionStlMessageLocation>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageLocationLatitudeConverter))]
public record class ChannelDefinitionStlMessageLocationLatitude : ModelBase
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

    public ChannelDefinitionStlMessageLocationLatitude(double value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageLocationLatitude(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of ChannelDefinitionStlMessageLocationLatitude"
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
                "Data did not match any variant of ChannelDefinitionStlMessageLocationLatitude"
            ),
        };
    }

    public static implicit operator ChannelDefinitionStlMessageLocationLatitude(double value) =>
        new(value);

    public static implicit operator ChannelDefinitionStlMessageLocationLatitude(string value) =>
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
                "Data did not match any variant of ChannelDefinitionStlMessageLocationLatitude"
            );
        }
    }

    public virtual bool Equals(ChannelDefinitionStlMessageLocationLatitude? other) =>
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

sealed class ChannelDefinitionStlMessageLocationLatitudeConverter
    : JsonConverter<ChannelDefinitionStlMessageLocationLatitude>
{
    public override ChannelDefinitionStlMessageLocationLatitude? Read(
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
        ChannelDefinitionStlMessageLocationLatitude value,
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
[JsonConverter(typeof(ChannelDefinitionStlMessageLocationLongitudeConverter))]
public record class ChannelDefinitionStlMessageLocationLongitude : ModelBase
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

    public ChannelDefinitionStlMessageLocationLongitude(double value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageLocationLongitude(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of ChannelDefinitionStlMessageLocationLongitude"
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
                "Data did not match any variant of ChannelDefinitionStlMessageLocationLongitude"
            ),
        };
    }

    public static implicit operator ChannelDefinitionStlMessageLocationLongitude(double value) =>
        new(value);

    public static implicit operator ChannelDefinitionStlMessageLocationLongitude(string value) =>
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
                "Data did not match any variant of ChannelDefinitionStlMessageLocationLongitude"
            );
        }
    }

    public virtual bool Equals(ChannelDefinitionStlMessageLocationLongitude? other) =>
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

sealed class ChannelDefinitionStlMessageLocationLongitudeConverter
    : JsonConverter<ChannelDefinitionStlMessageLocationLongitude>
{
    public override ChannelDefinitionStlMessageLocationLongitude? Read(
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
        ChannelDefinitionStlMessageLocationLongitude value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        ChannelDefinitionStlMessageMedia,
        ChannelDefinitionStlMessageMediaFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, ChannelDefinitionStlMessageMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ChannelDefinitionStlMessageMediaType>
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
    public required ChannelDefinitionStlMessageMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ChannelDefinitionStlMessageMediaUrl>("url");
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

    public ChannelDefinitionStlMessageMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageMedia(
        ChannelDefinitionStlMessageMedia channelDefinitionStlMessageMedia
    )
        : base(channelDefinitionStlMessageMedia) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageMedia(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageMedia(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageMediaFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageMediaFromRaw : IFromRawJson<ChannelDefinitionStlMessageMedia>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageMediaTypeConverter))]
public enum ChannelDefinitionStlMessageMediaType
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

sealed class ChannelDefinitionStlMessageMediaTypeConverter
    : JsonConverter<ChannelDefinitionStlMessageMediaType>
{
    public override ChannelDefinitionStlMessageMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => ChannelDefinitionStlMessageMediaType.Image,
            "video" => ChannelDefinitionStlMessageMediaType.Video,
            "audio" => ChannelDefinitionStlMessageMediaType.Audio,
            "document" => ChannelDefinitionStlMessageMediaType.Document,
            "animation" => ChannelDefinitionStlMessageMediaType.Animation,
            "sticker" => ChannelDefinitionStlMessageMediaType.Sticker,
            "voice" => ChannelDefinitionStlMessageMediaType.Voice,
            "videoNote" => ChannelDefinitionStlMessageMediaType.VideoNote,
            "livePhoto" => ChannelDefinitionStlMessageMediaType.LivePhoto,
            _ => (ChannelDefinitionStlMessageMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageMediaType.Image => "image",
                ChannelDefinitionStlMessageMediaType.Video => "video",
                ChannelDefinitionStlMessageMediaType.Audio => "audio",
                ChannelDefinitionStlMessageMediaType.Document => "document",
                ChannelDefinitionStlMessageMediaType.Animation => "animation",
                ChannelDefinitionStlMessageMediaType.Sticker => "sticker",
                ChannelDefinitionStlMessageMediaType.Voice => "voice",
                ChannelDefinitionStlMessageMediaType.VideoNote => "videoNote",
                ChannelDefinitionStlMessageMediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(ChannelDefinitionStlMessageMediaUrlConverter))]
public record class ChannelDefinitionStlMessageMediaUrl : ModelBase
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

    public ChannelDefinitionStlMessageMediaUrl(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageMediaUrl(JsonElement element)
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
                    "Data did not match any variant of ChannelDefinitionStlMessageMediaUrl"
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
                "Data did not match any variant of ChannelDefinitionStlMessageMediaUrl"
            ),
        };
    }

    public static implicit operator ChannelDefinitionStlMessageMediaUrl(JsonElement value) =>
        new(value);

    public static implicit operator ChannelDefinitionStlMessageMediaUrl(string value) => new(value);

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
                "Data did not match any variant of ChannelDefinitionStlMessageMediaUrl"
            );
        }
    }

    public virtual bool Equals(ChannelDefinitionStlMessageMediaUrl? other) =>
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

sealed class ChannelDefinitionStlMessageMediaUrlConverter
    : JsonConverter<ChannelDefinitionStlMessageMediaUrl>
{
    public override ChannelDefinitionStlMessageMediaUrl? Read(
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
        ChannelDefinitionStlMessageMediaUrl value,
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
        ChannelDefinitionStlMessageOffer,
        ChannelDefinitionStlMessageOfferFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageOffer : JsonModel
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
    public ChannelDefinitionStlMessageOfferExpiry? Expiry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelDefinitionStlMessageOfferExpiry>("expiry");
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

    public ChannelDefinitionStlMessageOffer() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageOffer(
        ChannelDefinitionStlMessageOffer channelDefinitionStlMessageOffer
    )
        : base(channelDefinitionStlMessageOffer) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageOffer(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageOffer(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageOfferFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageOffer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageOfferFromRaw : IFromRawJson<ChannelDefinitionStlMessageOffer>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageOffer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageOffer.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Expiry date. Group: Commerce and offers. Usage: Map it to the offer's
/// expiry date. Say when the offer ends. May be a variable ({{name}}) filled with
/// an ISO 8601 date-time per send. Required unless countdown is false.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageOfferExpiryConverter))]
public record class ChannelDefinitionStlMessageOfferExpiry : ModelBase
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

    public ChannelDefinitionStlMessageOfferExpiry(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinitionStlMessageOfferExpiry(JsonElement element)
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
                    "Data did not match any variant of ChannelDefinitionStlMessageOfferExpiry"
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
                "Data did not match any variant of ChannelDefinitionStlMessageOfferExpiry"
            ),
        };
    }

    public static implicit operator ChannelDefinitionStlMessageOfferExpiry(JsonElement value) =>
        new(value);

    public static implicit operator ChannelDefinitionStlMessageOfferExpiry(string value) =>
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
                "Data did not match any variant of ChannelDefinitionStlMessageOfferExpiry"
            );
        }
    }

    public virtual bool Equals(ChannelDefinitionStlMessageOfferExpiry? other) =>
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

sealed class ChannelDefinitionStlMessageOfferExpiryConverter
    : JsonConverter<ChannelDefinitionStlMessageOfferExpiry>
{
    public override ChannelDefinitionStlMessageOfferExpiry? Read(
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
        ChannelDefinitionStlMessageOfferExpiry value,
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
        ChannelDefinitionStlMessageTemplate,
        ChannelDefinitionStlMessageTemplateFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageTemplate : JsonModel
{
    /// <summary>
    /// Aliases: Template category. Group: Approved templates and free-form messages.
    /// Usage: Map it to the template category for review, and check category-only
    /// features against it (a carousel is marketing only; a location header is utility
    /// and marketing only). Drop it on free-form channels.
    /// </summary>
    public ApiEnum<string, ChannelDefinitionStlMessageTemplateCategory>? Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ChannelDefinitionStlMessageTemplateCategory>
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
    public IReadOnlyDictionary<string, ChannelDefinitionStlMessageTemplateVariablesItem>? Variables
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                FrozenDictionary<string, ChannelDefinitionStlMessageTemplateVariablesItem>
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
                ChannelDefinitionStlMessageTemplateVariablesItem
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

    public ChannelDefinitionStlMessageTemplate() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageTemplate(
        ChannelDefinitionStlMessageTemplate channelDefinitionStlMessageTemplate
    )
        : base(channelDefinitionStlMessageTemplate) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageTemplate(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageTemplate(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageTemplateFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelDefinitionStlMessageTemplateFromRaw : IFromRawJson<ChannelDefinitionStlMessageTemplate>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageTemplate.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Template category. Group: Approved templates and free-form messages.
/// Usage: Map it to the template category for review, and check category-only features
/// against it (a carousel is marketing only; a location header is utility and marketing
/// only). Drop it on free-form channels.
/// </summary>
[JsonConverter(typeof(ChannelDefinitionStlMessageTemplateCategoryConverter))]
public enum ChannelDefinitionStlMessageTemplateCategory
{
    Marketing,
    Utility,
    Authentication,
}

sealed class ChannelDefinitionStlMessageTemplateCategoryConverter
    : JsonConverter<ChannelDefinitionStlMessageTemplateCategory>
{
    public override ChannelDefinitionStlMessageTemplateCategory Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "marketing" => ChannelDefinitionStlMessageTemplateCategory.Marketing,
            "utility" => ChannelDefinitionStlMessageTemplateCategory.Utility,
            "authentication" => ChannelDefinitionStlMessageTemplateCategory.Authentication,
            _ => (ChannelDefinitionStlMessageTemplateCategory)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelDefinitionStlMessageTemplateCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ChannelDefinitionStlMessageTemplateCategory.Marketing => "marketing",
                ChannelDefinitionStlMessageTemplateCategory.Utility => "utility",
                ChannelDefinitionStlMessageTemplateCategory.Authentication => "authentication",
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
        ChannelDefinitionStlMessageTemplateVariablesItem,
        ChannelDefinitionStlMessageTemplateVariablesItemFromRaw
    >)
)]
public sealed record class ChannelDefinitionStlMessageTemplateVariablesItem : JsonModel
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

    public ChannelDefinitionStlMessageTemplateVariablesItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageTemplateVariablesItem(
        ChannelDefinitionStlMessageTemplateVariablesItem channelDefinitionStlMessageTemplateVariablesItem
    )
        : base(channelDefinitionStlMessageTemplateVariablesItem) { }
#pragma warning restore CS8618

    public ChannelDefinitionStlMessageTemplateVariablesItem(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelDefinitionStlMessageTemplateVariablesItem(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelDefinitionStlMessageTemplateVariablesItemFromRaw.FromRawUnchecked"/>
    public static ChannelDefinitionStlMessageTemplateVariablesItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ChannelDefinitionStlMessageTemplateVariablesItem(string example)
        : this()
    {
        this.Example = example;
    }
}

class ChannelDefinitionStlMessageTemplateVariablesItemFromRaw
    : IFromRawJson<ChannelDefinitionStlMessageTemplateVariablesItem>
{
    /// <inheritdoc/>
    public ChannelDefinitionStlMessageTemplateVariablesItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ChannelDefinitionStlMessageTemplateVariablesItem.FromRawUnchecked(rawData);
}

/// <summary>
/// The review of one version of a template on one channel.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Channel, ChannelFromRaw>))]
public sealed record class Channel : JsonModel
{
    /// <summary>
    /// The channel: sms, whatsapp, rcs or mms
    /// </summary>
    public string? ChannelValue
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
    /// Whether this is the version the channel sends, when it sends: approved there
    /// and not stopped by Meta. Whether the account can send on the channel (an active
    /// sender) is not part of it
    /// </summary>
    public bool? Live
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("live");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("live", value);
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
    /// PENDING, APPROVED, REJECTED, REVOKED when an approval was withdrawn, SUPERSEDED
    /// when a newer version replaced it before a decision, or the state WhatsApp
    /// reports for the template (PAUSED, DISABLED, DELETED and the like)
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
    /// When the channel was decided, or submitted while it is in review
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
        _ = this.ChannelValue;
        _ = this.Live;
        _ = this.Reason;
        _ = this.Status;
        _ = this.UpdatedAt;
    }

    public Channel() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Channel(Channel channel)
        : base(channel) { }
#pragma warning restore CS8618

    public Channel(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Channel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ChannelFromRaw.FromRawUnchecked"/>
    public static Channel FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ChannelFromRaw : IFromRawJson<Channel>
{
    /// <inheritdoc/>
    public Channel FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Channel.FromRawUnchecked(rawData);
}

/// <summary>
/// The version's content
/// </summary>
[JsonConverter(typeof(VersionDefinitionConverter))]
public record class VersionDefinition : ModelBase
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

    public VersionDefinition(TemplateDefinition value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinition(VersionDefinitionStlMessage value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinition(JsonElement element)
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
    /// type <see cref="VersionDefinitionStlMessage"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStlMessage(out var value)) {
    ///     // `value` is of type `VersionDefinitionStlMessage`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStlMessage([NotNullWhen(true)] out VersionDefinitionStlMessage? value)
    {
        value = this.Value as VersionDefinitionStlMessage;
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
    ///     (VersionDefinitionStlMessage value) =&gt; {...},
    ///     (JsonElement value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<TemplateDefinition> template,
        System::Action<VersionDefinitionStlMessage> stlMessage,
        System::Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case TemplateDefinition value:
                template(value);
                break;
            case VersionDefinitionStlMessage value:
                stlMessage(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of VersionDefinition"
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
    ///     (VersionDefinitionStlMessage value) =&gt; {...},
    ///     (JsonElement value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<TemplateDefinition, T> template,
        System::Func<VersionDefinitionStlMessage, T> stlMessage,
        System::Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            TemplateDefinition value => template(value),
            VersionDefinitionStlMessage value => stlMessage(value),
            JsonElement value => jsonElement(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of VersionDefinition"
            ),
        };
    }

    public static implicit operator VersionDefinition(TemplateDefinition value) => new(value);

    public static implicit operator VersionDefinition(VersionDefinitionStlMessage value) =>
        new(value);

    public static implicit operator VersionDefinition(JsonElement value) => new(value);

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
                "Data did not match any variant of VersionDefinition"
            );
        }
        this.Switch(
            (template) => template.Validate(),
            (stlMessage) => stlMessage.Validate(),
            (_) => { }
        );
    }

    public virtual bool Equals(VersionDefinition? other) =>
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
            VersionDefinitionStlMessage _ => 1,
            JsonElement _ => 2,
            _ => -1,
        };
    }
}

sealed class VersionDefinitionConverter : JsonConverter<VersionDefinition?>
{
    public override VersionDefinition? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<VersionDefinitionStlMessage>(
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
        VersionDefinition? value,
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
    typeof(JsonModelConverter<VersionDefinitionStlMessage, VersionDefinitionStlMessageFromRaw>)
)]
public sealed record class VersionDefinitionStlMessage : JsonModel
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
    public required ApiEnum<string, VersionDefinitionStlMessageStlVersion> StlVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VersionDefinitionStlMessageStlVersion>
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
    public VersionDefinitionStlMessageAuth? Auth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageAuth>("auth");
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
    public IReadOnlyList<VersionDefinitionStlMessageButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<VersionDefinitionStlMessageButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<VersionDefinitionStlMessageButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public VersionDefinitionStlMessageCard? Card
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageCard>("card");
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
    public VersionDefinitionStlMessageCarousel? Carousel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageCarousel>("carousel");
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

    public VersionDefinitionStlMessageContact? Contact
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageContact>("contact");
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
    public ApiEnum<string, VersionDefinitionStlMessageFormat>? Format
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, VersionDefinitionStlMessageFormat>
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
    public VersionDefinitionStlMessageLink? Link
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageLink>("link");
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
    public VersionDefinitionStlMessageList? List
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageList>("list");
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

    public VersionDefinitionStlMessageLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageLocation>("location");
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
    public IReadOnlyList<VersionDefinitionStlMessageMedia>? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<VersionDefinitionStlMessageMedia>
            >("media");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<VersionDefinitionStlMessageMedia>?>(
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
    public VersionDefinitionStlMessageOffer? Offer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageOffer>("offer");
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
    public VersionDefinitionStlMessageTemplate? Template
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageTemplate>("template");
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

    public VersionDefinitionStlMessage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessage(VersionDefinitionStlMessage versionDefinitionStlMessage)
        : base(versionDefinitionStlMessage) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageFromRaw : IFromRawJson<VersionDefinitionStlMessage>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessage.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: none (document). Usage: Read it first to choose the parsing
/// rules for the rest of the message. Never remove it.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageStlVersionConverter))]
public enum VersionDefinitionStlMessageStlVersion
{
    V1_0,
}

sealed class VersionDefinitionStlMessageStlVersionConverter
    : JsonConverter<VersionDefinitionStlMessageStlVersion>
{
    public override VersionDefinitionStlMessageStlVersion Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "1.0" => VersionDefinitionStlMessageStlVersion.V1_0,
            _ => (VersionDefinitionStlMessageStlVersion)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageStlVersion value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageStlVersion.V1_0 => "1.0",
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
        VersionDefinitionStlMessageAuth,
        VersionDefinitionStlMessageAuthFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageAuth : JsonModel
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
    public required ApiEnum<string, VersionDefinitionStlMessageAuthMethod> Method
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VersionDefinitionStlMessageAuthMethod>
            >("method");
        }
        init { this._rawData.Set("method", value); }
    }

    /// <summary>
    /// Aliases: Supported apps, Autofill apps. Group: Payments and authentication.
    /// Usage: Map it to WhatsApp's supported apps for a one-tap button. Needed for
    /// one-tap; other channels ignore it today.
    /// </summary>
    public IReadOnlyList<VersionDefinitionStlMessageAuthApp>? Apps
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<VersionDefinitionStlMessageAuthApp>
            >("apps");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<VersionDefinitionStlMessageAuthApp>?>(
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
    public ApiEnum<string, VersionDefinitionStlMessageAuthDelivery>? Delivery
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, VersionDefinitionStlMessageAuthDelivery>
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

    public VersionDefinitionStlMessageAuth() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageAuth(
        VersionDefinitionStlMessageAuth versionDefinitionStlMessageAuth
    )
        : base(versionDefinitionStlMessageAuth) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageAuth(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageAuth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageAuthFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageAuthFromRaw : IFromRawJson<VersionDefinitionStlMessageAuth>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageAuth.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: OTP (otp). Group: Payments and authentication. Usage: Read it to choose
/// the kind of authentication; STL 1.0 has one-time codes only. Never remove it.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageAuthMethodConverter))]
public enum VersionDefinitionStlMessageAuthMethod
{
    Otp,
}

sealed class VersionDefinitionStlMessageAuthMethodConverter
    : JsonConverter<VersionDefinitionStlMessageAuthMethod>
{
    public override VersionDefinitionStlMessageAuthMethod Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "otp" => VersionDefinitionStlMessageAuthMethod.Otp,
            _ => (VersionDefinitionStlMessageAuthMethod)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageAuthMethod value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageAuthMethod.Otp => "otp",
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
        VersionDefinitionStlMessageAuthApp,
        VersionDefinitionStlMessageAuthAppFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageAuthApp : JsonModel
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

    public VersionDefinitionStlMessageAuthApp() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageAuthApp(
        VersionDefinitionStlMessageAuthApp versionDefinitionStlMessageAuthApp
    )
        : base(versionDefinitionStlMessageAuthApp) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageAuthApp(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageAuthApp(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageAuthAppFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageAuthApp FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageAuthAppFromRaw : IFromRawJson<VersionDefinitionStlMessageAuthApp>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageAuthApp FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageAuthApp.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: OTP button; Copy code (copyCode); One-tap (oneTap). Group: Payments
/// and authentication. Usage: Map it to the WhatsApp authentication button type.
/// Let the recipient copy or autofill the code in one tap; drop it on channels without
/// code buttons.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageAuthDeliveryConverter))]
public enum VersionDefinitionStlMessageAuthDelivery
{
    CopyCode,
    OneTap,
}

sealed class VersionDefinitionStlMessageAuthDeliveryConverter
    : JsonConverter<VersionDefinitionStlMessageAuthDelivery>
{
    public override VersionDefinitionStlMessageAuthDelivery Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "copyCode" => VersionDefinitionStlMessageAuthDelivery.CopyCode,
            "oneTap" => VersionDefinitionStlMessageAuthDelivery.OneTap,
            _ => (VersionDefinitionStlMessageAuthDelivery)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageAuthDelivery value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageAuthDelivery.CopyCode => "copyCode",
                VersionDefinitionStlMessageAuthDelivery.OneTap => "oneTap",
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
        VersionDefinitionStlMessageButton,
        VersionDefinitionStlMessageButtonFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageButton : JsonModel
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
    public required ApiEnum<string, VersionDefinitionStlMessageButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VersionDefinitionStlMessageButtonType>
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
    public VersionDefinitionStlMessageButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageButtonEvent>("event");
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

    public VersionDefinitionStlMessageButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageButtonLocation>(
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
    public ApiEnum<string, VersionDefinitionStlMessageButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, VersionDefinitionStlMessageButtonOpen>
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
    public ApiEnum<string, VersionDefinitionStlMessageButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, VersionDefinitionStlMessageButtonSize>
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

    public VersionDefinitionStlMessageButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageButton(
        VersionDefinitionStlMessageButton versionDefinitionStlMessageButton
    )
        : base(versionDefinitionStlMessageButton) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageButton(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageButtonFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageButtonFromRaw : IFromRawJson<VersionDefinitionStlMessageButton>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageButtonTypeConverter))]
public enum VersionDefinitionStlMessageButtonType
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

sealed class VersionDefinitionStlMessageButtonTypeConverter
    : JsonConverter<VersionDefinitionStlMessageButtonType>
{
    public override VersionDefinitionStlMessageButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => VersionDefinitionStlMessageButtonType.Reply,
            "url" => VersionDefinitionStlMessageButtonType.Url,
            "call" => VersionDefinitionStlMessageButtonType.Call,
            "copyCode" => VersionDefinitionStlMessageButtonType.CopyCode,
            "shareLocation" => VersionDefinitionStlMessageButtonType.ShareLocation,
            "viewLocation" => VersionDefinitionStlMessageButtonType.ViewLocation,
            "calendar" => VersionDefinitionStlMessageButtonType.Calendar,
            "flow" => VersionDefinitionStlMessageButtonType.Flow,
            _ => (VersionDefinitionStlMessageButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageButtonType.Reply => "reply",
                VersionDefinitionStlMessageButtonType.Url => "url",
                VersionDefinitionStlMessageButtonType.Call => "call",
                VersionDefinitionStlMessageButtonType.CopyCode => "copyCode",
                VersionDefinitionStlMessageButtonType.ShareLocation => "shareLocation",
                VersionDefinitionStlMessageButtonType.ViewLocation => "viewLocation",
                VersionDefinitionStlMessageButtonType.Calendar => "calendar",
                VersionDefinitionStlMessageButtonType.Flow => "flow",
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
        VersionDefinitionStlMessageButtonEvent,
        VersionDefinitionStlMessageButtonEventFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageButtonEvent : JsonModel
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

    public VersionDefinitionStlMessageButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageButtonEvent(
        VersionDefinitionStlMessageButtonEvent versionDefinitionStlMessageButtonEvent
    )
        : base(versionDefinitionStlMessageButtonEvent) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageButtonEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageButtonEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageButtonEventFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageButtonEventFromRaw
    : IFromRawJson<VersionDefinitionStlMessageButtonEvent>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        VersionDefinitionStlMessageButtonLocation,
        VersionDefinitionStlMessageButtonLocationFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required VersionDefinitionStlMessageButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<VersionDefinitionStlMessageButtonLocationLatitude>(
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
    public required VersionDefinitionStlMessageButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<VersionDefinitionStlMessageButtonLocationLongitude>(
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

    public VersionDefinitionStlMessageButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageButtonLocation(
        VersionDefinitionStlMessageButtonLocation versionDefinitionStlMessageButtonLocation
    )
        : base(versionDefinitionStlMessageButtonLocation) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageButtonLocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageButtonLocationFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageButtonLocationFromRaw
    : IFromRawJson<VersionDefinitionStlMessageButtonLocation>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageButtonLocationLatitudeConverter))]
public record class VersionDefinitionStlMessageButtonLocationLatitude : ModelBase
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

    public VersionDefinitionStlMessageButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageButtonLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of VersionDefinitionStlMessageButtonLocationLatitude"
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
                "Data did not match any variant of VersionDefinitionStlMessageButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator VersionDefinitionStlMessageButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator VersionDefinitionStlMessageButtonLocationLatitude(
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
                "Data did not match any variant of VersionDefinitionStlMessageButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(VersionDefinitionStlMessageButtonLocationLatitude? other) =>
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

sealed class VersionDefinitionStlMessageButtonLocationLatitudeConverter
    : JsonConverter<VersionDefinitionStlMessageButtonLocationLatitude>
{
    public override VersionDefinitionStlMessageButtonLocationLatitude? Read(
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
        VersionDefinitionStlMessageButtonLocationLatitude value,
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
[JsonConverter(typeof(VersionDefinitionStlMessageButtonLocationLongitudeConverter))]
public record class VersionDefinitionStlMessageButtonLocationLongitude : ModelBase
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

    public VersionDefinitionStlMessageButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageButtonLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of VersionDefinitionStlMessageButtonLocationLongitude"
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
                "Data did not match any variant of VersionDefinitionStlMessageButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator VersionDefinitionStlMessageButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator VersionDefinitionStlMessageButtonLocationLongitude(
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
                "Data did not match any variant of VersionDefinitionStlMessageButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(VersionDefinitionStlMessageButtonLocationLongitude? other) =>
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

sealed class VersionDefinitionStlMessageButtonLocationLongitudeConverter
    : JsonConverter<VersionDefinitionStlMessageButtonLocationLongitude>
{
    public override VersionDefinitionStlMessageButtonLocationLongitude? Read(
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
        VersionDefinitionStlMessageButtonLocationLongitude value,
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
[JsonConverter(typeof(VersionDefinitionStlMessageButtonOpenConverter))]
public enum VersionDefinitionStlMessageButtonOpen
{
    Browser,
    Webview,
}

sealed class VersionDefinitionStlMessageButtonOpenConverter
    : JsonConverter<VersionDefinitionStlMessageButtonOpen>
{
    public override VersionDefinitionStlMessageButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => VersionDefinitionStlMessageButtonOpen.Browser,
            "webview" => VersionDefinitionStlMessageButtonOpen.Webview,
            _ => (VersionDefinitionStlMessageButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageButtonOpen.Browser => "browser",
                VersionDefinitionStlMessageButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(VersionDefinitionStlMessageButtonSizeConverter))]
public enum VersionDefinitionStlMessageButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class VersionDefinitionStlMessageButtonSizeConverter
    : JsonConverter<VersionDefinitionStlMessageButtonSize>
{
    public override VersionDefinitionStlMessageButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => VersionDefinitionStlMessageButtonSize.Full,
            "half" => VersionDefinitionStlMessageButtonSize.Half,
            "tall" => VersionDefinitionStlMessageButtonSize.Tall,
            _ => (VersionDefinitionStlMessageButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageButtonSize.Full => "full",
                VersionDefinitionStlMessageButtonSize.Half => "half",
                VersionDefinitionStlMessageButtonSize.Tall => "tall",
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
        VersionDefinitionStlMessageCard,
        VersionDefinitionStlMessageCardFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageCard : JsonModel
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
    public IReadOnlyList<VersionDefinitionStlMessageCardButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<VersionDefinitionStlMessageCardButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<VersionDefinitionStlMessageCardButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: Card layout. Group: Rich card. Usage: Map it to the RCS standalone
    /// card's orientation and media height. Arrange the card; drop it on every other channel.
    /// </summary>
    public VersionDefinitionStlMessageCardLayout? Layout
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageCardLayout>("layout");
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

    public VersionDefinitionStlMessageCardMedia? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageCardMedia>("media");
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

    public VersionDefinitionStlMessageCard() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageCard(
        VersionDefinitionStlMessageCard versionDefinitionStlMessageCard
    )
        : base(versionDefinitionStlMessageCard) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageCard(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageCard(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageCardFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageCardFromRaw : IFromRawJson<VersionDefinitionStlMessageCard>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageCard.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        VersionDefinitionStlMessageCardButton,
        VersionDefinitionStlMessageCardButtonFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageCardButton : JsonModel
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
    public required ApiEnum<string, VersionDefinitionStlMessageCardButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VersionDefinitionStlMessageCardButtonType>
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
    public VersionDefinitionStlMessageCardButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageCardButtonEvent>(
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

    public VersionDefinitionStlMessageCardButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageCardButtonLocation>(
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
    public ApiEnum<string, VersionDefinitionStlMessageCardButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, VersionDefinitionStlMessageCardButtonOpen>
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
    public ApiEnum<string, VersionDefinitionStlMessageCardButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, VersionDefinitionStlMessageCardButtonSize>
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

    public VersionDefinitionStlMessageCardButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageCardButton(
        VersionDefinitionStlMessageCardButton versionDefinitionStlMessageCardButton
    )
        : base(versionDefinitionStlMessageCardButton) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageCardButton(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageCardButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageCardButtonFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageCardButtonFromRaw
    : IFromRawJson<VersionDefinitionStlMessageCardButton>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageCardButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageCardButtonTypeConverter))]
public enum VersionDefinitionStlMessageCardButtonType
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

sealed class VersionDefinitionStlMessageCardButtonTypeConverter
    : JsonConverter<VersionDefinitionStlMessageCardButtonType>
{
    public override VersionDefinitionStlMessageCardButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => VersionDefinitionStlMessageCardButtonType.Reply,
            "url" => VersionDefinitionStlMessageCardButtonType.Url,
            "call" => VersionDefinitionStlMessageCardButtonType.Call,
            "copyCode" => VersionDefinitionStlMessageCardButtonType.CopyCode,
            "shareLocation" => VersionDefinitionStlMessageCardButtonType.ShareLocation,
            "viewLocation" => VersionDefinitionStlMessageCardButtonType.ViewLocation,
            "calendar" => VersionDefinitionStlMessageCardButtonType.Calendar,
            "flow" => VersionDefinitionStlMessageCardButtonType.Flow,
            _ => (VersionDefinitionStlMessageCardButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageCardButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageCardButtonType.Reply => "reply",
                VersionDefinitionStlMessageCardButtonType.Url => "url",
                VersionDefinitionStlMessageCardButtonType.Call => "call",
                VersionDefinitionStlMessageCardButtonType.CopyCode => "copyCode",
                VersionDefinitionStlMessageCardButtonType.ShareLocation => "shareLocation",
                VersionDefinitionStlMessageCardButtonType.ViewLocation => "viewLocation",
                VersionDefinitionStlMessageCardButtonType.Calendar => "calendar",
                VersionDefinitionStlMessageCardButtonType.Flow => "flow",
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
        VersionDefinitionStlMessageCardButtonEvent,
        VersionDefinitionStlMessageCardButtonEventFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageCardButtonEvent : JsonModel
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

    public VersionDefinitionStlMessageCardButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageCardButtonEvent(
        VersionDefinitionStlMessageCardButtonEvent versionDefinitionStlMessageCardButtonEvent
    )
        : base(versionDefinitionStlMessageCardButtonEvent) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageCardButtonEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageCardButtonEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageCardButtonEventFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageCardButtonEventFromRaw
    : IFromRawJson<VersionDefinitionStlMessageCardButtonEvent>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageCardButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        VersionDefinitionStlMessageCardButtonLocation,
        VersionDefinitionStlMessageCardButtonLocationFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageCardButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required VersionDefinitionStlMessageCardButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<VersionDefinitionStlMessageCardButtonLocationLatitude>(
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
    public required VersionDefinitionStlMessageCardButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<VersionDefinitionStlMessageCardButtonLocationLongitude>(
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

    public VersionDefinitionStlMessageCardButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageCardButtonLocation(
        VersionDefinitionStlMessageCardButtonLocation versionDefinitionStlMessageCardButtonLocation
    )
        : base(versionDefinitionStlMessageCardButtonLocation) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageCardButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageCardButtonLocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageCardButtonLocationFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageCardButtonLocationFromRaw
    : IFromRawJson<VersionDefinitionStlMessageCardButtonLocation>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageCardButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageCardButtonLocationLatitudeConverter))]
public record class VersionDefinitionStlMessageCardButtonLocationLatitude : ModelBase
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

    public VersionDefinitionStlMessageCardButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageCardButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageCardButtonLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of VersionDefinitionStlMessageCardButtonLocationLatitude"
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
                "Data did not match any variant of VersionDefinitionStlMessageCardButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator VersionDefinitionStlMessageCardButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator VersionDefinitionStlMessageCardButtonLocationLatitude(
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
                "Data did not match any variant of VersionDefinitionStlMessageCardButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(VersionDefinitionStlMessageCardButtonLocationLatitude? other) =>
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

sealed class VersionDefinitionStlMessageCardButtonLocationLatitudeConverter
    : JsonConverter<VersionDefinitionStlMessageCardButtonLocationLatitude>
{
    public override VersionDefinitionStlMessageCardButtonLocationLatitude? Read(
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
        VersionDefinitionStlMessageCardButtonLocationLatitude value,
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
[JsonConverter(typeof(VersionDefinitionStlMessageCardButtonLocationLongitudeConverter))]
public record class VersionDefinitionStlMessageCardButtonLocationLongitude : ModelBase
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

    public VersionDefinitionStlMessageCardButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageCardButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageCardButtonLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of VersionDefinitionStlMessageCardButtonLocationLongitude"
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
                "Data did not match any variant of VersionDefinitionStlMessageCardButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator VersionDefinitionStlMessageCardButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator VersionDefinitionStlMessageCardButtonLocationLongitude(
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
                "Data did not match any variant of VersionDefinitionStlMessageCardButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(VersionDefinitionStlMessageCardButtonLocationLongitude? other) =>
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

sealed class VersionDefinitionStlMessageCardButtonLocationLongitudeConverter
    : JsonConverter<VersionDefinitionStlMessageCardButtonLocationLongitude>
{
    public override VersionDefinitionStlMessageCardButtonLocationLongitude? Read(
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
        VersionDefinitionStlMessageCardButtonLocationLongitude value,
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
[JsonConverter(typeof(VersionDefinitionStlMessageCardButtonOpenConverter))]
public enum VersionDefinitionStlMessageCardButtonOpen
{
    Browser,
    Webview,
}

sealed class VersionDefinitionStlMessageCardButtonOpenConverter
    : JsonConverter<VersionDefinitionStlMessageCardButtonOpen>
{
    public override VersionDefinitionStlMessageCardButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => VersionDefinitionStlMessageCardButtonOpen.Browser,
            "webview" => VersionDefinitionStlMessageCardButtonOpen.Webview,
            _ => (VersionDefinitionStlMessageCardButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageCardButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageCardButtonOpen.Browser => "browser",
                VersionDefinitionStlMessageCardButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(VersionDefinitionStlMessageCardButtonSizeConverter))]
public enum VersionDefinitionStlMessageCardButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class VersionDefinitionStlMessageCardButtonSizeConverter
    : JsonConverter<VersionDefinitionStlMessageCardButtonSize>
{
    public override VersionDefinitionStlMessageCardButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => VersionDefinitionStlMessageCardButtonSize.Full,
            "half" => VersionDefinitionStlMessageCardButtonSize.Half,
            "tall" => VersionDefinitionStlMessageCardButtonSize.Tall,
            _ => (VersionDefinitionStlMessageCardButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageCardButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageCardButtonSize.Full => "full",
                VersionDefinitionStlMessageCardButtonSize.Half => "half",
                VersionDefinitionStlMessageCardButtonSize.Tall => "tall",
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
        VersionDefinitionStlMessageCardLayout,
        VersionDefinitionStlMessageCardLayoutFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageCardLayout : JsonModel
{
    /// <summary>
    /// Aliases: Media height. Group: Rich card. Usage: Map it to the RCS media height
    /// (short 112, medium 168, tall 264 DP). Size the card's media; drop it elsewhere.
    /// </summary>
    public ApiEnum<string, VersionDefinitionStlMessageCardLayoutMediaHeight>? MediaHeight
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, VersionDefinitionStlMessageCardLayoutMediaHeight>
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
    public ApiEnum<string, VersionDefinitionStlMessageCardLayoutOrientation>? Orientation
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, VersionDefinitionStlMessageCardLayoutOrientation>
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

    public VersionDefinitionStlMessageCardLayout() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageCardLayout(
        VersionDefinitionStlMessageCardLayout versionDefinitionStlMessageCardLayout
    )
        : base(versionDefinitionStlMessageCardLayout) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageCardLayout(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageCardLayout(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageCardLayoutFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageCardLayout FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageCardLayoutFromRaw
    : IFromRawJson<VersionDefinitionStlMessageCardLayout>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageCardLayout FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageCardLayout.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Media height. Group: Rich card. Usage: Map it to the RCS media height
/// (short 112, medium 168, tall 264 DP). Size the card's media; drop it elsewhere.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageCardLayoutMediaHeightConverter))]
public enum VersionDefinitionStlMessageCardLayoutMediaHeight
{
    Short,
    Medium,
    Tall,
}

sealed class VersionDefinitionStlMessageCardLayoutMediaHeightConverter
    : JsonConverter<VersionDefinitionStlMessageCardLayoutMediaHeight>
{
    public override VersionDefinitionStlMessageCardLayoutMediaHeight Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "short" => VersionDefinitionStlMessageCardLayoutMediaHeight.Short,
            "medium" => VersionDefinitionStlMessageCardLayoutMediaHeight.Medium,
            "tall" => VersionDefinitionStlMessageCardLayoutMediaHeight.Tall,
            _ => (VersionDefinitionStlMessageCardLayoutMediaHeight)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageCardLayoutMediaHeight value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageCardLayoutMediaHeight.Short => "short",
                VersionDefinitionStlMessageCardLayoutMediaHeight.Medium => "medium",
                VersionDefinitionStlMessageCardLayoutMediaHeight.Tall => "tall",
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
[JsonConverter(typeof(VersionDefinitionStlMessageCardLayoutOrientationConverter))]
public enum VersionDefinitionStlMessageCardLayoutOrientation
{
    Vertical,
    Horizontal,
}

sealed class VersionDefinitionStlMessageCardLayoutOrientationConverter
    : JsonConverter<VersionDefinitionStlMessageCardLayoutOrientation>
{
    public override VersionDefinitionStlMessageCardLayoutOrientation Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "vertical" => VersionDefinitionStlMessageCardLayoutOrientation.Vertical,
            "horizontal" => VersionDefinitionStlMessageCardLayoutOrientation.Horizontal,
            _ => (VersionDefinitionStlMessageCardLayoutOrientation)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageCardLayoutOrientation value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageCardLayoutOrientation.Vertical => "vertical",
                VersionDefinitionStlMessageCardLayoutOrientation.Horizontal => "horizontal",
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
        VersionDefinitionStlMessageCardMedia,
        VersionDefinitionStlMessageCardMediaFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageCardMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, VersionDefinitionStlMessageCardMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VersionDefinitionStlMessageCardMediaType>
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
    public required VersionDefinitionStlMessageCardMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<VersionDefinitionStlMessageCardMediaUrl>("url");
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

    public VersionDefinitionStlMessageCardMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageCardMedia(
        VersionDefinitionStlMessageCardMedia versionDefinitionStlMessageCardMedia
    )
        : base(versionDefinitionStlMessageCardMedia) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageCardMedia(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageCardMedia(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageCardMediaFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageCardMediaFromRaw
    : IFromRawJson<VersionDefinitionStlMessageCardMedia>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageCardMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageCardMediaTypeConverter))]
public enum VersionDefinitionStlMessageCardMediaType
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

sealed class VersionDefinitionStlMessageCardMediaTypeConverter
    : JsonConverter<VersionDefinitionStlMessageCardMediaType>
{
    public override VersionDefinitionStlMessageCardMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => VersionDefinitionStlMessageCardMediaType.Image,
            "video" => VersionDefinitionStlMessageCardMediaType.Video,
            "audio" => VersionDefinitionStlMessageCardMediaType.Audio,
            "document" => VersionDefinitionStlMessageCardMediaType.Document,
            "animation" => VersionDefinitionStlMessageCardMediaType.Animation,
            "sticker" => VersionDefinitionStlMessageCardMediaType.Sticker,
            "voice" => VersionDefinitionStlMessageCardMediaType.Voice,
            "videoNote" => VersionDefinitionStlMessageCardMediaType.VideoNote,
            "livePhoto" => VersionDefinitionStlMessageCardMediaType.LivePhoto,
            _ => (VersionDefinitionStlMessageCardMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageCardMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageCardMediaType.Image => "image",
                VersionDefinitionStlMessageCardMediaType.Video => "video",
                VersionDefinitionStlMessageCardMediaType.Audio => "audio",
                VersionDefinitionStlMessageCardMediaType.Document => "document",
                VersionDefinitionStlMessageCardMediaType.Animation => "animation",
                VersionDefinitionStlMessageCardMediaType.Sticker => "sticker",
                VersionDefinitionStlMessageCardMediaType.Voice => "voice",
                VersionDefinitionStlMessageCardMediaType.VideoNote => "videoNote",
                VersionDefinitionStlMessageCardMediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(VersionDefinitionStlMessageCardMediaUrlConverter))]
public record class VersionDefinitionStlMessageCardMediaUrl : ModelBase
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

    public VersionDefinitionStlMessageCardMediaUrl(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageCardMediaUrl(JsonElement element)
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
                    "Data did not match any variant of VersionDefinitionStlMessageCardMediaUrl"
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
                "Data did not match any variant of VersionDefinitionStlMessageCardMediaUrl"
            ),
        };
    }

    public static implicit operator VersionDefinitionStlMessageCardMediaUrl(JsonElement value) =>
        new(value);

    public static implicit operator VersionDefinitionStlMessageCardMediaUrl(string value) =>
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
                "Data did not match any variant of VersionDefinitionStlMessageCardMediaUrl"
            );
        }
    }

    public virtual bool Equals(VersionDefinitionStlMessageCardMediaUrl? other) =>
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

sealed class VersionDefinitionStlMessageCardMediaUrlConverter
    : JsonConverter<VersionDefinitionStlMessageCardMediaUrl>
{
    public override VersionDefinitionStlMessageCardMediaUrl? Read(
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
        VersionDefinitionStlMessageCardMediaUrl value,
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
        VersionDefinitionStlMessageCarousel,
        VersionDefinitionStlMessageCarouselFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageCarousel : JsonModel
{
    /// <summary>
    /// Aliases: Cards. Group: Carousel. Usage: Map each item to one carousel card,
    /// in order. Show one swipeable card per item; past a channel's count (Viber
    /// 2–5), drop the last cards.
    /// </summary>
    public required IReadOnlyList<VersionDefinitionStlMessageCarouselCard> Cards
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<VersionDefinitionStlMessageCarouselCard>
            >("cards");
        }
        init
        {
            this._rawData.Set<ImmutableArray<VersionDefinitionStlMessageCarouselCard>>(
                "cards",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: Card width. Group: Carousel. Usage: Map it to the RCS carousel card
    /// width (small 180 DP, medium 296 DP). Size the cards; drop it on every other channel.
    /// </summary>
    public ApiEnum<string, VersionDefinitionStlMessageCarouselWidth>? Width
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, VersionDefinitionStlMessageCarouselWidth>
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

    public VersionDefinitionStlMessageCarousel() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageCarousel(
        VersionDefinitionStlMessageCarousel versionDefinitionStlMessageCarousel
    )
        : base(versionDefinitionStlMessageCarousel) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageCarousel(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageCarousel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageCarouselFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageCarousel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public VersionDefinitionStlMessageCarousel(
        IReadOnlyList<VersionDefinitionStlMessageCarouselCard> cards
    )
        : this()
    {
        this.Cards = cards;
    }
}

class VersionDefinitionStlMessageCarouselFromRaw : IFromRawJson<VersionDefinitionStlMessageCarousel>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageCarousel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageCarousel.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        VersionDefinitionStlMessageCarouselCard,
        VersionDefinitionStlMessageCarouselCardFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageCarouselCard : JsonModel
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
    public IReadOnlyList<VersionDefinitionStlMessageCarouselCardButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<VersionDefinitionStlMessageCarouselCardButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<VersionDefinitionStlMessageCarouselCardButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public VersionDefinitionStlMessageCarouselCardMedia? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageCarouselCardMedia>(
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

    public VersionDefinitionStlMessageCarouselCard() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageCarouselCard(
        VersionDefinitionStlMessageCarouselCard versionDefinitionStlMessageCarouselCard
    )
        : base(versionDefinitionStlMessageCarouselCard) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageCarouselCard(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageCarouselCard(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageCarouselCardFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageCarouselCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageCarouselCardFromRaw
    : IFromRawJson<VersionDefinitionStlMessageCarouselCard>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageCarouselCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageCarouselCard.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        VersionDefinitionStlMessageCarouselCardButton,
        VersionDefinitionStlMessageCarouselCardButtonFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageCarouselCardButton : JsonModel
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
    public required ApiEnum<string, VersionDefinitionStlMessageCarouselCardButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VersionDefinitionStlMessageCarouselCardButtonType>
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
    public VersionDefinitionStlMessageCarouselCardButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageCarouselCardButtonEvent>(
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

    public VersionDefinitionStlMessageCarouselCardButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageCarouselCardButtonLocation>(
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
    public ApiEnum<string, VersionDefinitionStlMessageCarouselCardButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, VersionDefinitionStlMessageCarouselCardButtonOpen>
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
    public ApiEnum<string, VersionDefinitionStlMessageCarouselCardButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, VersionDefinitionStlMessageCarouselCardButtonSize>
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

    public VersionDefinitionStlMessageCarouselCardButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageCarouselCardButton(
        VersionDefinitionStlMessageCarouselCardButton versionDefinitionStlMessageCarouselCardButton
    )
        : base(versionDefinitionStlMessageCarouselCardButton) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageCarouselCardButton(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageCarouselCardButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageCarouselCardButtonFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageCarouselCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageCarouselCardButtonFromRaw
    : IFromRawJson<VersionDefinitionStlMessageCarouselCardButton>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageCarouselCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageCarouselCardButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageCarouselCardButtonTypeConverter))]
public enum VersionDefinitionStlMessageCarouselCardButtonType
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

sealed class VersionDefinitionStlMessageCarouselCardButtonTypeConverter
    : JsonConverter<VersionDefinitionStlMessageCarouselCardButtonType>
{
    public override VersionDefinitionStlMessageCarouselCardButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => VersionDefinitionStlMessageCarouselCardButtonType.Reply,
            "url" => VersionDefinitionStlMessageCarouselCardButtonType.Url,
            "call" => VersionDefinitionStlMessageCarouselCardButtonType.Call,
            "copyCode" => VersionDefinitionStlMessageCarouselCardButtonType.CopyCode,
            "shareLocation" => VersionDefinitionStlMessageCarouselCardButtonType.ShareLocation,
            "viewLocation" => VersionDefinitionStlMessageCarouselCardButtonType.ViewLocation,
            "calendar" => VersionDefinitionStlMessageCarouselCardButtonType.Calendar,
            "flow" => VersionDefinitionStlMessageCarouselCardButtonType.Flow,
            _ => (VersionDefinitionStlMessageCarouselCardButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageCarouselCardButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageCarouselCardButtonType.Reply => "reply",
                VersionDefinitionStlMessageCarouselCardButtonType.Url => "url",
                VersionDefinitionStlMessageCarouselCardButtonType.Call => "call",
                VersionDefinitionStlMessageCarouselCardButtonType.CopyCode => "copyCode",
                VersionDefinitionStlMessageCarouselCardButtonType.ShareLocation => "shareLocation",
                VersionDefinitionStlMessageCarouselCardButtonType.ViewLocation => "viewLocation",
                VersionDefinitionStlMessageCarouselCardButtonType.Calendar => "calendar",
                VersionDefinitionStlMessageCarouselCardButtonType.Flow => "flow",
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
        VersionDefinitionStlMessageCarouselCardButtonEvent,
        VersionDefinitionStlMessageCarouselCardButtonEventFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageCarouselCardButtonEvent : JsonModel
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

    public VersionDefinitionStlMessageCarouselCardButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageCarouselCardButtonEvent(
        VersionDefinitionStlMessageCarouselCardButtonEvent versionDefinitionStlMessageCarouselCardButtonEvent
    )
        : base(versionDefinitionStlMessageCarouselCardButtonEvent) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageCarouselCardButtonEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageCarouselCardButtonEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageCarouselCardButtonEventFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageCarouselCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageCarouselCardButtonEventFromRaw
    : IFromRawJson<VersionDefinitionStlMessageCarouselCardButtonEvent>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageCarouselCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageCarouselCardButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        VersionDefinitionStlMessageCarouselCardButtonLocation,
        VersionDefinitionStlMessageCarouselCardButtonLocationFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageCarouselCardButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required VersionDefinitionStlMessageCarouselCardButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<VersionDefinitionStlMessageCarouselCardButtonLocationLatitude>(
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
    public required VersionDefinitionStlMessageCarouselCardButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<VersionDefinitionStlMessageCarouselCardButtonLocationLongitude>(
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

    public VersionDefinitionStlMessageCarouselCardButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageCarouselCardButtonLocation(
        VersionDefinitionStlMessageCarouselCardButtonLocation versionDefinitionStlMessageCarouselCardButtonLocation
    )
        : base(versionDefinitionStlMessageCarouselCardButtonLocation) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageCarouselCardButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageCarouselCardButtonLocation(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageCarouselCardButtonLocationFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageCarouselCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageCarouselCardButtonLocationFromRaw
    : IFromRawJson<VersionDefinitionStlMessageCarouselCardButtonLocation>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageCarouselCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageCarouselCardButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageCarouselCardButtonLocationLatitudeConverter))]
public record class VersionDefinitionStlMessageCarouselCardButtonLocationLatitude : ModelBase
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

    public VersionDefinitionStlMessageCarouselCardButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageCarouselCardButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageCarouselCardButtonLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of VersionDefinitionStlMessageCarouselCardButtonLocationLatitude"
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
                "Data did not match any variant of VersionDefinitionStlMessageCarouselCardButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator VersionDefinitionStlMessageCarouselCardButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator VersionDefinitionStlMessageCarouselCardButtonLocationLatitude(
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
                "Data did not match any variant of VersionDefinitionStlMessageCarouselCardButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(
        VersionDefinitionStlMessageCarouselCardButtonLocationLatitude? other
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

sealed class VersionDefinitionStlMessageCarouselCardButtonLocationLatitudeConverter
    : JsonConverter<VersionDefinitionStlMessageCarouselCardButtonLocationLatitude>
{
    public override VersionDefinitionStlMessageCarouselCardButtonLocationLatitude? Read(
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
        VersionDefinitionStlMessageCarouselCardButtonLocationLatitude value,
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
[JsonConverter(typeof(VersionDefinitionStlMessageCarouselCardButtonLocationLongitudeConverter))]
public record class VersionDefinitionStlMessageCarouselCardButtonLocationLongitude : ModelBase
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

    public VersionDefinitionStlMessageCarouselCardButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageCarouselCardButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageCarouselCardButtonLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of VersionDefinitionStlMessageCarouselCardButtonLocationLongitude"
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
                "Data did not match any variant of VersionDefinitionStlMessageCarouselCardButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator VersionDefinitionStlMessageCarouselCardButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator VersionDefinitionStlMessageCarouselCardButtonLocationLongitude(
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
                "Data did not match any variant of VersionDefinitionStlMessageCarouselCardButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(
        VersionDefinitionStlMessageCarouselCardButtonLocationLongitude? other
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

sealed class VersionDefinitionStlMessageCarouselCardButtonLocationLongitudeConverter
    : JsonConverter<VersionDefinitionStlMessageCarouselCardButtonLocationLongitude>
{
    public override VersionDefinitionStlMessageCarouselCardButtonLocationLongitude? Read(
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
        VersionDefinitionStlMessageCarouselCardButtonLocationLongitude value,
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
[JsonConverter(typeof(VersionDefinitionStlMessageCarouselCardButtonOpenConverter))]
public enum VersionDefinitionStlMessageCarouselCardButtonOpen
{
    Browser,
    Webview,
}

sealed class VersionDefinitionStlMessageCarouselCardButtonOpenConverter
    : JsonConverter<VersionDefinitionStlMessageCarouselCardButtonOpen>
{
    public override VersionDefinitionStlMessageCarouselCardButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => VersionDefinitionStlMessageCarouselCardButtonOpen.Browser,
            "webview" => VersionDefinitionStlMessageCarouselCardButtonOpen.Webview,
            _ => (VersionDefinitionStlMessageCarouselCardButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageCarouselCardButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageCarouselCardButtonOpen.Browser => "browser",
                VersionDefinitionStlMessageCarouselCardButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(VersionDefinitionStlMessageCarouselCardButtonSizeConverter))]
public enum VersionDefinitionStlMessageCarouselCardButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class VersionDefinitionStlMessageCarouselCardButtonSizeConverter
    : JsonConverter<VersionDefinitionStlMessageCarouselCardButtonSize>
{
    public override VersionDefinitionStlMessageCarouselCardButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => VersionDefinitionStlMessageCarouselCardButtonSize.Full,
            "half" => VersionDefinitionStlMessageCarouselCardButtonSize.Half,
            "tall" => VersionDefinitionStlMessageCarouselCardButtonSize.Tall,
            _ => (VersionDefinitionStlMessageCarouselCardButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageCarouselCardButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageCarouselCardButtonSize.Full => "full",
                VersionDefinitionStlMessageCarouselCardButtonSize.Half => "half",
                VersionDefinitionStlMessageCarouselCardButtonSize.Tall => "tall",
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
        VersionDefinitionStlMessageCarouselCardMedia,
        VersionDefinitionStlMessageCarouselCardMediaFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageCarouselCardMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, VersionDefinitionStlMessageCarouselCardMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VersionDefinitionStlMessageCarouselCardMediaType>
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
    public required VersionDefinitionStlMessageCarouselCardMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<VersionDefinitionStlMessageCarouselCardMediaUrl>(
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

    public VersionDefinitionStlMessageCarouselCardMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageCarouselCardMedia(
        VersionDefinitionStlMessageCarouselCardMedia versionDefinitionStlMessageCarouselCardMedia
    )
        : base(versionDefinitionStlMessageCarouselCardMedia) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageCarouselCardMedia(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageCarouselCardMedia(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageCarouselCardMediaFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageCarouselCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageCarouselCardMediaFromRaw
    : IFromRawJson<VersionDefinitionStlMessageCarouselCardMedia>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageCarouselCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageCarouselCardMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageCarouselCardMediaTypeConverter))]
public enum VersionDefinitionStlMessageCarouselCardMediaType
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

sealed class VersionDefinitionStlMessageCarouselCardMediaTypeConverter
    : JsonConverter<VersionDefinitionStlMessageCarouselCardMediaType>
{
    public override VersionDefinitionStlMessageCarouselCardMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => VersionDefinitionStlMessageCarouselCardMediaType.Image,
            "video" => VersionDefinitionStlMessageCarouselCardMediaType.Video,
            "audio" => VersionDefinitionStlMessageCarouselCardMediaType.Audio,
            "document" => VersionDefinitionStlMessageCarouselCardMediaType.Document,
            "animation" => VersionDefinitionStlMessageCarouselCardMediaType.Animation,
            "sticker" => VersionDefinitionStlMessageCarouselCardMediaType.Sticker,
            "voice" => VersionDefinitionStlMessageCarouselCardMediaType.Voice,
            "videoNote" => VersionDefinitionStlMessageCarouselCardMediaType.VideoNote,
            "livePhoto" => VersionDefinitionStlMessageCarouselCardMediaType.LivePhoto,
            _ => (VersionDefinitionStlMessageCarouselCardMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageCarouselCardMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageCarouselCardMediaType.Image => "image",
                VersionDefinitionStlMessageCarouselCardMediaType.Video => "video",
                VersionDefinitionStlMessageCarouselCardMediaType.Audio => "audio",
                VersionDefinitionStlMessageCarouselCardMediaType.Document => "document",
                VersionDefinitionStlMessageCarouselCardMediaType.Animation => "animation",
                VersionDefinitionStlMessageCarouselCardMediaType.Sticker => "sticker",
                VersionDefinitionStlMessageCarouselCardMediaType.Voice => "voice",
                VersionDefinitionStlMessageCarouselCardMediaType.VideoNote => "videoNote",
                VersionDefinitionStlMessageCarouselCardMediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(VersionDefinitionStlMessageCarouselCardMediaUrlConverter))]
public record class VersionDefinitionStlMessageCarouselCardMediaUrl : ModelBase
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

    public VersionDefinitionStlMessageCarouselCardMediaUrl(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageCarouselCardMediaUrl(JsonElement element)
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
                    "Data did not match any variant of VersionDefinitionStlMessageCarouselCardMediaUrl"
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
                "Data did not match any variant of VersionDefinitionStlMessageCarouselCardMediaUrl"
            ),
        };
    }

    public static implicit operator VersionDefinitionStlMessageCarouselCardMediaUrl(
        JsonElement value
    ) => new(value);

    public static implicit operator VersionDefinitionStlMessageCarouselCardMediaUrl(string value) =>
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
                "Data did not match any variant of VersionDefinitionStlMessageCarouselCardMediaUrl"
            );
        }
    }

    public virtual bool Equals(VersionDefinitionStlMessageCarouselCardMediaUrl? other) =>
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

sealed class VersionDefinitionStlMessageCarouselCardMediaUrlConverter
    : JsonConverter<VersionDefinitionStlMessageCarouselCardMediaUrl>
{
    public override VersionDefinitionStlMessageCarouselCardMediaUrl? Read(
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
        VersionDefinitionStlMessageCarouselCardMediaUrl value,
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
[JsonConverter(typeof(VersionDefinitionStlMessageCarouselWidthConverter))]
public enum VersionDefinitionStlMessageCarouselWidth
{
    Small,
    Medium,
}

sealed class VersionDefinitionStlMessageCarouselWidthConverter
    : JsonConverter<VersionDefinitionStlMessageCarouselWidth>
{
    public override VersionDefinitionStlMessageCarouselWidth Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "small" => VersionDefinitionStlMessageCarouselWidth.Small,
            "medium" => VersionDefinitionStlMessageCarouselWidth.Medium,
            _ => (VersionDefinitionStlMessageCarouselWidth)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageCarouselWidth value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageCarouselWidth.Small => "small",
                VersionDefinitionStlMessageCarouselWidth.Medium => "medium",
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
        VersionDefinitionStlMessageContact,
        VersionDefinitionStlMessageContactFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageContact : JsonModel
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

    public VersionDefinitionStlMessageContact() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageContact(
        VersionDefinitionStlMessageContact versionDefinitionStlMessageContact
    )
        : base(versionDefinitionStlMessageContact) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageContact(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageContact(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageContactFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageContact FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public VersionDefinitionStlMessageContact(string name)
        : this()
    {
        this.Name = name;
    }
}

class VersionDefinitionStlMessageContactFromRaw : IFromRawJson<VersionDefinitionStlMessageContact>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageContact FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageContact.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Formatting; Markdown (markdown). Group: Text formatting. Usage: Read
/// it to turn STL marks in the text into the channel's markup. Where a channel has
/// no formatting, strip the marks and keep the words; a good candidate to simplify
/// to plain.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageFormatConverter))]
public enum VersionDefinitionStlMessageFormat
{
    Plain,
    Markdown,
}

sealed class VersionDefinitionStlMessageFormatConverter
    : JsonConverter<VersionDefinitionStlMessageFormat>
{
    public override VersionDefinitionStlMessageFormat Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "plain" => VersionDefinitionStlMessageFormat.Plain,
            "markdown" => VersionDefinitionStlMessageFormat.Markdown,
            _ => (VersionDefinitionStlMessageFormat)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageFormat value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageFormat.Plain => "plain",
                VersionDefinitionStlMessageFormat.Markdown => "markdown",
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
        VersionDefinitionStlMessageLink,
        VersionDefinitionStlMessageLinkFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageLink : JsonModel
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

    public VersionDefinitionStlMessageLink() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageLink(
        VersionDefinitionStlMessageLink versionDefinitionStlMessageLink
    )
        : base(versionDefinitionStlMessageLink) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageLink(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageLink(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageLinkFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageLink FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public VersionDefinitionStlMessageLink(string url)
        : this()
    {
        this.Url = url;
    }
}

class VersionDefinitionStlMessageLinkFromRaw : IFromRawJson<VersionDefinitionStlMessageLink>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageLink FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageLink.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: List message, List picker. Group: Lists and pickers. Usage: Map it to
/// the Viber list message or the Apple list picker; the body is the list's prompt.
/// Let the recipient pick from a menu; elsewhere a good candidate to simplify into
/// reply buttons or numbered lines in the body.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        VersionDefinitionStlMessageList,
        VersionDefinitionStlMessageListFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageList : JsonModel
{
    /// <summary>
    /// Aliases: Sections. Group: Lists and pickers. Usage: Map each item to an Apple
    /// list picker section; Viber takes one section. Group the options; merge them
    /// into one section where a channel has no sections.
    /// </summary>
    public required IReadOnlyList<VersionDefinitionStlMessageListSection> Sections
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<VersionDefinitionStlMessageListSection>
            >("sections");
        }
        init
        {
            this._rawData.Set<ImmutableArray<VersionDefinitionStlMessageListSection>>(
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

    public VersionDefinitionStlMessageList() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageList(
        VersionDefinitionStlMessageList versionDefinitionStlMessageList
    )
        : base(versionDefinitionStlMessageList) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageList(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageList(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageListFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageList FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public VersionDefinitionStlMessageList(
        IReadOnlyList<VersionDefinitionStlMessageListSection> sections
    )
        : this()
    {
        this.Sections = sections;
    }
}

class VersionDefinitionStlMessageListFromRaw : IFromRawJson<VersionDefinitionStlMessageList>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageList FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageList.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        VersionDefinitionStlMessageListSection,
        VersionDefinitionStlMessageListSectionFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageListSection : JsonModel
{
    /// <summary>
    /// Aliases: Selectable replies, Items. Group: Lists and pickers. Usage: Map
    /// each item to one list option. Show the options to pick from; past a channel's
    /// count (Viber 2–5), drop the last items.
    /// </summary>
    public required IReadOnlyList<VersionDefinitionStlMessageListSectionItem> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<VersionDefinitionStlMessageListSectionItem>
            >("items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<VersionDefinitionStlMessageListSectionItem>>(
                "items",
                ImmutableArray.ToImmutableArray(value)
            );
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

    public VersionDefinitionStlMessageListSection() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageListSection(
        VersionDefinitionStlMessageListSection versionDefinitionStlMessageListSection
    )
        : base(versionDefinitionStlMessageListSection) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageListSection(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageListSection(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageListSectionFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageListSection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public VersionDefinitionStlMessageListSection(
        IReadOnlyList<VersionDefinitionStlMessageListSectionItem> items
    )
        : this()
    {
        this.Items = items;
    }
}

class VersionDefinitionStlMessageListSectionFromRaw
    : IFromRawJson<VersionDefinitionStlMessageListSection>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageListSection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageListSection.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        VersionDefinitionStlMessageListSectionItem,
        VersionDefinitionStlMessageListSectionItemFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageListSectionItem : JsonModel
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

    public VersionDefinitionStlMessageListSectionItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageListSectionItem(
        VersionDefinitionStlMessageListSectionItem versionDefinitionStlMessageListSectionItem
    )
        : base(versionDefinitionStlMessageListSectionItem) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageListSectionItem(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageListSectionItem(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageListSectionItemFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageListSectionItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageListSectionItemFromRaw
    : IFromRawJson<VersionDefinitionStlMessageListSectionItem>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageListSectionItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageListSectionItem.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        VersionDefinitionStlMessageLocation,
        VersionDefinitionStlMessageLocationFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required VersionDefinitionStlMessageLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<VersionDefinitionStlMessageLocationLatitude>(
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
    public required VersionDefinitionStlMessageLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<VersionDefinitionStlMessageLocationLongitude>(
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

    public VersionDefinitionStlMessageLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageLocation(
        VersionDefinitionStlMessageLocation versionDefinitionStlMessageLocation
    )
        : base(versionDefinitionStlMessageLocation) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageLocation(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageLocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageLocationFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageLocationFromRaw : IFromRawJson<VersionDefinitionStlMessageLocation>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageLocationLatitudeConverter))]
public record class VersionDefinitionStlMessageLocationLatitude : ModelBase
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

    public VersionDefinitionStlMessageLocationLatitude(double value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageLocationLatitude(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of VersionDefinitionStlMessageLocationLatitude"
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
                "Data did not match any variant of VersionDefinitionStlMessageLocationLatitude"
            ),
        };
    }

    public static implicit operator VersionDefinitionStlMessageLocationLatitude(double value) =>
        new(value);

    public static implicit operator VersionDefinitionStlMessageLocationLatitude(string value) =>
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
                "Data did not match any variant of VersionDefinitionStlMessageLocationLatitude"
            );
        }
    }

    public virtual bool Equals(VersionDefinitionStlMessageLocationLatitude? other) =>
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

sealed class VersionDefinitionStlMessageLocationLatitudeConverter
    : JsonConverter<VersionDefinitionStlMessageLocationLatitude>
{
    public override VersionDefinitionStlMessageLocationLatitude? Read(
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
        VersionDefinitionStlMessageLocationLatitude value,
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
[JsonConverter(typeof(VersionDefinitionStlMessageLocationLongitudeConverter))]
public record class VersionDefinitionStlMessageLocationLongitude : ModelBase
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

    public VersionDefinitionStlMessageLocationLongitude(double value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageLocationLongitude(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of VersionDefinitionStlMessageLocationLongitude"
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
                "Data did not match any variant of VersionDefinitionStlMessageLocationLongitude"
            ),
        };
    }

    public static implicit operator VersionDefinitionStlMessageLocationLongitude(double value) =>
        new(value);

    public static implicit operator VersionDefinitionStlMessageLocationLongitude(string value) =>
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
                "Data did not match any variant of VersionDefinitionStlMessageLocationLongitude"
            );
        }
    }

    public virtual bool Equals(VersionDefinitionStlMessageLocationLongitude? other) =>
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

sealed class VersionDefinitionStlMessageLocationLongitudeConverter
    : JsonConverter<VersionDefinitionStlMessageLocationLongitude>
{
    public override VersionDefinitionStlMessageLocationLongitude? Read(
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
        VersionDefinitionStlMessageLocationLongitude value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        VersionDefinitionStlMessageMedia,
        VersionDefinitionStlMessageMediaFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, VersionDefinitionStlMessageMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VersionDefinitionStlMessageMediaType>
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
    public required VersionDefinitionStlMessageMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<VersionDefinitionStlMessageMediaUrl>("url");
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

    public VersionDefinitionStlMessageMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageMedia(
        VersionDefinitionStlMessageMedia versionDefinitionStlMessageMedia
    )
        : base(versionDefinitionStlMessageMedia) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageMedia(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageMedia(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageMediaFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageMediaFromRaw : IFromRawJson<VersionDefinitionStlMessageMedia>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageMediaTypeConverter))]
public enum VersionDefinitionStlMessageMediaType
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

sealed class VersionDefinitionStlMessageMediaTypeConverter
    : JsonConverter<VersionDefinitionStlMessageMediaType>
{
    public override VersionDefinitionStlMessageMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => VersionDefinitionStlMessageMediaType.Image,
            "video" => VersionDefinitionStlMessageMediaType.Video,
            "audio" => VersionDefinitionStlMessageMediaType.Audio,
            "document" => VersionDefinitionStlMessageMediaType.Document,
            "animation" => VersionDefinitionStlMessageMediaType.Animation,
            "sticker" => VersionDefinitionStlMessageMediaType.Sticker,
            "voice" => VersionDefinitionStlMessageMediaType.Voice,
            "videoNote" => VersionDefinitionStlMessageMediaType.VideoNote,
            "livePhoto" => VersionDefinitionStlMessageMediaType.LivePhoto,
            _ => (VersionDefinitionStlMessageMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageMediaType.Image => "image",
                VersionDefinitionStlMessageMediaType.Video => "video",
                VersionDefinitionStlMessageMediaType.Audio => "audio",
                VersionDefinitionStlMessageMediaType.Document => "document",
                VersionDefinitionStlMessageMediaType.Animation => "animation",
                VersionDefinitionStlMessageMediaType.Sticker => "sticker",
                VersionDefinitionStlMessageMediaType.Voice => "voice",
                VersionDefinitionStlMessageMediaType.VideoNote => "videoNote",
                VersionDefinitionStlMessageMediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(VersionDefinitionStlMessageMediaUrlConverter))]
public record class VersionDefinitionStlMessageMediaUrl : ModelBase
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

    public VersionDefinitionStlMessageMediaUrl(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageMediaUrl(JsonElement element)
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
                    "Data did not match any variant of VersionDefinitionStlMessageMediaUrl"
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
                "Data did not match any variant of VersionDefinitionStlMessageMediaUrl"
            ),
        };
    }

    public static implicit operator VersionDefinitionStlMessageMediaUrl(JsonElement value) =>
        new(value);

    public static implicit operator VersionDefinitionStlMessageMediaUrl(string value) => new(value);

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
                "Data did not match any variant of VersionDefinitionStlMessageMediaUrl"
            );
        }
    }

    public virtual bool Equals(VersionDefinitionStlMessageMediaUrl? other) =>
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

sealed class VersionDefinitionStlMessageMediaUrlConverter
    : JsonConverter<VersionDefinitionStlMessageMediaUrl>
{
    public override VersionDefinitionStlMessageMediaUrl? Read(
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
        VersionDefinitionStlMessageMediaUrl value,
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
        VersionDefinitionStlMessageOffer,
        VersionDefinitionStlMessageOfferFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageOffer : JsonModel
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
    public VersionDefinitionStlMessageOfferExpiry? Expiry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VersionDefinitionStlMessageOfferExpiry>("expiry");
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

    public VersionDefinitionStlMessageOffer() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageOffer(
        VersionDefinitionStlMessageOffer versionDefinitionStlMessageOffer
    )
        : base(versionDefinitionStlMessageOffer) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageOffer(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageOffer(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageOfferFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageOffer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageOfferFromRaw : IFromRawJson<VersionDefinitionStlMessageOffer>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageOffer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageOffer.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Expiry date. Group: Commerce and offers. Usage: Map it to the offer's
/// expiry date. Say when the offer ends. May be a variable ({{name}}) filled with
/// an ISO 8601 date-time per send. Required unless countdown is false.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageOfferExpiryConverter))]
public record class VersionDefinitionStlMessageOfferExpiry : ModelBase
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

    public VersionDefinitionStlMessageOfferExpiry(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public VersionDefinitionStlMessageOfferExpiry(JsonElement element)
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
                    "Data did not match any variant of VersionDefinitionStlMessageOfferExpiry"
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
                "Data did not match any variant of VersionDefinitionStlMessageOfferExpiry"
            ),
        };
    }

    public static implicit operator VersionDefinitionStlMessageOfferExpiry(JsonElement value) =>
        new(value);

    public static implicit operator VersionDefinitionStlMessageOfferExpiry(string value) =>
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
                "Data did not match any variant of VersionDefinitionStlMessageOfferExpiry"
            );
        }
    }

    public virtual bool Equals(VersionDefinitionStlMessageOfferExpiry? other) =>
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

sealed class VersionDefinitionStlMessageOfferExpiryConverter
    : JsonConverter<VersionDefinitionStlMessageOfferExpiry>
{
    public override VersionDefinitionStlMessageOfferExpiry? Read(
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
        VersionDefinitionStlMessageOfferExpiry value,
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
        VersionDefinitionStlMessageTemplate,
        VersionDefinitionStlMessageTemplateFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageTemplate : JsonModel
{
    /// <summary>
    /// Aliases: Template category. Group: Approved templates and free-form messages.
    /// Usage: Map it to the template category for review, and check category-only
    /// features against it (a carousel is marketing only; a location header is utility
    /// and marketing only). Drop it on free-form channels.
    /// </summary>
    public ApiEnum<string, VersionDefinitionStlMessageTemplateCategory>? Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, VersionDefinitionStlMessageTemplateCategory>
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
    public IReadOnlyDictionary<string, VersionDefinitionStlMessageTemplateVariablesItem>? Variables
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                FrozenDictionary<string, VersionDefinitionStlMessageTemplateVariablesItem>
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
                VersionDefinitionStlMessageTemplateVariablesItem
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

    public VersionDefinitionStlMessageTemplate() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageTemplate(
        VersionDefinitionStlMessageTemplate versionDefinitionStlMessageTemplate
    )
        : base(versionDefinitionStlMessageTemplate) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageTemplate(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageTemplate(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageTemplateFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VersionDefinitionStlMessageTemplateFromRaw : IFromRawJson<VersionDefinitionStlMessageTemplate>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageTemplate.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Template category. Group: Approved templates and free-form messages.
/// Usage: Map it to the template category for review, and check category-only features
/// against it (a carousel is marketing only; a location header is utility and marketing
/// only). Drop it on free-form channels.
/// </summary>
[JsonConverter(typeof(VersionDefinitionStlMessageTemplateCategoryConverter))]
public enum VersionDefinitionStlMessageTemplateCategory
{
    Marketing,
    Utility,
    Authentication,
}

sealed class VersionDefinitionStlMessageTemplateCategoryConverter
    : JsonConverter<VersionDefinitionStlMessageTemplateCategory>
{
    public override VersionDefinitionStlMessageTemplateCategory Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "marketing" => VersionDefinitionStlMessageTemplateCategory.Marketing,
            "utility" => VersionDefinitionStlMessageTemplateCategory.Utility,
            "authentication" => VersionDefinitionStlMessageTemplateCategory.Authentication,
            _ => (VersionDefinitionStlMessageTemplateCategory)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VersionDefinitionStlMessageTemplateCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VersionDefinitionStlMessageTemplateCategory.Marketing => "marketing",
                VersionDefinitionStlMessageTemplateCategory.Utility => "utility",
                VersionDefinitionStlMessageTemplateCategory.Authentication => "authentication",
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
        VersionDefinitionStlMessageTemplateVariablesItem,
        VersionDefinitionStlMessageTemplateVariablesItemFromRaw
    >)
)]
public sealed record class VersionDefinitionStlMessageTemplateVariablesItem : JsonModel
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

    public VersionDefinitionStlMessageTemplateVariablesItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionDefinitionStlMessageTemplateVariablesItem(
        VersionDefinitionStlMessageTemplateVariablesItem versionDefinitionStlMessageTemplateVariablesItem
    )
        : base(versionDefinitionStlMessageTemplateVariablesItem) { }
#pragma warning restore CS8618

    public VersionDefinitionStlMessageTemplateVariablesItem(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VersionDefinitionStlMessageTemplateVariablesItem(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VersionDefinitionStlMessageTemplateVariablesItemFromRaw.FromRawUnchecked"/>
    public static VersionDefinitionStlMessageTemplateVariablesItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public VersionDefinitionStlMessageTemplateVariablesItem(string example)
        : this()
    {
        this.Example = example;
    }
}

class VersionDefinitionStlMessageTemplateVariablesItemFromRaw
    : IFromRawJson<VersionDefinitionStlMessageTemplateVariablesItem>
{
    /// <inheritdoc/>
    public VersionDefinitionStlMessageTemplateVariablesItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VersionDefinitionStlMessageTemplateVariablesItem.FromRawUnchecked(rawData);
}
