using System.Collections.Frozen;
using System.Collections.Generic;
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

    public Definition(TemplateTemplateDefinition value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Definition(StlDocument value, JsonElement? element = null)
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
            _ => throw new SentInvalidDataException("Data did not match any variant of Definition"),
        };
    }

    public static implicit operator Definition(TemplateTemplateDefinition value) => new(value);

    public static implicit operator Definition(StlDocument value) => new(value);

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
        this.Switch((template) => template.Validate(), (stlDocument) => stlDocument.Validate());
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
            TemplateTemplateDefinition _ => 0,
            StlDocument _ => 1,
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
        Definition value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}
