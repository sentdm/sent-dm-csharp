using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Profiles;

/// <summary>
/// Brand and KYC data grouped into contact, business, and compliance sections
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BrandsBrandData, BrandsBrandDataFromRaw>))]
public sealed record class BrandsBrandData : JsonModel
{
    /// <summary>
    /// Compliance and TCR information for brand registration
    /// </summary>
    public required BrandComplianceInfo Compliance {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BrandComplianceInfo>(
                "compliance"
            );
        }
        init { this._rawData.Set("compliance", value); }
    }

    /// <summary>
    /// Contact information for brand KYC
    /// </summary>
    public required BrandContactInfo Contact {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BrandContactInfo>(
                "contact"
            );
        }
        init { this._rawData.Set("contact", value); }
    }

    /// <summary>
    /// Business details and address information
    /// </summary>
    public BrandsBrandDataBusiness? Business {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BrandsBrandDataBusiness>(
                "business"
            );
        }
        init { this._rawData.Set("business", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Compliance.Validate();
        this.Contact.Validate();
        this.Business?.Validate();
    }

    public BrandsBrandData ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public BrandsBrandData (BrandsBrandData brandsBrandData) : base(
        brandsBrandData
    )
    {  }
    #pragma warning restore CS8618

    public BrandsBrandData (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    BrandsBrandData (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="BrandsBrandDataFromRaw.FromRawUnchecked"/>
    public static BrandsBrandData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class BrandsBrandDataFromRaw : IFromRawJson<BrandsBrandData>
{
    /// <inheritdoc/>
    public BrandsBrandData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>BrandsBrandData.FromRawUnchecked(rawData);
}

/// <summary>
/// Business details and address information
/// </summary>
[JsonConverter(typeof(BrandsBrandDataBusinessConverter))]
public record class BrandsBrandDataBusiness : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public BrandsBrandDataBusiness (
        BrandBusinessInfo value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BrandsBrandDataBusiness (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="BrandBusinessInfo"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickBrandBusinessInfo(out var value)) {
///     // `value` is of type `BrandBusinessInfo`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickBrandBusinessInfo(
        [NotNullWhen(true)] out BrandBusinessInfo? value
    )
    {
        value =this.Value as BrandBusinessInfo ;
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
///     (BrandBusinessInfo value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<BrandBusinessInfo> brandBusinessInfo,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case BrandBusinessInfo value:
                brandBusinessInfo(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of BrandsBrandDataBusiness");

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
///     (BrandBusinessInfo value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<BrandBusinessInfo, T> brandBusinessInfo,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            BrandBusinessInfo value=>brandBusinessInfo(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of BrandsBrandDataBusiness")
        } ;
    }

    public static implicit operator BrandsBrandDataBusiness (
        BrandBusinessInfo value
    )=> new(value) ;

    public static implicit operator BrandsBrandDataBusiness (
        JsonElement value
    )=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of BrandsBrandDataBusiness");
        }
        this.Switch((brandBusinessInfo) => brandBusinessInfo.Validate(),
        (_) => {});
    }

    public virtual bool Equals(BrandsBrandDataBusiness? other)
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
        { BrandBusinessInfo _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class BrandsBrandDataBusinessConverter : JsonConverter<BrandsBrandDataBusiness?>
{
    public override BrandsBrandDataBusiness? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(
            ref reader,
            options
        );
        try
        {
            var deserialized = JsonSerializer.Deserialize<BrandBusinessInfo>(element, options);
            if (deserialized != null) {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        BrandsBrandDataBusiness? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}