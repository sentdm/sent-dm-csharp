using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Templates;

/// <summary>
/// One attachment on an MMS template body.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateMediaItem, TemplateMediaItemFromRaw>))]
public sealed record class TemplateMediaItem : JsonModel
{
    /// <summary>
    /// Optional, case-insensitive: image, video, document or contact.
    /// </summary>
    public string? MediaType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("mediaType");
        }
        init { this._rawData.Set("mediaType", value); }
    }

    /// <summary>
    /// When supplied, use a public HTTPS URL with a DNS hostname. IP literals are refused.
    /// </summary>
    public string? Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("url");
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
        _ = this.MediaType;
        _ = this.Url;
    }

    public TemplateMediaItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateMediaItem(TemplateMediaItem templateMediaItem)
        : base(templateMediaItem) { }
#pragma warning restore CS8618

    public TemplateMediaItem(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateMediaItem(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateMediaItemFromRaw.FromRawUnchecked"/>
    public static TemplateMediaItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateMediaItemFromRaw : IFromRawJson<TemplateMediaItem>
{
    /// <inheritdoc/>
    public TemplateMediaItem FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TemplateMediaItem.FromRawUnchecked(rawData);
}
