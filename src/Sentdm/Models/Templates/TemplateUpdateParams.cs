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

    public TemplateUpdateParamsDefinition(
        TemplateTemplateDefinition value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinition(StlDocument value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateUpdateParamsDefinition(JsonElement element)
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
                "Data did not match any variant of TemplateUpdateParamsDefinition"
            ),
        };
    }

    public static implicit operator TemplateUpdateParamsDefinition(
        TemplateTemplateDefinition value
    ) => new(value);

    public static implicit operator TemplateUpdateParamsDefinition(StlDocument value) => new(value);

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
        this.Switch((template) => template.Validate(), (stlDocument) => stlDocument.Validate());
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
            TemplateTemplateDefinition _ => 0,
            StlDocument _ => 1,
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
        TemplateUpdateParamsDefinition? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}
