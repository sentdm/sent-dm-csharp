using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;
using System = System;

namespace Sentdm.Models.Templates;

/// <summary>
/// What a template sends: a legacy definition, or an STL document (an object with `stlVersion`).
/// </summary>
[JsonConverter(typeof(AnyTemplateDefinitionConverter))]
public record class AnyTemplateDefinition : ModelBase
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

    public AnyTemplateDefinition(TemplateDefinition value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public AnyTemplateDefinition(StlDocument value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public AnyTemplateDefinition(JsonElement element)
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
    /// if (instance.TryPickTemplateDefinition(out var value)) {
    ///     // `value` is of type `TemplateDefinition`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTemplateDefinition([NotNullWhen(true)] out TemplateDefinition? value)
    {
        value = this.Value as TemplateDefinition;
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
    ///     (TemplateDefinition value) =&gt; {...},
    ///     (StlDocument value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<TemplateDefinition> templateDefinition,
        System::Action<StlDocument> stlDocument
    )
    {
        switch (this.Value)
        {
            case TemplateDefinition value:
                templateDefinition(value);
                break;
            case StlDocument value:
                stlDocument(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of AnyTemplateDefinition"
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
    ///     (StlDocument value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<TemplateDefinition, T> templateDefinition,
        System::Func<StlDocument, T> stlDocument
    )
    {
        return this.Value switch
        {
            TemplateDefinition value => templateDefinition(value),
            StlDocument value => stlDocument(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of AnyTemplateDefinition"
            ),
        };
    }

    public static implicit operator AnyTemplateDefinition(TemplateDefinition value) => new(value);

    public static implicit operator AnyTemplateDefinition(StlDocument value) => new(value);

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
                "Data did not match any variant of AnyTemplateDefinition"
            );
        }
        this.Switch(
            (templateDefinition) => templateDefinition.Validate(),
            (stlDocument) => stlDocument.Validate()
        );
    }

    public virtual bool Equals(AnyTemplateDefinition? other) =>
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
            StlDocument _ => 1,
            _ => -1,
        };
    }
}

sealed class AnyTemplateDefinitionConverter : JsonConverter<AnyTemplateDefinition>
{
    public override AnyTemplateDefinition? Read(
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
        AnyTemplateDefinition value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}
