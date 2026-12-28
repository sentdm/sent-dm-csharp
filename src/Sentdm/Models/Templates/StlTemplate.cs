using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;
using System = System;

namespace Sentdm.Models.Templates;

/// <summary>
/// Aliases: Message template, Templates. Group: Approved templates and free-form
/// messages. Usage: Map it to the channel's template object where one exists (WhatsApp;
/// Viber in Russia, Ukraine and Belarus) to submit for approval; free-form channels
/// read only its variables. Leave it out for a free-form message.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<StlTemplate, StlTemplateFromRaw>))]
public sealed record class StlTemplate : JsonModel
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

    public StlTemplate() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public StlTemplate(StlTemplate stlTemplate)
        : base(stlTemplate) { }
#pragma warning restore CS8618

    public StlTemplate(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    StlTemplate(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="StlTemplateFromRaw.FromRawUnchecked"/>
    public static StlTemplate FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class StlTemplateFromRaw : IFromRawJson<StlTemplate>
{
    /// <inheritdoc/>
    public StlTemplate FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        StlTemplate.FromRawUnchecked(rawData);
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
