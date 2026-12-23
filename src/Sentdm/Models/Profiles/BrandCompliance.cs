using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Profiles;

[JsonConverter(typeof(JsonModelConverter<BrandCompliance, BrandComplianceFromRaw>))]
public sealed record class BrandCompliance : JsonModel
{
    /// <summary>
    /// Brand relationship level with TCR
    /// </summary>
    public ApiEnum<string, BrandRelationship>? BrandRelationship {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BrandRelationship>>(
                "brand_relationship"
            );
        }
        init { this._rawData.Set("brand_relationship", value); }
    }

    /// <summary>
    /// List of destination countries for messaging
    /// </summary>
    public IReadOnlyList<DestinationCountry>? DestinationCountries {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<DestinationCountry>>(
                "destination_countries"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set<ImmutableArray<DestinationCountry>?>(
                "destination_countries",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Whether this is a TCR (Campaign Registry) application
    /// </summary>
    public bool? IsTcrApplication {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "is_tcr_application"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("is_tcr_application", value);
        }
    }

    /// <summary>
    /// Additional notes about the business or use case
    /// </summary>
    public string? Notes {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "notes"
            );
        }
        init { this._rawData.Set("notes", value); }
    }

    /// <summary>
    /// Phone number prefix for messaging (e.g., "+1")
    /// </summary>
    public string? PhoneNumberPrefix {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "phone_number_prefix"
            );
        }
        init { this._rawData.Set("phone_number_prefix", value); }
    }

    /// <summary>
    /// Always null. The brand's free-text primary use case is no longer stored:
    /// it reached neither TCR nor any decision, and its column is dropped with no
    /// backfill, because the values were prose and the typed equivalent is the campaign's
    /// MessagingUseCaseUS.              Retained so existing v3 clients reading
    /// primary_use_case keep deserializing. Unlike the profile sharing flags, which
    /// can answer false truthfully, there is no value to report here — the field
    /// is present and empty rather than present and wrong.
    /// </summary>
    [Obsolete("deprecated")]
    public string? PrimaryUseCase {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "primary_use_case"
            );
        }
        init { this._rawData.Set("primary_use_case", value); }
    }

    /// <summary>
    /// Business vertical/industry category
    /// </summary>
    public ApiEnum<string, Vertical>? Vertical {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Vertical>>(
                "vertical"
            );
        }
        init { this._rawData.Set("vertical", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.BrandRelationship?.Validate();
        foreach (var item in this.DestinationCountries ?? [])
        {
            item.Validate();
        }
        _ = this.IsTcrApplication;
        _ = this.Notes;
        _ = this.PhoneNumberPrefix;
        _ = this.PrimaryUseCase;
        this.Vertical?.Validate();
    }

    public BrandCompliance ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public BrandCompliance (BrandCompliance brandCompliance) : base(
        brandCompliance
    )
    {  }
    #pragma warning restore CS8618

    public BrandCompliance (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    BrandCompliance (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="BrandComplianceFromRaw.FromRawUnchecked"/>
    public static BrandCompliance FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class BrandComplianceFromRaw : IFromRawJson<BrandCompliance>
{
    /// <inheritdoc/>
    public BrandCompliance FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>BrandCompliance.FromRawUnchecked(rawData);
}

/// <summary>
/// Brand relationship level with TCR
/// </summary>
[JsonConverter(typeof(BrandRelationshipConverter))]
public enum BrandRelationship
{
    BasicAccount, MediumAccount, LargeAccount, SmallAccount, KeyAccount
}sealed class BrandRelationshipConverter : JsonConverter<BrandRelationship>
{
    public override BrandRelationship Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "BASIC_ACCOUNT"=>BrandRelationship.BasicAccount,
            "MEDIUM_ACCOUNT"=>BrandRelationship.MediumAccount,
            "LARGE_ACCOUNT"=>BrandRelationship.LargeAccount,
            "SMALL_ACCOUNT"=>BrandRelationship.SmallAccount,
            "KEY_ACCOUNT"=>BrandRelationship.KeyAccount,
            _ =>(BrandRelationship)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BrandRelationship value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            BrandRelationship.BasicAccount=>"BASIC_ACCOUNT",
            BrandRelationship.MediumAccount=>"MEDIUM_ACCOUNT",
            BrandRelationship.LargeAccount=>"LARGE_ACCOUNT",
            BrandRelationship.SmallAccount=>"SMALL_ACCOUNT",
            BrandRelationship.KeyAccount=>"KEY_ACCOUNT",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}/// <summary>
/// Business vertical/industry category
/// </summary>
[JsonConverter(typeof(VerticalConverter))]
public enum Vertical
{
    Professional,
    RealEstate,
    Healthcare,
    HumanResources,
    Energy,
    Entertainment,
    Retail,
    Transportation,
    Agriculture,
    Insurance,
    Postal,
    Education,
    Hospitality,
    Financial,
    Political,
    Gambling,
    Legal,
    Construction,
    Ngo,
    Manufacturing,
    Government,
    Technology,
    Communication
}sealed class VerticalConverter : JsonConverter<Vertical>
{
    public override Vertical Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "PROFESSIONAL"=>Vertical.Professional,
            "REAL_ESTATE"=>Vertical.RealEstate,
            "HEALTHCARE"=>Vertical.Healthcare,
            "HUMAN_RESOURCES"=>Vertical.HumanResources,
            "ENERGY"=>Vertical.Energy,
            "ENTERTAINMENT"=>Vertical.Entertainment,
            "RETAIL"=>Vertical.Retail,
            "TRANSPORTATION"=>Vertical.Transportation,
            "AGRICULTURE"=>Vertical.Agriculture,
            "INSURANCE"=>Vertical.Insurance,
            "POSTAL"=>Vertical.Postal,
            "EDUCATION"=>Vertical.Education,
            "HOSPITALITY"=>Vertical.Hospitality,
            "FINANCIAL"=>Vertical.Financial,
            "POLITICAL"=>Vertical.Political,
            "GAMBLING"=>Vertical.Gambling,
            "LEGAL"=>Vertical.Legal,
            "CONSTRUCTION"=>Vertical.Construction,
            "NGO"=>Vertical.Ngo,
            "MANUFACTURING"=>Vertical.Manufacturing,
            "GOVERNMENT"=>Vertical.Government,
            "TECHNOLOGY"=>Vertical.Technology,
            "COMMUNICATION"=>Vertical.Communication,
            _ =>(Vertical)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer, Vertical value, JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            Vertical.Professional=>"PROFESSIONAL",
            Vertical.RealEstate=>"REAL_ESTATE",
            Vertical.Healthcare=>"HEALTHCARE",
            Vertical.HumanResources=>"HUMAN_RESOURCES",
            Vertical.Energy=>"ENERGY",
            Vertical.Entertainment=>"ENTERTAINMENT",
            Vertical.Retail=>"RETAIL",
            Vertical.Transportation=>"TRANSPORTATION",
            Vertical.Agriculture=>"AGRICULTURE",
            Vertical.Insurance=>"INSURANCE",
            Vertical.Postal=>"POSTAL",
            Vertical.Education=>"EDUCATION",
            Vertical.Hospitality=>"HOSPITALITY",
            Vertical.Financial=>"FINANCIAL",
            Vertical.Political=>"POLITICAL",
            Vertical.Gambling=>"GAMBLING",
            Vertical.Legal=>"LEGAL",
            Vertical.Construction=>"CONSTRUCTION",
            Vertical.Ngo=>"NGO",
            Vertical.Manufacturing=>"MANUFACTURING",
            Vertical.Government=>"GOVERNMENT",
            Vertical.Technology=>"TECHNOLOGY",
            Vertical.Communication=>"COMMUNICATION",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}