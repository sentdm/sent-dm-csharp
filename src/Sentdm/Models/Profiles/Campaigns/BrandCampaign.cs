using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Profiles.Campaigns;

/// <summary>
/// A 10DLC campaign registered for a brand.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BrandCampaign, BrandCampaignFromRaw>))]
public sealed record class BrandCampaign : JsonModel
{
    public string? ID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "id"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("id", value);
        }
    }

    public DateTimeOffset? BilledDate {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>(
                "billedDate"
            );
        }
        init { this._rawData.Set("billedDate", value); }
    }

    public string? BrandID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "brandId"
            );
        }
        init { this._rawData.Set("brandId", value); }
    }

    public double? Cost {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>(
                "cost"
            );
        }
        init { this._rawData.Set("cost", value); }
    }

    public DateTimeOffset? CreatedAt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>(
                "createdAt"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("createdAt", value);
        }
    }

    public string? CustomerID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "customerId"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("customerId", value);
        }
    }

    /// <summary>
    /// True once every carrier has completed its DCA election and the campaign is
    /// operationally ready for traffic.
    /// </summary>
    public bool? DcaElectionsComplete {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "dcaElectionsComplete"
            );
        }
        init { this._rawData.Set("dcaElectionsComplete", value); }
    }

    public DateTimeOffset? DcaElectionsCompletedAt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>(
                "dcaElectionsCompletedAt"
            );
        }
        init { this._rawData.Set("dcaElectionsCompletedAt", value); }
    }

    public string? Description {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "description"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("description", value);
        }
    }

    /// <summary>
    /// True when the one-time campaign submission fee has already been charged.
    /// </summary>
    public bool? HasSubmissionTransaction {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "hasSubmissionTransaction"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("hasSubmissionTransaction", value);
        }
    }

    public string? HelpKeywords {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "helpKeywords"
            );
        }
        init { this._rawData.Set("helpKeywords", value); }
    }

    public string? HelpMessage {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "helpMessage"
            );
        }
        init { this._rawData.Set("helpMessage", value); }
    }

    /// <summary>
    /// Whether the campaign is the organization's, which the profile runs on, rather
    /// than one of the profile's own. A profile running on its organization's campaign
    /// can hold campaigns of its own beside it, and the list returns both.
    /// </summary>
    public bool? IsInherited {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "isInherited"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("isInherited", value);
        }
    }

    public string? MessageFlow {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "messageFlow"
            );
        }
        init { this._rawData.Set("messageFlow", value); }
    }

    public string? Name {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "name"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("name", value);
        }
    }

    public string? OptinKeywords {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "optinKeywords"
            );
        }
        init { this._rawData.Set("optinKeywords", value); }
    }

    public string? OptinMessage {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "optinMessage"
            );
        }
        init { this._rawData.Set("optinMessage", value); }
    }

    public string? OptoutKeywords {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "optoutKeywords"
            );
        }
        init { this._rawData.Set("optoutKeywords", value); }
    }

    public string? OptoutMessage {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "optoutMessage"
            );
        }
        init { this._rawData.Set("optoutMessage", value); }
    }

    public string? PrivacyPolicyLink {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "privacyPolicyLink"
            );
        }
        init { this._rawData.Set("privacyPolicyLink", value); }
    }

    public ApiEnum<string, Status>? Status {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Status>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    public DateTimeOffset? SubmittedAt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>(
                "submittedAt"
            );
        }
        init { this._rawData.Set("submittedAt", value); }
    }

    public bool? SubmittedToTcr {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "submittedToTCR"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("submittedToTCR", value);
        }
    }

    /// <summary>
    /// The Campaign Registry identifier, once the campaign has been accepted.
    /// </summary>
    public string? TcrCampaignID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "tcrCampaignId"
            );
        }
        init { this._rawData.Set("tcrCampaignId", value); }
    }

    /// <summary>
    /// Surfaced so customers can see why a submission did not reach the registry.
    /// </summary>
    public string? TcrSyncError {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "tcrSyncError"
            );
        }
        init { this._rawData.Set("tcrSyncError", value); }
    }

    public string? TermsAndConditionsLink {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "termsAndConditionsLink"
            );
        }
        init { this._rawData.Set("termsAndConditionsLink", value); }
    }

    /// <summary>
    /// Campaign type (for example KYC or App).
    /// </summary>
    public string? Type {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "type"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("type", value);
        }
    }

    public DateTimeOffset? UpdatedAt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>(
                "updatedAt"
            );
        }
        init { this._rawData.Set("updatedAt", value); }
    }

    public IReadOnlyList<CampaignUseCase>? UseCases {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<CampaignUseCase>>(
                "useCases"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set<ImmutableArray<CampaignUseCase>?>(
                "useCases",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Expected messaging volume for this campaign — customer-supplied on create/update,
    /// and the             input to both the TCR usecase classification (LOW_VOLUME
    /// vs MIXED/specific) and the campaign fee             tier. Surfaced so customers
    /// can read back the value they set.
    /// </summary>
    public string? Volume {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "volume"
            );
        }
        init { this._rawData.Set("volume", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.BilledDate;
        _ = this.BrandID;
        _ = this.Cost;
        _ = this.CreatedAt;
        _ = this.CustomerID;
        _ = this.DcaElectionsComplete;
        _ = this.DcaElectionsCompletedAt;
        _ = this.Description;
        _ = this.HasSubmissionTransaction;
        _ = this.HelpKeywords;
        _ = this.HelpMessage;
        _ = this.IsInherited;
        _ = this.MessageFlow;
        _ = this.Name;
        _ = this.OptinKeywords;
        _ = this.OptinMessage;
        _ = this.OptoutKeywords;
        _ = this.OptoutMessage;
        _ = this.PrivacyPolicyLink;
        this.Status?.Validate();
        _ = this.SubmittedAt;
        _ = this.SubmittedToTcr;
        _ = this.TcrCampaignID;
        _ = this.TcrSyncError;
        _ = this.TermsAndConditionsLink;
        _ = this.Type;
        _ = this.UpdatedAt;
        foreach (var item in this.UseCases ?? [])
        {
            item.Validate();
        }
        _ = this.Volume;
    }

    public BrandCampaign ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public BrandCampaign (BrandCampaign brandCampaign) : base(brandCampaign)
    {  }
    #pragma warning restore CS8618

    public BrandCampaign (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    BrandCampaign (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="BrandCampaignFromRaw.FromRawUnchecked"/>
    public static BrandCampaign FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class BrandCampaignFromRaw : IFromRawJson<BrandCampaign>
{
    /// <inheritdoc/>
    public BrandCampaign FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>BrandCampaign.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(StatusConverter))]
public enum Status
{
    SentCreated, Active, Expired
}sealed class StatusConverter : JsonConverter<Status>
{
    public override Status Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "SENT_CREATED"=>Status.SentCreated,
            "ACTIVE"=>Status.Active,
            "EXPIRED"=>Status.Expired,
            _ =>(Status)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer, Status value, JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            Status.SentCreated=>"SENT_CREATED",
            Status.Active=>"ACTIVE",
            Status.Expired=>"EXPIRED",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}