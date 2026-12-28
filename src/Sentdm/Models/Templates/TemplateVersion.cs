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
/// One version of a template.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateVersion, TemplateVersionFromRaw>))]
public sealed record class TemplateVersion : JsonModel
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
    public IReadOnlyList<TemplateVersionChannel>? Channels
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<TemplateVersionChannel>>(
                "channels"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateVersionChannel>?>(
                "channels",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The version's content
    /// </summary>
    public TemplateVersionDefinition? Definition
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateVersionDefinition>("definition");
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
    public int? Version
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
        _ = this.Version;
    }

    public TemplateVersion() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateVersion(TemplateVersion templateVersion)
        : base(templateVersion) { }
#pragma warning restore CS8618

    public TemplateVersion(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateVersion(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateVersionFromRaw.FromRawUnchecked"/>
    public static TemplateVersion FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateVersionFromRaw : IFromRawJson<TemplateVersion>
{
    /// <inheritdoc/>
    public TemplateVersion FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TemplateVersion.FromRawUnchecked(rawData);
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

    public ChannelDefinition(TemplateTemplateDefinition value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelDefinition(StlDocument value, JsonElement? element = null)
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
                "Data did not match any variant of ChannelDefinition"
            ),
        };
    }

    public static implicit operator ChannelDefinition(TemplateTemplateDefinition value) =>
        new(value);

    public static implicit operator ChannelDefinition(StlDocument value) => new(value);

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
        this.Switch((template) => template.Validate(), (stlDocument) => stlDocument.Validate());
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
            TemplateTemplateDefinition _ => 0,
            StlDocument _ => 1,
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
        ChannelDefinition value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// The version's content
/// </summary>
[JsonConverter(typeof(TemplateVersionDefinitionConverter))]
public record class TemplateVersionDefinition : ModelBase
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

    public TemplateVersionDefinition(TemplateTemplateDefinition value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateVersionDefinition(StlDocument value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public TemplateVersionDefinition(JsonElement element)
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
                    "Data did not match any variant of TemplateVersionDefinition"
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
                "Data did not match any variant of TemplateVersionDefinition"
            ),
        };
    }

    public static implicit operator TemplateVersionDefinition(TemplateTemplateDefinition value) =>
        new(value);

    public static implicit operator TemplateVersionDefinition(StlDocument value) => new(value);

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
                "Data did not match any variant of TemplateVersionDefinition"
            );
        }
        this.Switch((template) => template.Validate(), (stlDocument) => stlDocument.Validate());
    }

    public virtual bool Equals(TemplateVersionDefinition? other) =>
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

sealed class TemplateVersionDefinitionConverter : JsonConverter<TemplateVersionDefinition?>
{
    public override TemplateVersionDefinition? Read(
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
        TemplateVersionDefinition? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}
