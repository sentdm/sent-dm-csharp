using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;
using System = System;

namespace Sentdm.Models.Templates;

/// <summary>
/// Updates an existing template's name, category, language, definition, or submits
/// it for review. While a legacy template is in review (status PENDING, or any channel
/// awaiting a verdict) its definition, category and language are frozen and a resubmission
/// is refused — those requests answer 409 CONFLICT_006. The display name stays editable throughout.
///
/// <para>A legacy template's `definition`, `category` and `language` are editable
/// only from status DRAFT, REJECTED or APPROVED. An edit to any of them on a legacy
/// template in another state (PAUSED, DISABLED or REVOKED) is refused with 400 VALIDATION_001
/// and the detail "Template (except display name) cannot be updated unless it is
/// in draft or rejected status"; `name` stays editable in every state. `submit_for_review`
/// on a PAUSED, DISABLED or REVOKED template is accepted and answers 200, but opens
/// no review and does not move the status — only the reviewer can reinstate it.</para>
///
/// <para>For legacy templates, save edits first and request review separately. `submit_for_review:
/// true` submits the stored version and can return 200 without applying other edits.
/// Changes to approved content take effect immediately. Channels in re-review stop
/// sending until approved again. A requested AUTHENTICATION category becomes UTILITY
/// when the new or retained definition has a header.</para>
///
/// <para>Protected onboarding templates can return 400 BUSINESS_030. Legacy display
/// names reserve the `sent_` prefix.</para>
///
/// <para>None of those status rules applies to an STL template: its draft is editable
/// in any state, also while a version is in review, and what it sends changes only
/// once a submitted version is approved.</para>
///
/// <para>An STL template (`content_format: content`) takes `definition` as an STL
/// document (an object with `stlVersion`, see stl.schema.json), and `channel_definitions`
/// for channels with a document of their own (for example `rcs`; a null value takes
/// it away). Either replaces the draft; `submit_for_review` then submits it as the
/// next version, or answers the version already submitted when nothing changed. An
/// STL document that is not valid answers 400 VALIDATION_001 with `details` keyed
/// by the path inside it (for example `definition.buttons.0.url`, or `channel_definitions.rcs.body`).
/// A document that fails that schema check writes nothing; a submit refused for readiness
/// keeps the draft just saved (and `name`, `category` and `language`). An STL template's
/// `language` can change at any time. WhatsApp takes it with the next submit, also
/// when the content is unchanged, and keeps sending the approved version in its
/// own language until WhatsApp approves the new one. An STL `definition` or `channel_definitions`
/// on a legacy template answers 400 VALIDATION_001, and a legacy `definition` on
/// an STL template answers 409 CONFLICT_026.</para>
///
/// <para>Legacy definitions are deprecated and stop being accepted on 1 March 2027;
/// write templates as STL (an object with `stlVersion`). A request whose `definition`
/// is a legacy one is answered with the headers `Deprecation: true` and `Link: &lt;https://sent.dm/stl/1.0/stl.schema.json&gt;; rel="successor-version"`.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class TemplateUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? ID { get; init; }

    /// <summary>
    /// Template category: MARKETING, UTILITY, AUTHENTICATION When nonblank, use
    /// MARKETING, UTILITY or AUTHENTICATION.
    /// </summary>
    public string? Category
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("category");
        }
        init { this._rawBodyData.Set("category", value); }
    }

    /// <summary>
    /// STL documents of channels that send content of their own instead of definition,
    /// by channel name (for example sms). STL templates only; a null value takes
    /// that channel's own document away.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement?>? ChannelDefinitions
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<FrozenDictionary<string, JsonElement?>>(
                "channel_definitions"
            );
        }
        init
        {
            this._rawBodyData.Set<FrozenDictionary<string, JsonElement?>?>(
                "channel_definitions",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// A legacy definition (header, body, footer, buttons), or an STL document (an
    /// object with `stlVersion`, see stl.schema.json). An STL document is accepted
    /// on an STL template only. Legacy definitions are deprecated and stop being
    /// accepted on 1 March 2027; write templates as STL (an object with `stlVersion`).
    /// </summary>
    public TemplateUpdateParamsDefinition? Definition
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<TemplateUpdateParamsDefinition>("definition");
        }
        init { this._rawBodyData.Set("definition", value); }
    }

    /// <summary>
    /// Template language code (e.g., en_US)
    /// </summary>
    public string? Language
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("language");
        }
        init { this._rawBodyData.Set("language", value); }
    }

    /// <summary>
    /// Display name. Legacy templates reserve the sent_ prefix, ignoring leading
    /// whitespace and case.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("name");
        }
        init { this._rawBodyData.Set("name", value); }
    }

    /// <summary>
    /// Set to true to simulate this change. Validation can read live data. Rate limits
    /// and replay handling still apply.
    /// </summary>
    public bool? Sandbox
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("sandbox");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("sandbox", value);
        }
    }

    /// <summary>
    /// Whether to submit the template for review after updating (default: false)
    /// </summary>
    public bool? SubmitForReview
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("submit_for_review");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("submit_for_review", value);
        }
    }

    public string? IdempotencyKey
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>("Idempotency-Key");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawHeaderData.Set("Idempotency-Key", value);
        }
    }

    public string? XProfileID
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>("x-profile-id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawHeaderData.Set("x-profile-id", value);
        }
    }

    public TemplateUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParams(TemplateUpdateParams templateUpdateParams)
        : base(templateUpdateParams)
    {
        this.ID = templateUpdateParams.ID;

        this._rawBodyData = new(templateUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public TemplateUpdateParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string id
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.ID = id;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static TemplateUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string id
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            id
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["ID"] = JsonSerializer.SerializeToElement(this.ID),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(TemplateUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.ID?.Equals(other.ID) ?? other.ID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + string.Format("/v3/templates/{0}", this.ID)
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        );
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// A legacy definition (header, body, footer, buttons), or an STL document (an object
/// with `stlVersion`, see stl.schema.json). An STL document is accepted on an STL
/// template only. Legacy definitions are deprecated and stop being accepted on 1
/// March 2027; write templates as STL (an object with `stlVersion`).
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionConverter))]
public record class TemplateUpdateParamsDefinition : ModelBase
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

    public TemplateUpdateParamsDefinition(TemplateDefinition value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinition(
        TemplateUpdateParamsDefinitionStlMessage value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinition(JsonElement element)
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
    /// type <see cref="TemplateUpdateParamsDefinitionStlMessage"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStlMessage(out var value)) {
    ///     // `value` is of type `TemplateUpdateParamsDefinitionStlMessage`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStlMessage(
        [NotNullWhen(true)] out TemplateUpdateParamsDefinitionStlMessage? value
    )
    {
        value = this.Value as TemplateUpdateParamsDefinitionStlMessage;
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
    ///     (TemplateUpdateParamsDefinitionStlMessage value) =&gt; {...},
    ///     (JsonElement value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<TemplateDefinition> template,
        System::Action<TemplateUpdateParamsDefinitionStlMessage> stlMessage,
        System::Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case TemplateDefinition value:
                template(value);
                break;
            case TemplateUpdateParamsDefinitionStlMessage value:
                stlMessage(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of TemplateUpdateParamsDefinition"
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
    ///     (TemplateUpdateParamsDefinitionStlMessage value) =&gt; {...},
    ///     (JsonElement value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<TemplateDefinition, T> template,
        System::Func<TemplateUpdateParamsDefinitionStlMessage, T> stlMessage,
        System::Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            TemplateDefinition value => template(value),
            TemplateUpdateParamsDefinitionStlMessage value => stlMessage(value),
            JsonElement value => jsonElement(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of TemplateUpdateParamsDefinition"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinition(TemplateDefinition value) =>
        new(value);

    public static implicit operator TemplateUpdateParamsDefinition(
        TemplateUpdateParamsDefinitionStlMessage value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinition(JsonElement value) => new(value);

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
                "Data did not match any variant of TemplateUpdateParamsDefinition"
            );
        }
        this.Switch(
            (template) => template.Validate(),
            (stlMessage) => stlMessage.Validate(),
            (_) => { }
        );
    }

    public virtual bool Equals(TemplateUpdateParamsDefinition? other) =>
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
            TemplateUpdateParamsDefinitionStlMessage _ => 1,
            JsonElement _ => 2,
            _ => -1,
        };
    }
}

