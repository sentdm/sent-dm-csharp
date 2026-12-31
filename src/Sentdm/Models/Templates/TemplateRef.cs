using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Templates;

/// <summary>
/// SDK-style template reference: resolve by id, by slug or by name (exactly one),
/// with optional parameters.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateRef, TemplateRefFromRaw>))]
public sealed record class TemplateRef : JsonModel
{
    /// <summary>
    /// Template ID (mutually exclusive with slug and name)
    /// </summary>
    public string? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Template name (mutually exclusive with id and slug)
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// Values by variable name. Omit or leave blank to use a configured default.
    /// Missing media slots are required only when all resolved channels are WhatsApp.
    /// At most 100 values of up to 4,096 characters each, and 32,768 characters
    /// over all names and values. A value is inserted as it is: a placeholder written
    /// inside one is sent as text.
    /// </summary>
    public IReadOnlyDictionary<string, string>? Parameters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, string>>("parameters");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string>?>(
                "parameters",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Trimmed and lowercased. If nonblank, use up to 100 letters, digits and underscores,
    /// starting with a letter or digit. A UUID must be supplied as id.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Name;
        _ = this.Parameters;
        _ = this.Slug;
    }

    public TemplateRef() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateRef(TemplateRef templateRef)
        : base(templateRef) { }
#pragma warning restore CS8618

    public TemplateRef(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateRef(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateRefFromRaw.FromRawUnchecked"/>
    public static TemplateRef FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateRefFromRaw : IFromRawJson<TemplateRef>
{
    /// <inheritdoc/>
    public TemplateRef FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TemplateRef.FromRawUnchecked(rawData);
}
