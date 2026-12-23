using System = System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Templates;

[JsonConverter(typeof(JsonModelConverter<TemplateVariableProps, TemplateVariablePropsFromRaw>))]
public sealed record class TemplateVariableProps : JsonModel
{
    public string? Alt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "alt"
            );
        }
        init { this._rawData.Set("alt", value); }
    }

    /// <summary>
    /// Media format. A header media slot can supply a sample without a static URL.
    /// </summary>
    public string? MediaType {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "mediaType"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("mediaType", value);
        }
    }

    public string? Regex {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "regex"
            );
        }
        init { this._rawData.Set("regex", value); }
    }

    /// <summary>
    /// Example value substituted into the template when previewing it and when submitting
    /// it to Meta for review. Free text by nature, so the converter accepts a JSON
    /// number or boolean here and normalizes it — see JsonScalarToStringConverter
    /// for why — and guarantees it is always serialized back out as a JSON string.
    /// </summary>
    public string? Sample {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "sample"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("sample", value);
        }
    }

    public string? ShortUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "shortUrl"
            );
        }
        init { this._rawData.Set("shortUrl", value); }
    }

    public string? Url {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "url"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("url", value);
        }
    }

    public ApiEnum<string, VariableType>? VariableType {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, VariableType>>(
                "variableType"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("variableType", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Alt;
        _ = this.MediaType;
        _ = this.Regex;
        _ = this.Sample;
        _ = this.ShortUrl;
        _ = this.Url;
        this.VariableType?.Validate();
    }

    public TemplateVariableProps ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateVariableProps (
        TemplateVariableProps templateVariableProps
    ) : base(templateVariableProps)
    {  }
    #pragma warning restore CS8618

    public TemplateVariableProps (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateVariableProps (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplateVariablePropsFromRaw.FromRawUnchecked"/>
    public static TemplateVariableProps FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class TemplateVariablePropsFromRaw : IFromRawJson<TemplateVariableProps>
{
    /// <inheritdoc/>
    public TemplateVariableProps FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateVariableProps.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(VariableTypeConverter))]
public enum VariableType
{
    Text, Link, Image, File
}sealed class VariableTypeConverter : JsonConverter<VariableType>
{
    public override VariableType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text"=>VariableType.Text,
            "link"=>VariableType.Link,
            "image"=>VariableType.Image,
            "file"=>VariableType.File,
            _ =>(VariableType)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer, VariableType value, JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            VariableType.Text=>"text",
            VariableType.Link=>"link",
            VariableType.Image=>"image",
            VariableType.File=>"file",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}