sealed class TemplateUpdateParamsDefinitionConverter
    : JsonConverter<TemplateUpdateParamsDefinition?>
{
    public override TemplateUpdateParamsDefinition? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<TemplateUpdateParamsDefinitionStlMessage>(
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
        TemplateUpdateParamsDefinition? value,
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
        TemplateUpdateParamsDefinitionStlMessage,
        TemplateUpdateParamsDefinitionStlMessageFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessage : JsonModel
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
    public required ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageStlVersion> StlVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageStlVersion>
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
    public TemplateUpdateParamsDefinitionStlMessageAuth? Auth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageAuth>(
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
    public IReadOnlyList<TemplateUpdateParamsDefinitionStlMessageButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplateUpdateParamsDefinitionStlMessageButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateUpdateParamsDefinitionStlMessageButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public TemplateUpdateParamsDefinitionStlMessageCard? Card
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageCard>(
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
    public TemplateUpdateParamsDefinitionStlMessageCarousel? Carousel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageCarousel>(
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

    public TemplateUpdateParamsDefinitionStlMessageContact? Contact
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageContact>(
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
    public ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageFormat>? Format
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageFormat>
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
    public TemplateUpdateParamsDefinitionStlMessageLink? Link
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageLink>(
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
    public TemplateUpdateParamsDefinitionStlMessageList? List
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageList>(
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

    public TemplateUpdateParamsDefinitionStlMessageLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageLocation>(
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
    public IReadOnlyList<TemplateUpdateParamsDefinitionStlMessageMedia>? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplateUpdateParamsDefinitionStlMessageMedia>
            >("media");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateUpdateParamsDefinitionStlMessageMedia>?>(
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
    public TemplateUpdateParamsDefinitionStlMessageOffer? Offer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageOffer>(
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
    public TemplateUpdateParamsDefinitionStlMessageTemplate? Template
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageTemplate>(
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

    public TemplateUpdateParamsDefinitionStlMessage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessage(
        TemplateUpdateParamsDefinitionStlMessage templateUpdateParamsDefinitionStlMessage
    )
        : base(templateUpdateParamsDefinitionStlMessage) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessage(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessage>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessage.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: none (document). Usage: Read it first to choose the parsing
/// rules for the rest of the message. Never remove it.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageStlVersionConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageStlVersion
{
    V1_0,
}

sealed class TemplateUpdateParamsDefinitionStlMessageStlVersionConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageStlVersion>
{
    public override TemplateUpdateParamsDefinitionStlMessageStlVersion Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "1.0" => TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0,
            _ => (TemplateUpdateParamsDefinitionStlMessageStlVersion)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageStlVersion value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageStlVersion.V1_0 => "1.0",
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
        TemplateUpdateParamsDefinitionStlMessageAuth,
        TemplateUpdateParamsDefinitionStlMessageAuthFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageAuth : JsonModel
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
    public required ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageAuthMethod> Method
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageAuthMethod>
            >("method");
        }
        init { this._rawData.Set("method", value); }
    }

    /// <summary>
    /// Aliases: Supported apps, Autofill apps. Group: Payments and authentication.
    /// Usage: Map it to WhatsApp's supported apps for a one-tap button. Needed for
    /// one-tap; other channels ignore it today.
    /// </summary>
    public IReadOnlyList<TemplateUpdateParamsDefinitionStlMessageAuthApp>? Apps
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplateUpdateParamsDefinitionStlMessageAuthApp>
            >("apps");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateUpdateParamsDefinitionStlMessageAuthApp>?>(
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
    public ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageAuthDelivery>? Delivery
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageAuthDelivery>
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

    public TemplateUpdateParamsDefinitionStlMessageAuth() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageAuth(
        TemplateUpdateParamsDefinitionStlMessageAuth templateUpdateParamsDefinitionStlMessageAuth
    )
        : base(templateUpdateParamsDefinitionStlMessageAuth) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageAuth(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageAuth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageAuthFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageAuthFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageAuth>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageAuth.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: OTP (otp). Group: Payments and authentication. Usage: Read it to choose
/// the kind of authentication; STL 1.0 has one-time codes only. Never remove it.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageAuthMethodConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageAuthMethod
{
    Otp,
}

sealed class TemplateUpdateParamsDefinitionStlMessageAuthMethodConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageAuthMethod>
{
    public override TemplateUpdateParamsDefinitionStlMessageAuthMethod Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "otp" => TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp,
            _ => (TemplateUpdateParamsDefinitionStlMessageAuthMethod)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageAuthMethod value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageAuthMethod.Otp => "otp",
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
        TemplateUpdateParamsDefinitionStlMessageAuthApp,
        TemplateUpdateParamsDefinitionStlMessageAuthAppFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageAuthApp : JsonModel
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

    public TemplateUpdateParamsDefinitionStlMessageAuthApp() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageAuthApp(
        TemplateUpdateParamsDefinitionStlMessageAuthApp templateUpdateParamsDefinitionStlMessageAuthApp
    )
        : base(templateUpdateParamsDefinitionStlMessageAuthApp) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageAuthApp(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageAuthApp(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageAuthAppFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageAuthApp FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageAuthAppFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageAuthApp>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageAuthApp FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageAuthApp.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: OTP button; Copy code (copyCode); One-tap (oneTap). Group: Payments
/// and authentication. Usage: Map it to the WhatsApp authentication button type.
/// Let the recipient copy or autofill the code in one tap; drop it on channels without
/// code buttons.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageAuthDeliveryConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageAuthDelivery
{
    CopyCode,
    OneTap,
}

sealed class TemplateUpdateParamsDefinitionStlMessageAuthDeliveryConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageAuthDelivery>
{
    public override TemplateUpdateParamsDefinitionStlMessageAuthDelivery Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "copyCode" => TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode,
            "oneTap" => TemplateUpdateParamsDefinitionStlMessageAuthDelivery.OneTap,
            _ => (TemplateUpdateParamsDefinitionStlMessageAuthDelivery)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageAuthDelivery value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageAuthDelivery.CopyCode => "copyCode",
                TemplateUpdateParamsDefinitionStlMessageAuthDelivery.OneTap => "oneTap",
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
        TemplateUpdateParamsDefinitionStlMessageButton,
        TemplateUpdateParamsDefinitionStlMessageButtonFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageButton : JsonModel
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
    public required ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageButtonType>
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
    public TemplateUpdateParamsDefinitionStlMessageButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageButtonEvent>(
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

    public TemplateUpdateParamsDefinitionStlMessageButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageButtonLocation>(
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
    public ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageButtonOpen>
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
    public ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageButtonSize>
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

    public TemplateUpdateParamsDefinitionStlMessageButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageButton(
        TemplateUpdateParamsDefinitionStlMessageButton templateUpdateParamsDefinitionStlMessageButton
    )
        : base(templateUpdateParamsDefinitionStlMessageButton) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageButton(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageButtonFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageButtonFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageButton>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageButtonTypeConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageButtonType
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

sealed class TemplateUpdateParamsDefinitionStlMessageButtonTypeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageButtonType>
{
    public override TemplateUpdateParamsDefinitionStlMessageButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => TemplateUpdateParamsDefinitionStlMessageButtonType.Reply,
            "url" => TemplateUpdateParamsDefinitionStlMessageButtonType.Url,
            "call" => TemplateUpdateParamsDefinitionStlMessageButtonType.Call,
            "copyCode" => TemplateUpdateParamsDefinitionStlMessageButtonType.CopyCode,
            "shareLocation" => TemplateUpdateParamsDefinitionStlMessageButtonType.ShareLocation,
            "viewLocation" => TemplateUpdateParamsDefinitionStlMessageButtonType.ViewLocation,
            "calendar" => TemplateUpdateParamsDefinitionStlMessageButtonType.Calendar,
            "flow" => TemplateUpdateParamsDefinitionStlMessageButtonType.Flow,
            _ => (TemplateUpdateParamsDefinitionStlMessageButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageButtonType.Reply => "reply",
                TemplateUpdateParamsDefinitionStlMessageButtonType.Url => "url",
                TemplateUpdateParamsDefinitionStlMessageButtonType.Call => "call",
                TemplateUpdateParamsDefinitionStlMessageButtonType.CopyCode => "copyCode",
                TemplateUpdateParamsDefinitionStlMessageButtonType.ShareLocation => "shareLocation",
                TemplateUpdateParamsDefinitionStlMessageButtonType.ViewLocation => "viewLocation",
                TemplateUpdateParamsDefinitionStlMessageButtonType.Calendar => "calendar",
                TemplateUpdateParamsDefinitionStlMessageButtonType.Flow => "flow",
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
        TemplateUpdateParamsDefinitionStlMessageButtonEvent,
        TemplateUpdateParamsDefinitionStlMessageButtonEventFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageButtonEvent : JsonModel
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

    public TemplateUpdateParamsDefinitionStlMessageButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageButtonEvent(
        TemplateUpdateParamsDefinitionStlMessageButtonEvent templateUpdateParamsDefinitionStlMessageButtonEvent
    )
        : base(templateUpdateParamsDefinitionStlMessageButtonEvent) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageButtonEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageButtonEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageButtonEventFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageButtonEventFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageButtonEvent>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateUpdateParamsDefinitionStlMessageButtonLocation,
        TemplateUpdateParamsDefinitionStlMessageButtonLocationFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude>(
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
    public required TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude>(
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

    public TemplateUpdateParamsDefinitionStlMessageButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageButtonLocation(
        TemplateUpdateParamsDefinitionStlMessageButtonLocation templateUpdateParamsDefinitionStlMessageButtonLocation
    )
        : base(templateUpdateParamsDefinitionStlMessageButtonLocation) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageButtonLocation(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageButtonLocationFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageButtonLocationFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageButtonLocation>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitudeConverter))]
public record class TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude : ModelBase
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

    public TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude"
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude(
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(
        TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude? other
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

sealed class TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitudeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude>
{
    public override TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude? Read(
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
        TemplateUpdateParamsDefinitionStlMessageButtonLocationLatitude value,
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
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitudeConverter))]
public record class TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude : ModelBase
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

    public TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude"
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude(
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(
        TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude? other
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

sealed class TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitudeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude>
{
    public override TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude? Read(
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
        TemplateUpdateParamsDefinitionStlMessageButtonLocationLongitude value,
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
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageButtonOpenConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageButtonOpen
{
    Browser,
    Webview,
}

sealed class TemplateUpdateParamsDefinitionStlMessageButtonOpenConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageButtonOpen>
{
    public override TemplateUpdateParamsDefinitionStlMessageButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser,
            "webview" => TemplateUpdateParamsDefinitionStlMessageButtonOpen.Webview,
            _ => (TemplateUpdateParamsDefinitionStlMessageButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageButtonOpen.Browser => "browser",
                TemplateUpdateParamsDefinitionStlMessageButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageButtonSizeConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class TemplateUpdateParamsDefinitionStlMessageButtonSizeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageButtonSize>
{
    public override TemplateUpdateParamsDefinitionStlMessageButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => TemplateUpdateParamsDefinitionStlMessageButtonSize.Full,
            "half" => TemplateUpdateParamsDefinitionStlMessageButtonSize.Half,
            "tall" => TemplateUpdateParamsDefinitionStlMessageButtonSize.Tall,
            _ => (TemplateUpdateParamsDefinitionStlMessageButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageButtonSize.Full => "full",
                TemplateUpdateParamsDefinitionStlMessageButtonSize.Half => "half",
                TemplateUpdateParamsDefinitionStlMessageButtonSize.Tall => "tall",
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
        TemplateUpdateParamsDefinitionStlMessageCard,
        TemplateUpdateParamsDefinitionStlMessageCardFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageCard : JsonModel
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
    public IReadOnlyList<TemplateUpdateParamsDefinitionStlMessageCardButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplateUpdateParamsDefinitionStlMessageCardButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateUpdateParamsDefinitionStlMessageCardButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: Card layout. Group: Rich card. Usage: Map it to the RCS standalone
    /// card's orientation and media height. Arrange the card; drop it on every other channel.
    /// </summary>
    public TemplateUpdateParamsDefinitionStlMessageCardLayout? Layout
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageCardLayout>(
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

    public TemplateUpdateParamsDefinitionStlMessageCardMedia? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageCardMedia>(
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

    public TemplateUpdateParamsDefinitionStlMessageCard() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageCard(
        TemplateUpdateParamsDefinitionStlMessageCard templateUpdateParamsDefinitionStlMessageCard
    )
        : base(templateUpdateParamsDefinitionStlMessageCard) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageCard(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageCard(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageCardFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageCardFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageCard>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageCard.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateUpdateParamsDefinitionStlMessageCardButton,
        TemplateUpdateParamsDefinitionStlMessageCardButtonFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageCardButton : JsonModel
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
    public required ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCardButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCardButtonType>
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
    public TemplateUpdateParamsDefinitionStlMessageCardButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageCardButtonEvent>(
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

    public TemplateUpdateParamsDefinitionStlMessageCardButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageCardButtonLocation>(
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
    public ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCardButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCardButtonOpen>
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
    public ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCardButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCardButtonSize>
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

    public TemplateUpdateParamsDefinitionStlMessageCardButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageCardButton(
        TemplateUpdateParamsDefinitionStlMessageCardButton templateUpdateParamsDefinitionStlMessageCardButton
    )
        : base(templateUpdateParamsDefinitionStlMessageCardButton) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageCardButton(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageCardButton(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageCardButtonFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageCardButtonFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageCardButton>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageCardButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCardButtonTypeConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageCardButtonType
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

sealed class TemplateUpdateParamsDefinitionStlMessageCardButtonTypeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCardButtonType>
{
    public override TemplateUpdateParamsDefinitionStlMessageCardButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply,
            "url" => TemplateUpdateParamsDefinitionStlMessageCardButtonType.Url,
            "call" => TemplateUpdateParamsDefinitionStlMessageCardButtonType.Call,
            "copyCode" => TemplateUpdateParamsDefinitionStlMessageCardButtonType.CopyCode,
            "shareLocation" => TemplateUpdateParamsDefinitionStlMessageCardButtonType.ShareLocation,
            "viewLocation" => TemplateUpdateParamsDefinitionStlMessageCardButtonType.ViewLocation,
            "calendar" => TemplateUpdateParamsDefinitionStlMessageCardButtonType.Calendar,
            "flow" => TemplateUpdateParamsDefinitionStlMessageCardButtonType.Flow,
            _ => (TemplateUpdateParamsDefinitionStlMessageCardButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageCardButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageCardButtonType.Reply => "reply",
                TemplateUpdateParamsDefinitionStlMessageCardButtonType.Url => "url",
                TemplateUpdateParamsDefinitionStlMessageCardButtonType.Call => "call",
                TemplateUpdateParamsDefinitionStlMessageCardButtonType.CopyCode => "copyCode",
                TemplateUpdateParamsDefinitionStlMessageCardButtonType.ShareLocation =>
                    "shareLocation",
                TemplateUpdateParamsDefinitionStlMessageCardButtonType.ViewLocation =>
                    "viewLocation",
                TemplateUpdateParamsDefinitionStlMessageCardButtonType.Calendar => "calendar",
                TemplateUpdateParamsDefinitionStlMessageCardButtonType.Flow => "flow",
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
        TemplateUpdateParamsDefinitionStlMessageCardButtonEvent,
        TemplateUpdateParamsDefinitionStlMessageCardButtonEventFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageCardButtonEvent : JsonModel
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

    public TemplateUpdateParamsDefinitionStlMessageCardButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageCardButtonEvent(
        TemplateUpdateParamsDefinitionStlMessageCardButtonEvent templateUpdateParamsDefinitionStlMessageCardButtonEvent
    )
        : base(templateUpdateParamsDefinitionStlMessageCardButtonEvent) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageCardButtonEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageCardButtonEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageCardButtonEventFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageCardButtonEventFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageCardButtonEvent>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageCardButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateUpdateParamsDefinitionStlMessageCardButtonLocation,
        TemplateUpdateParamsDefinitionStlMessageCardButtonLocationFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageCardButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude>(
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
    public required TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude>(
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

    public TemplateUpdateParamsDefinitionStlMessageCardButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageCardButtonLocation(
        TemplateUpdateParamsDefinitionStlMessageCardButtonLocation templateUpdateParamsDefinitionStlMessageCardButtonLocation
    )
        : base(templateUpdateParamsDefinitionStlMessageCardButtonLocation) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageCardButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageCardButtonLocation(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageCardButtonLocationFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageCardButtonLocationFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageCardButtonLocation>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageCardButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitudeConverter))]
public record class TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude : ModelBase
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

    public TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude"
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude(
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(
        TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude? other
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

sealed class TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitudeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude>
{
    public override TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude? Read(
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
        TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLatitude value,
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
    typeof(TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitudeConverter)
)]
public record class TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude : ModelBase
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

    public TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude"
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude(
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(
        TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude? other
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

sealed class TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitudeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude>
{
    public override TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude? Read(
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
        TemplateUpdateParamsDefinitionStlMessageCardButtonLocationLongitude value,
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
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCardButtonOpenConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageCardButtonOpen
{
    Browser,
    Webview,
}

sealed class TemplateUpdateParamsDefinitionStlMessageCardButtonOpenConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCardButtonOpen>
{
    public override TemplateUpdateParamsDefinitionStlMessageCardButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser,
            "webview" => TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Webview,
            _ => (TemplateUpdateParamsDefinitionStlMessageCardButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageCardButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Browser => "browser",
                TemplateUpdateParamsDefinitionStlMessageCardButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCardButtonSizeConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageCardButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class TemplateUpdateParamsDefinitionStlMessageCardButtonSizeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCardButtonSize>
{
    public override TemplateUpdateParamsDefinitionStlMessageCardButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full,
            "half" => TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Half,
            "tall" => TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Tall,
            _ => (TemplateUpdateParamsDefinitionStlMessageCardButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageCardButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Full => "full",
                TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Half => "half",
                TemplateUpdateParamsDefinitionStlMessageCardButtonSize.Tall => "tall",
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
        TemplateUpdateParamsDefinitionStlMessageCardLayout,
        TemplateUpdateParamsDefinitionStlMessageCardLayoutFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageCardLayout : JsonModel
{
    /// <summary>
    /// Aliases: Media height. Group: Rich card. Usage: Map it to the RCS media height
    /// (short 112, medium 168, tall 264 DP). Size the card's media; drop it elsewhere.
    /// </summary>
    public ApiEnum<
        string,
        TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight
    >? MediaHeight
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight>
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
        TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation
    >? Orientation
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation>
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

    public TemplateUpdateParamsDefinitionStlMessageCardLayout() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageCardLayout(
        TemplateUpdateParamsDefinitionStlMessageCardLayout templateUpdateParamsDefinitionStlMessageCardLayout
    )
        : base(templateUpdateParamsDefinitionStlMessageCardLayout) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageCardLayout(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageCardLayout(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageCardLayoutFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageCardLayout FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageCardLayoutFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageCardLayout>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageCardLayout FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageCardLayout.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Media height. Group: Rich card. Usage: Map it to the RCS media height
/// (short 112, medium 168, tall 264 DP). Size the card's media; drop it elsewhere.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeightConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight
{
    Short,
    Medium,
    Tall,
}

sealed class TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeightConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight>
{
    public override TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "short" => TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short,
            "medium" => TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Medium,
            "tall" => TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Tall,
            _ => (TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Short => "short",
                TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Medium => "medium",
                TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight.Tall => "tall",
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
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientationConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation
{
    Vertical,
    Horizontal,
}

sealed class TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientationConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation>
{
    public override TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "vertical" => TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical,
            "horizontal" =>
                TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Horizontal,
            _ => (TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Vertical =>
                    "vertical",
                TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation.Horizontal =>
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
        TemplateUpdateParamsDefinitionStlMessageCardMedia,
        TemplateUpdateParamsDefinitionStlMessageCardMediaFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageCardMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCardMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCardMediaType>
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
    public required TemplateUpdateParamsDefinitionStlMessageCardMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateUpdateParamsDefinitionStlMessageCardMediaUrl>(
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

    public TemplateUpdateParamsDefinitionStlMessageCardMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageCardMedia(
        TemplateUpdateParamsDefinitionStlMessageCardMedia templateUpdateParamsDefinitionStlMessageCardMedia
    )
        : base(templateUpdateParamsDefinitionStlMessageCardMedia) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageCardMedia(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageCardMedia(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageCardMediaFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageCardMediaFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageCardMedia>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageCardMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCardMediaTypeConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageCardMediaType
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

sealed class TemplateUpdateParamsDefinitionStlMessageCardMediaTypeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCardMediaType>
{
    public override TemplateUpdateParamsDefinitionStlMessageCardMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image,
            "video" => TemplateUpdateParamsDefinitionStlMessageCardMediaType.Video,
            "audio" => TemplateUpdateParamsDefinitionStlMessageCardMediaType.Audio,
            "document" => TemplateUpdateParamsDefinitionStlMessageCardMediaType.Document,
            "animation" => TemplateUpdateParamsDefinitionStlMessageCardMediaType.Animation,
            "sticker" => TemplateUpdateParamsDefinitionStlMessageCardMediaType.Sticker,
            "voice" => TemplateUpdateParamsDefinitionStlMessageCardMediaType.Voice,
            "videoNote" => TemplateUpdateParamsDefinitionStlMessageCardMediaType.VideoNote,
            "livePhoto" => TemplateUpdateParamsDefinitionStlMessageCardMediaType.LivePhoto,
            _ => (TemplateUpdateParamsDefinitionStlMessageCardMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageCardMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageCardMediaType.Image => "image",
                TemplateUpdateParamsDefinitionStlMessageCardMediaType.Video => "video",
                TemplateUpdateParamsDefinitionStlMessageCardMediaType.Audio => "audio",
                TemplateUpdateParamsDefinitionStlMessageCardMediaType.Document => "document",
                TemplateUpdateParamsDefinitionStlMessageCardMediaType.Animation => "animation",
                TemplateUpdateParamsDefinitionStlMessageCardMediaType.Sticker => "sticker",
                TemplateUpdateParamsDefinitionStlMessageCardMediaType.Voice => "voice",
                TemplateUpdateParamsDefinitionStlMessageCardMediaType.VideoNote => "videoNote",
                TemplateUpdateParamsDefinitionStlMessageCardMediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCardMediaUrlConverter))]
public record class TemplateUpdateParamsDefinitionStlMessageCardMediaUrl : ModelBase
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

    public TemplateUpdateParamsDefinitionStlMessageCardMediaUrl(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageCardMediaUrl(JsonElement element)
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
                    "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCardMediaUrl"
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCardMediaUrl"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageCardMediaUrl(
        JsonElement value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageCardMediaUrl(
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCardMediaUrl"
            );
        }
    }

    public virtual bool Equals(TemplateUpdateParamsDefinitionStlMessageCardMediaUrl? other) =>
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

sealed class TemplateUpdateParamsDefinitionStlMessageCardMediaUrlConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCardMediaUrl>
{
    public override TemplateUpdateParamsDefinitionStlMessageCardMediaUrl? Read(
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
        TemplateUpdateParamsDefinitionStlMessageCardMediaUrl value,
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
        TemplateUpdateParamsDefinitionStlMessageCarousel,
        TemplateUpdateParamsDefinitionStlMessageCarouselFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageCarousel : JsonModel
{
    /// <summary>
    /// Aliases: Cards. Group: Carousel. Usage: Map each item to one carousel card,
    /// in order. Show one swipeable card per item; past a channel's count (Viber
    /// 2–5), drop the last cards.
    /// </summary>
    public required IReadOnlyList<TemplateUpdateParamsDefinitionStlMessageCarouselCard> Cards
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<TemplateUpdateParamsDefinitionStlMessageCarouselCard>
            >("cards");
        }
        init
        {
            this._rawData.Set<ImmutableArray<TemplateUpdateParamsDefinitionStlMessageCarouselCard>>(
                "cards",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: Card width. Group: Carousel. Usage: Map it to the RCS carousel card
    /// width (small 180 DP, medium 296 DP). Size the cards; drop it on every other channel.
    /// </summary>
    public ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCarouselWidth>? Width
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCarouselWidth>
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

    public TemplateUpdateParamsDefinitionStlMessageCarousel() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageCarousel(
        TemplateUpdateParamsDefinitionStlMessageCarousel templateUpdateParamsDefinitionStlMessageCarousel
    )
        : base(templateUpdateParamsDefinitionStlMessageCarousel) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageCarousel(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageCarousel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageCarouselFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageCarousel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageCarousel(
        IReadOnlyList<TemplateUpdateParamsDefinitionStlMessageCarouselCard> cards
    )
        : this()
    {
        this.Cards = cards;
    }
}

class TemplateUpdateParamsDefinitionStlMessageCarouselFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageCarousel>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageCarousel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageCarousel.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateUpdateParamsDefinitionStlMessageCarouselCard,
        TemplateUpdateParamsDefinitionStlMessageCarouselCardFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageCarouselCard : JsonModel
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
    public IReadOnlyList<TemplateUpdateParamsDefinitionStlMessageCarouselCardButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<TemplateUpdateParamsDefinitionStlMessageCarouselCardButton>
            >("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateUpdateParamsDefinitionStlMessageCarouselCardButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia>(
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

    public TemplateUpdateParamsDefinitionStlMessageCarouselCard() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageCarouselCard(
        TemplateUpdateParamsDefinitionStlMessageCarouselCard templateUpdateParamsDefinitionStlMessageCarouselCard
    )
        : base(templateUpdateParamsDefinitionStlMessageCarouselCard) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageCarouselCard(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageCarouselCard(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageCarouselCardFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageCarouselCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageCarouselCardFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageCarouselCard>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageCarouselCard FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageCarouselCard.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButton,
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageCarouselCardButton : JsonModel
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
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType
    > Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType>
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
    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent>(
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

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation>(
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
    public ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen>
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
    public ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize>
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

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButton(
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButton templateUpdateParamsDefinitionStlMessageCarouselCardButton
    )
        : base(templateUpdateParamsDefinitionStlMessageCarouselCardButton) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButton(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageCarouselCardButton(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageCarouselCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageCarouselCardButton>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageCarouselCardButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonTypeConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType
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

sealed class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonTypeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType>
{
    public override TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply,
            "url" => TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Url,
            "call" => TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Call,
            "copyCode" => TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.CopyCode,
            "shareLocation" =>
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.ShareLocation,
            "viewLocation" =>
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.ViewLocation,
            "calendar" => TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Calendar,
            "flow" => TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Flow,
            _ => (TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Reply => "reply",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Url => "url",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Call => "call",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.CopyCode =>
                    "copyCode",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.ShareLocation =>
                    "shareLocation",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.ViewLocation =>
                    "viewLocation",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Calendar =>
                    "calendar",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType.Flow => "flow",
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
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent,
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEventFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent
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

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent(
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent templateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent
    )
        : base(templateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEventFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEventFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation,
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation
    : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude>(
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
    public required TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude>(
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

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation(
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation templateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation
    )
        : base(templateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocation.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(
    typeof(TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitudeConverter)
)]
public record class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude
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

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude(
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
                    "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude"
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude(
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude? other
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

sealed class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitudeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude>
{
    public override TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude? Read(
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
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLatitude value,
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
    typeof(TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitudeConverter)
)]
public record class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude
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

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude(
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
                    "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude"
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude(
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude? other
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

sealed class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitudeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude>
{
    public override TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude? Read(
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
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonLocationLongitude value,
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
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpenConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen
{
    Browser,
    Webview,
}

sealed class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpenConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen>
{
    public override TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser,
            "webview" => TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Webview,
            _ => (TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Browser => "browser",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSizeConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSizeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize>
{
    public override TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full,
            "half" => TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Half,
            "tall" => TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Tall,
            _ => (TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Full => "full",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Half => "half",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize.Tall => "tall",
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
        TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia,
        TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia : JsonModel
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
        TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType
    > Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType>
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
    public required TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl>(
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

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia(
        TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia templateUpdateParamsDefinitionStlMessageCarouselCardMedia
    )
        : base(templateUpdateParamsDefinitionStlMessageCarouselCardMedia) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageCarouselCardMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaTypeConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType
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

sealed class TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaTypeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType>
{
    public override TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image,
            "video" => TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Video,
            "audio" => TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Audio,
            "document" => TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Document,
            "animation" => TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Animation,
            "sticker" => TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Sticker,
            "voice" => TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Voice,
            "videoNote" => TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.VideoNote,
            "livePhoto" => TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.LivePhoto,
            _ => (TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Image => "image",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Video => "video",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Audio => "audio",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Document =>
                    "document",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Animation =>
                    "animation",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Sticker => "sticker",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.Voice => "voice",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.VideoNote =>
                    "videoNote",
                TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType.LivePhoto =>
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
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrlConverter))]
public record class TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl : ModelBase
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

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl(JsonElement element)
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
                    "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl"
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl(
        JsonElement value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl(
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl"
            );
        }
    }

    public virtual bool Equals(
        TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl? other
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

sealed class TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrlConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl>
{
    public override TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl? Read(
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
        TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaUrl value,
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
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageCarouselWidthConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageCarouselWidth
{
    Small,
    Medium,
}

sealed class TemplateUpdateParamsDefinitionStlMessageCarouselWidthConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageCarouselWidth>
{
    public override TemplateUpdateParamsDefinitionStlMessageCarouselWidth Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "small" => TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small,
            "medium" => TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Medium,
            _ => (TemplateUpdateParamsDefinitionStlMessageCarouselWidth)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageCarouselWidth value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Small => "small",
                TemplateUpdateParamsDefinitionStlMessageCarouselWidth.Medium => "medium",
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
        TemplateUpdateParamsDefinitionStlMessageContact,
        TemplateUpdateParamsDefinitionStlMessageContactFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageContact : JsonModel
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

    public TemplateUpdateParamsDefinitionStlMessageContact() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageContact(
        TemplateUpdateParamsDefinitionStlMessageContact templateUpdateParamsDefinitionStlMessageContact
    )
        : base(templateUpdateParamsDefinitionStlMessageContact) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageContact(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageContact(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageContactFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageContact FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageContact(string name)
        : this()
    {
        this.Name = name;
    }
}

class TemplateUpdateParamsDefinitionStlMessageContactFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageContact>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageContact FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageContact.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Formatting; Markdown (markdown). Group: Text formatting. Usage: Read
/// it to turn STL marks in the text into the channel's markup. Where a channel has
/// no formatting, strip the marks and keep the words; a good candidate to simplify
/// to plain.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageFormatConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageFormat
{
    Plain,
    Markdown,
}

sealed class TemplateUpdateParamsDefinitionStlMessageFormatConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageFormat>
{
    public override TemplateUpdateParamsDefinitionStlMessageFormat Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "plain" => TemplateUpdateParamsDefinitionStlMessageFormat.Plain,
            "markdown" => TemplateUpdateParamsDefinitionStlMessageFormat.Markdown,
            _ => (TemplateUpdateParamsDefinitionStlMessageFormat)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageFormat value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageFormat.Plain => "plain",
                TemplateUpdateParamsDefinitionStlMessageFormat.Markdown => "markdown",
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
        TemplateUpdateParamsDefinitionStlMessageLink,
        TemplateUpdateParamsDefinitionStlMessageLinkFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageLink : JsonModel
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

    public TemplateUpdateParamsDefinitionStlMessageLink() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageLink(
        TemplateUpdateParamsDefinitionStlMessageLink templateUpdateParamsDefinitionStlMessageLink
    )
        : base(templateUpdateParamsDefinitionStlMessageLink) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageLink(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageLink(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageLinkFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageLink FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageLink(string url)
        : this()
    {
        this.Url = url;
    }
}

class TemplateUpdateParamsDefinitionStlMessageLinkFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageLink>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageLink FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageLink.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: List message, List picker. Group: Lists and pickers. Usage: Map it to
/// the Viber list message or the Apple list picker; the body is the list's prompt.
/// Let the recipient pick from a menu; elsewhere a good candidate to simplify into
/// reply buttons or numbered lines in the body.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TemplateUpdateParamsDefinitionStlMessageList,
        TemplateUpdateParamsDefinitionStlMessageListFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageList : JsonModel
{
    /// <summary>
    /// Aliases: Sections. Group: Lists and pickers. Usage: Map each item to an Apple
    /// list picker section; Viber takes one section. Group the options; merge them
    /// into one section where a channel has no sections.
    /// </summary>
    public required IReadOnlyList<TemplateUpdateParamsDefinitionStlMessageListSection> Sections
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<TemplateUpdateParamsDefinitionStlMessageListSection>
            >("sections");
        }
        init
        {
            this._rawData.Set<ImmutableArray<TemplateUpdateParamsDefinitionStlMessageListSection>>(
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

    public TemplateUpdateParamsDefinitionStlMessageList() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageList(
        TemplateUpdateParamsDefinitionStlMessageList templateUpdateParamsDefinitionStlMessageList
    )
        : base(templateUpdateParamsDefinitionStlMessageList) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageList(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageList(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageListFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageList FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageList(
        IReadOnlyList<TemplateUpdateParamsDefinitionStlMessageListSection> sections
    )
        : this()
    {
        this.Sections = sections;
    }
}

class TemplateUpdateParamsDefinitionStlMessageListFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageList>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageList FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageList.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateUpdateParamsDefinitionStlMessageListSection,
        TemplateUpdateParamsDefinitionStlMessageListSectionFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageListSection : JsonModel
{
    /// <summary>
    /// Aliases: Selectable replies, Items. Group: Lists and pickers. Usage: Map
    /// each item to one list option. Show the options to pick from; past a channel's
    /// count (Viber 2–5), drop the last items.
    /// </summary>
    public required IReadOnlyList<TemplateUpdateParamsDefinitionStlMessageListSectionItem> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<TemplateUpdateParamsDefinitionStlMessageListSectionItem>
            >("items");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<TemplateUpdateParamsDefinitionStlMessageListSectionItem>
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

    public TemplateUpdateParamsDefinitionStlMessageListSection() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageListSection(
        TemplateUpdateParamsDefinitionStlMessageListSection templateUpdateParamsDefinitionStlMessageListSection
    )
        : base(templateUpdateParamsDefinitionStlMessageListSection) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageListSection(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageListSection(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageListSectionFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageListSection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageListSection(
        IReadOnlyList<TemplateUpdateParamsDefinitionStlMessageListSectionItem> items
    )
        : this()
    {
        this.Items = items;
    }
}

class TemplateUpdateParamsDefinitionStlMessageListSectionFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageListSection>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageListSection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageListSection.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateUpdateParamsDefinitionStlMessageListSectionItem,
        TemplateUpdateParamsDefinitionStlMessageListSectionItemFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageListSectionItem : JsonModel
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

    public TemplateUpdateParamsDefinitionStlMessageListSectionItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageListSectionItem(
        TemplateUpdateParamsDefinitionStlMessageListSectionItem templateUpdateParamsDefinitionStlMessageListSectionItem
    )
        : base(templateUpdateParamsDefinitionStlMessageListSectionItem) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageListSectionItem(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageListSectionItem(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageListSectionItemFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageListSectionItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageListSectionItemFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageListSectionItem>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageListSectionItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageListSectionItem.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateUpdateParamsDefinitionStlMessageLocation,
        TemplateUpdateParamsDefinitionStlMessageLocationFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required TemplateUpdateParamsDefinitionStlMessageLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateUpdateParamsDefinitionStlMessageLocationLatitude>(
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
    public required TemplateUpdateParamsDefinitionStlMessageLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateUpdateParamsDefinitionStlMessageLocationLongitude>(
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

    public TemplateUpdateParamsDefinitionStlMessageLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageLocation(
        TemplateUpdateParamsDefinitionStlMessageLocation templateUpdateParamsDefinitionStlMessageLocation
    )
        : base(templateUpdateParamsDefinitionStlMessageLocation) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageLocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageLocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageLocationFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageLocationFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageLocation>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageLocationLatitudeConverter))]
public record class TemplateUpdateParamsDefinitionStlMessageLocationLatitude : ModelBase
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

    public TemplateUpdateParamsDefinitionStlMessageLocationLatitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageLocationLatitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageLocationLatitude"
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageLocationLatitude"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageLocationLatitude(
        double value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageLocationLatitude(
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageLocationLatitude"
            );
        }
    }

    public virtual bool Equals(TemplateUpdateParamsDefinitionStlMessageLocationLatitude? other) =>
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

sealed class TemplateUpdateParamsDefinitionStlMessageLocationLatitudeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageLocationLatitude>
{
    public override TemplateUpdateParamsDefinitionStlMessageLocationLatitude? Read(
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
        TemplateUpdateParamsDefinitionStlMessageLocationLatitude value,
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
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageLocationLongitudeConverter))]
public record class TemplateUpdateParamsDefinitionStlMessageLocationLongitude : ModelBase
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

    public TemplateUpdateParamsDefinitionStlMessageLocationLongitude(
        double value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageLocationLongitude(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageLocationLongitude"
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageLocationLongitude"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageLocationLongitude(
        double value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageLocationLongitude(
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageLocationLongitude"
            );
        }
    }

    public virtual bool Equals(TemplateUpdateParamsDefinitionStlMessageLocationLongitude? other) =>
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

sealed class TemplateUpdateParamsDefinitionStlMessageLocationLongitudeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageLocationLongitude>
{
    public override TemplateUpdateParamsDefinitionStlMessageLocationLongitude? Read(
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
        TemplateUpdateParamsDefinitionStlMessageLocationLongitude value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        TemplateUpdateParamsDefinitionStlMessageMedia,
        TemplateUpdateParamsDefinitionStlMessageMediaFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageMediaType>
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
    public required TemplateUpdateParamsDefinitionStlMessageMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateUpdateParamsDefinitionStlMessageMediaUrl>(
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

    public TemplateUpdateParamsDefinitionStlMessageMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageMedia(
        TemplateUpdateParamsDefinitionStlMessageMedia templateUpdateParamsDefinitionStlMessageMedia
    )
        : base(templateUpdateParamsDefinitionStlMessageMedia) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageMedia(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageMedia(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageMediaFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageMediaFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageMedia>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageMediaTypeConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageMediaType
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

sealed class TemplateUpdateParamsDefinitionStlMessageMediaTypeConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageMediaType>
{
    public override TemplateUpdateParamsDefinitionStlMessageMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => TemplateUpdateParamsDefinitionStlMessageMediaType.Image,
            "video" => TemplateUpdateParamsDefinitionStlMessageMediaType.Video,
            "audio" => TemplateUpdateParamsDefinitionStlMessageMediaType.Audio,
            "document" => TemplateUpdateParamsDefinitionStlMessageMediaType.Document,
            "animation" => TemplateUpdateParamsDefinitionStlMessageMediaType.Animation,
            "sticker" => TemplateUpdateParamsDefinitionStlMessageMediaType.Sticker,
            "voice" => TemplateUpdateParamsDefinitionStlMessageMediaType.Voice,
            "videoNote" => TemplateUpdateParamsDefinitionStlMessageMediaType.VideoNote,
            "livePhoto" => TemplateUpdateParamsDefinitionStlMessageMediaType.LivePhoto,
            _ => (TemplateUpdateParamsDefinitionStlMessageMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageMediaType.Image => "image",
                TemplateUpdateParamsDefinitionStlMessageMediaType.Video => "video",
                TemplateUpdateParamsDefinitionStlMessageMediaType.Audio => "audio",
                TemplateUpdateParamsDefinitionStlMessageMediaType.Document => "document",
                TemplateUpdateParamsDefinitionStlMessageMediaType.Animation => "animation",
                TemplateUpdateParamsDefinitionStlMessageMediaType.Sticker => "sticker",
                TemplateUpdateParamsDefinitionStlMessageMediaType.Voice => "voice",
                TemplateUpdateParamsDefinitionStlMessageMediaType.VideoNote => "videoNote",
                TemplateUpdateParamsDefinitionStlMessageMediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageMediaUrlConverter))]
public record class TemplateUpdateParamsDefinitionStlMessageMediaUrl : ModelBase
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

    public TemplateUpdateParamsDefinitionStlMessageMediaUrl(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageMediaUrl(JsonElement element)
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
                    "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageMediaUrl"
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageMediaUrl"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageMediaUrl(
        JsonElement value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageMediaUrl(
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageMediaUrl"
            );
        }
    }

    public virtual bool Equals(TemplateUpdateParamsDefinitionStlMessageMediaUrl? other) =>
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

sealed class TemplateUpdateParamsDefinitionStlMessageMediaUrlConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageMediaUrl>
{
    public override TemplateUpdateParamsDefinitionStlMessageMediaUrl? Read(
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
        TemplateUpdateParamsDefinitionStlMessageMediaUrl value,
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
        TemplateUpdateParamsDefinitionStlMessageOffer,
        TemplateUpdateParamsDefinitionStlMessageOfferFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageOffer : JsonModel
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
    public TemplateUpdateParamsDefinitionStlMessageOfferExpiry? Expiry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateUpdateParamsDefinitionStlMessageOfferExpiry>(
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

    public TemplateUpdateParamsDefinitionStlMessageOffer() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageOffer(
        TemplateUpdateParamsDefinitionStlMessageOffer templateUpdateParamsDefinitionStlMessageOffer
    )
        : base(templateUpdateParamsDefinitionStlMessageOffer) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageOffer(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageOffer(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageOfferFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageOffer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageOfferFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageOffer>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageOffer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageOffer.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Expiry date. Group: Commerce and offers. Usage: Map it to the offer's
/// expiry date. Say when the offer ends. May be a variable ({{name}}) filled with
/// an ISO 8601 date-time per send. Required unless countdown is false.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageOfferExpiryConverter))]
public record class TemplateUpdateParamsDefinitionStlMessageOfferExpiry : ModelBase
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

    public TemplateUpdateParamsDefinitionStlMessageOfferExpiry(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinitionStlMessageOfferExpiry(JsonElement element)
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
                    "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageOfferExpiry"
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageOfferExpiry"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageOfferExpiry(
        JsonElement value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinitionStlMessageOfferExpiry(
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
                "Data did not match any variant of TemplateUpdateParamsDefinitionStlMessageOfferExpiry"
            );
        }
    }

    public virtual bool Equals(TemplateUpdateParamsDefinitionStlMessageOfferExpiry? other) =>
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

sealed class TemplateUpdateParamsDefinitionStlMessageOfferExpiryConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageOfferExpiry>
{
    public override TemplateUpdateParamsDefinitionStlMessageOfferExpiry? Read(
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
        TemplateUpdateParamsDefinitionStlMessageOfferExpiry value,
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
        TemplateUpdateParamsDefinitionStlMessageTemplate,
        TemplateUpdateParamsDefinitionStlMessageTemplateFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageTemplate : JsonModel
{
    /// <summary>
    /// Aliases: Template category. Group: Approved templates and free-form messages.
    /// Usage: Map it to the template category for review, and check category-only
    /// features against it (a carousel is marketing only; a location header is utility
    /// and marketing only). Drop it on free-form channels.
    /// </summary>
    public ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageTemplateCategory>? Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, TemplateUpdateParamsDefinitionStlMessageTemplateCategory>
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
        TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
    >? Variables
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                FrozenDictionary<
                    string,
                    TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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
                TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem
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

    public TemplateUpdateParamsDefinitionStlMessageTemplate() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageTemplate(
        TemplateUpdateParamsDefinitionStlMessageTemplate templateUpdateParamsDefinitionStlMessageTemplate
    )
        : base(templateUpdateParamsDefinitionStlMessageTemplate) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageTemplate(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageTemplate(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageTemplateFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateUpdateParamsDefinitionStlMessageTemplateFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageTemplate>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageTemplate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageTemplate.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Template category. Group: Approved templates and free-form messages.
/// Usage: Map it to the template category for review, and check category-only features
/// against it (a carousel is marketing only; a location header is utility and marketing
/// only). Drop it on free-form channels.
/// </summary>
[JsonConverter(typeof(TemplateUpdateParamsDefinitionStlMessageTemplateCategoryConverter))]
public enum TemplateUpdateParamsDefinitionStlMessageTemplateCategory
{
    Marketing,
    Utility,
    Authentication,
}

sealed class TemplateUpdateParamsDefinitionStlMessageTemplateCategoryConverter
    : JsonConverter<TemplateUpdateParamsDefinitionStlMessageTemplateCategory>
{
    public override TemplateUpdateParamsDefinitionStlMessageTemplateCategory Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "marketing" => TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing,
            "utility" => TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Utility,
            "authentication" =>
                TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Authentication,
            _ => (TemplateUpdateParamsDefinitionStlMessageTemplateCategory)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateUpdateParamsDefinitionStlMessageTemplateCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Marketing => "marketing",
                TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Utility => "utility",
                TemplateUpdateParamsDefinitionStlMessageTemplateCategory.Authentication =>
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
        TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem,
        TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItemFromRaw
    >)
)]
public sealed record class TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem : JsonModel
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

    public TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem(
        TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem templateUpdateParamsDefinitionStlMessageTemplateVariablesItem
    )
        : base(templateUpdateParamsDefinitionStlMessageTemplateVariablesItem) { }
#pragma warning restore CS8618

    public TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItemFromRaw.FromRawUnchecked"/>
    public static TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem(string example)
        : this()
    {
        this.Example = example;
    }
}

class TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItemFromRaw
    : IFromRawJson<TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem>
{
    /// <inheritdoc/>
    public TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateUpdateParamsDefinitionStlMessageTemplateVariablesItem.FromRawUnchecked(rawData);
}
