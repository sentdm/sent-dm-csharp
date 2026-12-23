using System = System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Templates;

/// <summary>
/// One attachment on an MMS template body.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateMediaItem, TemplateMediaItemFromRaw>))]
public sealed record class TemplateMediaItem : JsonModel
{
    /// <summary>
    /// Public HTTPS URL with a DNS hostname. IP literals are refused.
    /// </summary>
    public required string Url {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "url"
            );
        }
        init { this._rawData.Set("url", value); }
    }

    /// <summary>
    /// Optional, case-insensitive: image, video, document or contact.
    /// </summary>
    public ApiEnum<string, MediaType>? MediaType {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, MediaType>>(
                "mediaType"
            );
        }
        init { this._rawData.Set("mediaType", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Url;
        this.MediaType?.Validate();
    }

    public TemplateMediaItem ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateMediaItem (TemplateMediaItem templateMediaItem) : base(
        templateMediaItem
    )
    {  }
    #pragma warning restore CS8618

    public TemplateMediaItem (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateMediaItem (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplateMediaItemFromRaw.FromRawUnchecked"/>
    public static TemplateMediaItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public TemplateMediaItem (string url) : this()
    { this.Url = url; }
}

class TemplateMediaItemFromRaw : IFromRawJson<TemplateMediaItem>
{
    /// <inheritdoc/>
    public TemplateMediaItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateMediaItem.FromRawUnchecked(rawData);
}

/// <summary>
/// Optional, case-insensitive: image, video, document or contact.
/// </summary>
[JsonConverter(typeof(MediaTypeConverter))]
public enum MediaType
{
    Image, Video, Document, Contact
}sealed class MediaTypeConverter : JsonConverter<MediaType>
{
    public override MediaType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "image"=>MediaType.Image,
            "video"=>MediaType.Video,
            "document"=>MediaType.Document,
            "contact"=>MediaType.Contact,
            _ =>(MediaType)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer, MediaType value, JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            MediaType.Image=>"image",
            MediaType.Video=>"video",
            MediaType.Document=>"document",
            MediaType.Contact=>"contact",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}