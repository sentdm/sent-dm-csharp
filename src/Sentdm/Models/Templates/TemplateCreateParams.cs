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
/// Creates a new message template with header, body, footer, and buttons. The template
/// can be submitted for review immediately or saved as draft for later submission.
/// `name` is optional: when omitted or blank, a name is generated from the template's
/// content. It can be changed afterwards with `PUT /v3/templates/{id}`. `definition`
/// is either a legacy definition or an STL document (an object with `stlVersion`,
/// see stl.schema.json). An STL template left without `name` or `language` (or with
/// `language` set to `AUTO`) gets them from its text, and one left without `category`
/// gets one too; its optional `channel_definitions` gives channels STL documents
/// of their own (for example `sms`), and `submit_for_review` submits it. It answers
/// `content_format: content` with the STL under `pending` until a version is approved.
/// An STL template's `language` can be changed with `PUT /v3/templates/{id}`; WhatsApp
/// takes it with the next version submitted. An STL document that is not valid answers
/// 400 VALIDATION_001 with `details` keyed by the path inside it (for example `definition.buttons.0.url`,
/// or `channel_definitions.sms.body` for a channel's own).
///
/// <para>Legacy definitions are deprecated and stop being accepted on 1 March 2027;
/// write templates as STL (an object with `stlVersion`). A request whose `definition`
/// is a legacy one is answered with the headers `Deprecation: true` and `Link: &lt;https://sent.dm/stl/1.0/stl.schema.json&gt;; rel="successor-version"`.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class TemplateCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// Create this template automatically on every sender profile of the organization,
    /// now and in future (default: false). Accepted only from an organization that
    /// has been enabled for it, and only at creation — it cannot be changed afterwards.
    /// </summary>
    public bool? AutoCreateForSp
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("auto_create_for_sp");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("auto_create_for_sp", value);
        }
    }

    /// <summary>
    /// Template category: MARKETING, UTILITY, AUTHENTICATION (optional, auto-detected
    /// if not provided) When nonblank, use MARKETING, UTILITY or AUTHENTICATION.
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
    /// by channel name (for example sms). Only with an STL definition; a null value
    /// gives that channel nothing of its own.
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
    /// Reserved after trimming, ignoring case: from-org-template, from-inherited-template,
    /// from-agent and from-mcp.
    /// </summary>
    public string? CreationSource
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("creation_source");
        }
        init { this._rawBodyData.Set("creation_source", value); }
    }

    /// <summary>
    /// A legacy definition, or an STL document (an object with `stlVersion`, see
    /// stl.schema.json). Legacy definitions are deprecated and stop being accepted
    /// on 1 March 2027; write templates as STL (an object with `stlVersion`).
    /// </summary>
    public Definition? Definition
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<Definition>("definition");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("definition", value);
        }
    }

    /// <summary>
    /// Template language code (e.g., en_US) (optional, auto-detected if not provided)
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
    /// Template display name (optional). When omitted or blank, a name is generated
    /// from the template's content. It can be changed afterwards with PUT /v3/templates/{id}.
    /// Up to 255 characters after trimming.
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
    /// Whether to submit the template for review after creation (default: false)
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

    public TemplateCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateCreateParams(TemplateCreateParams templateCreateParams)
        : base(templateCreateParams)
    {
        this._rawBodyData = new(templateCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public TemplateCreateParams(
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
    TemplateCreateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static TemplateCreateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData)
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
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

    public virtual bool Equals(TemplateCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/v3/templates")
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
/// A legacy definition, or an STL document (an object with `stlVersion`, see stl.schema.json).
/// Legacy definitions are deprecated and stop being accepted on 1 March 2027; write
/// templates as STL (an object with `stlVersion`).
/// </summary>
[JsonConverter(typeof(DefinitionConverter))]
public record class Definition : ModelBase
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

    public Definition(TemplateDefinition value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Definition(StlMessage value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Definition(JsonElement element)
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
    /// type <see cref="StlMessage"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStlMessage(out var value)) {
    ///     // `value` is of type `StlMessage`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStlMessage([NotNullWhen(true)] out StlMessage? value)
    {
        value = this.Value as StlMessage;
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
    ///     (StlMessage value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<TemplateDefinition> template,
        System::Action<StlMessage> stlMessage
    )
    {
        switch (this.Value)
        {
            case TemplateDefinition value:
                template(value);
                break;
            case StlMessage value:
                stlMessage(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Definition");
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
    ///     (StlMessage value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<TemplateDefinition, T> template,
        System::Func<StlMessage, T> stlMessage
    )
    {
        return this.Value switch
        {
            TemplateDefinition value => template(value),
            StlMessage value => stlMessage(value),
            _ => throw new SentInvalidDataException("Data did not match any variant of Definition"),
        };
    }

    public static implicit operator Definition(TemplateDefinition value) => new(value);

    public static implicit operator Definition(StlMessage value) => new(value);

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
            throw new SentInvalidDataException("Data did not match any variant of Definition");
        }
        this.Switch((template) => template.Validate(), (stlMessage) => stlMessage.Validate());
    }

    public virtual bool Equals(Definition? other) =>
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
            StlMessage _ => 1,
            _ => -1,
        };
    }
}

sealed class DefinitionConverter : JsonConverter<Definition>
{
    public override Definition? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<StlMessage>(element, options);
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
        Definition value,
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
[JsonConverter(typeof(JsonModelConverter<StlMessage, StlMessageFromRaw>))]
public sealed record class StlMessage : JsonModel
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
    public required ApiEnum<string, StlVersion> StlVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, StlVersion>>("stlVersion");
        }
        init { this._rawData.Set("stlVersion", value); }
    }

    /// <summary>
    /// Aliases: Authentication template. Group: Payments and authentication. Usage:
    /// Map it to the WhatsApp authentication template or an RCS one-time code read
    /// by the SMS Retriever API. Give the recipient a one-time code; where a channel
    /// has no code feature, a good candidate to fall back to a code in the body.
    /// </summary>
    public Auth? Auth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Auth>("auth");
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
    public IReadOnlyList<Button>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Button>>("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<Button>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public Card? Card
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Card>("card");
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
    public Carousel? Carousel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Carousel>("carousel");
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

    public Contact? Contact
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Contact>("contact");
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
    public ApiEnum<string, Format>? Format
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Format>>("format");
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
    public Link? Link
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Link>("link");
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
    public global::Sentdm.Models.Templates.List? List
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<global::Sentdm.Models.Templates.List>("list");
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

    public StlMessageLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<StlMessageLocation>("location");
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
    public IReadOnlyList<StlMessageMedia>? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<StlMessageMedia>>("media");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<StlMessageMedia>?>(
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
    public Offer? Offer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Offer>("offer");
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
    public Template? Template
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Template>("template");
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

    public StlMessage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public StlMessage(StlMessage stlMessage)
        : base(stlMessage) { }
#pragma warning restore CS8618

    public StlMessage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    StlMessage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="StlMessageFromRaw.FromRawUnchecked"/>
    public static StlMessage FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class StlMessageFromRaw : IFromRawJson<StlMessage>
{
    /// <inheritdoc/>
    public StlMessage FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        StlMessage.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: none (document). Usage: Read it first to choose the parsing
/// rules for the rest of the message. Never remove it.
/// </summary>
[JsonConverter(typeof(StlVersionConverter))]
public enum StlVersion
{
    V1_0,
}

sealed class StlVersionConverter : JsonConverter<StlVersion>
{
    public override StlVersion Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "1.0" => StlVersion.V1_0,
            _ => (StlVersion)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        StlVersion value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                StlVersion.V1_0 => "1.0",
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
[JsonConverter(typeof(JsonModelConverter<Auth, AuthFromRaw>))]
public sealed record class Auth : JsonModel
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
    public required ApiEnum<string, Method> Method
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Method>>("method");
        }
        init { this._rawData.Set("method", value); }
    }

    /// <summary>
    /// Aliases: Supported apps, Autofill apps. Group: Payments and authentication.
    /// Usage: Map it to WhatsApp's supported apps for a one-tap button. Needed for
    /// one-tap; other channels ignore it today.
    /// </summary>
    public IReadOnlyList<App>? Apps
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<App>>("apps");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<App>?>(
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
    public ApiEnum<string, Delivery>? Delivery
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Delivery>>("delivery");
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

    public Auth() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Auth(Auth auth)
        : base(auth) { }
#pragma warning restore CS8618

    public Auth(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Auth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AuthFromRaw.FromRawUnchecked"/>
    public static Auth FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AuthFromRaw : IFromRawJson<Auth>
{
    /// <inheritdoc/>
    public Auth FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Auth.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: OTP (otp). Group: Payments and authentication. Usage: Read it to choose
/// the kind of authentication; STL 1.0 has one-time codes only. Never remove it.
/// </summary>
[JsonConverter(typeof(MethodConverter))]
public enum Method
{
    Otp,
}

sealed class MethodConverter : JsonConverter<Method>
{
    public override Method Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "otp" => Method.Otp,
            _ => (Method)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Method value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Method.Otp => "otp",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<App, AppFromRaw>))]
public sealed record class App : JsonModel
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

    public App() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public App(App app)
        : base(app) { }
#pragma warning restore CS8618

    public App(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    App(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AppFromRaw.FromRawUnchecked"/>
    public static App FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AppFromRaw : IFromRawJson<App>
{
    /// <inheritdoc/>
    public App FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        App.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: OTP button; Copy code (copyCode); One-tap (oneTap). Group: Payments
/// and authentication. Usage: Map it to the WhatsApp authentication button type.
/// Let the recipient copy or autofill the code in one tap; drop it on channels without
/// code buttons.
/// </summary>
[JsonConverter(typeof(DeliveryConverter))]
public enum Delivery
{
    CopyCode,
    OneTap,
}

sealed class DeliveryConverter : JsonConverter<Delivery>
{
    public override Delivery Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "copyCode" => Delivery.CopyCode,
            "oneTap" => Delivery.OneTap,
            _ => (Delivery)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Delivery value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Delivery.CopyCode => "copyCode",
                Delivery.OneTap => "oneTap",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<Button, ButtonFromRaw>))]
public sealed record class Button : JsonModel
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
    public required ApiEnum<string, global::Sentdm.Models.Templates.Type> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, global::Sentdm.Models.Templates.Type>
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
    public Event? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Event>("event");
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

    public Location? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Location>("location");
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
    public ApiEnum<string, Open>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Open>>("open");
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
    public ApiEnum<string, Size>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Size>>("size");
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

    public Button() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Button(Button button)
        : base(button) { }
#pragma warning restore CS8618

    public Button(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Button(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ButtonFromRaw.FromRawUnchecked"/>
    public static Button FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ButtonFromRaw : IFromRawJson<Button>
{
    /// <inheritdoc/>
    public Button FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Button.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(TypeConverter))]
public enum Type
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

sealed class TypeConverter : JsonConverter<global::Sentdm.Models.Templates.Type>
{
    public override global::Sentdm.Models.Templates.Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => global::Sentdm.Models.Templates.Type.Reply,
            "url" => global::Sentdm.Models.Templates.Type.Url,
            "call" => global::Sentdm.Models.Templates.Type.Call,
            "copyCode" => global::Sentdm.Models.Templates.Type.CopyCode,
            "shareLocation" => global::Sentdm.Models.Templates.Type.ShareLocation,
            "viewLocation" => global::Sentdm.Models.Templates.Type.ViewLocation,
            "calendar" => global::Sentdm.Models.Templates.Type.Calendar,
            "flow" => global::Sentdm.Models.Templates.Type.Flow,
            _ => (global::Sentdm.Models.Templates.Type)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        global::Sentdm.Models.Templates.Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                global::Sentdm.Models.Templates.Type.Reply => "reply",
                global::Sentdm.Models.Templates.Type.Url => "url",
                global::Sentdm.Models.Templates.Type.Call => "call",
                global::Sentdm.Models.Templates.Type.CopyCode => "copyCode",
                global::Sentdm.Models.Templates.Type.ShareLocation => "shareLocation",
                global::Sentdm.Models.Templates.Type.ViewLocation => "viewLocation",
                global::Sentdm.Models.Templates.Type.Calendar => "calendar",
                global::Sentdm.Models.Templates.Type.Flow => "flow",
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
[JsonConverter(typeof(JsonModelConverter<Event, EventFromRaw>))]
public sealed record class Event : JsonModel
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

    public Event() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Event(Event event_)
        : base(event_) { }
#pragma warning restore CS8618

    public Event(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Event(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="EventFromRaw.FromRawUnchecked"/>
    public static Event FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class EventFromRaw : IFromRawJson<Event>
{
    /// <inheritdoc/>
    public Event FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Event.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Location, LocationFromRaw>))]
public sealed record class Location : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required Latitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Latitude>("latitude");
        }
        init { this._rawData.Set("latitude", value); }
    }

    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// longitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required Longitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Longitude>("longitude");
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

    public Location() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Location(Location location)
        : base(location) { }
#pragma warning restore CS8618

    public Location(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Location(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LocationFromRaw.FromRawUnchecked"/>
    public static Location FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LocationFromRaw : IFromRawJson<Location>
{
    /// <inheritdoc/>
    public Location FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Location.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(LatitudeConverter))]
public record class Latitude : ModelBase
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

    public Latitude(double value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Latitude(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Latitude(JsonElement element)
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
                throw new SentInvalidDataException("Data did not match any variant of Latitude");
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
            _ => throw new SentInvalidDataException("Data did not match any variant of Latitude"),
        };
    }

    public static implicit operator Latitude(double value) => new(value);

    public static implicit operator Latitude(string value) => new(value);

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
            throw new SentInvalidDataException("Data did not match any variant of Latitude");
        }
    }

    public virtual bool Equals(Latitude? other) =>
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

sealed class LatitudeConverter : JsonConverter<Latitude>
{
    public override Latitude? Read(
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

    public override void Write(Utf8JsonWriter writer, Latitude value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's longitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(LongitudeConverter))]
public record class Longitude : ModelBase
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

    public Longitude(double value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Longitude(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Longitude(JsonElement element)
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
                throw new SentInvalidDataException("Data did not match any variant of Longitude");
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
            _ => throw new SentInvalidDataException("Data did not match any variant of Longitude"),
        };
    }

    public static implicit operator Longitude(double value) => new(value);

    public static implicit operator Longitude(string value) => new(value);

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
            throw new SentInvalidDataException("Data did not match any variant of Longitude");
        }
    }

    public virtual bool Equals(Longitude? other) =>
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

sealed class LongitudeConverter : JsonConverter<Longitude>
{
    public override Longitude? Read(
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
        Longitude value,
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
[JsonConverter(typeof(OpenConverter))]
public enum Open
{
    Browser,
    Webview,
}

sealed class OpenConverter : JsonConverter<Open>
{
    public override Open Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => Open.Browser,
            "webview" => Open.Webview,
            _ => (Open)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Open value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Open.Browser => "browser",
                Open.Webview => "webview",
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
[JsonConverter(typeof(SizeConverter))]
public enum Size
{
    Full,
    Half,
    Tall,
}

sealed class SizeConverter : JsonConverter<Size>
{
    public override Size Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => Size.Full,
            "half" => Size.Half,
            "tall" => Size.Tall,
            _ => (Size)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Size value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Size.Full => "full",
                Size.Half => "half",
                Size.Tall => "tall",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<Card, CardFromRaw>))]
public sealed record class Card : JsonModel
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
    public IReadOnlyList<CardButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<CardButton>>("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<CardButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: Card layout. Group: Rich card. Usage: Map it to the RCS standalone
    /// card's orientation and media height. Arrange the card; drop it on every other channel.
    /// </summary>
    public Layout? Layout
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Layout>("layout");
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

    public Media? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Media>("media");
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

    public Card() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Card(Card card)
        : base(card) { }
#pragma warning restore CS8618

    public Card(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Card(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardFromRaw.FromRawUnchecked"/>
    public static Card FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardFromRaw : IFromRawJson<Card>
{
    /// <inheritdoc/>
    public Card FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Card.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<CardButton, CardButtonFromRaw>))]
public sealed record class CardButton : JsonModel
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
    public required ApiEnum<string, CardButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, CardButtonType>>("type");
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
    public CardButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardButtonEvent>("event");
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

    public CardButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardButtonLocation>("location");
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
    public ApiEnum<string, CardButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, CardButtonOpen>>("open");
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
    public ApiEnum<string, CardButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, CardButtonSize>>("size");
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

    public CardButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardButton(CardButton cardButton)
        : base(cardButton) { }
#pragma warning restore CS8618

    public CardButton(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardButtonFromRaw.FromRawUnchecked"/>
    public static CardButton FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardButtonFromRaw : IFromRawJson<CardButton>
{
    /// <inheritdoc/>
    public CardButton FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CardButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(CardButtonTypeConverter))]
public enum CardButtonType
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

sealed class CardButtonTypeConverter : JsonConverter<CardButtonType>
{
    public override CardButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => CardButtonType.Reply,
            "url" => CardButtonType.Url,
            "call" => CardButtonType.Call,
            "copyCode" => CardButtonType.CopyCode,
            "shareLocation" => CardButtonType.ShareLocation,
            "viewLocation" => CardButtonType.ViewLocation,
            "calendar" => CardButtonType.Calendar,
            "flow" => CardButtonType.Flow,
            _ => (CardButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CardButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CardButtonType.Reply => "reply",
                CardButtonType.Url => "url",
                CardButtonType.Call => "call",
                CardButtonType.CopyCode => "copyCode",
                CardButtonType.ShareLocation => "shareLocation",
                CardButtonType.ViewLocation => "viewLocation",
                CardButtonType.Calendar => "calendar",
                CardButtonType.Flow => "flow",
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
[JsonConverter(typeof(JsonModelConverter<CardButtonEvent, CardButtonEventFromRaw>))]
public sealed record class CardButtonEvent : JsonModel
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

    public CardButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardButtonEvent(CardButtonEvent cardButtonEvent)
        : base(cardButtonEvent) { }
#pragma warning restore CS8618

    public CardButtonEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardButtonEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardButtonEventFromRaw.FromRawUnchecked"/>
    public static CardButtonEvent FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardButtonEventFromRaw : IFromRawJson<CardButtonEvent>
{
    /// <inheritdoc/>
    public CardButtonEvent FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CardButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<CardButtonLocation, CardButtonLocationFromRaw>))]
public sealed record class CardButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required CardButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CardButtonLocationLatitude>("latitude");
        }
        init { this._rawData.Set("latitude", value); }
    }

    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// longitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required CardButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CardButtonLocationLongitude>("longitude");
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

    public CardButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardButtonLocation(CardButtonLocation cardButtonLocation)
        : base(cardButtonLocation) { }
#pragma warning restore CS8618

    public CardButtonLocation(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardButtonLocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardButtonLocationFromRaw.FromRawUnchecked"/>
    public static CardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardButtonLocationFromRaw : IFromRawJson<CardButtonLocation>
{
    /// <inheritdoc/>
    public CardButtonLocation FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CardButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(CardButtonLocationLatitudeConverter))]
public record class CardButtonLocationLatitude : ModelBase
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

    public CardButtonLocationLatitude(double value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CardButtonLocationLatitude(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CardButtonLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of CardButtonLocationLatitude"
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
                "Data did not match any variant of CardButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator CardButtonLocationLatitude(double value) => new(value);

    public static implicit operator CardButtonLocationLatitude(string value) => new(value);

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
                "Data did not match any variant of CardButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(CardButtonLocationLatitude? other) =>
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

sealed class CardButtonLocationLatitudeConverter : JsonConverter<CardButtonLocationLatitude>
{
    public override CardButtonLocationLatitude? Read(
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
        CardButtonLocationLatitude value,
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
[JsonConverter(typeof(CardButtonLocationLongitudeConverter))]
public record class CardButtonLocationLongitude : ModelBase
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

    public CardButtonLocationLongitude(double value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CardButtonLocationLongitude(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CardButtonLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of CardButtonLocationLongitude"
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
                "Data did not match any variant of CardButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator CardButtonLocationLongitude(double value) => new(value);

    public static implicit operator CardButtonLocationLongitude(string value) => new(value);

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
                "Data did not match any variant of CardButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(CardButtonLocationLongitude? other) =>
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

sealed class CardButtonLocationLongitudeConverter : JsonConverter<CardButtonLocationLongitude>
{
    public override CardButtonLocationLongitude? Read(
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
        CardButtonLocationLongitude value,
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
[JsonConverter(typeof(CardButtonOpenConverter))]
public enum CardButtonOpen
{
    Browser,
    Webview,
}

sealed class CardButtonOpenConverter : JsonConverter<CardButtonOpen>
{
    public override CardButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => CardButtonOpen.Browser,
            "webview" => CardButtonOpen.Webview,
            _ => (CardButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CardButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CardButtonOpen.Browser => "browser",
                CardButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(CardButtonSizeConverter))]
public enum CardButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class CardButtonSizeConverter : JsonConverter<CardButtonSize>
{
    public override CardButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => CardButtonSize.Full,
            "half" => CardButtonSize.Half,
            "tall" => CardButtonSize.Tall,
            _ => (CardButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CardButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CardButtonSize.Full => "full",
                CardButtonSize.Half => "half",
                CardButtonSize.Tall => "tall",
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
[JsonConverter(typeof(JsonModelConverter<Layout, LayoutFromRaw>))]
public sealed record class Layout : JsonModel
{
    /// <summary>
    /// Aliases: Media height. Group: Rich card. Usage: Map it to the RCS media height
    /// (short 112, medium 168, tall 264 DP). Size the card's media; drop it elsewhere.
    /// </summary>
    public ApiEnum<string, MediaHeight>? MediaHeight
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, MediaHeight>>("mediaHeight");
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
    public ApiEnum<string, Orientation>? Orientation
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Orientation>>("orientation");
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

    public Layout() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Layout(Layout layout)
        : base(layout) { }
#pragma warning restore CS8618

    public Layout(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Layout(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LayoutFromRaw.FromRawUnchecked"/>
    public static Layout FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LayoutFromRaw : IFromRawJson<Layout>
{
    /// <inheritdoc/>
    public Layout FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Layout.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Media height. Group: Rich card. Usage: Map it to the RCS media height
/// (short 112, medium 168, tall 264 DP). Size the card's media; drop it elsewhere.
/// </summary>
[JsonConverter(typeof(MediaHeightConverter))]
public enum MediaHeight
{
    Short,
    Medium,
    Tall,
}

sealed class MediaHeightConverter : JsonConverter<MediaHeight>
{
    public override MediaHeight Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "short" => MediaHeight.Short,
            "medium" => MediaHeight.Medium,
            "tall" => MediaHeight.Tall,
            _ => (MediaHeight)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        MediaHeight value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                MediaHeight.Short => "short",
                MediaHeight.Medium => "medium",
                MediaHeight.Tall => "tall",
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
[JsonConverter(typeof(OrientationConverter))]
public enum Orientation
{
    Vertical,
    Horizontal,
}

sealed class OrientationConverter : JsonConverter<Orientation>
{
    public override Orientation Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "vertical" => Orientation.Vertical,
            "horizontal" => Orientation.Horizontal,
            _ => (Orientation)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        Orientation value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Orientation.Vertical => "vertical",
                Orientation.Horizontal => "horizontal",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<Media, MediaFromRaw>))]
public sealed record class Media : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, MediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, MediaType>>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Aliases: Media URL. Group: Media attachments. Usage: Read it to fetch or
    /// upload the file for the channel. Point to the file; never remove it. May
    /// be a variable alone ({{name}}) or contain variables, filled per send, so
    /// an approved template can send a different file each time.
    /// </summary>
    public required Url Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Url>("url");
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

    public Media() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Media(Media media)
        : base(media) { }
#pragma warning restore CS8618

    public Media(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Media(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MediaFromRaw.FromRawUnchecked"/>
    public static Media FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MediaFromRaw : IFromRawJson<Media>
{
    /// <inheritdoc/>
    public Media FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Media.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(MediaTypeConverter))]
public enum MediaType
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

sealed class MediaTypeConverter : JsonConverter<MediaType>
{
    public override MediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => MediaType.Image,
            "video" => MediaType.Video,
            "audio" => MediaType.Audio,
            "document" => MediaType.Document,
            "animation" => MediaType.Animation,
            "sticker" => MediaType.Sticker,
            "voice" => MediaType.Voice,
            "videoNote" => MediaType.VideoNote,
            "livePhoto" => MediaType.LivePhoto,
            _ => (MediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        MediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                MediaType.Image => "image",
                MediaType.Video => "video",
                MediaType.Audio => "audio",
                MediaType.Document => "document",
                MediaType.Animation => "animation",
                MediaType.Sticker => "sticker",
                MediaType.Voice => "voice",
                MediaType.VideoNote => "videoNote",
                MediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(UrlConverter))]
public record class Url : ModelBase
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

    public Url(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Url(JsonElement element)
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
                throw new SentInvalidDataException("Data did not match any variant of Url");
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
            _ => throw new SentInvalidDataException("Data did not match any variant of Url"),
        };
    }

    public static implicit operator Url(JsonElement value) => new(value);

    public static implicit operator Url(string value) => new(value);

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
            throw new SentInvalidDataException("Data did not match any variant of Url");
        }
    }

    public virtual bool Equals(Url? other) =>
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

sealed class UrlConverter : JsonConverter<Url>
{
    public override Url? Read(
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

    public override void Write(Utf8JsonWriter writer, Url value, JsonSerializerOptions options)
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
[JsonConverter(typeof(JsonModelConverter<Carousel, CarouselFromRaw>))]
public sealed record class Carousel : JsonModel
{
    /// <summary>
    /// Aliases: Cards. Group: Carousel. Usage: Map each item to one carousel card,
    /// in order. Show one swipeable card per item; past a channel's count (Viber
    /// 2–5), drop the last cards.
    /// </summary>
    public required IReadOnlyList<CarouselCard> Cards
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<CarouselCard>>("cards");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CarouselCard>>(
                "cards",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: Card width. Group: Carousel. Usage: Map it to the RCS carousel card
    /// width (small 180 DP, medium 296 DP). Size the cards; drop it on every other channel.
    /// </summary>
    public ApiEnum<string, Width>? Width
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Width>>("width");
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

    public Carousel() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Carousel(Carousel carousel)
        : base(carousel) { }
#pragma warning restore CS8618

    public Carousel(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Carousel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CarouselFromRaw.FromRawUnchecked"/>
    public static Carousel FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Carousel(IReadOnlyList<CarouselCard> cards)
        : this()
    {
        this.Cards = cards;
    }
}

class CarouselFromRaw : IFromRawJson<Carousel>
{
    /// <inheritdoc/>
    public Carousel FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Carousel.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<CarouselCard, CarouselCardFromRaw>))]
public sealed record class CarouselCard : JsonModel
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
    public IReadOnlyList<CarouselCardButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<CarouselCardButton>>("buttons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<CarouselCardButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public CarouselCardMedia? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CarouselCardMedia>("media");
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

    public CarouselCard() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CarouselCard(CarouselCard carouselCard)
        : base(carouselCard) { }
#pragma warning restore CS8618

    public CarouselCard(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CarouselCard(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CarouselCardFromRaw.FromRawUnchecked"/>
    public static CarouselCard FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CarouselCardFromRaw : IFromRawJson<CarouselCard>
{
    /// <inheritdoc/>
    public CarouselCard FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CarouselCard.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<CarouselCardButton, CarouselCardButtonFromRaw>))]
public sealed record class CarouselCardButton : JsonModel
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
    public required ApiEnum<string, CarouselCardButtonType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, CarouselCardButtonType>>("type");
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
    public CarouselCardButtonEvent? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CarouselCardButtonEvent>("event");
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

    public CarouselCardButtonLocation? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CarouselCardButtonLocation>("location");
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
    public ApiEnum<string, CarouselCardButtonOpen>? Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, CarouselCardButtonOpen>>("open");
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
    public ApiEnum<string, CarouselCardButtonSize>? Size
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, CarouselCardButtonSize>>("size");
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

    public CarouselCardButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CarouselCardButton(CarouselCardButton carouselCardButton)
        : base(carouselCardButton) { }
#pragma warning restore CS8618

    public CarouselCardButton(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CarouselCardButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CarouselCardButtonFromRaw.FromRawUnchecked"/>
    public static CarouselCardButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CarouselCardButtonFromRaw : IFromRawJson<CarouselCardButton>
{
    /// <inheritdoc/>
    public CarouselCardButton FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CarouselCardButton.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Quick reply, Suggested reply, Callback (reply); URL button, Open URL,
/// Mini App, Web app (url); Phone number, Dial (call); Copy code, Copy-text, Coupon
/// code (copyCode); Share location, Request location (shareLocation); View location
/// (viewLocation); Create calendar event (calendar); WhatsApp Flow (flow). Group:
/// Buttons and suggested replies. Usage: Read it to pick the channel's button kind.
/// Do the right thing on tap; drop the button where a channel lacks the kind.
/// </summary>
[JsonConverter(typeof(CarouselCardButtonTypeConverter))]
public enum CarouselCardButtonType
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

sealed class CarouselCardButtonTypeConverter : JsonConverter<CarouselCardButtonType>
{
    public override CarouselCardButtonType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => CarouselCardButtonType.Reply,
            "url" => CarouselCardButtonType.Url,
            "call" => CarouselCardButtonType.Call,
            "copyCode" => CarouselCardButtonType.CopyCode,
            "shareLocation" => CarouselCardButtonType.ShareLocation,
            "viewLocation" => CarouselCardButtonType.ViewLocation,
            "calendar" => CarouselCardButtonType.Calendar,
            "flow" => CarouselCardButtonType.Flow,
            _ => (CarouselCardButtonType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CarouselCardButtonType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CarouselCardButtonType.Reply => "reply",
                CarouselCardButtonType.Url => "url",
                CarouselCardButtonType.Call => "call",
                CarouselCardButtonType.CopyCode => "copyCode",
                CarouselCardButtonType.ShareLocation => "shareLocation",
                CarouselCardButtonType.ViewLocation => "viewLocation",
                CarouselCardButtonType.Calendar => "calendar",
                CarouselCardButtonType.Flow => "flow",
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
[JsonConverter(typeof(JsonModelConverter<CarouselCardButtonEvent, CarouselCardButtonEventFromRaw>))]
public sealed record class CarouselCardButtonEvent : JsonModel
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

    public CarouselCardButtonEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CarouselCardButtonEvent(CarouselCardButtonEvent carouselCardButtonEvent)
        : base(carouselCardButtonEvent) { }
#pragma warning restore CS8618

    public CarouselCardButtonEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CarouselCardButtonEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CarouselCardButtonEventFromRaw.FromRawUnchecked"/>
    public static CarouselCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CarouselCardButtonEventFromRaw : IFromRawJson<CarouselCardButtonEvent>
{
    /// <inheritdoc/>
    public CarouselCardButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CarouselCardButtonEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<CarouselCardButtonLocation, CarouselCardButtonLocationFromRaw>)
)]
public sealed record class CarouselCardButtonLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required CarouselCardButtonLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CarouselCardButtonLocationLatitude>("latitude");
        }
        init { this._rawData.Set("latitude", value); }
    }

    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// longitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required CarouselCardButtonLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CarouselCardButtonLocationLongitude>("longitude");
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

    public CarouselCardButtonLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CarouselCardButtonLocation(CarouselCardButtonLocation carouselCardButtonLocation)
        : base(carouselCardButtonLocation) { }
#pragma warning restore CS8618

    public CarouselCardButtonLocation(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CarouselCardButtonLocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CarouselCardButtonLocationFromRaw.FromRawUnchecked"/>
    public static CarouselCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CarouselCardButtonLocationFromRaw : IFromRawJson<CarouselCardButtonLocation>
{
    /// <inheritdoc/>
    public CarouselCardButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CarouselCardButtonLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(CarouselCardButtonLocationLatitudeConverter))]
public record class CarouselCardButtonLocationLatitude : ModelBase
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

    public CarouselCardButtonLocationLatitude(double value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CarouselCardButtonLocationLatitude(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CarouselCardButtonLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of CarouselCardButtonLocationLatitude"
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
                "Data did not match any variant of CarouselCardButtonLocationLatitude"
            ),
        };
    }

    public static implicit operator CarouselCardButtonLocationLatitude(double value) => new(value);

    public static implicit operator CarouselCardButtonLocationLatitude(string value) => new(value);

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
                "Data did not match any variant of CarouselCardButtonLocationLatitude"
            );
        }
    }

    public virtual bool Equals(CarouselCardButtonLocationLatitude? other) =>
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

sealed class CarouselCardButtonLocationLatitudeConverter
    : JsonConverter<CarouselCardButtonLocationLatitude>
{
    public override CarouselCardButtonLocationLatitude? Read(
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
        CarouselCardButtonLocationLatitude value,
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
[JsonConverter(typeof(CarouselCardButtonLocationLongitudeConverter))]
public record class CarouselCardButtonLocationLongitude : ModelBase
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

    public CarouselCardButtonLocationLongitude(double value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CarouselCardButtonLocationLongitude(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CarouselCardButtonLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of CarouselCardButtonLocationLongitude"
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
                "Data did not match any variant of CarouselCardButtonLocationLongitude"
            ),
        };
    }

    public static implicit operator CarouselCardButtonLocationLongitude(double value) => new(value);

    public static implicit operator CarouselCardButtonLocationLongitude(string value) => new(value);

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
                "Data did not match any variant of CarouselCardButtonLocationLongitude"
            );
        }
    }

    public virtual bool Equals(CarouselCardButtonLocationLongitude? other) =>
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

sealed class CarouselCardButtonLocationLongitudeConverter
    : JsonConverter<CarouselCardButtonLocationLongitude>
{
    public override CarouselCardButtonLocationLongitude? Read(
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
        CarouselCardButtonLocationLongitude value,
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
[JsonConverter(typeof(CarouselCardButtonOpenConverter))]
public enum CarouselCardButtonOpen
{
    Browser,
    Webview,
}

sealed class CarouselCardButtonOpenConverter : JsonConverter<CarouselCardButtonOpen>
{
    public override CarouselCardButtonOpen Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "browser" => CarouselCardButtonOpen.Browser,
            "webview" => CarouselCardButtonOpen.Webview,
            _ => (CarouselCardButtonOpen)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CarouselCardButtonOpen value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CarouselCardButtonOpen.Browser => "browser",
                CarouselCardButtonOpen.Webview => "webview",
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
[JsonConverter(typeof(CarouselCardButtonSizeConverter))]
public enum CarouselCardButtonSize
{
    Full,
    Half,
    Tall,
}

sealed class CarouselCardButtonSizeConverter : JsonConverter<CarouselCardButtonSize>
{
    public override CarouselCardButtonSize Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "full" => CarouselCardButtonSize.Full,
            "half" => CarouselCardButtonSize.Half,
            "tall" => CarouselCardButtonSize.Tall,
            _ => (CarouselCardButtonSize)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CarouselCardButtonSize value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CarouselCardButtonSize.Full => "full",
                CarouselCardButtonSize.Half => "half",
                CarouselCardButtonSize.Tall => "tall",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<CarouselCardMedia, CarouselCardMediaFromRaw>))]
public sealed record class CarouselCardMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, CarouselCardMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, CarouselCardMediaType>>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Aliases: Media URL. Group: Media attachments. Usage: Read it to fetch or
    /// upload the file for the channel. Point to the file; never remove it. May
    /// be a variable alone ({{name}}) or contain variables, filled per send, so
    /// an approved template can send a different file each time.
    /// </summary>
    public required CarouselCardMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CarouselCardMediaUrl>("url");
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

    public CarouselCardMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CarouselCardMedia(CarouselCardMedia carouselCardMedia)
        : base(carouselCardMedia) { }
#pragma warning restore CS8618

    public CarouselCardMedia(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CarouselCardMedia(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CarouselCardMediaFromRaw.FromRawUnchecked"/>
    public static CarouselCardMedia FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CarouselCardMediaFromRaw : IFromRawJson<CarouselCardMedia>
{
    /// <inheritdoc/>
    public CarouselCardMedia FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CarouselCardMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(CarouselCardMediaTypeConverter))]
public enum CarouselCardMediaType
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

sealed class CarouselCardMediaTypeConverter : JsonConverter<CarouselCardMediaType>
{
    public override CarouselCardMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => CarouselCardMediaType.Image,
            "video" => CarouselCardMediaType.Video,
            "audio" => CarouselCardMediaType.Audio,
            "document" => CarouselCardMediaType.Document,
            "animation" => CarouselCardMediaType.Animation,
            "sticker" => CarouselCardMediaType.Sticker,
            "voice" => CarouselCardMediaType.Voice,
            "videoNote" => CarouselCardMediaType.VideoNote,
            "livePhoto" => CarouselCardMediaType.LivePhoto,
            _ => (CarouselCardMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CarouselCardMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CarouselCardMediaType.Image => "image",
                CarouselCardMediaType.Video => "video",
                CarouselCardMediaType.Audio => "audio",
                CarouselCardMediaType.Document => "document",
                CarouselCardMediaType.Animation => "animation",
                CarouselCardMediaType.Sticker => "sticker",
                CarouselCardMediaType.Voice => "voice",
                CarouselCardMediaType.VideoNote => "videoNote",
                CarouselCardMediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(CarouselCardMediaUrlConverter))]
public record class CarouselCardMediaUrl : ModelBase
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

    public CarouselCardMediaUrl(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public CarouselCardMediaUrl(JsonElement element)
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
                    "Data did not match any variant of CarouselCardMediaUrl"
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
                "Data did not match any variant of CarouselCardMediaUrl"
            ),
        };
    }

    public static implicit operator CarouselCardMediaUrl(JsonElement value) => new(value);

    public static implicit operator CarouselCardMediaUrl(string value) => new(value);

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
                "Data did not match any variant of CarouselCardMediaUrl"
            );
        }
    }

    public virtual bool Equals(CarouselCardMediaUrl? other) =>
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

sealed class CarouselCardMediaUrlConverter : JsonConverter<CarouselCardMediaUrl>
{
    public override CarouselCardMediaUrl? Read(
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
        CarouselCardMediaUrl value,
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
[JsonConverter(typeof(WidthConverter))]
public enum Width
{
    Small,
    Medium,
}

sealed class WidthConverter : JsonConverter<Width>
{
    public override Width Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "small" => Width.Small,
            "medium" => Width.Medium,
            _ => (Width)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Width value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Width.Small => "small",
                Width.Medium => "medium",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<Contact, ContactFromRaw>))]
public sealed record class Contact : JsonModel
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

    public Contact() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Contact(Contact contact)
        : base(contact) { }
#pragma warning restore CS8618

    public Contact(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Contact(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ContactFromRaw.FromRawUnchecked"/>
    public static Contact FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Contact(string name)
        : this()
    {
        this.Name = name;
    }
}

class ContactFromRaw : IFromRawJson<Contact>
{
    /// <inheritdoc/>
    public Contact FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Contact.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Formatting; Markdown (markdown). Group: Text formatting. Usage: Read
/// it to turn STL marks in the text into the channel's markup. Where a channel has
/// no formatting, strip the marks and keep the words; a good candidate to simplify
/// to plain.
/// </summary>
[JsonConverter(typeof(FormatConverter))]
public enum Format
{
    Plain,
    Markdown,
}

sealed class FormatConverter : JsonConverter<Format>
{
    public override Format Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "plain" => Format.Plain,
            "markdown" => Format.Markdown,
            _ => (Format)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Format value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Format.Plain => "plain",
                Format.Markdown => "markdown",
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
[JsonConverter(typeof(JsonModelConverter<Link, LinkFromRaw>))]
public sealed record class Link : JsonModel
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

    public Link() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Link(Link link)
        : base(link) { }
#pragma warning restore CS8618

    public Link(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Link(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LinkFromRaw.FromRawUnchecked"/>
    public static Link FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Link(string url)
        : this()
    {
        this.Url = url;
    }
}

class LinkFromRaw : IFromRawJson<Link>
{
    /// <inheritdoc/>
    public Link FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Link.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: List message, List picker. Group: Lists and pickers. Usage: Map it to
/// the Viber list message or the Apple list picker; the body is the list's prompt.
/// Let the recipient pick from a menu; elsewhere a good candidate to simplify into
/// reply buttons or numbered lines in the body.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<global::Sentdm.Models.Templates.List, ListFromRaw>))]
public sealed record class List : JsonModel
{
    /// <summary>
    /// Aliases: Sections. Group: Lists and pickers. Usage: Map each item to an Apple
    /// list picker section; Viber takes one section. Group the options; merge them
    /// into one section where a channel has no sections.
    /// </summary>
    public required IReadOnlyList<Section> Sections
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Section>>("sections");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Section>>(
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

    public List() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public List(global::Sentdm.Models.Templates.List list)
        : base(list) { }
#pragma warning restore CS8618

    public List(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    List(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ListFromRaw.FromRawUnchecked"/>
    public static global::Sentdm.Models.Templates.List FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public List(IReadOnlyList<Section> sections)
        : this()
    {
        this.Sections = sections;
    }
}

class ListFromRaw : IFromRawJson<global::Sentdm.Models.Templates.List>
{
    /// <inheritdoc/>
    public global::Sentdm.Models.Templates.List FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => global::Sentdm.Models.Templates.List.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Section, SectionFromRaw>))]
public sealed record class Section : JsonModel
{
    /// <summary>
    /// Aliases: Selectable replies, Items. Group: Lists and pickers. Usage: Map
    /// each item to one list option. Show the options to pick from; past a channel's
    /// count (Viber 2–5), drop the last items.
    /// </summary>
    public required IReadOnlyList<Item> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Item>>("items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Item>>(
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

    public Section() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Section(Section section)
        : base(section) { }
#pragma warning restore CS8618

    public Section(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Section(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SectionFromRaw.FromRawUnchecked"/>
    public static Section FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Section(IReadOnlyList<Item> items)
        : this()
    {
        this.Items = items;
    }
}

class SectionFromRaw : IFromRawJson<Section>
{
    /// <inheritdoc/>
    public Section FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Section.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Item, ItemFromRaw>))]
public sealed record class Item : JsonModel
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

    public Item() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Item(Item item)
        : base(item) { }
#pragma warning restore CS8618

    public Item(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Item(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ItemFromRaw.FromRawUnchecked"/>
    public static Item FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ItemFromRaw : IFromRawJson<Item>
{
    /// <inheritdoc/>
    public Item FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Item.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<StlMessageLocation, StlMessageLocationFromRaw>))]
public sealed record class StlMessageLocation : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// latitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required StlMessageLocationLatitude Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<StlMessageLocationLatitude>("latitude");
        }
        init { this._rawData.Set("latitude", value); }
    }

    /// <summary>
    /// Aliases: none. Group: Location and contact. Usage: Map it to the location's
    /// longitude. Place the pin; never remove it. May be a variable ({{name}}) filled
    /// with a number per send.
    /// </summary>
    public required StlMessageLocationLongitude Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<StlMessageLocationLongitude>("longitude");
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

    public StlMessageLocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public StlMessageLocation(StlMessageLocation stlMessageLocation)
        : base(stlMessageLocation) { }
#pragma warning restore CS8618

    public StlMessageLocation(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    StlMessageLocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="StlMessageLocationFromRaw.FromRawUnchecked"/>
    public static StlMessageLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class StlMessageLocationFromRaw : IFromRawJson<StlMessageLocation>
{
    /// <inheritdoc/>
    public StlMessageLocation FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        StlMessageLocation.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: none. Group: Location and contact. Usage: Map it to the location's latitude.
/// Place the pin; never remove it. May be a variable ({{name}}) filled with a number
/// per send.
/// </summary>
[JsonConverter(typeof(StlMessageLocationLatitudeConverter))]
public record class StlMessageLocationLatitude : ModelBase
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

    public StlMessageLocationLatitude(double value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public StlMessageLocationLatitude(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public StlMessageLocationLatitude(JsonElement element)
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
                    "Data did not match any variant of StlMessageLocationLatitude"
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
                "Data did not match any variant of StlMessageLocationLatitude"
            ),
        };
    }

    public static implicit operator StlMessageLocationLatitude(double value) => new(value);

    public static implicit operator StlMessageLocationLatitude(string value) => new(value);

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
                "Data did not match any variant of StlMessageLocationLatitude"
            );
        }
    }

    public virtual bool Equals(StlMessageLocationLatitude? other) =>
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

sealed class StlMessageLocationLatitudeConverter : JsonConverter<StlMessageLocationLatitude>
{
    public override StlMessageLocationLatitude? Read(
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
        StlMessageLocationLatitude value,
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
[JsonConverter(typeof(StlMessageLocationLongitudeConverter))]
public record class StlMessageLocationLongitude : ModelBase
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

    public StlMessageLocationLongitude(double value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public StlMessageLocationLongitude(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public StlMessageLocationLongitude(JsonElement element)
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
                    "Data did not match any variant of StlMessageLocationLongitude"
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
                "Data did not match any variant of StlMessageLocationLongitude"
            ),
        };
    }

    public static implicit operator StlMessageLocationLongitude(double value) => new(value);

    public static implicit operator StlMessageLocationLongitude(string value) => new(value);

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
                "Data did not match any variant of StlMessageLocationLongitude"
            );
        }
    }

    public virtual bool Equals(StlMessageLocationLongitude? other) =>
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

sealed class StlMessageLocationLongitudeConverter : JsonConverter<StlMessageLocationLongitude>
{
    public override StlMessageLocationLongitude? Read(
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
        StlMessageLocationLongitude value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(typeof(JsonModelConverter<StlMessageMedia, StlMessageMediaFromRaw>))]
public sealed record class StlMessageMedia : JsonModel
{
    /// <summary>
    /// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice
    /// note (voice). Group: Media attachments. Usage: Read it to pick the channel's
    /// media kind. Show the file the right way; where a channel lacks the kind, fall
    /// back (voice and videoNote to audio and video, livePhoto to image, animation
    /// to video) or drop the item.
    /// </summary>
    public required ApiEnum<string, StlMessageMediaType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, StlMessageMediaType>>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Aliases: Media URL. Group: Media attachments. Usage: Read it to fetch or
    /// upload the file for the channel. Point to the file; never remove it. May
    /// be a variable alone ({{name}}) or contain variables, filled per send, so
    /// an approved template can send a different file each time.
    /// </summary>
    public required StlMessageMediaUrl Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<StlMessageMediaUrl>("url");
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

    public StlMessageMedia() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public StlMessageMedia(StlMessageMedia stlMessageMedia)
        : base(stlMessageMedia) { }
#pragma warning restore CS8618

    public StlMessageMedia(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    StlMessageMedia(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="StlMessageMediaFromRaw.FromRawUnchecked"/>
    public static StlMessageMedia FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class StlMessageMediaFromRaw : IFromRawJson<StlMessageMedia>
{
    /// <inheritdoc/>
    public StlMessageMedia FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        StlMessageMedia.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Picture, Photos (image); File (document); GIF (animation); Voice note
/// (voice). Group: Media attachments. Usage: Read it to pick the channel's media
/// kind. Show the file the right way; where a channel lacks the kind, fall back (voice
/// and videoNote to audio and video, livePhoto to image, animation to video) or drop
/// the item.
/// </summary>
[JsonConverter(typeof(StlMessageMediaTypeConverter))]
public enum StlMessageMediaType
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

sealed class StlMessageMediaTypeConverter : JsonConverter<StlMessageMediaType>
{
    public override StlMessageMediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image" => StlMessageMediaType.Image,
            "video" => StlMessageMediaType.Video,
            "audio" => StlMessageMediaType.Audio,
            "document" => StlMessageMediaType.Document,
            "animation" => StlMessageMediaType.Animation,
            "sticker" => StlMessageMediaType.Sticker,
            "voice" => StlMessageMediaType.Voice,
            "videoNote" => StlMessageMediaType.VideoNote,
            "livePhoto" => StlMessageMediaType.LivePhoto,
            _ => (StlMessageMediaType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        StlMessageMediaType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                StlMessageMediaType.Image => "image",
                StlMessageMediaType.Video => "video",
                StlMessageMediaType.Audio => "audio",
                StlMessageMediaType.Document => "document",
                StlMessageMediaType.Animation => "animation",
                StlMessageMediaType.Sticker => "sticker",
                StlMessageMediaType.Voice => "voice",
                StlMessageMediaType.VideoNote => "videoNote",
                StlMessageMediaType.LivePhoto => "livePhoto",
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
[JsonConverter(typeof(StlMessageMediaUrlConverter))]
public record class StlMessageMediaUrl : ModelBase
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

    public StlMessageMediaUrl(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public StlMessageMediaUrl(JsonElement element)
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
                    "Data did not match any variant of StlMessageMediaUrl"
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
                "Data did not match any variant of StlMessageMediaUrl"
            ),
        };
    }

    public static implicit operator StlMessageMediaUrl(JsonElement value) => new(value);

    public static implicit operator StlMessageMediaUrl(string value) => new(value);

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
                "Data did not match any variant of StlMessageMediaUrl"
            );
        }
    }

    public virtual bool Equals(StlMessageMediaUrl? other) =>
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

sealed class StlMessageMediaUrlConverter : JsonConverter<StlMessageMediaUrl>
{
    public override StlMessageMediaUrl? Read(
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
        StlMessageMediaUrl value,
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
[JsonConverter(typeof(JsonModelConverter<Offer, OfferFromRaw>))]
public sealed record class Offer : JsonModel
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
    public Expiry? Expiry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Expiry>("expiry");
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

    public Offer() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Offer(Offer offer)
        : base(offer) { }
#pragma warning restore CS8618

    public Offer(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Offer(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="OfferFromRaw.FromRawUnchecked"/>
    public static Offer FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class OfferFromRaw : IFromRawJson<Offer>
{
    /// <inheritdoc/>
    public Offer FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Offer.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Expiry date. Group: Commerce and offers. Usage: Map it to the offer's
/// expiry date. Say when the offer ends. May be a variable ({{name}}) filled with
/// an ISO 8601 date-time per send. Required unless countdown is false.
/// </summary>
[JsonConverter(typeof(ExpiryConverter))]
public record class Expiry : ModelBase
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

    public Expiry(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Expiry(JsonElement element)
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
                throw new SentInvalidDataException("Data did not match any variant of Expiry");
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
            _ => throw new SentInvalidDataException("Data did not match any variant of Expiry"),
        };
    }

    public static implicit operator Expiry(JsonElement value) => new(value);

    public static implicit operator Expiry(string value) => new(value);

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
            throw new SentInvalidDataException("Data did not match any variant of Expiry");
        }
    }

    public virtual bool Equals(Expiry? other) =>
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

sealed class ExpiryConverter : JsonConverter<Expiry>
{
    public override Expiry? Read(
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

    public override void Write(Utf8JsonWriter writer, Expiry value, JsonSerializerOptions options)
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
[JsonConverter(typeof(JsonModelConverter<Template, TemplateFromRaw>))]
public sealed record class Template : JsonModel
{
    /// <summary>
    /// Aliases: Template category. Group: Approved templates and free-form messages.
    /// Usage: Map it to the template category for review, and check category-only
    /// features against it (a carousel is marketing only; a location header is utility
    /// and marketing only). Drop it on free-form channels.
    /// </summary>
    public ApiEnum<string, Category>? Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Category>>("category");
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
    public IReadOnlyDictionary<string, VariablesItem>? Variables
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, VariablesItem>>(
                "variables"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<FrozenDictionary<string, VariablesItem>?>(
                "variables",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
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

    public Template() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Template(Template template)
        : base(template) { }
#pragma warning restore CS8618

    public Template(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Template(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateFromRaw.FromRawUnchecked"/>
    public static Template FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateFromRaw : IFromRawJson<Template>
{
    /// <inheritdoc/>
    public Template FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Template.FromRawUnchecked(rawData);
}

/// <summary>
/// Aliases: Template category. Group: Approved templates and free-form messages.
/// Usage: Map it to the template category for review, and check category-only features
/// against it (a carousel is marketing only; a location header is utility and marketing
/// only). Drop it on free-form channels.
/// </summary>
[JsonConverter(typeof(CategoryConverter))]
public enum Category
{
    Marketing,
    Utility,
    Authentication,
}

sealed class CategoryConverter : JsonConverter<Category>
{
    public override Category Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "marketing" => Category.Marketing,
            "utility" => Category.Utility,
            "authentication" => Category.Authentication,
            _ => (Category)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Category value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Category.Marketing => "marketing",
                Category.Utility => "utility",
                Category.Authentication => "authentication",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<VariablesItem, VariablesItemFromRaw>))]
public sealed record class VariablesItem : JsonModel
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

    public VariablesItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VariablesItem(VariablesItem variablesItem)
        : base(variablesItem) { }
#pragma warning restore CS8618

    public VariablesItem(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VariablesItem(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VariablesItemFromRaw.FromRawUnchecked"/>
    public static VariablesItem FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public VariablesItem(string example)
        : this()
    {
        this.Example = example;
    }
}

class VariablesItemFromRaw : IFromRawJson<VariablesItem>
{
    /// <inheritdoc/>
    public VariablesItem FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        VariablesItem.FromRawUnchecked(rawData);
}
