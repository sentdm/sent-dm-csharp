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
/// Header section of a message template
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateHeader, TemplateHeaderFromRaw>))]
public sealed record class TemplateHeader : JsonModel
{
    /// <summary>
    /// Request-only. The s.dm URL of the asset Meta's reviewers see — https://s.dm/s/{ID},
    /// eight uppercase characters, uploaded to s.dm out of band. NormalizeRichHeader
    /// folds it into the synthesized media variable's Props.Sample and clears it,
    /// so it never persists and a stored definition is indistinguishable from an
    /// imported one.              Stricter than the send path on purpose: TemplateUtils.ValidateMediaVariableValues
    /// accepts any absolute https URL for the per-send asset, because that one is
    /// the customer's and may live behind a signed CDN link. This one is the review
    /// sample, has to outlive every resubmission, and so must be ours. Do not "fix"
    /// one to match the other.
    /// </summary>
    public string? ExampleUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "example_url"
            );
        }
        init { this._rawData.Set("example_url", value); }
    }

    /// <summary>
    /// Request-only, location headers only. Normalized into the four reserved LocationVariableNames
    /// variables and cleared, for the same reason as ExampleUrl.
    /// </summary>
    public Location? Location {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Location>(
                "location"
            );
        }
        init { this._rawData.Set("location", value); }
    }

    /// <summary>
    /// Whether the asset registered at creation is reused when a caller omits the
    /// header's variable at send time. Default false — the caller must supply it
    /// per message, which is the behaviour every existing template has. Written only
    /// when true, so a default-valued header serializes byte-identically to one
    /// imported from Meta.              Stored and validated but not yet honoured
    /// at send: that lands with the Resumable Upload work, alongside the code that
    /// lets such a template be approved in the first place.
    /// </summary>
    public bool? StaticResource {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "static_resource"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("static_resource", value);
        }
    }

    /// <summary>
    /// The header template text with optional variable placeholders (e.g., "Welcome
    /// to {{0:variable}}")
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
    /// Header kinds supported for Meta submission. Saving a draft can apply text
    /// rules to an unknown kind; submission rejects unsupported kinds. On creation,
    /// media headers require an s.dm sample in example_url or the media variable's
    /// sample. On update it is optional.              text — up to 60 characters,
    /// at most one variable. image — png, jpg or jpeg. video — mp4. gif — mp4, max
    /// 3.5MB. WhatsApp renders larger files as an ordinary video. document — pdf
    /// or docx; only the first page is shown as a thumbnail, so pdf is the practical
    /// choice. location — a map pin, supplied through Location.              Kept
    /// lowercase because MetaToTemplateConverter writes Meta's format through ToLowerInvariant()
    /// into this field on import, and the two are compared directly.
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
    /// List of variables used in the header template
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ExampleUrl;
        this.Location?.Validate();
        _ = this.StaticResource;
        _ = this.Template;
        _ = this.Type;
        foreach (var item in this.Variables ?? [])
        {
            item.Validate();
        }
    }

    public TemplateHeader ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateHeader (TemplateHeader templateHeader) : base(templateHeader)
    {  }
    #pragma warning restore CS8618

    public TemplateHeader (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateHeader (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplateHeaderFromRaw.FromRawUnchecked"/>
    public static TemplateHeader FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class TemplateHeaderFromRaw : IFromRawJson<TemplateHeader>
{
    /// <inheritdoc/>
    public TemplateHeader FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateHeader.FromRawUnchecked(rawData);
}

/// <summary>
/// Request-only, location headers only. Normalized into the four reserved LocationVariableNames
/// variables and cleared, for the same reason as ExampleUrl.
/// </summary>
[JsonConverter(typeof(LocationConverter))]
public record class Location : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Location (TemplateHeaderLocation value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Location (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="TemplateHeaderLocation"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickTemplateHeader(out var value)) {
///     // `value` is of type `TemplateHeaderLocation`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickTemplateHeader(
        [NotNullWhen(true)] out TemplateHeaderLocation? value
    )
    {
        value =this.Value as TemplateHeaderLocation ;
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
///     (TemplateHeaderLocation value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        System::Action<TemplateHeaderLocation> templateHeader,
        System::Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case TemplateHeaderLocation value:
                templateHeader(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Location");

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
///     (TemplateHeaderLocation value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        System::Func<TemplateHeaderLocation, T> templateHeader,
        System::Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            TemplateHeaderLocation value=>templateHeader(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Location")
        } ;
    }

    public static implicit operator Location (
        TemplateHeaderLocation value
    )=> new(value) ;

    public static implicit operator Location (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Location");
        }
        this.Switch((templateHeader) => templateHeader.Validate(), (_) => {});
    }

    public virtual bool Equals(Location? other)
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
        { TemplateHeaderLocation _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class LocationConverter : JsonConverter<Location?>
{
    public override Location? Read(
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
            var deserialized = JsonSerializer.Deserialize<TemplateHeaderLocation>(element, options);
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
        Utf8JsonWriter writer, Location? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}